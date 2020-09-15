Public Class Form_04_Export_Data

    Private Sub Form_01_Export_Data_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Export_Data_progressBar.Value = 0
        Export_Data_progressBar.Visible = False
        Done_label.Visible = False
        Done_label.Text = "Done"
    End Sub

    Private Sub Export_Data_To_Selected_File_button_Click(sender As System.Object, e As System.EventArgs) Handles Export_Data_To_Selected_File_button.Click
        Export_Data_To_Selected_File_button.Enabled = False

        Dim control_file_Output_dialog As New SaveFileDialog()

        control_file_Output_dialog.FileName = Project_version_str & "_Export.txt"
        control_file_Output_dialog.InitialDirectory = "c:\" & DataDir_c_global
        control_file_Output_dialog.OverwritePrompt = True
        control_file_Output_dialog.RestoreDirectory = True
        control_file_Output_dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        control_file_Output_dialog.FilterIndex = 1

        If control_file_Output_dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then

            If control_file_Output_dialog.FileName.ToUpper.IndexOf("_DATA") >= 0 Then

                Dim control_file_Output_dialog_FileName = System.IO.Path.GetFileName(control_file_Output_dialog.FileName)

                MsgBox("Great horny toads! What are ya doin'...    " & vbNewLine & vbNewLine &
                               "                                    [Yosemite Sam, 1948, High Diving Hare]" & vbNewLine & vbNewLine & vbNewLine & vbNewLine &
                               "     Save exported data to file: " & control_file_Output_dialog_FileName & vbNewLine & vbNewLine & vbNewLine &
                               "     You are attempting to export on top of main data file." & vbNewLine & vbNewLine & vbNewLine &
                               "Main data file would be destroyed --- Export canceled" & vbNewLine,
                               Buttons:=MsgBoxStyle.Critical)
            Else
                Export_Data_Ouput_PathLabel.Text = control_file_Output_dialog.FileName
                Export_Data_progressBar.Visible = True
                Application.DoEvents()
                Dim numRecords As Integer = Form__main.Review_DataGridView_Export(Export_Data_Ouput_PathLabel.Text, Export_Data_progressBar)
                Done_label.Text += vbNewLine & numRecords.ToString & " records"
                Done_label.Visible = True
            End If
        End If

        Export_Data_To_Selected_File_button.Enabled = True
    End Sub

End Class