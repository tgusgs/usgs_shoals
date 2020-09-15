


Public Module dasa_mod_Form__startup_with_process



    Public Sub startup_with_process(Optional ByVal set_project_str As String = "",
                                    Optional ByRef Tag_Reader_tsk As Global.System.Threading.Tasks.Task = Nothing)

        If (Form__splash.Visible) Then
            Form__splash.show_exiting_sign()
        ElseIf (set_project_str.Length > 0) Then
            Form__splash.Form__select_project_Load_skip()
            Form__splash.BringToFront()
            Form__splash.show_exiting_sign()
            Form__splash.Visible = True
            Application.DoEvents()
        End If

        My.Settings.last_Project = ""
        My.Settings.Save()


        If status_window_external_exists Then

            Form__splash.Form__select_project_Load_skip()
            Form__splash.BringToFront()
            Form__splash.show_exiting_sign()
            Form__splash.Visible = True
            Form__main.Visible = False
            Application.DoEvents()


            Form__main.Sys_Action_Status_label_DoubleClick_actions()

            Do While status_window_external_exists = True
                Application.DoEvents()
                System.Threading.Thread.Sleep(30)
                Dim z = 3
            Loop

            Do Until Form__main.Rediscover_Tag_Reader_tsk.Status = Threading.Tasks.TaskStatus.RanToCompletion
                Application.DoEvents()
                System.Threading.Thread.Sleep(30)
                Dim z = 3
            Loop

        End If

        If Not (IsNothing(Tag_Reader_tsk)) Then
            Try
                Tag_Reader_tsk.Dispose()
            Catch ex As Exception
            End Try

            Try
                Dim stop_after_10_secs As New Stopwatch : stop_after_10_secs.Start()
                ' Do While ((Not (IsNothing(Tag_Reader_tsk))) Or stop_after_10_secs.ElapsedMilliseconds > 10000)
                Do Until ((Tag_Reader_tsk.Status = Threading.Tasks.TaskStatus.RanToCompletion) Or stop_after_10_secs.ElapsedMilliseconds > 10000)
                    Application.DoEvents()
                    System.Threading.Thread.Sleep(7)
                Loop
                stop_after_10_secs = Nothing
            Catch ex As Exception
            End Try
        End If


        Dim my_exe_fullpath As String = System.Reflection.Assembly.GetExecutingAssembly().GetName.CodeBase.ToString.Replace(".EXE", ".exe").Replace("file:///", "").Replace("/", "\")

        Dim p As Process = New Process
        p.StartInfo.FileName = my_exe_fullpath

        p.StartInfo.Arguments = set_project_str
        'p.StartInfo.UseShellExecute = True
        p.StartInfo.WindowStyle = ProcessWindowStyle.Normal
        p.StartInfo.WorkingDirectory = Environment.CurrentDirectory
        'p.StartInfo.Verb = "runas"
        Try
            p.Start()
            System.Environment.Exit(0)
            '  p.WaitForExit()
            '  result = p.ExitCode

        Catch ex As Exception
            If Not (ex.ToString.ToLower.IndexOf("Unable to run: " & my_exe_fullpath) >= 0) Then
                MsgBox("Error: " & ex.ToString, MsgBoxStyle.Critical)
            End If
        End Try


    End Sub


End Module


