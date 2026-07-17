Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar
Imports Microsoft.Data.SqlClient

Public Class frmAddSchedule

    Private _itemSuggest As SuggestionDropdown
    Private _assignSuggest As SuggestionDropdown
    Private LogID As Integer


    ' Mga file na pinili (full paths) — ise-save kasama ng schedule pag-click ng Add.
    Private ReadOnly _files As New List(Of String)()

    ' Kung galing sa double-click sa frmAsset, ito ang ItemCode na i-pe-preset.
    Private ReadOnly _presetItemCode As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(itemCode As String)
        InitializeComponent()
        _presetItemCode = itemCode
    End Sub

    Private Sub frmAddSchedule_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        _itemSuggest = New SuggestionDropdown(Me, txtItemCode)
        _itemSuggest.FilterColumnIndex = 0   'itemcode ang pagbabasehan ng filter
        _itemSuggest.RestrictToList = True   ' pick-only: dapat galing sa listahan
        _assignSuggest = New SuggestionDropdown(Me, txtAssign)
        _assignSuggest.FilterColumnIndex = 1   'empname ang pagbabasehan ng filter
        _assignSuggest.RestrictToList = True   ' pick-only: dapat galing sa listahan

        AddHandler _assignSuggest.ItemPicked,
                        Sub(s, ev)
                            txtAssign.Text = ev.Values(1)
                        End Sub
        LoadEmployees()

        AddHandler _itemSuggest.ItemPicked,
            Sub(s, ev)
                txtItemName.Text = ev.Values(1)
                txtWhsCode.Text = ev.Values(2)
                txtClass.Text = ev.Values(3)
                txtClassification.Text = ev.Values(4)
                txtOwner.Text = ev.Values(5)
            End Sub

        LoadItemMaster()

        ' Kung may pre-set na ItemCode (galing frmAsset double-click), punuin agad ang fields.
        If _presetItemCode <> "" Then
            PresetAsset(_presetItemCode)
        End If

    End Sub

    Private Sub LoadItemMaster()

        Dim rows As New List(Of String())

        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()

            Dim query As String = "SELECT
	                                a.itemcode
                                   ,a.itemname
                                   ,a.whscode
                                   ,a.ASS_CLASS
                                   ,a.Classification
                                   ,a.Owner
                                   ,CASE
                                    WHEN d.dstatus IS NULL  THEN 'NO REPAIR'
                                    ELSE d.dstatus
                                  END AS dstatus
                                FROM AMS_Master a
                                LEFT JOIN tbl_pm_class b
	                                ON a.ASS_CLASS = b.ClassName
                                Left JOIN tbl_pm_classification c
	                                ON a.Classification = c.ClassificationName
                                LEFT JOIN (SELECT dstatus, assetcode FROM rq_repair_dtl WHERE dstatus <> 'COMPLETED' AND dstatus <> 'CANCELED') d
	                                ON d.Assetcode = a.ItemCode
                                WHERE b.Active = '1'
                                AND c.Active = '1'
                                ORDER BY itemcode"

            Using cmd As SqlCommand = New SqlCommand(query, cn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        rows.Add({reader("itemcode").ToString(),
                                  reader("itemname").ToString(),
                                  reader("whscode").ToString(),
                                  reader("ASS_CLASS").ToString(),
                                  reader("Classification").ToString(),
                                 reader("Owner").ToString()})
                    End While
                End Using
            End Using
        End Using

        _itemSuggest.SetItems(rows)

    End Sub

    ' Punuin ang fields base sa ItemCode (galing AMS_Master) — para sa double-click sa frmAsset.
    Private Sub PresetAsset(itemCode As String)
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim query As String =
                "Select Top 1 itemcode, itemname, whscode, ASS_CLASS, Classification, Owner " &
                "From AMS_Master Where itemcode = @code"
            Using cmd As New SqlCommand(query, cn)
                cmd.Parameters.Add("@code", SqlDbType.VarChar).Value = itemCode
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        txtItemCode.Text = reader("itemcode").ToString()
                        txtItemName.Text = reader("itemname").ToString()
                        txtWhsCode.Text = reader("whscode").ToString()
                        txtClass.Text = reader("ASS_CLASS").ToString()
                        txtClassification.Text = reader("Classification").ToString()
                        txtOwner.Text = reader("Owner").ToString()
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub LoadEmployees()
        Dim rows As New List(Of String())
        Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
            cn.Open()
            Dim query As String = "Select empid, empname From EngMSUser where status = 'Active' Order By empname"
            Using cmd As SqlCommand = New SqlCommand(query, cn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        rows.Add({reader("empid").ToString(),
                                  reader("empname").ToString()})
                    End While
                End Using
            End Using
        End Using
        _assignSuggest.SetItems(rows)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtItemCode.Text = "" Or txtItemName.Text = "" Or txtWhsCode.Text = "" Or txtAssign.Text = "" Or cbSched.Text = "" Then
            MsgBox("Kindly Fill All Fields", MsgBoxStyle.Information)
            Exit Sub
        End If
        Try
            Using cn As New SqlConnection(If(isDebug, cnTest, cnMain))
                cn.Open()

                ' Isa lang ang schedule kada ItemCode (primary key) — tingnan muna
                Using checkCmd As New SqlCommand(
                    "Select Count(*) From tbl_pm_schedule Where ItemCode = @ItemCode", cn)

                    checkCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = txtItemCode.Text

                    If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                        MsgBox("ItemCode has already Scheduled",
                               MsgBoxStyle.Exclamation)
                        Return
                    End If
                End Using

                ' Bawal mag-schedule kapag may aktibong repair ang asset
                ' (kapareho ng pamantayan sa Dashboard: hindi COMPLETED/CANCELED = ongoing)
                Using repairCmd As New SqlCommand(
                    "Select Top 1 dStatus From rq_repair_dtl " &
                    "Where assetCode = @ItemCode And dStatus <> 'COMPLETED' And dStatus <> 'CANCELED'", cn)

                    repairCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = txtItemCode.Text

                    Dim repairStat As Object = repairCmd.ExecuteScalar()
                    If repairStat IsNot Nothing Then
                        MsgBox("This asset has an ongoing repair (" & repairStat.ToString() & "). " &
                               "Cannot add a PM schedule.", MsgBoxStyle.Exclamation)
                        Return
                    End If
                End Using

                Dim trans As SqlTransaction = cn.BeginTransaction()

                Try
                    Dim insertQuery As String = "Insert Into tbl_pm_schedule (ItemCode, ItemName, WhsCode, CreatedBy, CreatedDate, NextPMDate, SchedType, AssignTo, CLASS, Classification, Owner) Values (@ItemCode, @ItemName, @WhsCode, @CreatedBy, @CreatedDate, @NextPMDate, @SchedType, @AssignTo, @CLASS, @Classification, @Owner)"

                    Using command As New SqlCommand(insertQuery, cn, trans)
                        command.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = txtItemCode.Text
                        command.Parameters.Add("@ItemName", SqlDbType.VarChar).Value = txtItemName.Text
                        command.Parameters.Add("@WhsCode", SqlDbType.VarChar).Value = txtWhsCode.Text
                        command.Parameters.Add("@CreatedBy", SqlDbType.VarChar).Value = vEmpName
                        command.Parameters.Add("@CreatedDate", SqlDbType.Date).Value = Date.Today
                        command.Parameters.Add("@NextPMDate", SqlDbType.Date).Value = dpDate.Value.Date
                        command.Parameters.Add("@SchedType", SqlDbType.VarChar).Value = cbSched.Text
                        command.Parameters.Add("@AssignTo", SqlDbType.VarChar).Value = txtAssign.Text
                        command.Parameters.Add("@CLASS", SqlDbType.VarChar).Value = txtClass.Text
                        command.Parameters.Add("@Classification", SqlDbType.VarChar).Value = txtClassification.Text
                        command.Parameters.Add("@Owner", SqlDbType.VarChar).Value = txtOwner.Text
                        command.ExecuteNonQuery()
                    End Using

                    Dim insertHistQuery As String = "Insert Into tbl_pm_schedule_history (ItemCode, ItemName, NextPMDate, AssignTo, ActivityDate, ActivityBy, Status, OWNER, SchedType) Values (@ItemCode, @ItemName, @NextPMDate, @AssignTo, @ActivityDate, @ActivityBy, @Status, @OWNER, @SchedType); Select Cast(Scope_Identity() As Int)"

                    Using cmd As New SqlCommand(insertHistQuery, cn, trans)
                        cmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = txtItemCode.Text
                        cmd.Parameters.Add("@ItemName", SqlDbType.VarChar).Value = txtItemName.Text
                        cmd.Parameters.Add("@NextPMDate", SqlDbType.Date).Value = dpDate.Value.Date
                        cmd.Parameters.Add("@AssignTo", SqlDbType.VarChar).Value = txtAssign.Text

                        cmd.Parameters.Add("@ActivityDate", SqlDbType.Date).Value = Date.Today
                        cmd.Parameters.Add("@ActivityBy", SqlDbType.VarChar).Value = vEmpName
                        cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = "Add"
                        cmd.Parameters.Add("@OWNER", SqlDbType.VarChar).Value = txtOwner.Text
                        cmd.Parameters.Add("@SchedType", SqlDbType.VarChar).Value = cbSched.Text
                        LogID = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    ' I-save ang mga naka-attach na file (kung meron) — naka-link sa asset (ItemCode)
                    For Each filePath As String In _files
                        Dim data As Byte() = IO.File.ReadAllBytes(filePath)
                        Using attCmd As New SqlCommand(
                            "Insert Into tbl_pm_attachments (ItemCode, FileName, FileData, UploadedBy, HistoryLogID) " &
                            "Values (@ItemCode, @FileName, @FileData, @UploadedBy, @HistoryLogID)", cn, trans)
                            attCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = txtItemCode.Text
                            attCmd.Parameters.Add("@FileName", SqlDbType.NVarChar).Value = IO.Path.GetFileName(filePath)
                            attCmd.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = data
                            attCmd.Parameters.Add("@UploadedBy", SqlDbType.VarChar).Value = vEmpName
                            attCmd.Parameters.Add("@HistoryLogID", SqlDbType.Int).Value = LogID
                            attCmd.ExecuteNonQuery()
                        End Using
                    Next

                    trans.Commit()
                    MsgBox("Schedule Added!", MsgBoxStyle.Information)
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                Catch ex As Exception
                    trans.Rollback()
                    Throw
                End Try
            End Using
        Catch ex As Exception
            MsgBox("Error adding schedule: " & ex.Message, MsgBoxStyle.Critical)
        End Try


    End Sub



    ' Pumili ng isa o higit pang file na i-a-attach sa schedule.
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Using ofd As New OpenFileDialog()
            ofd.Multiselect = True
            ofd.Title = "Pumili ng files na i-a-attach"
            If ofd.ShowDialog() = DialogResult.OK Then
                For Each f As String In ofd.FileNames
                    If Not _files.Contains(f) Then _files.Add(f)
                Next
                RefreshFileList()
            End If
        End Using
    End Sub

    ' Double-click sa isang file = alisin sa listahan (bago pa ma-save).
    Private Sub lstFiles_DoubleClick(sender As Object, e As EventArgs) Handles lstFiles.DoubleClick
        If lstFiles.SelectedIndex >= 0 Then
            _files.RemoveAt(lstFiles.SelectedIndex)
            RefreshFileList()
        End If
    End Sub

    Private Sub RefreshFileList()
        lstFiles.Items.Clear()
        For Each f As String In _files
            lstFiles.Items.Add(IO.Path.GetFileName(f))
        Next
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
