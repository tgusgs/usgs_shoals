
Public Module dasa_mod_ctrl


#Region "c_getControls" '                                               Class - get list of controls
    Public Class c_getControls

        ' http://stackoverflow.com/questions/3419159/how-to-get-all-child-controls-of-a-winform-of-a-specific-type-button-textbox

        Public Function GetAllControls(Of T)(ByVal searchWithin As Control) As List(Of Control)

            Dim returnList As New List(Of Control)

            If searchWithin.HasChildren = True Then

                For Each ctrl As Control In searchWithin.Controls
                    If TypeOf ctrl Is T Then
                        returnList.Add(ctrl)
                    End If
                    returnList.AddRange(GetAllControls(Of T)(ctrl))
                Next

            ElseIf searchWithin.HasChildren = False Then

                For Each ctrl As Control In searchWithin.Controls
                    If TypeOf ctrl Is T Then
                        returnList.Add(ctrl)
                    End If
                    returnList.AddRange(GetAllControls(Of T)(ctrl))
                Next

            End If

            Return returnList

        End Function



        Public Function GetControlByName(ByVal searchWithin As Control, ByVal NameOfCtrl As String, ByRef ctrl As Control) As Integer
            Dim result As Integer = -1

            Dim ctl_List As New List(Of Control)
            ctl_List = GetAllControls(Of Control)(searchWithin)

            ctrl = Nothing

            For i As Integer = 0 To ctl_List.Count - 1
                If ctl_List(i).Name = NameOfCtrl Then
                    result = 0
                    ctrl = ctl_List(i)
                    Exit For
                End If
            Next

            Return result
        End Function

    End Class

#End Region '                                                         Class - get list of controls


