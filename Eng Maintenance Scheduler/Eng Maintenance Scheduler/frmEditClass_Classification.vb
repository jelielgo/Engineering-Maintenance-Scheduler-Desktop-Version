Imports Microsoft.Data.SqlClient

Public Class frmEditClass_Classification

    ' "Class" o "Classification" — para malaman kung saang table mag-u-update
    Private ReadOnly _tableType As String
    Private ReadOnly _originalName As String


    Public Sub New(tableType As String, originalName As String, isActive As Boolean)
        InitializeComponent()
        _tableType = tableType
        _originalName = originalName

        lblEdit.Text = "Edit " & tableType
        lblName.Text = tableType & " Name"
        txtClass.Text = originalName
        cbStatus.SelectedIndex = If(isActive, 0, 1)   ' 0 = Active, 1 = Inactive
    End Sub

    Private Function TableName() As String
        Return If(_tableType = "Class", "tbl_pm_class", "tbl_pm_classification")
    End Function

    Private Function NameCol() As String
        Return If(_tableType = "Class", "ClassName", "ClassificationName")
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim newName As String = txtClass.Text.Trim()
        If newName = "" OrElse cbStatus.Text = "" Then
            MsgBox("Kindly fill all fields.", MsgBoxStyle.Information)
            Return
        End If

        Dim active As Integer = If(cbStatus.Text = "Active", 1, 0)

        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()
                Using cmd As New SqlCommand(
                    "Update " & TableName() &
                    " Set " & NameCol() & " = @new, Active = @active Where " & NameCol() & " = @old", cn)

                    cmd.Parameters.AddWithValue("@new", newName)
                    cmd.Parameters.AddWithValue("@active", active)
                    cmd.Parameters.AddWithValue("@old", _originalName)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Updated!", MsgBoxStyle.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub


    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub


End Class
