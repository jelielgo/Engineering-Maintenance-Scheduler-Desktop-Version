Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class frmDashboard
    Inherits PageUserControl

    Private ReadOnly _defaultClasses As New List(Of String)
    Private ReadOnly _defaultAssClasses As New List(Of String)
    Private ReadOnly _defaultBranch As New List(Of String)
    Private ReadOnly _branchCode As New Dictionary(Of String, String)()   ' WhsName -> WhsCode

    Public Overrides Sub ReloadPage()

        If vAccessType = "ADMIN" Or vAccessType = "ENGINEER" Then
            btnSchedule.Visible = True
        Else
            btnSchedule.Visible = False
            cbClassification.Location = New Point(10, 58)
            cbClass.Location = New Point(266, 58)
            cbBranch.Location = New Point(357, 58)
            btnFilter.Location = New Point(582, 58)
        End If
        loadClass()
        loadClassification()
        LoadBranch()
        LoadPM(_defaultClasses, _defaultAssClasses, New List(Of String), "")
    End Sub

    Public Sub LoadPM(classifications As List(Of String),
                          classes As List(Of String),
                          branches As List(Of String),
                          searchText As String)
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()

            ' Placeholders para sa Classification: @cls0, @cls1, ...
            Dim clsPlace As New List(Of String)
            For i As Integer = 0 To classifications.Count - 1
                clsPlace.Add("@cls" & i)
            Next
            Dim clsClause As String = String.Join(", ", clsPlace)

            Dim query As String = "SELECT
                                    a.Itemcode
                                   ,a.ItemName
                                   ,a.WhsCode
                                   ,a.Owner
                                   ,a.LastPMDate
                                   ,a.NextPMDate
                                   ,a.AssignTo
                                   ,Case
                                        WHEN b.dstatus Is NULL THEN 'NO REPAIR'
                                        ELSE b.dstatus
                                    END AS Dstatus
                                   ,CASE
		                                WHEN CAST(GETDATE() AS DATE) > CAST(NextPMDate AS DATE) THEN 'OVERDUE'
		                                WHEN DATEDIFF(DAY, GETDATE(), NextPMDate) BETWEEN 0 AND 7 THEN 'NEAR DUE DATE'
		                                ELSE 'ON SCHEDULE'
	                                END AS Status
                                   ,ABS(DATEDIFF(DAY, GETDATE(), NextPMDate)) AS Days_Count
                                FROM tbl_pm_schedule a
                                LEFT JOIN (SELECT dStatus, assetCode From rq_repair_dtl Where dStatus <> 'COMPLETED' and dStatus <> 'CANCELED') b
                                ON a.ItemCode = b.Assetcode
                                WHERE 1 = 1 "

            Dim whsScoped As Boolean = (vAccessType = "USER" Or vAccessType = "LABORATORY")
            If whsScoped Then
                query &= " AND WhsCode = @WhsCode"
                cbBranch.Enabled = False
                cbBranch.PlaceholderText = If(vWhsName.Length >= 3, vWhsName.Substring(3), vWhsName)
            End If

            If classifications.Count > 0 Then
                query &= " And Classification IN (" & clsClause & ")"
            End If

            Dim ascPlace As New List(Of String)
            If classes IsNot Nothing AndAlso classes.Count > 0 Then
                For i As Integer = 0 To classes.Count - 1
                    ascPlace.Add("@asc" & i)
                Next
                query &= " AND CLASS IN (" & String.Join(", ", ascPlace) & ")"
            End If

            Dim brPlace As New List(Of String)
            If branches IsNot Nothing AndAlso branches.Count > 0 Then
                For i As Integer = 0 To branches.Count - 1
                    brPlace.Add("@branch" & i)
                Next
                query &= " AND WhsCode IN (" & String.Join(", ", brPlace) & ")"
            End If

            Dim hasSearch As Boolean = Not String.IsNullOrWhiteSpace(searchText)
            If hasSearch Then
                query &= " AND (ItemCode LIKE @search OR ItemName LIKE @search)"
            End If

            query &= " Order By NextPMDate"

            Using cmd As SqlCommand = New SqlCommand(query, cn)

                If hasSearch Then
                    cmd.Parameters.Add("@search", SqlDbType.VarChar).Value = "%" & searchText.Trim() & "%"
                End If
                For i As Integer = 0 To clsPlace.Count - 1
                    cmd.Parameters.Add("@cls" & i, SqlDbType.VarChar).Value = classifications(i)
                Next
                For i As Integer = 0 To ascPlace.Count - 1
                    cmd.Parameters.Add("@asc" & i, SqlDbType.VarChar).Value = classes(i)
                Next
                For i As Integer = 0 To brPlace.Count - 1
                    cmd.Parameters.Add("@branch" & i, SqlDbType.VarChar).Value = branches(i)
                Next
                If whsScoped Then
                    cmd.Parameters.Add("@WhsCode", SqlDbType.VarChar).Value = vWhsCode
                End If

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dview.Rows.Clear()
                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read()
                            dview.Rows.Add()
                            dview("ItemCode", i).Value = reader("ItemCode")
                            dview("ItemName", i).Value = reader("ItemName")
                            dview("WhsCode", i).Value = reader("Whscode")
                            dview("Branch", i).Value = reader("Owner")
                            dview("repStatus", i).Value = reader("Dstatus")
                            dview("LastPMDate", i).Value = reader("LastPMDate")
                            dview("NextPMDate", i).Value = reader("NextPMDate")
                            dview("AssignTo", i).Value = reader("AssignTo")
                            dview("DaysCount", i).Value = reader("DAYS_COUNT")

                            Dim status As String = reader("Status").ToString()
                            If reader("Status") = "OVERDUE" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.Red
                                dview.Rows(i).DefaultCellStyle.ForeColor = Color.White
                            End If
                            If reader("Status") = "NEAR DUE DATE" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                            End If
                            If reader("Status") = "ON SCHEDULE" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.White
                            End If

                            ' Panatilihing puti ang History button cell — hindi madamay sa kulay ng row
                            dview("History", i).Style.BackColor = Color.White
                            dview("History", i).Style.SelectionBackColor = Color.White
                            dview("History", i).Style.ForeColor = Color.Black

                            i += 1

                        End While
                    End If


                End Using
            End Using
        End Using
    End Sub

    Private Sub LoadBranch()

        _defaultBranch.Clear()
        _branchCode.Clear()
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()

            Dim query As String = "SELECT Code, Whsname FROM SAPSet WHERE Stat = 'O' AND SlsStat = 'O' order by WhsName"

            Using command As New SqlCommand(query, cn)

                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim rawName As String = reader("WhsName").ToString()
                        Dim code As String = reader("Code").ToString()

                        Dim display As String = If(rawName.Length >= 3, rawName.Substring(3), rawName)

                        _defaultBranch.Add(display)
                        If Not _branchCode.ContainsKey(display) Then _branchCode.Add(display, code)
                    End While
                End Using
            End Using
        End Using

        cbBranch.SetItems(_defaultBranch)
    End Sub

    ' cbClass -> galing tbl_pm_class (lokal lang ang list)
    Private Sub loadClass()

        _defaultAssClasses.Clear()


        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim classQuery As String =
                "Select ClassName From tbl_pm_class Where Active = 1 Order By ClassName"
            Using command As New SqlCommand(classQuery, cn)
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        _defaultAssClasses.Add(reader("ClassName").ToString())
                    End While
                End Using
            End Using
        End Using

        cbClass.SetItems(_defaultAssClasses)
    End Sub

    ' cbClassification -> galing tbl_pm_classification; dito rin pinupuno ang _defaultClasses
    Private Sub loadClassification()

        _defaultClasses.Clear()

        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim classQuery As String =
                "Select ClassificationName From tbl_pm_classification Where Active = 1 Order By ClassificationName"
            Using command As New SqlCommand(classQuery, cn)
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        _defaultClasses.Add(reader("ClassificationName").ToString())
                    End While
                End Using
            End Using
        End Using

        cbClassification.SetItems(_defaultClasses)
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        applyFilters()
    End Sub

    Private Sub btnRef_Click(sender As Object, e As EventArgs) Handles btnRef.Click
        applyFilters()
    End Sub

    Private Sub btnSchedule_Click(sender As Object, e As EventArgs) Handles btnSchedule.Click
        Using frm As New frmAddSchedule()
            If frm.ShowDialog() = DialogResult.OK Then
                applyFilters()
            End If
        End Using
    End Sub


    Private Sub SelectedPM()
        Dim refno As String = dview("ItemCode", dview.CurrentRow.Index).Value.ToString()
    End Sub

    Private Sub dview_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dview.CellDoubleClick
        If e.RowIndex < 0 Then
            Return
        End If

        If vAccessType <> "ADMIN" AndAlso vAccessType <> "ENGINEER" Then
            Return
        End If

        Dim code As String = dview.Rows(e.RowIndex).Cells("ItemCode").Value.ToString()
        Dim repStat As String = If(dview.Rows(e.RowIndex).Cells("repStatus").Value?.ToString(), "")

        Using frm As New frmScheduleDetails(code, repStat)
            If frm.ShowDialog() = DialogResult.OK Then
                applyFilters()
            End If
        End Using
    End Sub

    ' Pag-click ng History button sa isang row, ipakita ang PM history ng ItemCode.
    Private Sub dview_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dview.CellContentClick

        If e.RowIndex < 0 Then
            Return
        End If

        ' Tiyaking ang History button ang pinindot, hindi ibang cell
        If e.ColumnIndex <> dview.Columns("History").Index Then
            Return
        End If

        Dim code As String = dview.Rows(e.RowIndex).Cells("ItemCode").Value.ToString()

        Using frm As New frmHistory(code)
            frm.ShowDialog()
        End Using

    End Sub



    Private Sub applyFilters()
        Dim selClassification As List(Of String) = cbClassification.CheckedItems
        Dim selClass As List(Of String) = cbClass.CheckedItems
        Dim selBranch As List(Of String) = cbBranch.CheckedItems

        ' Classification: kung walang check, lahat ng tracked
        Dim classifications As List(Of String) =
            If(selClassification.Count > 0, selClassification, _defaultClasses)
        ' Class: kung walang check, lahat ng ACTIVE class (para ma-exclude ang inactive)
        Dim classes As List(Of String) =
            If(selClass.Count > 0, selClass, _defaultAssClasses)

        ' Branch: i-translate ang piniling WhsName -> WhsCode; empty = walang branch filter
        Dim branchCodes As New List(Of String)()
        For Each name As String In selBranch
            If _branchCode.ContainsKey(name) Then branchCodes.Add(_branchCode(name))
        Next

        ' Pag nag-filter/search: lahat na (NEW at non-NEW), hindi NEW-only
        LoadPM(classifications, classes, branchCodes, txtSearch.Text)
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        applyFilters()
    End Sub
End Class
