Public Module dasa_mod_ApplicationDoevents

    Public doevents_true As Boolean = True
    Public Sub application_doevents(Optional ByVal doevents_true As Boolean = False)
        'If doevents_true Then Application.DoEvents()
        Application.DoEvents()
    End Sub


End Module
