Imports Microsoft.Data.SqlClient


Public Class frmUserMaintenance
    Inherits PageUserControl

    Public Overrides Sub ReloadPage()
        LoadUser()
    End Sub

    Private Sub LoadUser()
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim query As String = "Select empid, empname, status, accountAccess From EngMSUser Order By empname"

            Using command As New SqlCommand(query, cn)
                Using reader As SqlDataReader = command.ExecuteReader()
                    dview.Rows.Clear()
                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read()
                            dview.Rows.Add()
                            dview("EmpID", i).Value = reader("empid")
                            dview("EmpName", i).Value = reader("empname")
                            dview("Status", i).Value = reader("status")
                            dview("access", i).Value = reader("accountAccess")
                            i += 1
                        End While
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnAddUser_Click(sender As Object, e As EventArgs) Handles btnAddUser.Click
        Using frm As New frmAddUser()
            If frm.ShowDialog() = DialogResult.OK Then
                LoadUser()
            End If
        End Using
    End Sub

    ' Pag-click ng Edit o Delete button sa isang row.
    Private Sub dview_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dview.CellContentClick

        If e.RowIndex < 0 Then
            Return
        End If

        Dim empId As Integer = Convert.ToInt32(dview.Rows(e.RowIndex).Cells("EmpID").Value)
        Dim empName As String = dview.Rows(e.RowIndex).Cells("EmpName").Value.ToString()

        If e.ColumnIndex = dview.Columns("colEdit").Index Then
            EditUser(empId, empName,
                     dview.Rows(e.RowIndex).Cells("access").Value.ToString(),
                     dview.Rows(e.RowIndex).Cells("Status").Value.ToString())

        ElseIf e.ColumnIndex = dview.Columns("colDelete").Index Then
            DeleteUser(empId, empName)
        End If

    End Sub

    Private Sub EditUser(empId As Integer, empName As String, currentAccess As String, currentStatus As String)
        Using frm As New frmEditUser(empId, empName, currentAccess, currentStatus)
            If frm.ShowDialog() = DialogResult.OK Then
                LoadUser()
            End If
        End Using
    End Sub

    ' Hard delete — tuluyang binubura ang record sa database.
    Private Sub DeleteUser(empId As Integer, empName As String)

        If MsgBox("Permanently delete '" & empName & "'? This cannot be undone.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question Or MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
            Return
        End If

        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()

                Dim query As String = "Delete From EngMSUser Where empid = @empid"
                Using cmd As New SqlCommand(query, cn)
                    cmd.Parameters.Add("@empid", SqlDbType.Int).Value = empId
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("User deleted.", MsgBoxStyle.Information)
            LoadUser()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim query As String = "Select empid, empname, status, accountAccess From EngMSUser where empid like @empid or empname like @empname Order By empname"

            Using command As New SqlCommand(query, cn)
                command.Parameters.Add("@empid", SqlDbType.Int).Value = If(Integer.TryParse(txtSearch.Text.Trim(), Nothing), txtSearch.Text.Trim(), DBNull.Value)
                command.Parameters.Add("@empname", SqlDbType.VarChar).Value = "%" & txtSearch.Text.Trim() & "%"
                Using reader As SqlDataReader = command.ExecuteReader()
                    dview.Rows.Clear()
                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read()
                            dview.Rows.Add()
                            dview("EmpID", i).Value = reader("empid")
                            dview("EmpName", i).Value = reader("empname")
                            dview("Status", i).Value = reader("status")
                            dview("access", i).Value = reader("accountAccess")
                            i += 1
                        End While
                    Else
                        MsgBox("No record found with EmpID or EmpName: " & txtSearch.Text.Trim(), MsgBoxStyle.Information)
                    End If
                End Using
            End Using
        End Using
    End Sub
End Class
