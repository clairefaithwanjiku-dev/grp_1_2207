Imports MySql.Data.MySqlClient

Module modDatabase
    Private ReadOnly ConnStr As String =
"Server=localhost;Port=3306;Database=lostfound;Uid=lostfound_user;Pwd=LF_pass_2026;"

    Public Function GetTable(sql As String, ParamArray params() As MySqlParameter) As DataTable
        Dim dt As New DataTable()
        Using con As New MySqlConnection(ConnStr)
            Using cmd As New MySqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params)
                con.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using
        Return dt
    End Function

    Public Function Execute(sql As String, ParamArray params() As MySqlParameter) As Integer
        Using con As New MySqlConnection(ConnStr)
            Using cmd As New MySqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params)
                con.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function HashPassword(pw As String) As String
        Using sha As System.Security.Cryptography.SHA256 = System.Security.Cryptography.SHA256.Create()
            Return Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(pw)))
        End Using
    End Function

    Public Function TestConnection() As Boolean
        Try
            Using con As New MySqlConnection(ConnStr)
                con.Open()
                Return True
            End Using
        Catch
            Return False
        End Try
    End Function
End Module