<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
    Inherits PageUserControl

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        dview = New ModernDataGridView()
        txtSearch = New RoundedTextBox.RoundedTextBox()
        btnSearch = New RoundedButton()
        btnRef = New RoundedButton()
        btnSchedule = New RoundedButton()
        GroupBox1 = New GroupBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        cbBranch = New CheckedComboBox()
        cbClass = New CheckedComboBox()
        cbClassification = New CheckedComboBox()
        btnFilter = New RoundedButton()
        ItemCode = New DataGridViewTextBoxColumn()
        ItemName = New DataGridViewTextBoxColumn()
        WhsCode = New DataGridViewTextBoxColumn()
        Branch = New DataGridViewTextBoxColumn()
        repStatus = New DataGridViewTextBoxColumn()
        LastPMDate = New DataGridViewTextBoxColumn()
        NextPMDate = New DataGridViewTextBoxColumn()
        AssignTo = New DataGridViewTextBoxColumn()
        DaysCount = New DataGridViewTextBoxColumn()
        History = New DataGridViewButtonColumn()
        CType(dview, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dview
        ' 
        dview.AllowUserToAddRows = False
        dview.AlternatingRowColor = Color.FromArgb(CByte(247), CByte(248), CByte(250))
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(247), CByte(248), CByte(250))
        dview.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dview.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dview.BackgroundColor = Color.White
        dview.BorderColor = Color.FromArgb(CByte(225), CByte(226), CByte(230))
        dview.BorderStyle = BorderStyle.None
        dview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.Padding = New Padding(10, 0, 4, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dview.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dview.ColumnHeadersHeight = 42
        dview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dview.Columns.AddRange(New DataGridViewColumn() {ItemCode, ItemName, WhsCode, Branch, repStatus, LastPMDate, NextPMDate, AssignTo, DaysCount, History})
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = Color.White
        DataGridViewCellStyle5.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle5.ForeColor = Color.FromArgb(CByte(45), CByte(46), CByte(50))
        DataGridViewCellStyle5.Padding = New Padding(10, 0, 4, 0)
        DataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        DataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.False
        dview.DefaultCellStyle = DataGridViewCellStyle5
        dview.EnableHeadersVisualStyles = False
        dview.Font = New Font("Segoe UI", 9.5F)
        dview.GridColor = Color.FromArgb(CByte(235), CByte(236), CByte(239))
        dview.HeaderBackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        dview.HeaderForeColor = Color.White
        dview.Location = New Point(10, 104)
        dview.Name = "dview"
        dview.RowHeadersVisible = False
        dview.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        dview.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        dview.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        dview.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dview.Size = New Size(1278, 458)
        dview.TabIndex = 0
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtSearch.BackColor = Color.White
        txtSearch.BorderColor = Color.DarkGray
        txtSearch.BorderRadius = 15
        txtSearch.BorderSize = 1
        txtSearch.DrawShadow = True
        txtSearch.EyeClosedIcon = Nothing
        txtSearch.EyeOpenIcon = Nothing
        txtSearch.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtSearch.Font = New Font("Segoe UI", 10F)
        txtSearch.ForeColor = Color.Black
        txtSearch.LeftIcon = Nothing
        txtSearch.Location = New Point(838, 58)
        txtSearch.Name = "txtSearch"
        txtSearch.PasswordCharacter = ChrW(0)
        txtSearch.PlaceholderColor = Color.Gray
        txtSearch.PlaceholderText = "Search itemcode..."
        txtSearch.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtSearch.ShowEyeButton = False
        txtSearch.Size = New Size(250, 40)
        txtSearch.TabIndex = 1
        ' 
        ' btnSearch
        ' 
        btnSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSearch.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnSearch.FlatAppearance.BorderSize = 0
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.ForeColor = Color.White
        btnSearch.HoverColor = Color.Empty
        btnSearch.HoverForeColor = Color.Empty
        btnSearch.Location = New Point(1094, 58)
        btnSearch.Name = "btnSearch"
        btnSearch.PressedColor = Color.Empty
        btnSearch.PressedForeColor = Color.Empty
        btnSearch.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSearch.Size = New Size(94, 40)
        btnSearch.TabIndex = 2
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' btnRef
        ' 
        btnRef.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRef.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnRef.FlatAppearance.BorderSize = 0
        btnRef.FlatStyle = FlatStyle.Flat
        btnRef.ForeColor = Color.White
        btnRef.HoverColor = Color.Empty
        btnRef.HoverForeColor = Color.Empty
        btnRef.Location = New Point(1194, 58)
        btnRef.Name = "btnRef"
        btnRef.PressedColor = Color.Empty
        btnRef.PressedForeColor = Color.Empty
        btnRef.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnRef.Size = New Size(94, 40)
        btnRef.TabIndex = 3
        btnRef.Text = "Refresh"
        btnRef.UseVisualStyleBackColor = False
        ' 
        ' btnSchedule
        ' 
        btnSchedule.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnSchedule.FlatAppearance.BorderSize = 0
        btnSchedule.FlatStyle = FlatStyle.Flat
        btnSchedule.ForeColor = Color.White
        btnSchedule.HoverColor = Color.Empty
        btnSchedule.HoverForeColor = Color.Empty
        btnSchedule.Location = New Point(10, 58)
        btnSchedule.Name = "btnSchedule"
        btnSchedule.PressedColor = Color.Empty
        btnSchedule.PressedForeColor = Color.Empty
        btnSchedule.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSchedule.Size = New Size(94, 40)
        btnSchedule.TabIndex = 4
        btnSchedule.Text = "Add Schedule"
        btnSchedule.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(10, 568)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(325, 64)
        GroupBox1.TabIndex = 5
        GroupBox1.TabStop = False
        GroupBox1.Text = "Legends"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.White
        Label3.BorderStyle = BorderStyle.FixedSingle
        Label3.Location = New Point(218, 29)
        Label3.Name = "Label3"
        Label3.Size = New Size(100, 23)
        Label3.TabIndex = 2
        Label3.Text = "ON SCHEDULE"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Yellow
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.Location = New Point(112, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 23)
        Label2.TabIndex = 1
        Label2.Text = "NEAR DUE DATE"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Red
        Label1.BorderStyle = BorderStyle.FixedSingle
        Label1.ForeColor = Color.White
        Label1.Location = New Point(6, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(100, 23)
        Label1.TabIndex = 0
        Label1.Text = "OVERDUE"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' cbBranch
        ' 
        cbBranch.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbBranch.BackColor = Color.White
        cbBranch.BorderColor = Color.DarkGray
        cbBranch.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbBranch.Font = New Font("Segoe UI", 10F)
        cbBranch.ForeColor = Color.Black
        cbBranch.Location = New Point(457, 58)
        cbBranch.Name = "cbBranch"
        cbBranch.PlaceholderText = "Select Branch"
        cbBranch.Size = New Size(219, 40)
        cbBranch.TabIndex = 15
        cbBranch.Text = "CheckedComboBox1"
        ' 
        ' cbClass
        ' 
        cbClass.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbClass.BackColor = Color.White
        cbClass.BorderColor = Color.DarkGray
        cbClass.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbClass.Font = New Font("Segoe UI", 10F)
        cbClass.ForeColor = Color.Black
        cbClass.Location = New Point(366, 58)
        cbClass.Name = "cbClass"
        cbClass.PlaceholderText = "Class"
        cbClass.Size = New Size(85, 40)
        cbClass.TabIndex = 14
        cbClass.Text = "CheckedComboBox1"
        ' 
        ' cbClassification
        ' 
        cbClassification.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbClassification.BackColor = Color.White
        cbClassification.BorderColor = Color.DarkGray
        cbClassification.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbClassification.Font = New Font("Segoe UI", 10F)
        cbClassification.ForeColor = Color.Black
        cbClassification.Location = New Point(110, 58)
        cbClassification.Name = "cbClassification"
        cbClassification.PlaceholderText = "Select classification..."
        cbClassification.Size = New Size(250, 40)
        cbClassification.TabIndex = 13
        ' 
        ' btnFilter
        ' 
        btnFilter.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnFilter.FlatAppearance.BorderSize = 0
        btnFilter.FlatStyle = FlatStyle.Flat
        btnFilter.ForeColor = Color.White
        btnFilter.HoverColor = Color.Empty
        btnFilter.HoverForeColor = Color.Empty
        btnFilter.Location = New Point(682, 58)
        btnFilter.Name = "btnFilter"
        btnFilter.PressedColor = Color.Empty
        btnFilter.PressedForeColor = Color.Empty
        btnFilter.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnFilter.Size = New Size(68, 40)
        btnFilter.TabIndex = 16
        btnFilter.Text = "Filter"
        btnFilter.UseVisualStyleBackColor = False
        ' 
        ' ItemCode
        ' 
        ItemCode.HeaderText = "ItemCode"
        ItemCode.Name = "ItemCode"
        ' 
        ' ItemName
        ' 
        ItemName.HeaderText = "ItemName"
        ItemName.Name = "ItemName"
        ' 
        ' WhsCode
        ' 
        WhsCode.HeaderText = "WhsCode"
        WhsCode.Name = "WhsCode"
        ' 
        ' Branch
        ' 
        Branch.HeaderText = "Branch"
        Branch.Name = "Branch"
        ' 
        ' repStatus
        ' 
        repStatus.HeaderText = "Repair Status"
        repStatus.Name = "repStatus"
        ' 
        ' LastPMDate
        ' 
        DataGridViewCellStyle3.Format = "d"
        DataGridViewCellStyle3.NullValue = Nothing
        LastPMDate.DefaultCellStyle = DataGridViewCellStyle3
        LastPMDate.HeaderText = "LastPMDate"
        LastPMDate.Name = "LastPMDate"
        ' 
        ' NextPMDate
        ' 
        DataGridViewCellStyle4.Format = "d"
        DataGridViewCellStyle4.NullValue = Nothing
        NextPMDate.DefaultCellStyle = DataGridViewCellStyle4
        NextPMDate.HeaderText = "NextPMDate"
        NextPMDate.Name = "NextPMDate"
        ' 
        ' AssignTo
        ' 
        AssignTo.HeaderText = "AssignTo"
        AssignTo.Name = "AssignTo"
        ' 
        ' DaysCount
        ' 
        DaysCount.HeaderText = "Days Left / Overdue"
        DaysCount.Name = "DaysCount"
        ' 
        ' History
        ' 
        History.HeaderText = "History"
        History.Name = "History"
        History.Text = "History"
        History.UseColumnTextForButtonValue = True
        ' 
        ' frmDashboard
        ' 
        Controls.Add(btnFilter)
        Controls.Add(cbBranch)
        Controls.Add(cbClass)
        Controls.Add(cbClassification)
        Controls.Add(GroupBox1)
        Controls.Add(btnSchedule)
        Controls.Add(btnRef)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(dview)
        Name = "frmDashboard"
        Size = New Size(1302, 635)
        CType(dview, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents dview As ModernDataGridView
    Friend WithEvents txtSearch As RoundedTextBox.RoundedTextBox
    Friend WithEvents btnSearch As RoundedButton
    Friend WithEvents btnRef As RoundedButton
    Friend WithEvents btnSchedule As RoundedButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents cbBranch As CheckedComboBox
    Friend WithEvents cbClass As CheckedComboBox
    Friend WithEvents cbClassification As CheckedComboBox
    Friend WithEvents btnFilter As RoundedButton
    Friend WithEvents ItemCode As DataGridViewTextBoxColumn
    Friend WithEvents ItemName As DataGridViewTextBoxColumn
    Friend WithEvents WhsCode As DataGridViewTextBoxColumn
    Friend WithEvents Branch As DataGridViewTextBoxColumn
    Friend WithEvents repStatus As DataGridViewTextBoxColumn
    Friend WithEvents LastPMDate As DataGridViewTextBoxColumn
    Friend WithEvents NextPMDate As DataGridViewTextBoxColumn
    Friend WithEvents AssignTo As DataGridViewTextBoxColumn
    Friend WithEvents DaysCount As DataGridViewTextBoxColumn
    Friend WithEvents History As DataGridViewButtonColumn

End Class
