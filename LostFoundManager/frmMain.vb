Public Class frmMain
    Public Shared Event ItemsChanged()
    Public Shared Sub NotifyItemsChanged()
        RaiseEvent ItemsChanged()
    End Sub
    Private content As Panel
    Private pnlDash As Panel
    Private ReadOnly lblHello As New Label()
    Private ReadOnly lblCohort As New Label()
    Private ReadOnly lblClock As New Label()
    Private ReadOnly lblTotal As New Label()
    Private ReadOnly lblUnclaimed As New Label()
    Private ReadOnly lblReturned As New Label()
    Private ReadOnly pnlBarFill As New Panel()
    Private ReadOnly barTrack As New Panel()
    Private ReadOnly tmrClock As New System.Windows.Forms.Timer()
    Private ReadOnly tip As New ToolTip()
    Private ReadOnly baseColor As Color = Color.FromArgb(30, 41, 59)
    Private ReadOnly hoverColor As Color = Color.FromArgb(71, 85, 105)

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Lost & Found Manager"
        Size = New Size(1000, 600)
        StartPosition = FormStartPosition.CenterScreen

        ' ---- content (Fill) added first, then header, then sidebar ----
        content = New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.FromArgb(241, 245, 249)}
        pnlDash = New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}
        content.Controls.Add(pnlDash)
        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 85, .BackColor = Color.White}
        Dim sidebar As New Panel With {.Dock = DockStyle.Left, .Width = 200, .BackColor = baseColor}
        Controls.Add(content)
        Controls.Add(header)
        Controls.Add(sidebar)

        ' ---- header ----
        lblHello.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblHello.AutoSize = True : lblHello.Location = New Point(20, 10)
        lblHello.Text = $"Welcome, {CurrentUsername} ({CurrentRole})"
        lblCohort.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblCohort.AutoSize = True : lblCohort.Location = New Point(20, 42)
        lblClock.Font = New Font("Segoe UI", 10)
        lblClock.AutoSize = True
        lblClock.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblClock.Location = New Point(560, 14)
        header.Controls.AddRange(New Control() {lblHello, lblCohort, lblClock})
        barTrack.Size = New Size(300, 8)
        barTrack.Location = New Point(20, 68)
        barTrack.BackColor = Color.Gainsboro
        pnlBarFill.Dock = DockStyle.Left
        pnlBarFill.Width = 0
        barTrack.Controls.Add(pnlBarFill)
        header.Controls.Add(barTrack)

        ' ---- KPI cards ----
        pnlDash.Controls.Add(MakeCard("Total items", lblTotal, 30, Color.FromArgb(59, 130, 246)))
        pnlDash.Controls.Add(MakeCard("Unclaimed", lblUnclaimed, 270, Color.FromArgb(245, 158, 11)))
        pnlDash.Controls.Add(MakeCard("Returned", lblReturned, 510, Color.FromArgb(34, 197, 94)))

        ' ---- sidebar buttons ----
        Dim names() As String = {"Dashboard", "Add Item", "Search", "Report", "Logout"}
        Dim tips() As String = {"Home", "Log a found item", "Search and verify claims", "End-of-cohort report", "Sign out"}
        For i As Integer = 0 To names.Length - 1
            Dim b As New Button With {
                .Text = "   " & names(i), .Name = "btn" & names(i).Replace(" ", ""),
                .FlatStyle = FlatStyle.Flat, .ForeColor = Color.White, .BackColor = baseColor,
                .TextAlign = ContentAlignment.MiddleLeft, .Font = New Font("Segoe UI", 11),
                .Size = New Size(200, 50), .Location = New Point(0, 20 + i * 52)
            }
            b.FlatAppearance.BorderSize = 0
            tip.SetToolTip(b, tips(i))
            AddHandler b.MouseEnter, Sub(s, ev) DirectCast(s, Button).BackColor = hoverColor
            AddHandler b.MouseLeave, Sub(s, ev) DirectCast(s, Button).BackColor = baseColor
            AddHandler b.Click, AddressOf NavClick
            sidebar.Controls.Add(b)
        Next

        ' ---- timer, KPIs, events ----
        tmrClock.Interval = 1000
        AddHandler tmrClock.Tick, Sub(s, ev) lblClock.Text = DateTime.Now.ToString("ddd dd MMM yyyy  HH:mm:ss")
        tmrClock.Start()
        lblClock.Text = DateTime.Now.ToString("ddd dd MMM yyyy  HH:mm:ss")

        AddHandler ItemsChanged, AddressOf RefreshKPIs   ' other forms: RaiseEvent frmMain.ItemsChanged()
        RefreshKPIs()
        UpdateCohortDay()
    End Sub

    Private Function MakeCard(title As String, valueLabel As Label, x As Integer, color As Color) As Panel
        Dim p As New Panel With {.Size = New Size(220, 120), .Location = New Point(x, 30), .BackColor = color}
        Dim t As New Label With {.Text = title, .ForeColor = Color.White, .Font = New Font("Segoe UI", 11), .AutoSize = True, .Location = New Point(15, 15)}
        valueLabel.Text = "0"
        valueLabel.ForeColor = Color.White
        valueLabel.Font = New Font("Segoe UI", 30, FontStyle.Bold)
        valueLabel.AutoSize = True
        valueLabel.Location = New Point(15, 45)
        p.Controls.Add(t)
        p.Controls.Add(valueLabel)
        Return p
    End Function

    Public Sub RefreshKPIs()

        Try
            lblTotal.Text = GetTable("SELECT COUNT(*) FROM Items").Rows(0)(0).ToString()
            lblUnclaimed.Text = GetTable("SELECT COUNT(*) FROM Items WHERE Status<>'Returned'").Rows(0)(0).ToString()
            lblReturned.Text = GetTable("SELECT COUNT(*) FROM Items WHERE Status='Returned'").Rows(0)(0).ToString()
        Catch ex As Exception
            MessageBox.Show("Could not load totals: " & ex.Message)
        End Try
    End Sub

    Private Sub UpdateCohortDay()
        Dim day As Integer = CInt((Date.Today - CohortStartDate).TotalDays) + 1
        day = Math.Max(1, Math.Min(day, 14))
        lblCohort.Text = $"Cohort Day {day} of 14"
        pnlBarFill.Width = CInt(barTrack.Width * day / 14)
        If day >= 12 Then
            pnlBarFill.BackColor = Color.OrangeRed
        ElseIf day >= 8 Then
            pnlBarFill.BackColor = Color.Orange
        Else
            pnlBarFill.BackColor = Color.SeaGreen
        End If
        If day >= 12 Then
            lblCohort.ForeColor = Color.OrangeRed
            lblCohort.Text &= "  -  prepare unclaimed items for handover!"
        End If
    End Sub



    Private Sub NavClick(sender As Object, e As EventArgs)
        Dim b = DirectCast(sender, Button)
        Select Case b.Name
            Case "btnDashboard"
                ShowDashboard()
            Case "btnAddItem"
                OpenForm("frmItemEntry")
            Case "btnSearch"
                OpenForm("frmSearch")
            Case "btnReport"
                OpenForm("frmReport")
            Case "btnLogout"
                If MessageBox.Show("Sign out now?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    CurrentUserID = 0 : CurrentUsername = "" : CurrentRole = ""
                    RemoveHandler ItemsChanged, AddressOf RefreshKPIs
                    tmrClock.Stop()
                    Dim login As New frmLogin()
                    login.Show()
                    Hide()
                End If
        End Select
    End Sub

    Private Sub ShowDashboard()
        For i As Integer = content.Controls.Count - 1 To 0 Step -1
            Dim c As Control = content.Controls(i)
            If c IsNot pnlDash Then
                content.Controls.Remove(c)
                c.Dispose()
            End If
        Next
        pnlDash.Visible = True
        RefreshKPIs()
    End Sub

    Private Sub OpenForm(formName As String)
        Dim t As Type = Type.GetType("LostFoundManager." & formName)
        If t Is Nothing Then
            MessageBox.Show($"{formName} has not been added to the project yet.", "Coming soon")
            Return
        End If

        ShowDashboard()
        pnlDash.Visible = False

        Dim f As Form = DirectCast(Activator.CreateInstance(t), Form)
        f.TopLevel = False
        f.FormBorderStyle = FormBorderStyle.None
        f.Dock = DockStyle.Fill
        content.Controls.Add(f)
        f.Show()
        f.BringToFront()
    End Sub
    Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class