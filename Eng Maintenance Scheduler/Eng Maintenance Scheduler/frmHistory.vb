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

        Dim query As String =
            "Select a.ActivityDate, a.OWNER, a.Status, a.LastPMDate, a.NextPMDate, a.AssignTo, a.ActivityBy, a.SchedType, a.Remarks, b.FileName, b.AttachmentID, b.UploadedDate " &
            "From tbl_pm_schedule_history a LEFT JOIN tbl_pm_attachments b ON a.LogID = b.HistoryLogID " &
            "Where a.ItemCode = @code " &
            "Order By ActivityDate Desc"

        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Using cmd As New SqlCommand(query, cn)
                cmd.Parameters.Add("@code", SqlDbType.VarChar).Value = _itemCode
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dgvHistory.Rows.Clear()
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
                End Using
            End Using
        End Using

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
