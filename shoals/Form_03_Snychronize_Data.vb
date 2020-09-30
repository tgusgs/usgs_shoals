Public Class Form_03_Snychronize_Data


    Private Sub Form_03_Snychronize_Data_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Form_03_Snychronize_Data_Load_actions()
    End Sub


    Public Sub Form_03_Snychronize_Data_Load_actions()
        Synchronize_dataGridView.Visible = False
        Synchronize_Data_progressBar.Value = 0
        Synchronize_Data_progressBar.Visible = False
        Synchronize_Done_label.Visible = False
        Synchronize_Done_label.Text = "Done"
        Synchronize_Data_button.Enabled = True
        Synchronize_Data_Narrative_label.BackColor = Color.LightYellow
        Me.FormBorderStyle = FormBorderStyle.Sizable
    End Sub

    Private Sub Synchronize_Data_button_Click(sender As System.Object, e As System.EventArgs) Handles Synchronize_Data_button.Click

        Synchronize_Data_button_Click_actions()

    End Sub


    Public Function Synchronize_Data_button_Click_actions(Optional external_call As Boolean = False) As Integer

        If external_call Then
            Me.Show()
            Synchronize_Data_Narrative_label.BackColor = Color.Gainsboro
            Me.FormBorderStyle = FormBorderStyle.SizableToolWindow
            Me.CenterToParent()
        End If

        Synchronize_Data_button.Enabled = False

        Synchronize_dataGridView.Visible = True
        Synchronize_Data_progressBar.Visible = True

        Application.DoEvents()

        Dim totalRecordsAdded = Form__main.Synchronize(Synchronize_dataGridView, Synchronize_Data_progressBar, count_label)

        Synchronize_Done_label.Text += vbNewLine & totalRecordsAdded.ToString & " total records added"
        Synchronize_Done_label.Visible = True

        If external_call = False Then
            Synchronize_Data_button.Enabled = True
        Else
            If totalRecordsAdded = 0 Then
                Dim current_dateTime = Now
                Do Until Now - current_dateTime >= New TimeSpan(0, 0, 0, 0, 500)
                    Application.DoEvents()
                    System.Threading.Thread.Sleep(7)
                Loop
                Me.Dispose()
            End If
        End If

        Return totalRecordsAdded
    End Function

End Class