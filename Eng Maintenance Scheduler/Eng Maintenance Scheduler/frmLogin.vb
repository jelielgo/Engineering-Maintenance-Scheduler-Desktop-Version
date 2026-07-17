Imports Microsoft.Data.SqlClient

Public Class frmLogin

    Private Sub btnLogIn_Click(sender As Object, e As EventArgs) Handles btnLogIn.Click
        If txtEmp.Text = "" Or txtPass.Text = "" Then
            MsgBox("Kindly Input Credentials", MsgBoxStyle.Information)
            Exit Sub
        End If
        Login()
    End Sub

    Private Sub Login()


        ' 1. Kunin muna ang authorization + access type mula EngMSUser (cnMain), by empid lang.
        Using cn2 As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn2.Open()
            Using cmd As New SqlCommand(
                "Select empid, empname, status, accountAccess From EngMSUser Where empid = @EmpID", cn2)

                cmd.Parameters.AddWithValue("@EmpID", txtEmp.Text)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        vUserID = reader("empid").ToString()
                        vEmpName = reader("empname").ToString()
                        vAccessStatus = reader("status").ToString()
                        vAccessType = reader("accountAccess").ToString()
                    Else
                        MsgBox("Kindly Contact IT Software for access", MsgBoxStyle.Information)
                        Return
                    End If
                End Using
            End Using
        End Using

        If vAccessStatus <> "Active" Then
            MsgBox("Your account is currently inactive. Kindly Contact IT Software for access",
                   MsgBoxStyle.Information)
            Return
        End If

        ' 2. Credential check (UserLogin) sa cnSap.
        Try
            Using cn As New SqlConnection(cnLogin)
                cn.Open()

                Dim query As String = "Exec UserLogin @EmpID, @Password"
                Using command As New SqlCommand(query, cn)
                    command.Parameters.AddWithValue("@EmpID", txtEmp.Text)
                    command.Parameters.AddWithValue("@Password", txtPass.Text)
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.HasRows Then
                            reader.Read()
                            vEmpName = reader("EmpName").ToString()
                            vDept = reader("Dept").ToString()
                            vWhsCode = reader("WhsCode").ToString()
                        Else
                            MsgBox("Wrong Credentials", MsgBoxStyle.Exclamation)
                            Return
                        End If
                    End Using
                End Using
            End Using
            Using cn As New SqlConnection(cnLogin)
                cn.Open()
                Dim query As String = "SELECT Code, Whsname FROM SAPSet WHERE Stat = 'O' AND SlsStat = 'O'"
                Using command As New SqlCommand(query, cn)
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.HasRows Then
                            While reader.Read()
                                If vWhsCode = reader("Code").ToString() Then
                                    vWhsName = reader("Whsname").ToString()
                                    Exit While
                                End If
                            End While
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Login error: " & ex.Message, MsgBoxStyle.Critical)
            Return
        End Try

        ' 3. Buksan ang main.
        frmMain.Show()
        Me.Hide()

    End Sub

    ' Gamitin ang InputKeyDown (hindi KeyDown) dahil UserControl ang RoundedTextBox —
    ' ang inner TextBox ang sumasalo ng keypress, kaya doon nanggagaling ang event.
    Private Sub txtPass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPass.InputKeyDown
        If e.KeyCode = Keys.Enter Then
            btnLogIn.PerformClick()
        End If
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If isDebug Then
            lblTesting.Visible = True
        End If
        lblVersion.Text = "Version: " & vVersionNum
    End Sub
End Class