#Region "c_ctrl_invoke -Invoke Assignments for 'thread-safe' calls" '   Class c_ctrl_invoke

    Public Class c_ctrl_invoke



        ' --------------------------------------------------------------------------------------------------------------------
        '           Controls
        ' --------------------------------------------------------------------------------------------------------------------



        Enum decoderRing_GetSet_ENUM
            dr_Text

            dr_Text_AddToExisting

            dr_BackColor

            dr_ForeColor

            dr_Enabled

            dr_Visible

            dr_ShowHide

            dr_Dispose

            dr_BringToFront

            dr_SendToBack

            dr_AutoScroll_Panel

            dr_Close_Form

            dr_Value_ProgressBar

        End Enum

        Private Delegate Sub decoderRing_GetSet_Callback(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)

        Friend Shared ScopeCheater As Object = Nothing

        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)

            Try
                If ctrl.InvokeRequired Then
                    Dim d As New decoderRing_GetSet_Callback(AddressOf decoderRing_GetSet)

                    If GetFALSE_SetTRUE = False Then ctrl_val = Nothing : ScopeCheater = Nothing

                    ctrl.Invoke(d, New Object() {ctrl, ctrl_attribute, GetFALSE_SetTRUE, ctrl_val})

                    If GetFALSE_SetTRUE = False Then
                        If ctrl_val Is Nothing Then
                            ctrl_val = ScopeCheater
                        End If
                    End If

                Else

                    If GetFALSE_SetTRUE = False Then ctrl_val = Nothing

                    Select Case ctrl_attribute

                        Case decoderRing_GetSet_ENUM.dr_Text
                            If GetFALSE_SetTRUE Then
                                ctrl.Text = CStr(ctrl_val)
                            Else
                                ctrl_val = TryCast(ctrl.Text, Object)
                                ScopeCheater = TryCast(ctrl.Text, Object)
                            End If


                        Case decoderRing_GetSet_ENUM.dr_Text_AddToExisting
                            ctrl.Text += CStr(ctrl_val)


                        Case decoderRing_GetSet_ENUM.dr_ForeColor
                            If GetFALSE_SetTRUE Then
                                ctrl.ForeColor = DirectCast(ctrl_val, Color)
                            Else
                                ctrl_val = ctrl.ForeColor
                                ScopeCheater = ctrl.ForeColor
                            End If


                        Case decoderRing_GetSet_ENUM.dr_BackColor
                            If GetFALSE_SetTRUE Then
                                ctrl.BackColor = DirectCast(ctrl_val, Color)
                            Else
                                ctrl_val = ctrl.BackColor
                                ScopeCheater = ctrl.BackColor
                            End If


                        Case decoderRing_GetSet_ENUM.dr_Enabled
                            If GetFALSE_SetTRUE Then
                                ctrl.Enabled = CBool(ctrl_val)
                            Else
                                ctrl_val = ctrl.Enabled
                                ScopeCheater = ctrl.Enabled
                            End If


                        Case decoderRing_GetSet_ENUM.dr_Visible
                            If GetFALSE_SetTRUE Then
                                ctrl.Visible = CBool(ctrl_val)
                            Else
                                ctrl_val = ctrl.Visible
                                ScopeCheater = ctrl.Visible
                            End If


                        Case decoderRing_GetSet_ENUM.dr_ShowHide
                            If CBool(ctrl_val) Then
                                ctrl.Show()
                            Else
                                ctrl.Hide()
                            End If


                        Case decoderRing_GetSet_ENUM.dr_Dispose
                            ctrl.Dispose()


                        Case decoderRing_GetSet_ENUM.dr_BringToFront
                            ctrl.BringToFront()


                        Case decoderRing_GetSet_ENUM.dr_SendToBack
                            ctrl.SendToBack()


                        Case decoderRing_GetSet_ENUM.dr_AutoScroll_Panel
                            If GetFALSE_SetTRUE Then
                                DirectCast(ctrl, Panel).AutoScroll = CBool(ctrl_val)
                            Else
                                ctrl_val = DirectCast(ctrl, Panel).AutoScroll
                                ScopeCheater = DirectCast(ctrl, Panel).AutoScroll
                            End If


                        Case decoderRing_GetSet_ENUM.dr_Close_Form
                            DirectCast(ctrl, Form).Close()


                        Case decoderRing_GetSet_ENUM.dr_Value_ProgressBar
                            If GetFALSE_SetTRUE Then
                                DirectCast(ctrl, ProgressBar).Value = CInt(ctrl_val)
                            Else
                                ctrl_val = DirectCast(ctrl, ProgressBar).Value
                                ScopeCheater = DirectCast(ctrl, ProgressBar).Value
                            End If


                        Case Else
                            '
                    End Select

                    application_doevents()
                    System.Threading.Thread.Sleep(7)
                    application_doevents()

                End If

            Catch ex As Exception
            End Try

        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)
            decoderRing_GetSet(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)
            decoderRing_GetSet(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)
            decoderRing_GetSet(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)
            decoderRing_GetSet(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)
            decoderRing_GetSet(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Object)
            decoderRing_GetSet(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_GetSet_String(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, GetFALSE_SetTRUE, ctrl_val_as_obj)
            ctrl_val = DirectCast(ctrl_val_as_obj, String)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            decoderRing_GetSet_String(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            decoderRing_GetSet_String(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            decoderRing_GetSet_String(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            decoderRing_GetSet_String(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            decoderRing_GetSet_String(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As String)
            decoderRing_GetSet_String(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_GetSet_Double(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, GetFALSE_SetTRUE, ctrl_val_as_obj)
            ctrl_val = DirectCast(ctrl_val_as_obj, Double)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            decoderRing_GetSet_Double(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            decoderRing_GetSet_Double(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            decoderRing_GetSet_Double(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            decoderRing_GetSet_Double(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            decoderRing_GetSet_Double(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Double)
            decoderRing_GetSet_Double(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_GetSet_Integer(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, GetFALSE_SetTRUE, ctrl_val_as_obj)
            ctrl_val = DirectCast(ctrl_val_as_obj, Integer)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            decoderRing_GetSet_Integer(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            decoderRing_GetSet_Integer(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            decoderRing_GetSet_Integer(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            decoderRing_GetSet_Integer(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            decoderRing_GetSet_Integer(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Integer)
            decoderRing_GetSet_Integer(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_GetSet_Boolean(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, GetFALSE_SetTRUE, ctrl_val_as_obj)
            ctrl_val = DirectCast(ctrl_val_as_obj, Boolean)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            decoderRing_GetSet_Boolean(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            decoderRing_GetSet_Boolean(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            decoderRing_GetSet_Boolean(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            decoderRing_GetSet_Boolean(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            decoderRing_GetSet_Boolean(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_GetSet(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal GetFALSE_SetTRUE As Boolean, ByRef ctrl_val As Boolean)
            decoderRing_GetSet_Boolean(DirectCast(ctrl, Control), ctrl_attribute, GetFALSE_SetTRUE, ctrl_val)
        End Sub

        Friend Shared Function decoderRing_Get(ByVal ctrl As Control, ByVal ctrl_attribute As Integer) As Object
            Dim result As Object = "ABC" ' Nothing
            decoderRing_GetSet(ctrl, ctrl_attribute, False, result)
            'If result Is "ABC" Then
            '    Dim z = 3
            'End If
            Return result
        End Function

        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As Control, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(ctrl, ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As Button, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As Label, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As Form, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Str(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer) As String
            Return CStr(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function

        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As Control, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(ctrl, ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As Button, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As Label, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As Form, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Dbl(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer) As Double
            Return CDbl(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function

        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As Control, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(ctrl, ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As Button, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As Label, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As Form, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Int(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer) As Integer
            Return CInt(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function

        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As Control, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(ctrl, ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As Button, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As Label, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As Form, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function
        Friend Overloads Shared Function decoderRing_Get_Bool(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer) As Boolean
            Return CBool(decoderRing_Get(DirectCast(ctrl, Control), ctrl_attribute))
        End Function

        Friend Shared Sub decoderRing_Set_Color(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, True, ctrl_val_as_obj)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            decoderRing_Set_Color(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            decoderRing_Set_Color(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            decoderRing_Set_Color(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            decoderRing_Set_Color(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            decoderRing_Set_Color(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Color)
            decoderRing_Set_Color(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_Set_String(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, True, ctrl_val_as_obj)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            decoderRing_Set_String(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            decoderRing_Set_String(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            decoderRing_Set_String(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            decoderRing_Set_String(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            decoderRing_Set_String(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal ctrl_val As String)
            decoderRing_Set_String(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_Set_Double(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, True, ctrl_val_as_obj)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            decoderRing_Set_Double(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            decoderRing_Set_Double(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            decoderRing_Set_Double(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            decoderRing_Set_Double(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            decoderRing_Set_Double(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Double)
            decoderRing_Set_Double(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_Set_Integer(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, True, ctrl_val_as_obj)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            decoderRing_Set_Integer(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            decoderRing_Set_Integer(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            decoderRing_Set_Integer(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            decoderRing_Set_Integer(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            decoderRing_Set_Integer(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Integer)
            decoderRing_Set_Integer(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub

        Friend Shared Sub decoderRing_Set_Boolean(ByVal ctrl As Control, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            Dim ctrl_val_as_obj As Object = DirectCast(ctrl_val, Object)
            decoderRing_GetSet(ctrl, ctrl_attribute, True, ctrl_val_as_obj)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Button, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            decoderRing_Set_Boolean(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As TextBox, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            decoderRing_Set_Boolean(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Label, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            decoderRing_Set_Boolean(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Form, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            decoderRing_Set_Boolean(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As Panel, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            decoderRing_Set_Boolean(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub
        Friend Overloads Shared Sub decoderRing_Set(ByVal ctrl As ProgressBar, ByVal ctrl_attribute As Integer, ByVal ctrl_val As Boolean)
            decoderRing_Set_Boolean(DirectCast(ctrl, Control), ctrl_attribute, ctrl_val)
        End Sub

        ' --------------------------------------------------------------------------------------------------------------------
        '           ProgressBar
        ' --------------------------------------------------------------------------------------------------------------------

        Private Delegate Sub decoderRing_MinMax_Callback(ByRef pBar As ProgressBar, ByVal [MinIntValue] As Integer, ByVal [MaxIntValue] As Integer)
        Friend Shared Sub decoderRing_MinMax(ByRef pBar As ProgressBar, ByVal [MinIntValue] As Integer, ByVal [MaxIntValue] As Integer)
            If pBar.InvokeRequired Then
                Dim d As New decoderRing_MinMax_Callback(AddressOf decoderRing_MinMax)
                pBar.Invoke(d, New Object() {pBar, [MinIntValue], [MaxIntValue]})
            Else
                pBar.Minimum = [MinIntValue]
                pBar.Maximum = [MaxIntValue]
            End If
        End Sub

        ' --------------------------------------------------------------------------------------------------------------------
        '           Panel
        ' --------------------------------------------------------------------------------------------------------------------

        Private Delegate Sub decoderRing_AutoScrollPosition_Callback(ByRef pan As Panel,
                                                                     ByRef AutoScrollPosition_cur As System.Drawing.Point,
                                                                     ByVal AutoScrollPosition_new As System.Drawing.Point)
        Friend Shared Sub decoderRing_AutoScrollPosition(ByRef pan As Panel,
                                                         Optional ByRef AutoScrollPosition_cur As System.Drawing.Point = Nothing,
                                                         Optional ByVal AutoScrollPosition_new As System.Drawing.Point = Nothing)
            If pan.InvokeRequired Then
                Dim d As New decoderRing_AutoScrollPosition_Callback(AddressOf decoderRing_AutoScrollPosition)
                pan.Invoke(d, New Object() {pan, AutoScrollPosition_cur, AutoScrollPosition_new})
            Else
                If Not (IsNothing(AutoScrollPosition_cur)) Then AutoScrollPosition_cur = pan.AutoScrollPosition
                If Not (IsNothing(AutoScrollPosition_new)) Then pan.AutoScrollPosition = AutoScrollPosition_new
            End If
        End Sub

    End Class


#End Region '             Class c_ctrl_invoke


#Region "c_text_measure" '                                              Class c_text_measure

    Public Class c_text_measure


        Friend Overloads Shared Function text_pixel_length(ByVal inputFont As Font, ByVal inputText As String) As Integer
            Return TextRenderer.MeasureText(inputText, inputFont).Width
        End Function


        Friend Overloads Shared Sub text_pixel_length(ByVal inputFont As Font,
                                                      ByVal inputTextArray() As String,
                                                      ByRef outputPixelSizeArray() As Integer)
            Try
                ReDim outputPixelSizeArray(inputTextArray.GetUpperBound(0))
            Catch ex As Exception
                Exit Sub
            End Try

            For i As Integer = 0 To inputTextArray.GetUpperBound(0)
                outputPixelSizeArray(i) = text_pixel_length(inputFont, inputTextArray(i))
            Next

        End Sub


        Friend Overloads Shared Sub text_pixel_length(ByVal inputFont As Font,
                                                      ByVal inputTextArray() As String,
                                                      ByRef outputPixelSizeArray() As Integer,
                                                      ByRef outputPixelSizeArrayMax() As Integer)

            text_pixel_length(inputFont, inputTextArray, outputPixelSizeArray)

            Dim i_end As Integer = outputPixelSizeArray.GetUpperBound(0)
            If i_end <> outputPixelSizeArrayMax.GetUpperBound(0) Then If i_end > outputPixelSizeArrayMax.GetUpperBound(0) Then i_end = outputPixelSizeArrayMax.GetUpperBound(0)

            For i = 0 To i_end
                If outputPixelSizeArrayMax(i) < outputPixelSizeArray(i) Then outputPixelSizeArrayMax(i) = outputPixelSizeArray(i)
            Next

        End Sub


    End Class

    'String text1 = "Measure this text";
    '   Font arialBold = new Font("Arial", 12.0F);
    '   Size textSize = TextRenderer.MeasureText(text1, arialBold);
    '   TextRenderer.DrawText(e.Graphics, text1, arialBold, 
    '       new Rectangle(new Point(10, 10), textSize), Color.Red);  



#End Region '                                                        Class c_text_measure


#Region "c_dasa_DataGridView" '                                         Class c_dasa_DataGridView


    Public Class c_dasa_DataGridView

#Region "dasa_DataGridView_ColumnFixedSizing" '                                     dasa_DataGridView_ColumnFixedSizing


        Friend Shared Sub dasa_DataGridView_ColumnFixedSizing(ByRef a_DataGridView As DataGridView, Optional ByVal column_num As Integer = -1)

            If column_num >= 0 Then
                a_DataGridView.Columns(column_num).Width = a_DataGridView.Columns(column_num).GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, True)
            Else
                For i As Integer = 0 To (a_DataGridView.ColumnCount - 1)
                    a_DataGridView.Columns(i).Width = a_DataGridView.Columns(i).GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, True)
                Next
            End If

        End Sub


#End Region


#Region "dasa_DataGridView_AutoSizing" '                                            dasa_DataGridView_AutoSizing

        Friend Shared Sub dasa_DataGridView_AutoSizing(ByRef a_DataGridView As DataGridView, ByVal a_DataGridView_row_height As Integer,
                                                       Optional ByVal true_Enable_Normal__false_Disable_Faster As Boolean = True)
            If true_Enable_Normal__false_Disable_Faster Then
                a_DataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders ': Application.DoEvents()
                a_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            Else
                a_DataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
                a_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            End If
        End Sub

#End Region '                                                      dasa_DataGridView_AutoSizing


#Region "dasa_DataGridView_SetDoubleBuffered" '                                     dasa_DataGridView_SetDoubleBuffered


        '
        '          dasa_DataGridView_SetDoubleBuffered
        '
        Friend Shared Sub dasa_DataGridView_SetDoubleBuffered(ByVal dgv As DataGridView, ByVal doubleBuffer As Boolean)
            ' this subroutine sets the doubleBuffered property on dataGridView
            '   if you have a dataGridView with several rows, you may see flickering on the screen, this property setting stops that flicker.
            '
            ' why doesn't goofy Microsoft expose this method without this arcane workaround
            '
            Dim ref_pi As Reflection.PropertyInfo = dgv.GetType().GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
            ref_pi.SetValue(dgv, doubleBuffer, Nothing)
        End Sub


#End Region '                                               dasa_DataGridView_SetDoubleBuffered


#Region "dasa_DataGridView_AddRows" '                                               dasa_DataGridView_AddRows


        ''' <summary>
        ''' 
        ''' This class contains MicroSoft documented work-around for their compiler bug.
        ''' 
        ''' https://msdn.microsoft.com/en-us/library/system.windows.forms.datagridviewrowcollection.addrange%28v=vs.100%29.aspx
        ''' Important note:
        ''' Due to a bug, the AddRange method will make your application stop responding if the AllowUserToAddRows property is true and the row for new records is selected. 
        ''' To work around this bug, you must cancel the selection of the row before calling this method, and then reselect the row. For more information, see the code example in this topic. 
        '''
        ''' Workaround for bug that prevents DataGridViewRowCollection.AddRange from working when the row for new records is selected.
        '''
        ''' </summary> 
        Friend Shared Sub dasa_DataGridView_AddRows(ByRef dataGridView_For_AddRange As DataGridView, ByVal ParamArray rows As DataGridViewRow())
            dasa_DataGridView_InsertRows(dataGridView_For_AddRange, dataGridView_For_AddRange.RowCount - 1, rows)
        End Sub
        '
        ' Workaround for bug that prevents DataGridViewRowCollection.InsertRange
        ' from working when any rows before the insertion index are selected.
        '
        Friend Shared Sub dasa_DataGridView_InsertRows(ByRef dataGridView_For_AddRange As DataGridView, ByVal index As Integer, ByVal ParamArray rows As DataGridViewRow())

            If index < 0 Then index = 0

            Dim selectedIndexes As New System.Collections.Generic.List(Of Integer)

            For Each row As DataGridViewRow In dataGridView_For_AddRange.SelectedRows
                If row.Index >= index Then
                    selectedIndexes.Add(row.Index)
                    row.Selected = False
                End If
            Next row

            dataGridView_For_AddRange.Rows.InsertRange(index, rows)

            For Each selectedIndex As Integer In selectedIndexes
                dataGridView_For_AddRange.Rows(selectedIndex).Selected = True
            Next selectedIndex

        End Sub



#End Region '                                                         dasa_DataGridView_AddRows


#Region "PasteToDataGridView"

        '
        '
        ' http://seanconnolly.com/archive/2008/05/18/how-to-paste-data-from-clipboard-to-datagridview-in-visual-basic.net.aspx.aspx
        '
        '
        'Someone was kind enough to post this in C# (http://forums.microsoft.com/MSDN/ShowPost.aspx?PostID=917754&SiteID=1), so I converted it to visual basic.net:

        'Sub pastefromclipboardtodatagridview(ByVal dgv As DataGridView)

        '    Dim rowSplitter As Char() = {vbCr, vbLf}

        '    Dim columnSplitter As Char() = {vbTab}



        '    'get the text from clipboard



        '    Dim dataInClipboard As IDataObject = Clipboard.GetDataObject()

        '    Dim stringInClipboard As String = CStr(dataInClipboard.GetData(DataFormats.Text))



        '    'split it into lines

        '    Dim rowsInClipboard As String() = stringInClipboard.Split(rowSplitter, StringSplitOptions.RemoveEmptyEntries)



        '    'get the row and column of selected cell in grid

        '    Dim r As Integer = dgv.SelectedCells(0).RowIndex

        '    Dim c As Integer = dgv.SelectedCells(0).ColumnIndex



        '    'add rows into grid to fit clipboard lines

        '    If (dgv.Rows.Count < (r + rowsInClipboard.Length)) Then

        '        dgv.Rows.Add(r + rowsInClipboard.Length - dgv.Rows.Count)

        '    End If



        '    ' loop through the lines, split them into cells and place the values in the corresponding cell.

        '    Dim iRow As Integer = 0

        '    While iRow < rowsInClipboard.Length

        '        'split row into cell values

        '        Dim valuesInRow As String() = rowsInClipboard(iRow).Split(columnSplitter)

        '        'cycle through cell values

        '        Dim iCol As Integer = 0

        '        While iCol < valuesInRow.Length

        '            'assign cell value, only if it within columns of the grid

        '            If (dgv.ColumnCount - 1 >= c + iCol) Then

        '                dgv.Rows(r + iRow).Cells(c + iCol).Value = valuesInRow(iCol)

        '            End If

        '            iCol += 1

        '        End While

        '        iRow += 1

        '    End While



        'End Sub



#End Region


    End Class


#End Region '                                                   Class c_dasa_DataGridView


#Region "c_dasa_NumericTextBox" '                                       Class dasa_NumericTextBox

    Public Class c_dasa_NumericTextBox_Decimal
        'http://social.msdn.microsoft.com/Forums/en-US/aab1d64c-a9dc-4dd2-8d2f-83a414e9c909/wish-to-use-text-box-to-only-allow-numeric-data-entry?forum=Vsexpressvb
        Inherits TextBox
        Protected Overrides Sub OnKeyPress(ByVal e As System.Windows.Forms.KeyPressEventArgs)
            '                                                                                   convert alpha O to numeric 0  - added 'O' translation to numeric zero
            Const O_lower As Char = CChar("o")
            Const O_upper As Char = CChar("O")
            Const zero As Char = CChar("0")
            If e.KeyChar = O_lower Then e.KeyChar = zero
            If e.KeyChar = O_upper Then e.KeyChar = zero

            Const L_lower As Char = CChar("l")
            Const L_upper As Char = CChar("L")
            Const one As Char = CChar("1")
            If e.KeyChar = L_lower Then e.KeyChar = one
            If e.KeyChar = L_upper Then e.KeyChar = one

            Dim DecimalPoint As Boolean = Me.Text.Contains(".")

            If Not (Char.IsDigit(e.KeyChar) Or Char.IsControl(e.KeyChar) Or (e.KeyChar = "." And Not DecimalPoint) Or
                   (e.KeyChar = "-" And Me.SelectionStart = 0)) Then
                e.Handled = True                                    '                                                           ignore user key press
            End If
        End Sub
        Protected Overrides Sub OnTextChanged(ByVal e As System.EventArgs)
            If (Me.Text.Trim.Length <= 0) Then
                Me.Text = ""
                Form__main.input_TextChanged(Me, e)
            ElseIf (Not IsNumeric(Me.Text)) And (Me.Text <> "-") And (Me.Text <> ".") Then
                Me.Text = ""
                Exit Sub
            End If
            Form__main.input_TextChanged(Me, e)
            'Form__main.input_TextChanged_Pre_chkFields(Me, e)
            'Form__main.chkFields(Me, e)
        End Sub
    End Class


    Public Class c_dasa_NumericTextBox_Integer
        'http://social.msdn.microsoft.com/Forums/en-US/aab1d64c-a9dc-4dd2-8d2f-83a414e9c909/wish-to-use-text-box-to-only-allow-numeric-data-entry?forum=Vsexpressvb
        Inherits TextBox
        Protected Overrides Sub OnKeyPress(ByVal e As System.Windows.Forms.KeyPressEventArgs)
            '                                                                                   convert alpha O to numeric 0  - added 'O' translation to numeric zero
            Const O_lower As Char = CChar("o")
            Const O_upper As Char = CChar("O")
            Const zero As Char = CChar("0")
            If e.KeyChar = O_lower Then e.KeyChar = zero
            If e.KeyChar = O_upper Then e.KeyChar = zero

            Const L_lower As Char = CChar("l")
            Const L_upper As Char = CChar("L")
            Const one As Char = CChar("1")
            If e.KeyChar = L_lower Then e.KeyChar = one
            If e.KeyChar = L_upper Then e.KeyChar = one

            If Not (Char.IsDigit(e.KeyChar) Or Char.IsControl(e.KeyChar) Or (e.KeyChar = "-" And Me.SelectionStart = 0)) Then
                e.Handled = True '                                                                                              ignore user key press
            End If
        End Sub
        Protected Overrides Sub OnTextChanged(ByVal e As System.EventArgs)
            If (Me.Text.Trim.Length <= 0) Then
                Me.Text = ""
                Form__main.input_TextChanged(Me, e)
            ElseIf (Not IsNumeric(Me.Text)) And (Me.Text <> "-") Then
                Me.Text = ""
                Exit Sub
            End If
            Form__main.input_TextChanged(Me, e)
            'Form__main.input_TextChanged_Pre_chkFields(Me, e)
            'Form__main.chkFields(Me, e)
        End Sub
    End Class


    Public Class c_dasa_NumericTextBox_pool

        Public original_controls() As Control = Nothing : Public original_controls_TabStop() As Boolean = Nothing

        Public dasa_NumericTextBox_Decimal_pool_array() As c_dasa_NumericTextBox_Decimal = Nothing

        Public dasa_NumericTextBox_Integer_pool_array() As c_dasa_NumericTextBox_Integer = Nothing


        Public Function Add(ByRef regular_TextBox As TextBox, Optional ByVal narrowToInteger As Boolean = False) As Control

            Dim result As Control = Nothing

            Dim problem_substituting As Boolean = False

            Dim UpperBound As Integer = 0

            Dim regular_TextBox_Name As String = regular_TextBox.Name

            Dim inputTextBox As TextBox = CType(regular_TextBox, TextBox)


            If regular_TextBox.GetType.Name = "TextBox" Then

                Dim UpperBound_original_control As Integer = 0

                If Not (IsNothing(original_controls)) Then
                    UpperBound_original_control = original_controls.GetUpperBound(0) + 1
                End If

                ReDim Preserve original_controls(UpperBound_original_control)
                original_controls(UpperBound_original_control) = regular_TextBox

                ReDim Preserve original_controls_TabStop(UpperBound_original_control)
                original_controls_TabStop(UpperBound_original_control) = regular_TextBox.TabStop

                If narrowToInteger Then

                    If Not (IsNothing(dasa_NumericTextBox_Integer_pool_array)) Then
                        UpperBound = dasa_NumericTextBox_Integer_pool_array.GetUpperBound(0) + 1
                    End If

                    Try
                        ReDim Preserve dasa_NumericTextBox_Integer_pool_array(UpperBound)

                        dasa_NumericTextBox_Integer_pool_array(UpperBound) = New c_dasa_NumericTextBox_Integer

                        inputTextBox.Parent.Controls.Add(dasa_NumericTextBox_Integer_pool_array(UpperBound))

                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).BackColor = inputTextBox.BackColor
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).Font = inputTextBox.Font
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).Location = inputTextBox.Location
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).MaxLength = inputTextBox.MaxLength
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).Name = regular_TextBox_Name & "_dasa"
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).Size = inputTextBox.Size
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).TabIndex = inputTextBox.TabIndex
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).TabStop = inputTextBox.TabStop
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).Tag = inputTextBox.Tag
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).TextAlign = inputTextBox.TextAlign
                        DirectCast(dasa_NumericTextBox_Integer_pool_array(UpperBound), TextBox).BringToFront()


                        'regular_TextBox.Parent.Controls.Remove(regular_TextBox)

                        result = dasa_NumericTextBox_Integer_pool_array(UpperBound)

                    Catch ex As Exception
                        problem_substituting = True
                    End Try

                Else '                                                                                              include decimal in allowed characters

                    If Not (IsNothing(dasa_NumericTextBox_Decimal_pool_array)) Then
                        UpperBound = dasa_NumericTextBox_Decimal_pool_array.GetUpperBound(0) + 1
                    End If

                    Try
                        ReDim Preserve dasa_NumericTextBox_Decimal_pool_array(UpperBound)

                        dasa_NumericTextBox_Decimal_pool_array(UpperBound) = New c_dasa_NumericTextBox_Decimal

                        inputTextBox.Parent.Controls.Add(dasa_NumericTextBox_Decimal_pool_array(UpperBound))

                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).BackColor = inputTextBox.BackColor
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).Font = inputTextBox.Font
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).Location = inputTextBox.Location
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).MaxLength = inputTextBox.MaxLength
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).Name = regular_TextBox_Name & "_dasa"
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).Size = inputTextBox.Size
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).TabIndex = inputTextBox.TabIndex
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).TabStop = inputTextBox.TabStop
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).Tag = inputTextBox.Tag
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).TextAlign = inputTextBox.TextAlign
                        DirectCast(dasa_NumericTextBox_Decimal_pool_array(UpperBound), TextBox).BringToFront()


                        '  regular_TextBox.Parent.Controls.Remove(regular_TextBox)

                        result = dasa_NumericTextBox_Decimal_pool_array(UpperBound)

                    Catch ex As Exception
                        problem_substituting = True
                    End Try
                End If

                regular_TextBox.TabStop = False

            Else
                problem_substituting = True
            End If

            If problem_substituting Then
                MsgBox("Error: unable to substitute dasa_NumericTextBox for: " & regular_TextBox_Name, MsgBoxStyle.Critical)
            End If

            Return result
        End Function


        Public Function remove_all() As Boolean
            Dim result As Boolean = True

            If Not (IsNothing(dasa_NumericTextBox_Decimal_pool_array)) Then
                For i As Integer = 0 To dasa_NumericTextBox_Decimal_pool_array.GetUpperBound(0)
                    dasa_NumericTextBox_Decimal_pool_array(i).Parent.Controls.Remove(dasa_NumericTextBox_Decimal_pool_array(i))
                    dasa_NumericTextBox_Decimal_pool_array(i) = Nothing
                Next
                dasa_NumericTextBox_Decimal_pool_array = Nothing
            End If

            If Not (IsNothing(dasa_NumericTextBox_Integer_pool_array)) Then
                For i As Integer = 0 To dasa_NumericTextBox_Integer_pool_array.GetUpperBound(0)
                    dasa_NumericTextBox_Integer_pool_array(i).Parent.Controls.Remove(dasa_NumericTextBox_Integer_pool_array(i))
                    dasa_NumericTextBox_Integer_pool_array(i) = Nothing
                Next
                dasa_NumericTextBox_Integer_pool_array = Nothing
            End If

            If Not (IsNothing(original_controls)) Then
                For i As Integer = 0 To original_controls.GetUpperBound(0)
                    original_controls(i).TabStop = original_controls_TabStop(i)
                Next
                original_controls = Nothing
            End If

            Return result
        End Function


    End Class


#End Region '                                                 Class c_dasa_NumericTextBox


#Region "c_dasa_DateTimePicker" '                                       Class dasa_DateTimePicker


    Public Class c_dasa_DateTimePicker

        '
        ' http://www.tek-tips.com/faqs.cfm?fid=5566
        ' dateTime Picker Background color
        ' does not allow changes in ForeColor --- unable to find any workarounds that actually work
        '

        Inherits System.Windows.Forms.DateTimePicker


        Public dasa_DateTimePicker_control As Control = Nothing

#Region " Component Designer generated code "

        Public Sub New(ByRef DateTimePickerControlUnderneath As DateTimePicker,
                       Optional ByVal backColor_passed As Color = Nothing)
            MyBase.New()

            ' This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

            If Not IsNothing(DateTimePickerControlUnderneath) Then

                DateTimePickerControlUnderneath.Parent.Controls.Add(Me)

                Me.ShowUpDown = True
                Me.Enabled = DateTimePickerControlUnderneath.Enabled
                Me.Format = DateTimePickerFormat.Custom
                Me.CustomFormat = DateTimePickerControlUnderneath.CustomFormat
                Me.Size = DateTimePickerControlUnderneath.Size
                Me.Location = DateTimePickerControlUnderneath.Location
                Me.Font = DateTimePickerControlUnderneath.Font
                Me.TabIndex = DateTimePickerControlUnderneath.TabIndex
                Me.TabStop = DateTimePickerControlUnderneath.TabStop
                Me.Tag = DateTimePickerControlUnderneath.Tag
                Me.Visible = DateTimePickerControlUnderneath.Visible
                Me.BringToFront()
                Me.Show()

                Me.Name = DateTimePickerControlUnderneath.Name & "_dasa"


                'Dim DateTimePickerControlUnderneath_name = DateTimePickerControlUnderneath.Name
                'Try
                '    DateTimePickerControlUnderneath.Name = DateTimePickerControlUnderneath_name & "_temp"
                '    Me.Name = DateTimePickerControlUnderneath_name
                '    DateTimePickerControlUnderneath.Parent.Controls.Remove(DateTimePickerControlUnderneath)
                '    DateTimePickerControlUnderneath = Nothing
                'Catch ex As Exception
                '    MsgBox("Error: unable to substitute dasa_DateTimePicker - remove failed: " & DateTimePickerControlUnderneath_name, _
                '           MsgBoxStyle.Critical)
                'End Try

                dasa_DateTimePicker_control = Me

            End If

            Dim backColor_passed_chk As Color = Nothing

            If backColor_passed = backColor_passed_chk Then
                mBackColor = Color.Khaki
            Else
                mBackColor = backColor_passed
            End If

        End Sub

        'Control overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Control Designer
        Private components As System.ComponentModel.IContainer

        ' NOTE: The following procedure is required by the Component Designer
        ' It can be modified using the Component Designer.  Do not modify it
        ' using the code editor.
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            components = New System.ComponentModel.Container()
        End Sub

#End Region

        'The module level variable that will store the background color
        Private mBackColor As Color = Color.Khaki 'SystemColors.Window

        'The BackColor property we will be calling
        Public Overrides Property BackColor() As Color
            Get
                Return mBackColor
            End Get
            Set(ByVal Value As Color)
                mBackColor = Value
                'After the BackColor has been set, Invalidate the control
                'This will force it to be redrawn
                Invalidate()
            End Set
        End Property

        'WndProc fires during the painting of the control
        Protected Overrides Sub WndProc(ByRef m As Message)
            'Check to see if message being send is WM_ERASEBKGND.
            'The hex value of this message is &H14.
            'This message is sent when the background of the
            'object needs to be erased. In our case though, instead of
            'erasing it, we will paint a rectangle over it
            If m.Msg = CInt(&H14) Then ' WM_ERASEBKGND
                Dim g As Graphics = Graphics.FromHdc(m.WParam)
                g.FillRectangle(New SolidBrush(mBackColor), ClientRectangle)
                g.Dispose()
                Return
            End If

            MyBase.WndProc(m)
        End Sub

    End Class



    Public Class c_dasa_DateTimePicker_pool

        Public original_controls() As Control = Nothing : Public original_controls_TabStop() As Boolean = Nothing

        Public dasa_DateTimePicker_pool_array() As c_dasa_DateTimePicker

        Public Function Add(Optional ByRef DateTimePickerControlUnderneath As DateTimePicker = Nothing,
                            Optional ByVal backColor_passed As Color = Nothing) As Control

            Dim result As Control = Nothing

            Dim UpperBound_original_control As Integer = 0

            If Not (IsNothing(original_controls)) Then
                UpperBound_original_control = original_controls.GetUpperBound(0) + 1
            End If

            ReDim Preserve original_controls(UpperBound_original_control)
            original_controls(UpperBound_original_control) = DateTimePickerControlUnderneath

            ReDim Preserve original_controls_TabStop(UpperBound_original_control)
            original_controls_TabStop(UpperBound_original_control) = DateTimePickerControlUnderneath.TabStop


            Dim UpperBound As Integer = 0

            If Not (IsNothing(dasa_DateTimePicker_pool_array)) Then
                UpperBound = dasa_DateTimePicker_pool_array.GetUpperBound(0) + 1
            End If

            Try
                ReDim Preserve dasa_DateTimePicker_pool_array(UpperBound)

                dasa_DateTimePicker_pool_array(UpperBound) = New c_dasa_DateTimePicker(DateTimePickerControlUnderneath:=DateTimePickerControlUnderneath,
                                                                                           backColor_passed:=backColor_passed)
                result = dasa_DateTimePicker_pool_array(UpperBound).dasa_DateTimePicker_control
            Catch ex As Exception
            End Try

            DateTimePickerControlUnderneath.TabStop = False

            Return result
        End Function


        Public Function remove_all() As Boolean
            Dim result As Boolean = True

            If Not (IsNothing(dasa_DateTimePicker_pool_array)) Then
                For i As Integer = 0 To dasa_DateTimePicker_pool_array.GetUpperBound(0)
                    dasa_DateTimePicker_pool_array(i).Parent.Controls.Remove(dasa_DateTimePicker_pool_array(i))
                    dasa_DateTimePicker_pool_array(i) = Nothing
                Next
                dasa_DateTimePicker_pool_array = Nothing
            End If

            If Not (IsNothing(original_controls)) Then
                For i As Integer = 0 To original_controls.GetUpperBound(0)
                    original_controls(i).TabStop = original_controls_TabStop(i)
                Next
                original_controls = Nothing
            End If

            Return result
        End Function


    End Class



#End Region '                                                 Class c_dasa_DateTimePicker - Allows background Color change


#Region "c_dasa_Panel" '                                                Class c_dasa_Panel

    '
    '    Imports System.Windows.Forms    
    '
    Public Class c_dasa_Panel

        '    http://www.hostProject.net/snippets/vb/74/semi-transparent-panel

        Inherits Panel

        Public Sub New()
            'Me.SetStyle(ControlStyles.DoubleBuffer Or ControlStyles.SupportsTransparentBackColor, True)
            'Me.SetStyle(ControlStyles.DoubleBuffer, True)


        End Sub

        Protected Overrides ReadOnly Property CreateParams() As System.Windows.Forms.CreateParams
            Get
                Dim cp As CreateParams
                cp = MyBase.CreateParams
                cp.ExStyle = &H20
                Return cp
            End Get
        End Property

        ' http://stackoverflow.com/questions/30393111/vb-net-extend-property-in-child-class
        Public Property a As Integer = 128
        Public r As Integer = 172
        Public g As Integer = 172
        Public b As Integer = 172

        Dim hit As Boolean = False

        Public Overrides Property BackColor As Color
            Get
                Return MyBase.BackColor
            End Get

            Set(value As Color)

                ' http://www.codeproject.com/Articles/87625/ARGB

                a = CByte(((value.ToArgb >> &H18) And &HFF)) '&H18 is 24, &HFF is 255
                r = CByte(((value.ToArgb >> &H10) And &HFF))
                g = CByte(((value.ToArgb >> 8) And &HFF))
                b = CByte(value.ToArgb And &HFF)

                Me.Visible = False
                Me.Visible = True





                Me.BringToFront()
            End Set
        End Property


        Protected Overrides Sub OnPaint(ByVal e As System.Windows.Forms.PaintEventArgs)
            ' e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(a, r, g, b)), Me.ClientRectangle)
            'e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Project, Color.BlanchedAlmond, Color.FromArgb(a, r, g, b)), Me.ClientRectangle)
            'e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Project, Color.BlanchedAlmond, Color.FromArgb(a, r, g, b)), Me.ClientRectangle)

            ' e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Percent10, Color.BlanchedAlmond, Color.FromArgb(a, r, g, b)), Me.ClientRectangle)
            ' e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Percent10, Color.DarkViolet, Color.FromArgb(a, r, g, b)), Me.ClientRectangle)

            ' e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Percent10, Color.DarkViolet, Color.Transparent), Me.ClientRectangle)
            ' e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Percent20, Color.DarkViolet, Color.Transparent), Me.ClientRectangle)
            e.Graphics.FillRectangle(New System.Drawing.Drawing2D.HatchBrush(Drawing2D.HatchStyle.Percent20, Color.DarkViolet, Color.FromArgb(a, r, g, b)), Me.ClientRectangle)

            Me.BringToFront()




        End Sub


        'Protected Overrides Sub OnSizeChanged(ByVal e As System.EventArgs)
        '    MyBase.OnSizeChanged(e)
        'End Sub
    End Class


#End Region  '                                                         Class c_dasa_Panel





#Region "c_dasa_ComboBox" '                                             Class c_dasa_ComboBox



    ' use following to change search list options
    ' https://www.codeproject.com/Tips/631196/ComboBox-with-Suggest-Ability-based-on-Substring-S
    '
    ' https://stackoverflow.com/questions/26362806/how-to-suggestappend-a-combobox-containing-a-string
    ' https://support.microsoft.com/en-us/help/320107/how-to-provide-automatic-text-completion-for-a-combobox-control-in-vis
    ' https://blogs.office.com/en-us/2012/05/03/using-a-combo-box-to-search-as-you-type/
    '
    '



    Public Class c_dasa_ComboBox
        ' https://stackoverflow.com/questions/13212179/changing-the-color-of-combobox-highlighting

        Inherits ComboBox
        'Public Shadows Property DrawMode() As System.Windows.Forms.DrawMode
        '
        ' --- part of: change highlightColor
        '
        '    Get
        '        Return m_DrawMode
        '    End Get
        '    Set
        '        m_DrawMode = Value
        '    End Set
        'End Property

        'Private Shadows m_DrawMode As System.Windows.Forms.DrawMode
        'Public Property HighlightColor() As Color
        '
        ' --- part of: change highlightColor
        '
        '    Get
        '        Return m_HighlightColor
        '    End Get
        '    Set
        '        m_HighlightColor = Value
        '    End Set
        'End Property
        'Private m_HighlightColor As Color

        Public Sub New()




            '
            ' --- part of: change highlightColor
            '
            ' MyBase.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            ' Me.HighlightColor = Color.FromArgb(255, 255, 110)
            ' Me.DrawItem += New DrawItemEventHandler(AddressOf AdvancedComboBox_DrawItem)
            ' AddHandler Me.DrawItem, AddressOf AdvancedComboBox_DrawItem


            '
            ' --- part of: change backgoundColor on DropDown
            '
            '     AddHandler Me.DropDown, AddressOf AdvancedComboBox_DropDown
            '     AddHandler Me.DropDownClosed, AddressOf AdvancedComboBox_DropDownClosed



        End Sub

        'Private Sub AdvancedComboBox_DrawItem(sender As Object, e As DrawItemEventArgs)
        '
        ' --- part of: change highlightColor
        '
        '    If e.Index < 0 Then
        '        Return
        '    End If

        '    Dim combo As ComboBox = TryCast(sender, ComboBox)
        '    If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
        '        e.Graphics.FillRectangle(New SolidBrush(HighlightColor), e.Bounds)
        '    Else
        '        e.Graphics.FillRectangle(New SolidBrush(combo.BackColor), e.Bounds)
        '    End If

        '    e.Graphics.DrawString(combo.Items(e.Index).ToString(), e.Font, New SolidBrush(combo.ForeColor), New Point(e.Bounds.X, e.Bounds.Y))

        '    e.DrawFocusRectangle()
        'End Sub




        'Dim combo_last_color As Color = Color.Khaki
        'Private Sub AdvancedComboBox_DropDown(sender As Object, e As EventArgs)
        '    '
        '    ' --- part of: change backgoundColor on DropDown
        '    '
        '    Dim combo As ComboBox = TryCast(sender, ComboBox)

        '    combo_last_color = combo.BackColor

        '    combo.BackColor = Color.Khaki

        'End Sub
        'Private Sub AdvancedComboBox_DropDownClosed(sender As Object, e As EventArgs)
        '    '
        '    ' --- part of: change backgoundColor on DropDown
        '    '
        '    Dim combo As ComboBox = TryCast(sender, ComboBox)

        '    combo.BackColor = combo_last_color
        'End Sub




    End Class



    Public Class c_dasa_ComboBox_pool

        Public original_controls() As Control = Nothing : Public original_controls_TabStop() As Boolean = Nothing

        Public dasa_ComboBox_pool_array() As c_dasa_ComboBox = Nothing


        Public Function Add(ByRef regular_ComboBox As ComboBox) As Control

            Dim result As Control = Nothing

            Dim problem_substituting As Boolean = False

            Dim UpperBound As Integer = 0

            Dim regular_ComboBox_Name As String = regular_ComboBox.Name

            Dim inputComboBox As ComboBox = CType(regular_ComboBox, ComboBox)


            If regular_ComboBox.GetType.Name = "ComboBox" Then

                Dim UpperBound_original_control As Integer = 0

                If Not (IsNothing(original_controls)) Then
                    UpperBound_original_control = original_controls.GetUpperBound(0) + 1
                End If

                ReDim Preserve original_controls(UpperBound_original_control)
                original_controls(UpperBound_original_control) = regular_ComboBox

                ReDim Preserve original_controls_TabStop(UpperBound_original_control)
                original_controls_TabStop(UpperBound_original_control) = regular_ComboBox.TabStop

                If True Then

                    If Not (IsNothing(dasa_ComboBox_pool_array)) Then
                        UpperBound = dasa_ComboBox_pool_array.GetUpperBound(0) + 1
                    End If

                    Try
                        ReDim Preserve dasa_ComboBox_pool_array(UpperBound)

                        dasa_ComboBox_pool_array(UpperBound) = New c_dasa_ComboBox

                        inputComboBox.Parent.Controls.Add(dasa_ComboBox_pool_array(UpperBound))

                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).BackColor = inputComboBox.BackColor
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).Font = inputComboBox.Font
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).Location = inputComboBox.Location
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).MaxLength = inputComboBox.MaxLength
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).Name = regular_ComboBox_Name & "_dasa"
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).Size = inputComboBox.Size
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).TabIndex = inputComboBox.TabIndex
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).TabStop = inputComboBox.TabStop
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).Tag = inputComboBox.Tag
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).BringToFront()
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).AutoCompleteMode = AutoCompleteMode.SuggestAppend
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).AutoCompleteSource = AutoCompleteSource.ListItems
                        DirectCast(dasa_ComboBox_pool_array(UpperBound), ComboBox).DropDownStyle = ComboBoxStyle.DropDownList




                        'regular_TextBox.Parent.Controls.Remove(regular_TextBox)

                        result = dasa_ComboBox_pool_array(UpperBound)

                    Catch ex As Exception
                        problem_substituting = True
                    End Try

                    regular_ComboBox.TabStop = False

                Else
                    problem_substituting = True
                End If

                If problem_substituting Then
                    MsgBox("Error: unable to substitute dasa_ComboBox for: " & regular_ComboBox_Name, MsgBoxStyle.Critical)
                End If

            End If

            Return result
        End Function


        Public Function remove_all() As Boolean
            Dim result As Boolean = True

            If Not (IsNothing(dasa_ComboBox_pool_array)) Then
                For i As Integer = 0 To dasa_ComboBox_pool_array.GetUpperBound(0)
                    dasa_ComboBox_pool_array(i).Parent.Controls.Remove(dasa_ComboBox_pool_array(i))
                    dasa_ComboBox_pool_array(i) = Nothing
                Next
                dasa_ComboBox_pool_array = Nothing
            End If

            If Not (IsNothing(original_controls)) Then
                For i As Integer = 0 To original_controls.GetUpperBound(0)
                    original_controls(i).TabStop = original_controls_TabStop(i)
                Next
                original_controls = Nothing
            End If

            Return result
        End Function


    End Class


#End Region '                                                       Class c_dasa_ComboBox






    ' ================================================================================================================================================================
    ' ================================================================================================================================================================
    ' ================================================================================================================================================================

#Region "movable controls"

    '
    'http://www.codeproject.com/Articles/31840/Move-controls-on-a-form-at-runtime
    '
    ' Alphons_van_der_Heijden
    '
    'Imports System.Drawing
    'Imports System.Windows.Forms


    'Class ControlMover
    '    Public Enum Direction
    '        Any
    '        Horizontal
    '        Vertical
    '    End Enum

    '    Public Shared Sub Init(control As Control)
    '        Init(control, Direction.Any)
    '    End Sub

    '    Public Shared Sub Init(control As Control, direction As Direction)
    '        Init(control, control, direction)
    '    End Sub

    '    Public Shared Sub Init(control As Control, container As Control, direction__1 As Direction)
    '        Dim Dragging As Boolean = False
    '        Dim DragStart As Point = Point.Empty
    '        control.MouseDown += Sub(sender As Object, e As MouseEventArgs)
    '                                 Dragging = True
    '                                 DragStart = New Point(e.X, e.Y)
    '                                 control.Capture = True

    '                             End Sub
    '        control.MouseUp += Sub(sender As Object, e As MouseEventArgs)
    '                               Dragging = False
    '                               control.Capture = False

    '                           End Sub
    '			control.MouseMove += Sub(sender As Object, e As MouseEventArgs) If Dragging Then
    '        If direction__1 <> Direction.Vertical Then
    '            container.Left = Math.Max(0, e.X + container.Left - DragStart.X)
    '        End If
    '        If direction__1 <> Direction.Horizontal Then
    '            container.Top = Math.Max(0, e.Y + container.Top - DragStart.Y)
    '        End If
    '			End If
    '    End Sub
    'End Class

#End Region


    ' Notes:

    'TextBox1.Select(0, TextBox1.Text.Length)  will select your entire string.

    'Textbox1.Focus() will place the cursor at the beginning of the line.

    'Textbox1.Select(Textbox1.Text.Length + 1, 1), will set the cursor to the end of the current string contained in the text box.


    ' ================================================================================================================================================================
    ' ================================================================================================================================================================
    ' ================================================================================================================================================================


End Module


