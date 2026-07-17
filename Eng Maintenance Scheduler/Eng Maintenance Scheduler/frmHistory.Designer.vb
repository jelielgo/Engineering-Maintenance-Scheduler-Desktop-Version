<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHistory
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmHistory))
        dgvHistory = New ModernDataGridView()
        colActivityDate = New DataGridViewTextBoxColumn()
        colBranch = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colLastPMDate = New DataGridViewTextBoxColumn()
        colNextPMDate = New DataGridViewTextBoxColumn()
        colAssignTo = New DataGridViewTextBoxColumn()
        colActivityBy = New DataGridViewTextBoxColumn()
        colSchedType = New DataGridViewTextBoxColumn()
        colRemarks = New DataGridViewTextBoxColumn()
        FileName = New DataGridViewTextBoxColumn()
        Uploaded = New DataGridViewTextBoxColumn()
        CType(dgvHistory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvHistory
        ' 
        dgvHistory.AllowUserToAddRows = False
        dgvHistory.AllowUserToDeleteRows = False
        dgvHistory.AlternatingRowColor = Color.FromArgb(CByte(247), CByte(248), CByte(250))
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(247), CByte(248), CByte(250))
        dgvHistory.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvHistory.BackgroundColor = Color.White
        dgvHistory.BorderColor = Color.FromArgb(CByte(225), CByte(226), CByte(230))
        dgvHistory.BorderStyle = BorderStyle.None
        dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.Padding = New Padding(10, 0, 4, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvHistory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvHistory.ColumnHeadersHeight = 42
        dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvHistory.Columns.AddRange(New DataGridViewColumn() {colActivityDate, colBranch, colStatus, colLastPMDate, colNextPMDate, colAssignTo, colActivityBy, colSchedType, colRemarks, FileName, Uploaded})
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(45), CByte(46), CByte(50))
        DataGridViewCellStyle3.Padding = New Padding(10, 0, 4, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvHistory.DefaultCellStyle = DataGridViewCellStyle3
        dgvHistory.Dock = DockStyle.Fill
        dgvHistory.EnableHeadersVisualStyles = False
        dgvHistory.Font = New Font("Segoe UI", 9.5F)
        dgvHistory.GridColor = Color.FromArgb(CByte(235), CByte(236), CByte(239))
        dgvHistory.HeaderBackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        dgvHistory.HeaderForeColor = Color.White
        dgvHistory.Location = New Point(12, 12)
        dgvHistory.Name = "dgvHistory"
        dgvHistory.ReadOnly = True
        dgvHistory.RowHeadersVisible = False
        dgvHistory.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        dgvHistory.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        dgvHistory.Size = New Size(816, 396)
        dgvHistory.TabIndex = 0
        ' 
        ' colActivityDate
        ' 
        colActivityDate.HeaderText = "Activity Date"
        colActivityDate.Name = "colActivityDate"
        colActivityDate.ReadOnly = True
        ' 
        ' colBranch
        ' 
        colBranch.HeaderText = "Branch"
        colBranch.Name = "colBranch"
        colBranch.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' colLastPMDate
        ' 
        colLastPMDate.HeaderText = "Last PM Date"
        colLastPMDate.Name = "colLastPMDate"
        colLastPMDate.ReadOnly = True
        ' 
        ' colNextPMDate
        ' 
        colNextPMDate.HeaderText = "Next PM Date"
        colNextPMDate.Name = "colNextPMDate"
        colNextPMDate.ReadOnly = True
        ' 
        ' colAssignTo
        ' 
        colAssignTo.HeaderText = "Assign To"
        colAssignTo.Name = "colAssignTo"
        colAssignTo.ReadOnly = True
        ' 
        ' colActivityBy
        ' 
        colActivityBy.HeaderText = "Activity By"
        colActivityBy.Name = "colActivityBy"
        colActivityBy.ReadOnly = True
        ' 
        ' colSchedType
        ' 
        colSchedType.HeaderText = "SchedType"
        colSchedType.Name = "colSchedType"
        colSchedType.ReadOnly = True
        ' 
        ' colRemarks
        ' 
        colRemarks.HeaderText = "Remarks"
        colRemarks.Name = "colRemarks"
        colRemarks.ReadOnly = True
        ' 
        ' FileName
        ' 
        FileName.HeaderText = "FileName"
        FileName.Name = "FileName"
        FileName.ReadOnly = True
        ' 
        ' Uploaded
        ' 
        Uploaded.HeaderText = "Date Uploaded"
        Uploaded.Name = "Uploaded"
        Uploaded.ReadOnly = True
        ' 
        ' frmHistory
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(840, 420)
        Controls.Add(dgvHistory)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frmHistory"
        Padding = New Padding(12)
        StartPosition = FormStartPosition.CenterScreen
        Text = "PM History"
        CType(dgvHistory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvHistory As ModernDataGridView
    Friend WithEvents colActivityDate As DataGridViewTextBoxColumn
    Friend WithEvents colBranch As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colLastPMDate As DataGridViewTextBoxColumn
    Friend WithEvents colNextPMDate As DataGridViewTextBoxColumn
    Friend WithEvents colAssignTo As DataGridViewTextBoxColumn
    Friend WithEvents colActivityBy As DataGridViewTextBoxColumn
    Friend WithEvents colSchedType As DataGridViewTextBoxColumn
    Friend WithEvents colRemarks As DataGridViewTextBoxColumn
    Friend WithEvents FileName As DataGridViewTextBoxColumn
    Friend WithEvents Uploaded As DataGridViewTextBoxColumn
End Class
