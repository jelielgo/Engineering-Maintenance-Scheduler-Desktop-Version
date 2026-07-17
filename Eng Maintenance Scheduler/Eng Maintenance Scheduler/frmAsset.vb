Imports Microsoft.Data.SqlClient

Public Class frmAsset
    Inherits PageUserControl

    ' Lahat ng tracked classifications (galing tbl_pm_classification). Default kapag walang filter.
    Private ReadOnly _defaultClasses As New List(Of String)
    Private ReadOnly _defaultAssClasses As New List(Of String)
    Private ReadOnly _defaultBranch As New List(Of String)
    Private ReadOnly _branchCode As New Dictionary(Of String, String)()   ' WhsName -> WhsCode

    Public Overrides Sub ReloadPage()
        loadClass()
        loadClassification()
        LoadBranch()
        cbStatus.SelectedIndex = 0   ' "All"

        ' Default: NEW branch + secname lang (mabilis), active classification at class lang
        AssetLoad(_defaultClasses, _defaultAssClasses, New List(Of String)(), "All", "", True)
    End Sub

    ' classifications -> a.Classification (default = lahat ng tracked)
    ' classes         -> a.ASS_CLASS    (optional: filter lang kung may naka-check)
    ' statusFilter    -> "All" / "Not PM" / "Scheduled"
    ' searchText      -> hinahanap sa ItemCode o ItemName (optional)
    ' newOnly = True  -> NEW branch+secname lang (default sa pagbukas)
    ' newOnly = False -> lahat (NEW at non-NEW), pero NEW pa rin ang nauuna sa order
    Private Sub AssetLoad(classifications As List(Of String),
                          classes As List(Of String),
                          branches As List(Of String),
                          statusFilter As String,
                          searchText As String,
                          newOnly As Boolean)

        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()

            ' Placeholders para sa Classification: @cls0, @cls1, ...
            Dim clsPlace As New List(Of String)
            For i As Integer = 0 To classifications.Count - 1
                clsPlace.Add("@cls" & i)
            Next
            Dim clsClause As String = String.Join(", ", clsPlace)

            ' Scope: NEW lang (default) o lahat (kapag nag-filter/search)
            Dim branchClause As String =
                If(newOnly,
                   "Branch = 'NEW' AND SecName = 'NEW'",
                   "((Branch = 'NEW' AND SecName = 'NEW') OR (Branch <> 'NEW' AND SecName <> 'NEW'))")

            Dim query As String =
                "SELECT a.ItemCode, a.ItemName, a.Owner, a.Branch, a.SecName,
                        a.SUPID, a.SUPName, a.Classification, a.Frequency, a.ASS_CLASS,
                        b.LatestPostDate,
                        Case WHEN c.dstatus Is NULL THEN 'NO REPAIR'
                        Else c.dstatus
                        End as dstatus,
                        CASE WHEN EXISTS (SELECT 1 FROM tbl_pm_schedule p WHERE p.ItemCode = a.ItemCode)
                             THEN 'Scheduled' ELSE 'Not PM' END AS PMStatus
                 FROM AMS_Master a
                 INNER JOIN (SELECT Assetcode, MAX(PostDate) AS LatestPostDate
                             FROM Ams_RqOign WITH (NOLOCK)
                             WHERE Stat NOT IN ('X')
                             GROUP BY Assetcode) b
                     ON a.ItemCode = b.AssetCode
                Left Join(SELECT dStatus, assetCode From rq_repair_dtl Where dStatus <> 'COMPLETED' and dStatus <> 'CANCELED') c
	             ON a.Itemcode = c.assetCode
                 WHERE " & branchClause & "
                 AND a.Classification IN (" & clsClause & ")"

            ' Optional: ASS_CLASS filter (cbClass)
            Dim ascPlace As New List(Of String)
            If classes IsNot Nothing AndAlso classes.Count > 0 Then
                For i As Integer = 0 To classes.Count - 1
                    ascPlace.Add("@asc" & i)
                Next
                query &= " AND a.ASS_CLASS IN (" & String.Join(", ", ascPlace) & ")"
            End If

            ' Optional: Branch filter (cbBranch) — filter sa WhsCode, kapag may pinili lang
            Dim brPlace As New List(Of String)
            If branches IsNot Nothing AndAlso branches.Count > 0 Then
                For i As Integer = 0 To branches.Count - 1
                    brPlace.Add("@branch" & i)
                Next
                query &= " AND a.WhsCode IN (" & String.Join(", ", brPlace) & ")"
            End If

            ' Optional: PM status filter
            If statusFilter = "Scheduled" Then
                query &= " AND EXISTS (SELECT 1 FROM tbl_pm_schedule ps WHERE ps.ItemCode = a.ItemCode)"
            ElseIf statusFilter = "Not PM" Then
                query &= " AND NOT EXISTS (SELECT 1 FROM tbl_pm_schedule ps WHERE ps.ItemCode = a.ItemCode)"
            End If

            ' Optional: search sa ItemCode o ItemName
            Dim hasSearch As Boolean = Not String.IsNullOrWhiteSpace(searchText)
            If hasSearch Then
                query &= " AND (a.ItemCode LIKE @search OR a.ItemName LIKE @search)"
            End If

            ' Access-based scope: USER/LABORATORY -> sariling WhsCode lang; ADMIN/ENGINEERING -> lahat
            Dim whsScoped As Boolean = (vAccessType = "USER" Or vAccessType = "LABORATORY")
            If whsScoped Then
                query &= " AND a.WhsCode = @WhsCode"
                cbBranch.Enabled = False
                cbBranch.PlaceholderText = If(vWhsName.Length >= 3, vWhsName.Substring(3), vWhsName)
            End If

            ' NEW muna, tapos Not PM muna, tapos ItemCode
            query &=
                " ORDER BY CASE WHEN Branch = 'NEW' AND SecName = 'NEW' THEN 0 ELSE 1 END,
                           CASE WHEN EXISTS (SELECT 1 FROM tbl_pm_schedule p2 WHERE p2.ItemCode = a.ItemCode)
                                THEN 1 ELSE 0 END,
                           a.ItemCode"

            Using cmd As New SqlCommand(query, cn)

                For i As Integer = 0 To classifications.Count - 1
                    cmd.Parameters.Add("@cls" & i, SqlDbType.VarChar).Value = classifications(i)
                Next

                For i As Integer = 0 To ascPlace.Count - 1
                    cmd.Parameters.Add("@asc" & i, SqlDbType.VarChar).Value = classes(i)
                Next

                For i As Integer = 0 To brPlace.Count - 1
                    cmd.Parameters.Add("@branch" & i, SqlDbType.VarChar).Value = branches(i)
                Next

                If hasSearch Then
                    cmd.Parameters.Add("@search", SqlDbType.VarChar).Value = "%" & searchText.Trim() & "%"
                End If

                If whsScoped Then
                    cmd.Parameters.Add("@WhsCode", SqlDbType.VarChar).Value = vWhsCode
                End If

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dview.Rows.Clear()
                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read()
                            dview.Rows.Add()
                            dview("Itemcode", i).Value = reader("Itemcode")
                            dview("Itemname", i).Value = reader("Itemname")
                            dview("Owner", i).Value = reader("Owner")
                            dview("Branch", i).Value = reader("Branch")
                            dview("SecName", i).Value = reader("SecName")
                            dview("SupID", i).Value = reader("SupID")
                            dview("SupName", i).Value = reader("SupName")
                            dview("Classification", i).Value = reader("Classification")
                            dview("Ass_Class", i).Value = reader("Ass_Class")
                            dview("repStatus", i).Value = reader("DStatus")
                            dview("PMStatus", i).Value = reader("PMStatus")

                            Dim pmStatus As String = reader("PMStatus").ToString()
                            Dim assetBranch As String = reader("Branch").ToString()
                            Dim assetSecName As String = reader("SecName").ToString()

                            If assetBranch = "NEW" And assetSecName = "NEW" And pmStatus = "Not PM" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.Green
                                dview.Rows(i).DefaultCellStyle.ForeColor = Color.White
                            End If
                            If assetBranch = "NEW" And assetSecName = "NEW" And pmStatus = "Scheduled" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.White
                                dview.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                            End If

                            If assetBranch <> "NEW" And assetSecName <> "NEW" And pmStatus = "Not PM" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.Red
                                dview.Rows(i).DefaultCellStyle.ForeColor = Color.White
                            End If
                            If assetBranch <> "NEW" And assetSecName <> "NEW" And pmStatus = "Scheduled" Then
                                dview.Rows(i).DefaultCellStyle.BackColor = Color.White
                                dview.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                            End If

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

            Dim query As String = "SELECT Code, Whsname FROM SAPSet WHERE Stat = 'O' AND SlsStat = 'O' Order By WhsName"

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
        ApplyFilter()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ApplyFilter()
    End Sub

    ' Enter sa search box = mag-filter agad
    Private Sub txtSearch_InputKeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.InputKeyDown
        If e.KeyCode = Keys.Enter Then
            ApplyFilter()
        End If
    End Sub

    ' Double-click sa asset na "Not PM" = buksan ang frmAddSchedule (naka-preset ang asset).
    Private Sub dview_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dview.CellDoubleClick
        If e.RowIndex < 0 Then Return   ' iwas sa header

        Dim repairStatus As String = dview("repStatus", e.RowIndex).Value?.ToString()

        If repairStatus <> "NO REPAIR" Then
            MessageBox.Show("Asset is currently under repair. Cannot add PM schedule.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If vAccessType <> "ADMIN" And vAccessType <> "ENGINEERING" Then Return   ' walang access

        Dim statusCell As Object = dview("PMStatus", e.RowIndex).Value
        Dim pmStatus As String = If(statusCell Is Nothing, "", statusCell.ToString())
        If pmStatus <> "Not PM" Then Return   ' naka-PM na — walang idadagdag

        Dim codeCell As Object = dview("Itemcode", e.RowIndex).Value
        Dim itemCode As String = If(codeCell Is Nothing, "", codeCell.ToString())
        If itemCode = "" Then Return

        Using frm As New frmAddSchedule(itemCode)
            If frm.ShowDialog() = DialogResult.OK Then
                ReloadPage()   ' i-refresh para ma-update ang PM status
            End If
        End Using
    End Sub

    Private Sub ApplyFilter()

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
        AssetLoad(classifications, classes, branchCodes, cbStatus.Text, txtSearch.Text, False)

    End Sub


End Class
