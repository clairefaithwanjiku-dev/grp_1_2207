Imports System.IO
Imports MySql.Data.MySqlClient
Public Class frmItemEntry
    Private ReadOnly errProvider As New ErrorProvider()
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        errProvider.Clear()
        Dim errors As New List(Of String)

        If txtItemName.Text.Trim() = "" Then
            errProvider.SetError(txtItemName, "Enter the item name")
            errors.Add("item name")
        End If

        If cboCategory.SelectedIndex = -1 Then
            errProvider.SetError(cboCategory, "Choose a category")
            errors.Add("category")
        End If

        If txtLocation.Text.Trim() = "" Then
            errProvider.SetError(txtLocation, "Enter where it was found")
            errors.Add("location")
        End If

        If txtSecretDetail.Text.Trim() = "" Then
            errProvider.SetError(txtSecretDetail, "Enter a secret detail for verification")
            errors.Add("secret detail")
        End If

        If errors.Count = 0 Then
            SaveItem()
        End If
    End Sub
    Private selectedPhotoPath As String = ""


    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Using dialog As New OpenFileDialog()
            dialog.Title = "Choose a photo of the item"
            dialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp"

            If dialog.ShowDialog() = DialogResult.OK Then
                Try
                    Using original As Image = Image.FromFile(dialog.FileName)
                        picItem.SizeMode = PictureBoxSizeMode.Zoom
                        picItem.Image = New Bitmap(original)
                    End Using
                    selectedPhotoPath = dialog.FileName
                Catch ex As Exception
                    MessageBox.Show("That file could not be opened as an image.")
                End Try
            End If
        End Using
    End Sub
    Private Sub SaveItem()
        Try
            Dim nextNum As Integer = Convert.ToInt32(GetTable(
                "SELECT COALESCE(MAX(CAST(SUBSTRING(ItemID, 4) AS UNSIGNED)), 0) + 1 FROM Items").Rows(0)(0))
            Dim newItemID As String = "LF-" & nextNum.ToString("D3")

            Dim savedPhoto As String = ""
            If selectedPhotoPath <> "" Then
                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "Photos"))
                savedPhoto = Path.Combine("Photos", newItemID & Path.GetExtension(selectedPhotoPath))
                File.Copy(selectedPhotoPath, Path.Combine(Application.StartupPath, savedPhoto), True)
            End If

            Execute("INSERT INTO Items (ItemID, Name, Category, Description, SecretDetail, LocationFound, DateLogged, PhotoPath, Status, LoggedBy) " &
                    "VALUES (@id, @name, @cat, @desc, @secret, @loc, @date, @photo, 'Unclaimed', @by)",
                    New MySqlParameter("@id", newItemID),
                    New MySqlParameter("@name", txtItemName.Text.Trim()),
                    New MySqlParameter("@cat", cboCategory.Text),
                    New MySqlParameter("@desc", txtDescription.Text.Trim()),
                    New MySqlParameter("@secret", txtSecretDetail.Text.Trim()),
                    New MySqlParameter("@loc", txtLocation.Text.Trim()),
                    New MySqlParameter("@date", dtpDateFound.Value),
                    New MySqlParameter("@photo", savedPhoto),
                    New MySqlParameter("@by", If(CurrentUserID > 0, CType(CurrentUserID, Object), DBNull.Value)))

            frmMain.NotifyItemsChanged()
            Dim toast As New frmToast("✓ Item " & newItemID & " logged successfully")
            toast.Show()

            txtItemName.Clear()
            cboCategory.SelectedIndex = -1
            txtDescription.Clear()
            txtLocation.Clear()
            txtSecretDetail.Clear()
            picItem.Image = Nothing
            selectedPhotoPath = ""
            lblHint.Text = ""
        Catch ex As Exception
            MessageBox.Show("Could not save: " & ex.Message)
        End Try
    End Sub

    Private Sub picItem_Click(sender As Object, e As EventArgs) Handles picItem.Click

    End Sub

    Private Sub frmItemEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private ReadOnly categoryHints As New Dictionary(Of String, String) From {
    {"Electronics", "Note the brand, colour and lock screen."},
    {"Clothing", "Note the size, brand and any marks or labels."},
    {"Documents", "Don't write ID numbers; keep those as the secret detail."},
    {"Bags", "Note the colour, brand and any keyrings or tags."},
    {"Other", "Describe anything unusual about it."}
}

    Private Sub cboCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCategory.SelectedIndexChanged
        Dim chosen As String = cboCategory.Text

        If categoryHints.ContainsKey(chosen) Then
            lblHint.Text = categoryHints(chosen)
        Else
            lblHint.Text = ""
        End If

        Select Case chosen
            Case "Documents"
                lblHint.ForeColor = Color.DarkOrange
            Case "Electronics"
                lblHint.ForeColor = Color.SteelBlue
            Case Else
                lblHint.ForeColor = Color.DimGray
        End Select
    End Sub


    Private Sub ClearError(sender As Object, e As EventArgs) Handles txtItemName.TextChanged, txtLocation.TextChanged, txtSecretDetail.TextChanged, cboCategory.SelectedIndexChanged
        errProvider.SetError(DirectCast(sender, Control), "")
    End Sub
End Class
