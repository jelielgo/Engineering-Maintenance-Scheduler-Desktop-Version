Imports Microsoft.Data.SqlClient

Public Class frmHistory

    ' Ang ItemCode na pinili sa dashboard.
    Private ReadOnly _itemCode As String

    Public Sub New(itemCode As String)
        InitializeComponent()
        _itemCode = itemCode
    End Sub

    Private Sub frmHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "PM History - " & _itemCode
        LoadHistory()
    End Sub


    Private Sub LoadHistory()

        dgvHistory.Columns("colActivityDate").DefaultCellStyle.Format = "MM/dd/yyyy"
        dgvHistory.Columns("colLastPMDate").DefaultCellStyle.Format = "MM/dd/yyyy"
        dgvHistory.Columns("colNextPMDate").DefaultCellStyle.Format = "MM/dd/yyyy"

        dgvHistory.Rows.Clear()

        ' --- Source 1: PM history + attachments AT amsRepair (parehong nasa cnMain) ---
        Dim mainQuery As String =
        "Select a.ActivityDate, a.OWNER, a.Status, a.LastPMDate, a.NextPMDate, a.AssignTo, a.ActivityBy, a.SchedType, a.Remarks, b.FileName, b.AttachmentID, b.UploadedDate " &
        "From tbl_pm_schedule_history a LEFT JOIN tbl_pm_attachments b ON a.LogID = b.HistoryLogID " &
        "Where a.ItemCode = @code " &
        "UNION ALL " &
        "Select CAST(r.DateRepr AS DATE), m.Owner, " &
        "CASE r.Stat WHEN 'C' THEN 'DONE' WHEN 'O' THEN 'IN PROGRESS' WHEN 'X' THEN 'CANCEL' WHEN 'RTN' THEN 'RETURN' WHEN 'P' THEN 'SUPPLIER REPAIR' END, " &
        "r.DateRepr, r.ScheduleDate, r.RepBy, " &
        "CAST(NULL AS VARCHAR(100)), " &
        "CASE m.Frequency WHEN '0' THEN 'NO SchedType' WHEN '1' THEN 'DAILY' WHEN '2' THEN 'WEEKLY' WHEN '3' THEN 'MONTHLY' WHEN '4' THEN 'QUARTERLY' WHEN '5' THEN 'SEMI ANNUAL' WHEN '6' THEN 'ANNUAL' END, " &
        "r.JobDone, CAST(NULL AS VARCHAR(255)), CAST(NULL AS INT), CAST(NULL AS DATETIME) " &
        "From amsRepair r INNER JOIN ams_master m ON r.Assetcode = m.itemcode " &
        "Where r.AssetCode = @code"

        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Using cmd As New SqlCommand(mainQuery, cn)
                cmd.Parameters.Add("@code", SqlDbType.VarChar).Value = _itemCode
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    AddHistoryRows(reader)
                End Using
            End Using
        End Using

        ' --- Source 2: SAP PM history (192.171.11.106, ibang server) ---
        Dim sapQuery As String =
        "SELECT CAST(c.DocDate AS DATE) AS ActivityDate, b.CardName AS OWNER, " &
        "CASE a.Stat WHEN '0' THEN 'OPEN' WHEN '1' THEN 'DONE' END AS Status, " &
        "a.DateComplete AS LastPMDate, a.TransDate AS NextPMDate, a.ReceiveBy AS AssignTo, " &
        "CAST(NULL AS VARCHAR(100)) AS ActivityBy, a.SchedType AS SchedType, a.Recommendation AS Remarks, " &
        "CAST(NULL AS VARCHAR(255)) AS FileName, CAST(NULL AS INT) AS AttachmentID, CAST(NULL AS DATETIME) AS UploadedDate " &
        "FROM mhsched a INNER JOIN MHOCRD b ON a.CardCode = b.CardCode " &
        "INNER JOIN MHSchedHist c ON a.DocEntry = c.DocEntry " &
        "WHERE a.ItemCode = @code"

        Try
            Using cn As New SqlConnection(If(isDebug, cnHistTest, cnHist))
                cn.Open()
                Using cmd As New SqlCommand(sapQuery, cn)
                    cmd.Parameters.Add("@code", SqlDbType.VarChar).Value = _itemCode
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        AddHistoryRows(reader)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Hindi ma-load ang SAP history (192.171.11.106): " & ex.Message, MsgBoxStyle.Exclamation)
        End Try

        ' Pagsamahin lahat at i-sort by Activity Date (pinakabago sa taas)
        If dgvHistory.Rows.Count > 0 Then
            dgvHistory.Sort(dgvHistory.Columns("colActivityDate"), System.ComponentModel.ListSortDirection.Descending)
        End If

    End Sub
    Private Sub AddHistoryRows(reader As SqlDataReader)
        While reader.Read()
            Dim i As Integer = dgvHistory.Rows.Add()
            dgvHistory("colActivityDate", i).Value = reader("ActivityDate")
            dgvHistory("colBranch", i).Value = reader("OWNER").ToString()
            dgvHistory("colStatus", i).Value = reader("Status").ToString()
            dgvHistory("colLastPMDate", i).Value = reader("LastPMDate")
            dgvHistory("colNextPMDate", i).Value = reader("NextPMDate")
            dgvHistory("colAssignTo", i).Value = reader("AssignTo").ToString()
            dgvHistory("colActivityBy", i).Value = reader("ActivityBy").ToString()
            dgvHistory("colSchedType", i).Value = reader("SchedType").ToString()
            dgvHistory("colRemarks", i).Value = reader("Remarks").ToString()
            dgvHistory("FileName", i).Value = reader("FileName").ToString()
            dgvHistory("Uploaded", i).Value = reader("UploadedDate").ToString()
            dgvHistory.Rows(i).Tag = reader("AttachmentID")
        End While
    End Sub

    Private Sub dgvHistory_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHistory.CellDoubleClick
        If e.RowIndex < 0 Then
            Return
        End If

        Dim tag As Object = dgvHistory.Rows(e.RowIndex).Tag
        If tag Is Nothing OrElse Convert.IsDBNull(tag) Then Return

        Dim attID As Integer = Convert.ToInt32(tag)

        Try
            Dim fileName As String = ""
            Dim data As Byte() = Nothing

            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()
                Using cmd As New SqlCommand("Select FileName, FileData From tbl_pm_attachments Where AttachmentID = @id", cn)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = attID
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            fileName = reader("FileName").ToString()
                            data = DirectCast(reader("FileData"), Byte())
                        End If
                    End Using
                End Using
            End Using

            If data Is Nothing Then Return
            Dim tempPath As String = IO.Path.Combine(IO.Path.GetTempPath(), fileName)
            IO.File.WriteAllBytes(tempPath, data)
            System.Diagnostics.Process.Start(New System.Diagnostics.ProcessStartInfo(tempPath) With {.UseShellExecute = True})
        Catch ex As Exception
            MsgBox("Error opening file: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub
End Class
