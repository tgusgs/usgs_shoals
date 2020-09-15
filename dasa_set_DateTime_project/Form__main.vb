Public Class Form__main
    Private Sub Form__main_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Me.Text &= "   " & my_version
        Me.TopMost = True                   ' initially bring to front almost as a splash screen
        Me.TopMost = False                  ' relinquish 'top most' allow other apps to move to front
    End Sub


    Dim set_datetime_hit As Boolean = False
    Private Sub Set_Sys_DateTime_btn_Click(sender As Object, e As EventArgs) Handles Set_Sys_DateTime_btn.Click

        set_datetime_hit = True

        ReDim pipe_args(0)

        pipe_args(0) = DateTimePicker1.Value.ToString("MM/dd/yyyy HH:mm tt")

        Me.Close()

    End Sub

    Private Sub Form__main_Closed(sender As Object, e As EventArgs) Handles MyBase.Closed,
                                                                            Cancel_btn.Click
        If set_datetime_hit Then
            Me.Dispose()
            Exit Sub
        End If

        System.Environment.Exit(-7)
    End Sub

End Class