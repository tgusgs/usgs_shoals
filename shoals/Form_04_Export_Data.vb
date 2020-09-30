Public Class Form_04_Export_Data

    Private Sub Form_01_Export_Data_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Export_Data_progressBar.Value = 0
        Export_Data_progressBar.Visible = False
        Done_label.Visible = False
        Done_label.Text = "Done"
        Export_Data_Narrative_label.BackColor = Color.LightYellow
        Me.FormBorderStyle = FormBorderStyle.Sizable
    End Sub

    Private Sub Export_Data_To_Selected_File_button_Click(sender As System.Object, e As System.EventArgs) Handles Export_Data_To_Selected_File_button.Click
        Export_Data_To_Selected_File_button_Click_actions()
    End Sub


    Dim export_file_Output_dialog As New SaveFileDialog()

    Public Function Export_Data_Select_Output_File() As String
        Dim result As String = ""

        export_file_Output_dialog.Title = "Export Shoals Data"
        export_file_Output_dialog.FileName = Project_version_str & "_Export.txt"
        export_file_Output_dialog.InitialDirectory = "c:\" & DataDir_c_global
        export_file_Output_dialog.OverwritePrompt = True
        export_file_Output_dialog.RestoreDirectory = True
        export_file_Output_dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        export_file_Output_dialog.FilterIndex = 1

        If export_file_Output_dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then

            If export_file_Output_dialog.FileName.ToUpper.IndexOf("_DATA") >= 0 Then

                Dim export_file_Output_dialog_FileName = System.IO.Path.GetFileName(export_file_Output_dialog.FileName)

                MsgBox("Great horny toads! What are ya doin'...    " & vbNewLine & vbNewLine &
                               "                                    [Yosemite Sam, 1948, High Diving Hare]" & vbNewLine & vbNewLine & vbNewLine & vbNewLine &
                               "     Save exported data to file: " & export_file_Output_dialog_FileName & vbNewLine & vbNewLine & vbNewLine &
                               "     You are attempting to export on top of main data file." & vbNewLine & vbNewLine & vbNewLine &
                               "Main data file would be destroyed --- Export canceled" & vbNewLine,
                               Buttons:=MsgBoxStyle.Critical)
            Else
                result = export_file_Output_dialog.FileName
            End If
        End If

        Return result
    End Function


    Public Sub Export_Data_To_Selected_File_button_Click_actions(Optional external_call As Boolean = False,
                                                                 Optional passed_output_filepath As String = "")

        Export_Data_To_Selected_File_button.Enabled = False

        Dim output_filepath As String = ""

        If external_call Then
            Me.Show()
            Me.CenterToParent()
            Export_Data_Narrative_label.BackColor = Color.Gainsboro
            Me.FormBorderStyle = FormBorderStyle.FixedToolWindow
            output_filepath = passed_output_filepath.Trim
        Else
            output_filepath = Export_Data_Select_Output_File()
            If output_filepath.Trim.Length <= 0 Then
                Export_Data_To_Selected_File_button.Enabled = True
                Exit Sub
            End If
        End If

        Export_Data_Ouput_PathLabel.Text = export_file_Output_dialog.FileName
        Export_Data_progressBar.Visible = True
        Application.DoEvents()

        Dim numRecords As Integer = Form__main.Review_DataGridView_Export(output_filepath, Export_Data_progressBar)
        Done_label.Text += vbNewLine & numRecords.ToString & " records"
        Done_label.Visible = True

        Application.DoEvents()

        If external_call Then
            'Dim current_dateTime = Now
            'Do Until Now - current_dateTime >= New TimeSpan(0, 0, 2)
            '    Application.DoEvents()
            '    System.Threading.Thread.Sleep(7)
            'Loop
            'Me.Dispose()
            Do While Me.Visible
                Application.DoEvents()
                System.Threading.Thread.Sleep(7)
            Loop
        Else
            Export_Data_To_Selected_File_button.Enabled = True
        End If

    End Sub


End Class