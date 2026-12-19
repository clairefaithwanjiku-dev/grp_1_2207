Imports System.IO
Imports MySql.Data.MySqlClient
Public Class frmItemEntry
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim itemName As String = txtItemName.Text.Trim()

        If itemName = "" Then
            MessageBox.Show("Enter the item name.")
            txtItemName.Focus()
        ElseIf cboCategory.SelectedIndex = -1 Then
            MessageBox.Show("Choose a category.")
            cboCategory.Focus()
        ElseIf txtLocation.Text.Trim() = "" Then
            MessageBox.Show("Enter where the item was found.")
            txtLocation.Focus()
        ElseIf txtSecretDetail.Text.Trim() = "" Then
            MessageBox.Show("Enter a secret detail for verification.")
            txtSecretDetail.Focus()
        Else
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
        Catch ex As Exception
            MessageBox.Show("Could not save: " & ex.Message)
        End Try
    End Sub

    Private Sub picItem_Click(sender As Object, e As EventArgs) Handles picItem.Click

    End Sub
End Class
