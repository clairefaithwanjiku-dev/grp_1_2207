Public Class frmSplash
    Private ReadOnly pb As New ProgressBar()
    Private ReadOnly lblStatus As New Label()
    Private ReadOnly tmr As New System.Windows.Forms.Timer()

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(420, 220)
        BackColor = Color.FromArgb(30, 41, 59)

        Dim lblTitle As New Label With {
            .Text = "Lost && Found Manager",
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(45, 55)
        }
        lblStatus.ForeColor = Color.LightGray
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(45, 135)
        pb.SetBounds(45, 165, 330, 14)

        Controls.AddRange(New Control() {lblTitle, lblStatus, pb})

        tmr.Interval = 40
        AddHandler tmr.Tick, AddressOf Tick
        tmr.Start()
    End Sub

    Private Sub Tick(sender As Object, e As EventArgs)
        pb.Value = Math.Min(pb.Value + 2, 100)

        If pb.Value < 40 Then
            lblStatus.Text = "Starting up..."
        ElseIf pb.Value < 80 Then
            lblStatus.Text = "Connecting to database..."
        Else
            lblStatus.Text = "Almost ready..."
        End If

        If pb.Value >= 100 Then
            tmr.Stop()
            If Not TestConnection() Then
                MessageBox.Show("Cannot connect to MySQL. Make sure MySQL is running.", "Database error")
                Application.Exit()
                Return
            End If
            Dim login As New frmLogin()
            login.Show()
            Hide()
        End If
    End Sub
End Class