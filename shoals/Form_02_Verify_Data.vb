Public Class Form_02_Verify_Data
    Private Sub Form_02_Verify_Data_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Form_02_Verify_Data_Load_actions()
    End Sub

    Public Sub Form_02_Verify_Data_Load_actions()
        Verify_dataGridView.Visible = False
        Verify_Data_progressBar.Value = 0
        Verify_Data_progressBar.Visible = False
        Verify_Done_label.Visible = False
        Verify_Done_label.Text = "Done"
        Verify_Data_button.Enabled = True
        Verify_Data_Narrative_label.BackColor = Color.LightYellow
        Me.FormBorderStyle = FormBorderStyle.Sizable
    End Sub

    Private Sub Verify_Data_button_Click(sender As Object, e As EventArgs) Handles Verify_Data_button.Click
        Verify_Data_button_Click_actions()
    End Sub

    Public Function Verify_Data_button_Click_actions(Optional external_call As Boolean = False) As Integer

        If external_call = True Then
            Me.Show()
            Verify_Data_Narrative_label.BackColor = Color.Gainsboro
            Me.FormBorderStyle = FormBorderStyle.SizableToolWindow
            Me.CenterToParent()
        End If

        Verify_Data_button.Enabled = False

        Verify_dataGridView.Visible = True
        Verify_Data_progressBar.Visible = True

        Application.DoEvents()

        Dim errors_found = Form__main.Verify(Verify_dataGridView, Verify_Data_progressBar)
        'Verify_Done_label.Text += vbNewLine & errors_found.ToString & " errors found"
        Verify_Done_label.Visible = True

        If external_call = False Then
            Verify_Data_button.Enabled = True
        Else
            If errors_found = 0 Then
                Dim current_dateTime = Now
                Do Until Now - current_dateTime >= New TimeSpan(0, 0, 0, 0, 500)
                    Application.DoEvents()
                    System.Threading.Thread.Sleep(7)
                Loop
                Me.Dispose()
            End If
        End If

        Return errors_found
    End Function





End Class