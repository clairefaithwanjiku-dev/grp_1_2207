<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblUsername = New Label()
        Me.lblPassword = New Label()
        txtUsername = New TextBox()
        Me.txtPassword = New TextBox()
        btnLogin = New Button()
        SuspendLayout()
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(65, 23)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(89, 25)
        lblUsername.TabIndex = 0
        lblUsername.Text = "username"
        ' 
        ' lblPassword
        ' 
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New Point(65, 113)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New Size(89, 25)
        Me.lblPassword.TabIndex = 1
        Me.lblPassword.Text = "password"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(232, 23)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(150, 31)
        txtUsername.TabIndex = 2
        ' 
        ' txtPassword
        ' 
        Me.txtPassword.Location = New Point(232, 113)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New Size(150, 31)
        Me.txtPassword.TabIndex = 3
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(508, 60)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(112, 34)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogin)
        Controls.Add(Me.txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(Me.lblPassword)
        Controls.Add(lblUsername)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblUsername As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents btnLogin As Button

End Class
