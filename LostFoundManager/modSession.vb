Module modSession
    Public CurrentUserID As Integer
    Public CurrentUsername As String = ""
    Public CurrentRole As String = ""
    Public CohortStartDate As Date = New Date(2026, 12, 12)
    Public Sub ShowToast(msg As String)
        Dim t As New frmToast(msg)
        t.Show()
    End Sub
End Module