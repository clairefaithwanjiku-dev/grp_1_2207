Imports MySql.Data.MySqlClient

Public Class frmLogin
    Private ReadOnly txtUsername As New TextBox()
    Private ReadOnly txtPassword As New TextBox()
    Private ReadOnly chkShow As New CheckBox()
    Private ReadOnly btnLogin As New Button()
    Private ReadOnly lblError As New Label()
    Private ReadOnly tmrLock As New System.Windows.Forms.Timer()
    Private attempts As Integer = 0

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Lost & Found Manager - Login"
        ClientSize = New Size(340, 310)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False

        Dim lblTitle As New Label With {.Text = "Lost && Found Manager", .Font = New Font("Segoe UI", 16, FontStyle.Bold), .AutoSize = True, .Location = New Point(30, 20)}
        Dim lblU As New Label With {.Text = "Username", .AutoSize = True, .Location = New Point(30, 75)}
        Dim lblP As New Label With {.Text = "Password", .AutoSize = True, .Location = New Point(30, 135)}
        txtUsername.SetBounds(30, 95, 280, 27)
        txtPassword.SetBounds(30, 155, 280, 27)
        txtPassword.UseSystemPasswordChar = True
        chkShow.Text = "Show password" : chkShow.AutoSize = True : chkShow.Location = New Point(30, 190)
        btnLogin.Text = "Login" : btnLogin.SetBounds(30, 220, 280, 36)
        lblError.ForeColor = Color.Red : lblError.SetBounds(30, 265, 280, 30)
        tmrLock.Interval = 10000

        Controls.AddRange(New Control() {lblTitle, lblU, txtUsername, lblP, txtPassword, chkShow, btnLogin, lblError})
        AcceptButton = btnLogin

        AddHandler btnLogin.Click, AddressOf DoLogin
        AddHandler chkShow.CheckedChanged, Sub() txtPassword.UseSystemPasswordChar = Not chkShow.Checked
        AddHandler tmrLock.Tick, AddressOf Unlock
    End Sub

    Private Sub DoLogin(sender As Object, e As EventArgs)
        If txtUsername.Text.Trim() = "" OrElse txtPassword.Text = "" Then
            lblError.Text = "Please enter username and password."
            Return
        End If

        Dim dt As DataTable
        Try
            dt = GetTable("SELECT UserID, Username, Role FROM Users WHERE Username=@u AND PasswordHash=@p",
                          New MySqlParameter("@u", txtUsername.Text.Trim()),
                          New MySqlParameter("@p", HashPassword(txtPassword.Text)))
        Catch ex As Exception
            MessageBox.Show("Could not reach the database: " & ex.Message, "Database error")
            Return
        End Try

        If dt.Rows.Count = 1 Then
            CurrentUserID = CInt(dt.Rows(0)("UserID"))
            CurrentUsername = dt.Rows(0)("Username").ToString()
            CurrentRole = dt.Rows(0)("Role").ToString()
            Dim main As New frmMain()
            main.Show()
            Hide()
        Else
            attempts += 1
            ShakeForm()
            lblError.Text = $"Invalid login. Attempt {attempts} of 3."
            txtPassword.Clear()
            txtPassword.Focus()
            If attempts >= 3 Then
                btnLogin.Enabled = False
                lblError.Text = "Too many attempts. Locked for 10 seconds."
                tmrLock.Start()
            End If
        End If
    End Sub

    Private Sub Unlock(sender As Object, e As EventArgs)
        tmrLock.Stop()
        attempts = 0
        btnLogin.Enabled = True
        lblError.Text = ""
    End Sub

    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()

    End Sub
    Private Async Sub ShakeForm()
        Dim origin As Integer = Left
        For i As Integer = 0 To 7
            Left = origin + If(i Mod 2 = 0, 12, -12)
            Await Task.Delay(30)
        Next
        Left = origin
    End Sub
End Class