Option Strict Off

Public Module dasa_mod_ctrl_status_window

    Public status_window_external_form As Form = Nothing
    Public status_window_external_exists As Boolean = False

#Region "c_form_status_window" '                                        Class c_form_status_window


    Public Class c_form_status_window_class_delegate

        Public Delegate Sub Cancel_Notice_Display_Sub_Delegate(ByVal Cancel_Notice_Display_Sub_indx As Integer)

    End Class

    Public Class c_form_status_window_class

        ' ------------------------------------------------------------------------------------------------------------
        ' ------------------------------------------------------------------------------------------------------------
        ' ------------------------------------------------------------------------------------------------------------

        Friend Sub New(ByRef Cancel_Notice_Display_Sub As c_form_status_window_class_delegate.Cancel_Notice_Display_Sub_Delegate,
        ByRef Cancel_Notice_Display_Sub_indx As Integer)

            Cancel_Notice_Display_Sub_Procedure = Cancel_Notice_Display_Sub
            Cancel_Notice_Display_Sub_indx_int = Cancel_Notice_Display_Sub_indx

            status_window_name = "status_window_" & Now.ToString("yyyyMMdd_HHmmssffff")
            status_window_thread = New System.Threading.Thread(AddressOf status_window_create_form)
            status_window_thread.Start()

            Do
                status_window_form = Application.OpenForms(status_window_name)
                System.Threading.Thread.Sleep(7)
            Loop While IsNothing(status_window_form)

            status_window_form_RichTextBox_descrip = CType(status_window_form.Controls("RichTextBox_descrip"), RichTextBox)
            status_window_form_RichTextBox_status = CType(status_window_form.Controls("RichTextBox_status"), RichTextBox)
            status_window_form_RichTextBox_found = CType(status_window_form.Controls("RichTextBox_found"), RichTextBox)
            status_window_form_progressBar_progress = CType(status_window_form.Controls("progressBar_progress"), ProgressBar)

            f_form_is_open_flag = True
            status_window_external_exists = True
        End Sub

        Friend Cancel_Notice_Display_Sub_Procedure As c_form_status_window_class_delegate.Cancel_Notice_Display_Sub_Delegate = Nothing
        Friend Cancel_Notice_Display_Sub_indx_int As Integer = -1

        Friend status_window_form As Form = Nothing
        Friend status_window_form_RichTextBox_descrip As RichTextBox = Nothing
        Friend status_window_form_RichTextBox_status As RichTextBox = Nothing
        Friend status_window_form_RichTextBox_found As RichTextBox = Nothing
        Friend status_window_form_progressBar_progress As ProgressBar = Nothing

        ' ------------------------------------------------------------------------------------------------------------
        ' ------------------------------------------------------------------------------------------------------------
        ' ------------------------------------------------------------------------------------------------------------

        Friend Sub t_form_show()
            Try
                c_ctrl_invoke.decoderRing_GetSet(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ShowHide, True, True)
                c_ctrl_invoke.decoderRing_GetSet(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_BringToFront, True, True)
            Catch ex As Exception
            End Try
        End Sub


        Friend t_form_close_active As Boolean = False
        Friend Sub t_form_close()

            t_form_close_active = True

            status_window_form_ClosedByProgram = True

            Try
                application_doevents(doevents_true)
                c_ctrl_invoke.decoderRing_GetSet(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Close_Form, True, True)
                application_doevents(doevents_true)
            Catch ex As Exception
            End Try

            Try
                application_doevents(doevents_true)
                c_ctrl_invoke.decoderRing_GetSet(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Dispose, True, True)
                application_doevents(doevents_true)
            Catch ex As Exception
            End Try

            'Try
            '    status_window_thread.Abort()
            '    Do
            '        System.Threading.Thread.Sleep(7)
            '    Loop While status_window_thread.ThreadState >= Threading.ThreadState.Running
            'Catch ex As Exception
            'End Try

            t_form_close_active = False

        End Sub

        Friend Function t_form_is_open() As Boolean
            Return f_form_is_open_flag
        End Function

        Friend Property t_form_title_text As String
            Get
                Try
                    Return c_ctrl_invoke.decoderRing_Get_Str(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text)
                Catch ex As Exception
                    Return ""
                End Try
            End Get
            Set(value As String)
                Try
                    c_ctrl_invoke.decoderRing_GetSet(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, value)
                Catch ex As Exception
                End Try
            End Set
        End Property

        Friend Property t_form_label_descrip_text As String
            Get
                Try
                    Return c_ctrl_invoke.decoderRing_Get_Str(status_window_form_RichTextBox_descrip, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text)
                Catch ex As Exception
                    Return ""
                End Try
            End Get
            Set(value As String)
                Try
                    c_ctrl_invoke.decoderRing_GetSet(status_window_form_RichTextBox_descrip, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, value)
                Catch ex As Exception
                End Try
            End Set
        End Property

        Friend Property t_form_label_status_text As String
            Get
                Try
                    Return c_ctrl_invoke.decoderRing_Get_Str(status_window_form_RichTextBox_status, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text)
                Catch ex As Exception
                    Return ""
                End Try
            End Get
            Set(value As String)
                Try
                    c_ctrl_invoke.decoderRing_GetSet(status_window_form_RichTextBox_status, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, value)
                Catch ex As Exception
                End Try
            End Set
        End Property

        Friend Property t_form_label_found_text As String
            Get
                Try
                    Return c_ctrl_invoke.decoderRing_Get_Str(status_window_form_RichTextBox_found, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text)
                Catch ex As Exception
                    Return ""
                End Try
            End Get
            Set(value As String)
                Try
                    c_ctrl_invoke.decoderRing_GetSet(status_window_form_RichTextBox_found, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, value)
                Catch ex As Exception
                End Try
            End Set
        End Property

        Const progressBar_progress_Max_steps As Double = 20

        Private progressBar_progress_value_loc As Double = 0
        Private progressBar_progress_steps_loc As Double = 1
        Private progressBar_progress_inc_loc As Double = 1
        Private progressBar_progress_steps_cnt_loc As Integer = 0

        Friend Property t_form_progressBar_progress_steps As Integer
            Get
                Return progressBar_progress_steps_cnt_loc
            End Get

            Set(value As Integer)

                progressBar_progress_steps_loc = value

                If progressBar_progress_steps_loc < 1 Then progressBar_progress_steps_loc = 1

                progressBar_progress_inc_loc = (progressBar_progress_Max_steps / progressBar_progress_steps_loc) * (100.0# / progressBar_progress_Max_steps)

                progressBar_progress_value_loc = 1

                t_form_progressBar_progress_value = 1

                Try
                    c_ctrl_invoke.decoderRing_Set(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_BringToFront, True)
                    c_ctrl_invoke.decoderRing_Set(status_window_form, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ShowHide, True)
                Catch ex As Exception
                End Try

            End Set
        End Property

        Friend Sub t_form_progressBar_progress_next_step()

            Dim last_progressBar_progress_value_loc As Double = progressBar_progress_value_loc

            progressBar_progress_value_loc += progressBar_progress_inc_loc

            If (Int(progressBar_progress_value_loc) > Int(last_progressBar_progress_value_loc)) Then
                t_form_progressBar_progress_value = CInt(progressBar_progress_value_loc)
            End If

        End Sub

        Friend Property t_form_progressBar_progress_value As Integer
            Get
                Try
                    progressBar_progress_value_loc = c_ctrl_invoke.decoderRing_Get_Int(status_window_form_progressBar_progress, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Value_ProgressBar)
                    Return CInt(progressBar_progress_value_loc)
                Catch ex As Exception
                    Return -1
                End Try
            End Get
            Set(value As Integer)
                Try
                    Dim safe_value As Integer = value
                    If safe_value > 100 Then safe_value = 100
                    If safe_value < 0 Then safe_value = 0
                    progressBar_progress_value_loc = safe_value
                    c_ctrl_invoke.decoderRing_GetSet(status_window_form_progressBar_progress, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Value_ProgressBar, True, progressBar_progress_value_loc)
                Catch ex As Exception
                End Try
            End Set
        End Property

        ' ------------------------------------------------------------------------------------------------------------
        ' ------------------------------------------------------------------------------------------------------------
        ' ------------------------------------------------------------------------------------------------------------


        ReadOnly status_window_thread As System.Threading.Thread = Nothing

        ReadOnly status_window_name As String = ""

        Private Sub status_window_create_form()

            Using frm As New Form

                '
                'RichTextBox_Descrip
                '
                Dim RichTextBox_descrip As New RichTextBox
                RichTextBox_descrip.Name = "RichTextBox_descrip"
                RichTextBox_descrip.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
                RichTextBox_descrip.BackColor = System.Drawing.SystemColors.Control
                RichTextBox_descrip.BorderStyle = System.Windows.Forms.BorderStyle.None
                RichTextBox_descrip.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
                RichTextBox_descrip.Location = New System.Drawing.Point(1, 1)
                RichTextBox_descrip.Size = New System.Drawing.Size(479, 106)
                RichTextBox_descrip.TabIndex = 0
                RichTextBox_descrip.Text = " "


                '
                'RichTextBox_Status
                '
                Dim RichTextBox_status As New RichTextBox
                RichTextBox_status.Name = "RichTextBox_status"

                RichTextBox_status.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
                RichTextBox_status.BackColor = System.Drawing.SystemColors.Control
                RichTextBox_status.BorderStyle = System.Windows.Forms.BorderStyle.None
                RichTextBox_status.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
                RichTextBox_status.Location = New System.Drawing.Point(44, 135)
                RichTextBox_status.Size = New System.Drawing.Size(398, 64)

                RichTextBox_status.TabIndex = 1
                RichTextBox_status.Text = " "




                '
                'RichTextBox_Found
                '
                Dim RichTextBox_found As New RichTextBox
                RichTextBox_found.Name = "RichTextBox_found"

                RichTextBox_found.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
                RichTextBox_found.BackColor = System.Drawing.SystemColors.Control
                RichTextBox_found.BorderStyle = System.Windows.Forms.BorderStyle.None
                RichTextBox_found.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
                RichTextBox_found.Location = New System.Drawing.Point(1, 223)
                RichTextBox_found.Size = New System.Drawing.Size(479, 63)
                RichTextBox_found.TabIndex = 2
                RichTextBox_found.Text = " "




                '
                'ProgressBar_Progress
                '
                Dim progressBar_progress = New System.Windows.Forms.ProgressBar()
                progressBar_progress.Name = "progressBar_progress"
                progressBar_progress.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
                progressBar_progress.Location = New System.Drawing.Point(61, 289)
                progressBar_progress.Size = New System.Drawing.Size(419, 23)



                '
                'Label_Progress
                '
                Dim Label_Progress = New System.Windows.Forms.Label()
                Label_Progress.Name = "Label_Progress"
                Label_Progress.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
                Label_Progress.AutoSize = True
                Label_Progress.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
                Label_Progress.Location = New System.Drawing.Point(3, 289)
                Label_Progress.Size = New System.Drawing.Size(50, 20)




                frm.Name = status_window_name
                frm.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
                frm.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
                frm.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
                frm.ClientSize = New System.Drawing.Size(481, 313)

                frm.Controls.Add(RichTextBox_descrip)
                frm.Controls.Add(RichTextBox_status)
                frm.Controls.Add(RichTextBox_found)
                frm.Controls.Add(progressBar_progress)
                frm.Controls.Add(Label_Progress)


                frm.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
                frm.Text = " "
                frm.TopMost = True
                frm.ResumeLayout(False)
                frm.PerformLayout()

                AddHandler frm.FormClosed, AddressOf status_window_form_Closed

                status_window_external_form = frm

                Application.Run(frm)
            End Using
        End Sub

        Private status_window_form_ClosedByProgram As Boolean = False

        Friend f_form_is_open_flag As Boolean = False
        Private Sub status_window_form_Closed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) ' Handles f.FormClosed {AddHandler}

            status_window_external_exists = False
            f_form_is_open_flag = False

            If e.CloseReason = CloseReason.UserClosing Then

                If status_window_form_ClosedByProgram = False Then

                    If Not (IsNothing(Cancel_Notice_Display_Sub_Procedure)) Then
                        Try
                            Cancel_Notice_Display_Sub_Procedure(Cancel_Notice_Display_Sub_indx_int)
                        Catch ex As Exception
                        End Try
                    End If
                End If

            End If

        End Sub

    End Class

#End Region '                                                  Class c_form_status_window


End Module

