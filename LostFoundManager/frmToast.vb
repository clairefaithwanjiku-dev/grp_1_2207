Public Class frmToast
    Private ReadOnly message As String

    Public Sub New(msg As String)
        InitializeComponent()
        message = msg
    End Sub

    Private Sub frmToast_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FormBorderStyle = FormBorderStyle.None
        ShowInTaskbar = False
        TopMost = True
        BackColor = Color.FromArgb(22, 163, 74)
        Size = New Size(320, 60)
        StartPosition = FormStartPosition.Manual
        Dim wa = Screen.PrimaryScreen.WorkingArea
        Location = New Point(wa.Right - Width - 20, wa.Bottom - Height - 20)

        Dim lbl As New Label With {
            .Text = message,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        Controls.Add(lbl)

        Dim t As New System.Windows.Forms.Timer With {.Interval = 3000}
        AddHandler t.Tick, Sub()
                               t.Stop()
                               Close()
                           End Sub
        t.Start()
    End Sub
End Class