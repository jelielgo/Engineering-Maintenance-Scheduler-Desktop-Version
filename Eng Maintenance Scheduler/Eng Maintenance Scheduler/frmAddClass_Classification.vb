Imports System.Formats.Asn1
Imports Microsoft.Data.SqlClient

Public Class frmAddClass_Classification

    Private ReadOnly _tableType As String
    Private _suggest As SuggestionDropdown
    Public Sub New(tableType As String)

        ' This call is required by the designer.
        InitializeComponent()

        _tableType = tableType
        lblEdit.Text = "Add " & tableType
        lblName.Text = tableType & " Name"
        cbStatus.SelectedIndex = 0 ' Default to Active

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

        Dim query As String = "Select Count(*) From " & TableName() & " Where " & NameCol() & " = @name"
        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()
                Using checkCmd As New SqlCommand(query, cn)
                    checkCmd.Parameters.AddWithValue("@name", newName)

                    If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                        MsgBox(_tableType & " name already exists.", MsgBoxStyle.Exclamation)
                        Return
                    End If
                End Using

                Dim queryInsert As String = "Insert Into " & TableName() & " (" & NameCol() & ", Active) Values (@name, @active)"
                Using cmd As New SqlCommand(queryInsert, cn)
                    cmd.Parameters.AddWithValue("@name", newName)
                    cmd.Parameters.AddWithValue("@active", active)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Added!", MsgBoxStyle.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub LoadClass()
        Dim rows As New List(Of String())
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim query As String = "SELECT distinct ASS_CLASS FROM ams_master WHERE ASS_CLASS is NOT NULL AND ASS_CLASS <> ''"
            Using cmd As SqlCommand = New SqlCommand(query, cn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        rows.Add({reader("ASS_CLASS").ToString()})
                    End While
                End Using
            End Using
        End Using
        _suggest.SetItems(rows)
    End Sub

    Private Sub LoadClassification()
        Dim rows As New List(Of String())
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim query As String = "SELECT distinct Classification FROM ams_master WHERE Classification is NOT NULL AND Classification <> ''"
            Using cmd As SqlCommand = New SqlCommand(query, cn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        rows.Add({reader("Classification").ToString()})
                    End While
                End Using
            End Using
        End Using
        _suggest.SetItems(rows)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub frmAddClass_Classification_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _suggest = New SuggestionDropdown(Me, txtClass)
        _suggest.FilterColumnIndex = 0
        _suggest.RestrictToList = True   ' pick-only: dapat galing sa listahan

        If _tableType = "Class" Then
            LoadClass()
        Else
            LoadClassification()
        End If

    End Sub
End Class