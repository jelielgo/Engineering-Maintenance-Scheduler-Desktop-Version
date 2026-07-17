Imports Microsoft.Data.SqlClient

Public Class frmAddUser

    Private _userIDSuggest As SuggestionDropdown
    Private _userNameSuggest As SuggestionDropdown

    Private Sub frmAddUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        _userIDSuggest = New SuggestionDropdown(Me, txtEmpID)
        _userIDSuggest.FilterColumnIndex = 0
        _userIDSuggest.RestrictToList = True   ' pick-only: dapat galing sa listahan
        AddHandler _userIDSuggest.ItemPicked,
            Sub(s, ev) txtEmpName.Text = ev.Values(1)


        _userNameSuggest = New SuggestionDropdown(Me, txtEmpName)
        _userNameSuggest.FilterColumnIndex = 1
        _userNameSuggest.RestrictToList = True   ' pick-only: dapat galing sa listahan
        AddHandler _userNameSuggest.ItemPicked,
            Sub(s, ev) txtEmpID.Text = ev.Values(0)

        LoadEmployees()

    End Sub


    Private Sub LoadEmployees()

        Dim rows As New List(Of String())

        Using cn As New SqlConnection(If(isDebug, cnTest, cnLogin))
            cn.Open()

            Dim query As String = "Select empid, empname From Users2 Order By empid"
            Using cmd As New SqlCommand(query, cn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        rows.Add({reader("empid").ToString(),
                                  reader("empname").ToString()})
                    End While
                End Using
            End Using
        End Using

        _userIDSuggest.SetItems(rows)
        _userNameSuggest.SetItems(rows)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtEmpID.Text = "" Or txtEmpName.Text = "" Or cbAccess.Text = "" Then
            MsgBox("Kindly Fill All Fields", MsgBoxStyle.Information)
            Return
        End If


        Dim empId As Integer
        If Not Integer.TryParse(txtEmpID.Text.Trim(), empId) Then
            MsgBox("Invalid EmpID.", MsgBoxStyle.Exclamation)
            Return
        End If

        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()

                Using checkCmd As New SqlCommand(
                    "Select Count(*) From EngMSUser Where empid = @empid", cn)

                    checkCmd.Parameters.Add("@empid", SqlDbType.Int).Value = empId

                    If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                        MsgBox("User already has an account.", MsgBoxStyle.Exclamation)
                        Return
                    End If
                End Using

                Dim query As String = "Insert Into EngMSUser (empid, empname, status, accountAccess) " &
                                      "Values (@empid, @empname, 'Active', @access)"

                Using command As New SqlCommand(query, cn)
                    command.Parameters.Add("@empid", SqlDbType.Int).Value = empId
                    command.Parameters.Add("@empname", SqlDbType.VarChar).Value = txtEmpName.Text
                    command.Parameters.Add("@access", SqlDbType.VarChar).Value = cbAccess.Text
                    command.ExecuteNonQuery()
                End Using

                MsgBox("User Added Successfully", MsgBoxStyle.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End Using
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
