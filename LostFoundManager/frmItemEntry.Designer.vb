<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmItemEntry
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
        Label1 = New Label()
        txtItemName = New TextBox()
        Label2 = New Label()
        cboCategory = New ComboBox()
        Label3 = New Label()
        txtDescription = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtLocation = New TextBox()
        txtSecretDetail = New TextBox()
        dtpDateFound = New DateTimePicker()
        picHidden = New PictureBox()
        picItem = New PictureBox()
        btnUpload = New Button()
        btnSave = New Button()
        lblHint = New Label()
        CType(picHidden, ComponentModel.ISupportInitialize).BeginInit()
        CType(picItem, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(30, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(66, 15)
        Label1.TabIndex = 0
        Label1.Text = "Item Name"
        ' 
        ' txtItemName
        ' 
        txtItemName.Location = New Point(170, 30)
        txtItemName.Name = "txtItemName"
        txtItemName.Size = New Size(250, 23)
        txtItemName.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(30, 83)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 15)
        Label2.TabIndex = 2
        Label2.Text = "Category"
        ' 
        ' cboCategory
        ' 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cboCategory.FormattingEnabled = True
        cboCategory.Items.AddRange(New Object() {"Electronics", "Clothing", "Documents", "Bags", "Other"})
        cboCategory.Location = New Point(170, 80)
        cboCategory.Name = "cboCategory"
        cboCategory.Size = New Size(250, 23)
        cboCategory.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(30, 133)
        Label3.Name = "Label3"
        Label3.Size = New Size(67, 15)
        Label3.TabIndex = 4
        Label3.Text = "Description"
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(170, 130)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(250, 80)
        txtDescription.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(30, 233)
        Label4.Name = "Label4"
        Label4.Size = New Size(90, 15)
        Label4.TabIndex = 6
        Label4.Text = "Location Found"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(30, 283)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 15)
        Label5.TabIndex = 7
        Label5.Text = "Date Found"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(30, 333)
        Label6.Name = "Label6"
        Label6.Size = New Size(77, 15)
        Label6.TabIndex = 8
        Label6.Text = "Secret Details"
        ' 
        ' txtLocation
        ' 
        txtLocation.Location = New Point(170, 230)
        txtLocation.Name = "txtLocation"
        txtLocation.Size = New Size(250, 23)
        txtLocation.TabIndex = 9
        ' 
        ' txtSecretDetail
        ' 
        txtSecretDetail.Location = New Point(170, 330)
        txtSecretDetail.Name = "txtSecretDetail"
        txtSecretDetail.Size = New Size(250, 23)
        txtSecretDetail.TabIndex = 10
        ' 
        ' dtpDateFound
        ' 
        dtpDateFound.Location = New Point(170, 280)
        dtpDateFound.Name = "dtpDateFound"
        dtpDateFound.Size = New Size(250, 23)
        dtpDateFound.TabIndex = 11
        ' 
        ' picHidden
        ' 
        picHidden.Location = New Point(480, 30)
        picHidden.Name = "picHidden"
        picHidden.Size = New Size(0, 0)
        picHidden.TabIndex = 12
        picHidden.TabStop = False
        ' 
        ' picItem
        ' 
        picItem.BorderStyle = BorderStyle.FixedSingle
        picItem.Location = New Point(480, 30)
        picItem.Name = "picItem"
        picItem.Size = New Size(260, 210)
        picItem.SizeMode = PictureBoxSizeMode.Zoom
        picItem.TabIndex = 13
        picItem.TabStop = False
        ' 
        ' btnUpload
        ' 
        btnUpload.Location = New Point(480, 255)
        btnUpload.Name = "btnUpload"
        btnUpload.Size = New Size(260, 35)
        btnUpload.TabIndex = 14
        btnUpload.Text = "Upload Photo"
        btnUpload.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(170, 385)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(250, 40)
        btnSave.TabIndex = 15
        btnSave.Text = "Save Item"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' lblHint
        ' 
        lblHint.ForeColor = Color.DimGray
        lblHint.Location = New Point(170, 106)
        lblHint.Name = "lblHint"
        lblHint.Size = New Size(250, 20)
        lblHint.TabIndex = 16
        ' 
        ' frmItemEntry
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblHint)
        Controls.Add(btnSave)
        Controls.Add(btnUpload)
        Controls.Add(picItem)
        Controls.Add(picHidden)
        Controls.Add(dtpDateFound)
        Controls.Add(txtSecretDetail)
        Controls.Add(txtLocation)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(txtDescription)
        Controls.Add(Label3)
        Controls.Add(cboCategory)
        Controls.Add(Label2)
        Controls.Add(txtItemName)
        Controls.Add(Label1)
        Location = New Point(170, 385)
        Name = "frmItemEntry"
        Text = "Log Found Item"
        CType(picHidden, ComponentModel.ISupportInitialize).EndInit()
        CType(picItem, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtLocation As TextBox
    Friend WithEvents txtSecretDetail As TextBox
    Friend WithEvents dtpDateFound As DateTimePicker
    Friend WithEvents picHidden As PictureBox
    Friend WithEvents picItem As PictureBox
    Friend WithEvents btnUpload As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents lblHint As Label

End Class
