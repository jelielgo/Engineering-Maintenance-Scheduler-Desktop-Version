Imports Microsoft.Data.SqlClient

Public Class frmEditUser

    ' Yung user na ie-edit. Ipinapasa sa constructor mula sa User Maintenance grid.
    Private ReadOnly _empId As Integer
    Private ReadOnly _empName As String
    Private ReadOnly _currentAccess As String
    Private ReadOnly _currentStatus As String

    Public Sub New(empId As Integer, empName As String, currentAccess As String, currentStatus As String)
        InitializeComponent()
        _empId = empId
        _empName = empName
        _currentAccess = currentAccess
        _currentStatus = currentStatus
    End Sub

    Private Sub frmEditUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUser.Text = _empId & " - " & _empName
        cbAccess.SelectedIndex = cbAccess.FindStringExact(_currentAccess.Trim())
        cbStatus.SelectedIndex = cbStatus.FindStringExact(_currentStatus.Trim())
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If cbAccess.Text = "" Or cbStatus.Text = "" Then
            MsgBox("Kindly Select Access and Status", MsgBoxStyle.Information)
            Return
        End If

        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()

                Dim query As String =
                    "Update EngMSUser Set accountAccess = @access, status = @status Where empid = @empid"

                Using cmd As New SqlCommand(query, cn)
                    cmd.Parameters.Add("@access", SqlDbType.VarChar).Value = cbAccess.Text
                    cmd.Parameters.Add("@status", SqlDbType.VarChar).Value = cbStatus.Text
                    cmd.Parameters.Add("@empid", SqlDbType.Int).Value = _empId
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("User updated!", MsgBoxStyle.Information)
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
