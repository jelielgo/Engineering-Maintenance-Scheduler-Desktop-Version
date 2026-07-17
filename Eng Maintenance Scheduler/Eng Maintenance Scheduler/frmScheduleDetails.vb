Imports Microsoft.Data.SqlClient

Public Class frmScheduleDetails

    ' Ang ItemCode na pinili sa dashboard. Ipinapasa sa constructor pag-bukas.
    Private ReadOnly _itemCode As String
    Private ReadOnly _repStatus As String

    ' True habang nilo-load ang data, para hindi muna mag-compute habang
    ' nagse-set tayo ng values sa mga field.
    Private _loading As Boolean = False

    ' Existing attachments na naka-save na sa DB (Id + filename), ayon sa display order.
    Private ReadOnly _existing As New List(Of (Id As Integer, Name As String))()

    ' Bagong piniling files (full paths) — pending muna; ise-save lang pag-click ng Done PM.
    Private ReadOnly _pendingFiles As New List(Of String)()

    Private LogID As Integer
    Public Sub New(itemCode As String, Optional repStatus As String = "")
        InitializeComponent()
        _itemCode = itemCode
        _repStatus = repStatus
    End Sub

    Private Sub frmScheduleDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDetails()
        LoadAttachments()
    End Sub

    ' Kunin ang detalye ng schedule mula database at ipakita sa mga field.
    Private Sub LoadDetails()

        _loading = True

        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()

            Dim query As String =
                "Select ItemCode, ItemName, WhsCode, NextPMDate, AssignTo, SchedType, Owner " &
                "From tbl_pm_schedule Where ItemCode = @itemcode"

            Using cmd As New SqlCommand(query, cn)
                cmd.Parameters.Add("@itemcode", SqlDbType.VarChar).Value = _itemCode

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        txtItemCodeDet.Text = reader("ItemCode").ToString()
                        txtItemNameDet.Text = reader("ItemName").ToString()
                        txtWhsCodeDet.Text = reader("WhsCode").ToString()
                        txtAssignDet.Text = reader("AssignTo").ToString()
                        txtOwner.Text = reader("Owner").ToString()
                        cbSchedDet.SelectedIndex = cbSchedDet.FindStringExact(reader("SchedType").ToString().Trim())
                        dpDateDet.Value = Convert.ToDateTime(reader("NextPMDate"))
                    End If
                End Using
            End Using

        End Using
        If vAccessType = "ADMIN" Then
            cbSchedDet.ReadOnly = False
        Else
            cbSchedDet.ReadOnly = True
        End If
        _loading = False
        ComputeNextDate()

    End Sub

    ' Pag binago ang PM date O ang sched type, i-update ang next PM date.
    Private Sub Recompute(sender As Object, e As EventArgs) _
        Handles dpDateDet.ValueChanged, cbSchedDet.SelectedIndexChanged

        If Not _loading Then
            ComputeNextDate()
        End If

    End Sub

    ' dpNextDate = dpDateDet + interval, base sa napiling SchedType.
    Private Sub ComputeNextDate()

        Dim baseDate As Date = dpDateDet.Value.Date

        Select Case cbSchedDet.Text.Trim()
            Case "Weekly" : dpNextDate.Value = baseDate.AddDays(7)
            Case "Monthly" : dpNextDate.Value = baseDate.AddMonths(1)
            Case "Quarterly" : dpNextDate.Value = baseDate.AddMonths(3)
            Case "Semi-Annual" : dpNextDate.Value = baseDate.AddMonths(6)
            Case "Annual" : dpNextDate.Value = baseDate.AddYears(1)
        End Select

    End Sub

    Private Sub btnDone_Click(sender As Object, e As EventArgs) Handles btnDone.Click
        If _repStatus <> "NO REPAIR" Then
            MsgBox("Cannot mark as Done. This PM has a repair report.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        If MsgBox("Mark this PM as Done?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = MsgBoxResult.No Then
            Return
        End If
        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()

                Dim trans As SqlTransaction = cn.BeginTransaction()
                Try

                    Dim query As String = "Update tbl_pm_schedule
                                   Set LastPMDate = @LastPMDate, 
                                   NextPMDate = @NextPMDate "
                    Dim schedUpdate As Boolean = vAccessType = "ADMIN"
                    If schedUpdate Then
                        query &= ", SchedType = @SchedType "
                    End If
                    query &= "Where ItemCode = @ItemCode"
                    Using command As New SqlCommand(query, cn, trans)
                        command.Parameters.Add("@LastPMDate", SqlDbType.Date).Value = dpDateDet.Value.Date
                        command.Parameters.Add("@NextPMDate", SqlDbType.Date).Value = dpNextDate.Value.Date
                        command.Parameters.Add("@Itemcode", SqlDbType.VarChar).Value = _itemCode
                        If schedUpdate Then
                            command.Parameters.Add("@SchedType", SqlDbType.VarChar).Value = cbSchedDet.Text.Trim()
                            MsgBox("Schedule type updated to: " & cbSchedDet.Text.Trim(), MsgBoxStyle.Information)
                        End If
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()

                        If rowsAffected = 0 Then
                            Throw New Exception("No record updated. ItemCode may not exist.")
                        End If
                    End Using

                    Dim insertQuery As String = "insert INTO tbl_pm_schedule_history (ItemCode, ItemName, LastPMDate, NextPMDate, Remarks, AssignTo, LastPMBy, ActivityDate, ActivityBy, Status, OWNER, SchedType) VALUES (@ItemCode, @ItemName, @LastPMDate, @NextPMDate, @Remarks, @AssignTo, @LastPMBy, @ActivityDate, @ActivityBy, @Status, @OWNER, @SchedType); Select Cast(Scope_Identity() As Int)"

                    Using cmd As New SqlCommand(insertQuery, cn, trans)
                        cmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = txtItemCodeDet.Text
                        cmd.Parameters.Add("@ItemName", SqlDbType.VarChar).Value = txtItemNameDet.Text
                        cmd.Parameters.Add("@LastPMDate", SqlDbType.Date).Value = dpDateDet.Value.Date
                        cmd.Parameters.Add("@NextPMDate", SqlDbType.Date).Value = dpNextDate.Value.Date
                        cmd.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = txtRemarks.Text
                        cmd.Parameters.Add("@AssignTo", SqlDbType.VarChar).Value = txtAssignDet.Text
                        cmd.Parameters.Add("@LastPMBy", SqlDbType.VarChar).Value = vEmpName
                        cmd.Parameters.Add("@ActivityDate", SqlDbType.Date).Value = Date.Today
                        cmd.Parameters.Add("@ActivityBy", SqlDbType.VarChar).Value = vEmpName
                        cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = "Done"
                        cmd.Parameters.Add("@OWNER", SqlDbType.VarChar).Value = txtOwner.Text
                        cmd.Parameters.Add("@SchedType", SqlDbType.VarChar).Value = cbSchedDet.Text.Trim()
                        LogID = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    ' I-save ang bagong attachments (kung meron) — naka-link sa asset (ItemCode)
                    For Each filePath As String In _pendingFiles
                        Dim data As Byte() = IO.File.ReadAllBytes(filePath)
                        Using attCmd As New SqlCommand(
                            "Insert Into tbl_pm_attachments (ItemCode, FileName, FileData, UploadedBy, HistoryLogID) " &
                            "Values (@ItemCode, @FileName, @FileData, @UploadedBy, @HistoryLogID)", cn, trans)
                            attCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = _itemCode
                            attCmd.Parameters.Add("@FileName", SqlDbType.NVarChar).Value = IO.Path.GetFileName(filePath)
                            attCmd.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = data
                            attCmd.Parameters.Add("@UploadedBy", SqlDbType.VarChar).Value = vEmpName
                            attCmd.Parameters.Add("@HistoryLogID", SqlDbType.Int).Value = LogID
                            attCmd.ExecuteNonQuery()
                        End Using
                    Next

                    trans.Commit()
                    MsgBox("PM mark as Done!", MsgBoxStyle.Information)
                    Me.DialogResult = DialogResult.OK
                    Me.Close()

                Catch ex As Exception
                    trans.Rollback()
                    Throw
                End Try
            End Using
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub

    ' Kunin ang existing (naka-save na) attachments para sa ItemCode na ito.
    Private Sub LoadAttachments()
        _existing.Clear()
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Using cmd As New SqlCommand(
                "Select AttachmentID, FileName From tbl_pm_attachments Where ItemCode = @ItemCode Order By UploadedDate", cn)
                cmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = _itemCode
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        _existing.Add((Convert.ToInt32(reader("AttachmentID")), reader("FileName").ToString()))
                    End While
                End Using
            End Using
        End Using
        RefreshFileList()
    End Sub

    ' Ipakita ang listahan: existing muna, tapos ang bagong pending files (may "(bago)" marker).
    Private Sub RefreshFileList()
        lstFilesDet.Items.Clear()
        For Each a In _existing
            lstFilesDet.Items.Add(a.Name)
        Next
        For Each f As String In _pendingFiles
            lstFilesDet.Items.Add(IO.Path.GetFileName(f) & "   (bago)")
        Next
    End Sub

    ' Pumili ng files — pending muna; hindi pa nase-save hangga't di na-click ang Done PM.
    Private Sub btnUploadDet_Click(sender As Object, e As EventArgs) Handles btnUploadDet.Click
        Using ofd As New OpenFileDialog()
            ofd.Multiselect = True
            ofd.Title = "Pumili ng files na i-a-attach"
            If ofd.ShowDialog() = DialogResult.OK Then
                For Each f As String In ofd.FileNames
                    If Not _pendingFiles.Contains(f) Then _pendingFiles.Add(f)
                Next
                RefreshFileList()
            End If
        End Using
    End Sub

    ' Double-click: kung existing (naka-save na) -> buksan mula DB; kung bagong pending -> alisin.
    Private Sub lstFilesDet_DoubleClick(sender As Object, e As EventArgs) Handles lstFilesDet.DoubleClick
        Dim idx As Integer = lstFilesDet.SelectedIndex
        If idx < 0 Then Return

        If idx < _existing.Count Then
            OpenExistingAttachment(_existing(idx).Id)
        Else
            _pendingFiles.RemoveAt(idx - _existing.Count)
            RefreshFileList()
        End If
    End Sub

    ' Buksan ang naka-save nang attachment — ida-download muna sa temp folder.
    Private Sub OpenExistingAttachment(attId As Integer)
        Try
            Dim fileName As String = ""
            Dim data As Byte() = Nothing
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()
                Using cmd As New SqlCommand(
                    "Select FileName, FileData From tbl_pm_attachments Where AttachmentID = @id", cn)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = attId
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            fileName = reader("FileName").ToString()
                            data = CType(reader("FileData"), Byte())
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
