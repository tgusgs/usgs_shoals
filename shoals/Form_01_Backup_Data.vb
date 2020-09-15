Public Class Form_01_Backup_Data

    Dim dataDrive_Prime_Dirs_OK() As Boolean

    Private Sub Form_01_Backup_Data_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Backup_Data_progressBar.Value = 0
        Backup_Data_progressBar.Visible = False
        Backup_Done_label.Visible = False
        Backup_Done_label.Text = "Done"
        Backup_Data_button.Enabled = True

        Dim result As Integer = 0

        result = Form__main.Backup_input(Backup_InputList:=Backup_Data_Input_Files_ListBox,
                                         Backup_OutputList:=Backup_Data_Output_Files_ListBox,
                                         Backup_progressbar:=Backup_Data_progressBar,
                                         dataDrive_Prime_Dirs_OK_for_backup:=dataDrive_Prime_Dirs_OK)

    End Sub

    Private Sub Backup_Data_button_Click(sender As Object, e As EventArgs) Handles Backup_Data_button.Click

        Backup_Data_button.Enabled = False

        Dim result As Integer = 0

        result = Form__main.Backup_output(Backup_InputList:=Backup_Data_Input_Files_ListBox,
                                          Backup_OutputList:=Backup_Data_Output_Files_ListBox,
                                          Backup_progressbar:=Backup_Data_progressBar,
                                          dataDrive_Prime_Dirs_OK_for_backup:=dataDrive_Prime_Dirs_OK)

        If result <> 0 Then
            Backup_Done_label.Text = "Done" & vbNewLine & "Backup Errors"
        Else
            Backup_Data_progressBar.ForeColor = Color.FromArgb(0, 0, 170)
            Backup_Done_label.ForeColor = Color.FromArgb(0, 0, 170)
        End If

        Backup_Done_label.Visible = True

        Backup_Data_button.Enabled = True

    End Sub

End Class