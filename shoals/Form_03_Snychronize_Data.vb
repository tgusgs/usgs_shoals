Public Class Form_03_Snychronize_Data


    Private Sub Form_02_Snychronize_Data_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Synchronize_dataGridView.Visible = False
        Synchronize_Data_progressBar.Value = 0
        Synchronize_Data_progressBar.Visible = False
        Synchronize_Done_label.Visible = False
        Synchronize_Done_label.Text = "Done"
        Synchronize_Data_button.Enabled = True
    End Sub

    Private Sub Synchronize_Data_button_Click(sender As System.Object, e As System.EventArgs) Handles Synchronize_Data_button.Click

        Synchronize_Data_button.Enabled = False

        Synchronize_dataGridView.Visible = True
        Synchronize_Data_progressBar.Visible = True

        Application.DoEvents()

        Dim totalRecordsAdded = Form__main.Synchronize(Synchronize_dataGridView, Synchronize_Data_progressBar, count_label)

        Synchronize_Done_label.Text += vbNewLine & totalRecordsAdded.ToString & " total records added"
        Synchronize_Done_label.Visible = True

        Synchronize_Data_button.Enabled = True

    End Sub

End Class