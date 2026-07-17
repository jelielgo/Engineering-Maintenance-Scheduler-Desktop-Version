Imports System.Reflection
Imports Microsoft.Data.SqlClient
Public Class frmClassMaintenance
    Inherits PageUserControl

    Private Sub RoundedComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbClass.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub LoadClass()
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            Dim query As String = "SELECT ClassName, Active FROM tbl_pm_class ORDER BY ClassName"
            Using command As New SqlCommand(query, cn)
                cn.Open()
                Dim reader As SqlDataReader = command.ExecuteReader()
                dview.Rows.Clear()
                Dim i As Integer = 0
                While reader.Read()
                    dview.Rows.Add()
                    dview("Classs", i).Value = reader("ClassName")

                    If reader("Active").ToString() = "True" Then
                        dview("Active_Class", i).Value = "Active"
                    Else
                        dview("Active_Class", i).Value = "Inactive"
                    End If

                    i += 1
                End While
            End Using
        End Using
    End Sub

    Private Sub LoadClassification()
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            Dim query As String = "SELECT ClassificationName, Active FROM tbl_pm_classification ORDER BY ClassificationName"
            Using command As New SqlCommand(query, cn)
                cn.Open()
                Dim reader As SqlDataReader = command.ExecuteReader()
                dview.Rows.Clear()
                Dim i As Integer = 0
                While reader.Read()
                    dview.Rows.Add()
                    dview("Classification", i).Value = reader("ClassificationName")
                    If reader("Active").ToString() = "True" Then
                        dview("Active_Classification", i).Value = "Active"
                    Else
                        dview("Active_Classification", i).Value = "Inactive"
                    End If

                    i += 1
                End While
            End Using
        End Using
    End Sub

    Public Overrides Sub ReloadPage()
        LoadData()
    End Sub
    Private Sub LoadData()
        If cbClass.SelectedItem Is Nothing Then
            dview.Columns("Classs").Visible = True
            dview.Columns("Active_Class").Visible = True
            dview.Columns("Edit_Class").Visible = True
            dview.Columns("Classification").Visible = False
            dview.Columns("Active_Classification").Visible = False
            dview.Columns("Edit_Classification").Visible = False
            LoadClass()
        End If
        If cbClass.SelectedItem = "Class" Then
            dview.Columns("Classs").Visible = True
            dview.Columns("Active_Class").Visible = True
            dview.Columns("Edit_Class").Visible = True
            dview.Columns("Classification").Visible = False
            dview.Columns("Active_Classification").Visible = False
            dview.Columns("Edit_Classification").Visible = False
            LoadClass()
        End If
        If cbClass.SelectedItem = "Classification" Then
            dview.Columns("Classification").Visible = True
            dview.Columns("Active_Classification").Visible = True
            dview.Columns("Edit_Classification").Visible = True
            dview.Columns("Classs").Visible = False
            dview.Columns("Active_Class").Visible = False
            dview.Columns("Edit_Class").Visible = False
            LoadClassification()
        End If
    End Sub

    Private Sub dview_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dview.CellContentClick
        If e.RowIndex < 0 Then
            Return
        End If


        If e.ColumnIndex = dview.Columns("Edit_Class").Index Then
            Dim name As String = dview.Rows(e.RowIndex).Cells("Classs").Value?.ToString()
            Dim active As Boolean = (dview.Rows(e.RowIndex).Cells("Active_Class").Value?.ToString() = "Active")
            OpenEdit("Class", name, active)

        ElseIf e.ColumnIndex = dview.Columns("Edit_Classification").Index Then
            Dim name As String = dview.Rows(e.RowIndex).Cells("Classification").Value?.ToString()
            Dim active As Boolean = (dview.Rows(e.RowIndex).Cells("Active_Classification").Value?.ToString() = "Active")
            OpenEdit("Classification", name, active)
        End If
    End Sub

    Private Sub OpenEdit(tableType As String, name As String, isActive As Boolean)
        Using frm As New frmEditClass_Classification(tableType, name, isActive)
            If frm.ShowDialog() = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Dim tableType As String = If(cbClass.SelectedItem?.ToString() = "Classification", "Classification", "Class")
        Using frm As New frmAddClass_Classification(tableType)
            If frm.ShowDialog() = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub


End Class
