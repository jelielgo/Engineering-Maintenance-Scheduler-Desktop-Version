<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAsset
    Inherits PageUserControl

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        btnFilter = New RoundedButton()
        dview = New ModernDataGridView()
        cbClassification = New CheckedComboBox()
        cbClass = New CheckedComboBox()
        cbStatus = New RoundedComboBox()
        txtSearch = New RoundedTextBox.RoundedTextBox()
        GroupBox1 = New GroupBox()
        Label2 = New Label()
        Label3 = New Label()
        Label1 = New Label()
        btnSearch = New RoundedButton()
        cbBranch = New CheckedComboBox()
        Itemcode = New DataGridViewTextBoxColumn()
        Itemname = New DataGridViewTextBoxColumn()
        Owner = New DataGridViewTextBoxColumn()
        Branch = New DataGridViewTextBoxColumn()
        SecName = New DataGridViewTextBoxColumn()
        SupID = New DataGridViewTextBoxColumn()
        SupName = New DataGridViewTextBoxColumn()
        Classification = New DataGridViewTextBoxColumn()
        Ass_Class = New DataGridViewTextBoxColumn()
        repStatus = New DataGridViewTextBoxColumn()
        PMStatus = New DataGridViewTextBoxColumn()
        CType(dview, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnFilter
        ' 
        btnFilter.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnFilter.FlatAppearance.BorderSize = 0
        btnFilter.FlatStyle = FlatStyle.Flat
        btnFilter.ForeColor = Color.White
        btnFilter.HoverColor = Color.Empty
        btnFilter.HoverForeColor = Color.Empty
        btnFilter.Location = New Point(665, 59)
        btnFilter.Name = "btnFilter"
        btnFilter.PressedColor = Color.Empty
        btnFilter.PressedForeColor = Color.Empty
        btnFilter.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnFilter.Size = New Size(68, 40)
        btnFilter.TabIndex = 1
        btnFilter.Text = "Filter"
        btnFilter.UseVisualStyleBackColor = False
        ' 
        ' dview
        ' 
        dview.AllowUserToAddRows = False
        dview.AllowUserToResizeRows = False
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
        dview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dview.Columns.AddRange(New DataGridViewColumn() {Itemcode, Itemname, Owner, Branch, SecName, SupID, SupName, Classification, Ass_Class, repStatus, PMStatus})
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(45), CByte(46), CByte(50))
        DataGridViewCellStyle3.Padding = New Padding(10, 0, 4, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dview.DefaultCellStyle = DataGridViewCellStyle3
        dview.EnableHeadersVisualStyles = False
        dview.Font = New Font("Segoe UI", 9.5F)
        dview.GridColor = Color.FromArgb(CByte(235), CByte(236), CByte(239))
        dview.HeaderBackColor = Color.FromArgb(CByte(40), CByte(90), CByte(72))
        dview.HeaderForeColor = Color.White
        dview.Location = New Point(3, 116)
        dview.Name = "dview"
        dview.RowHeadersVisible = False
        dview.RowTemplate.Height = 36
        dview.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        dview.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        dview.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dview.Size = New Size(1114, 292)
        dview.TabIndex = 4
        ' 
        ' cbClassification
        ' 
        cbClassification.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbClassification.BackColor = Color.White
        cbClassification.BorderColor = Color.DarkGray
        cbClassification.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbClassification.Font = New Font("Segoe UI", 10F)
        cbClassification.ForeColor = Color.Black
        cbClassification.Location = New Point(3, 59)
        cbClassification.Name = "cbClassification"
        cbClassification.PlaceholderText = "Select classification..."
        cbClassification.Size = New Size(250, 40)
        cbClassification.TabIndex = 6
        ' 
        ' cbClass
        ' 
        cbClass.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbClass.BackColor = Color.White
        cbClass.BorderColor = Color.DarkGray
        cbClass.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbClass.Font = New Font("Segoe UI", 10F)
        cbClass.ForeColor = Color.Black
        cbClass.Location = New Point(257, 59)
        cbClass.Name = "cbClass"
        cbClass.PlaceholderText = "Class"
        cbClass.Size = New Size(85, 40)
        cbClass.TabIndex = 7
        cbClass.Text = "CheckedComboBox1"
        ' 
        ' cbStatus
        ' 
        cbStatus.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbStatus.BackColor = Color.White
        cbStatus.BorderColor = Color.DarkGray
        cbStatus.DrawMode = DrawMode.OwnerDrawFixed
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbStatus.FlatStyle = FlatStyle.Flat
        cbStatus.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbStatus.Font = New Font("Segoe UI", 10F)
        cbStatus.ForeColor = Color.Black
        cbStatus.FormattingEnabled = True
        cbStatus.ItemHeight = 34
        cbStatus.Items.AddRange(New Object() {"All", "Not PM", "Scheduled"})
        cbStatus.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbStatus.Location = New Point(573, 59)
        cbStatus.Name = "cbStatus"
        cbStatus.PlaceholderColor = Color.Gray
        cbStatus.PlaceholderText = "Select..."
        cbStatus.Size = New Size(86, 40)
        cbStatus.TabIndex = 9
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
        txtSearch.Location = New Point(843, 59)
        txtSearch.Name = "txtSearch"
        txtSearch.PasswordCharacter = ChrW(0)
        txtSearch.PlaceholderColor = Color.Gray
        txtSearch.PlaceholderText = "Search itemcode / name..."
        txtSearch.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtSearch.ShowEyeButton = False
        txtSearch.Size = New Size(200, 40)
        txtSearch.TabIndex = 10
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(3, 414)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(324, 64)
        GroupBox1.TabIndex = 8
        GroupBox1.TabStop = False
        GroupBox1.Text = "Legends"
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Red
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.ForeColor = Color.White
        Label2.Location = New Point(112, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 23)
        Label2.TabIndex = 3
        Label2.Text = "NOT PM"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.White
        Label3.BorderStyle = BorderStyle.FixedSingle
        Label3.Location = New Point(218, 29)
        Label3.Name = "Label3"
        Label3.Size = New Size(100, 23)
        Label3.TabIndex = 2
        Label3.Text = "SCHEDULED"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Green
        Label1.BorderStyle = BorderStyle.FixedSingle
        Label1.ForeColor = Color.White
        Label1.Location = New Point(6, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(100, 23)
        Label1.TabIndex = 0
        Label1.Text = "NEW ASSET"
        Label1.TextAlign = ContentAlignment.MiddleCenter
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
        btnSearch.Location = New Point(1049, 59)
        btnSearch.Name = "btnSearch"
        btnSearch.PressedColor = Color.Empty
        btnSearch.PressedForeColor = Color.Empty
        btnSearch.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSearch.Size = New Size(68, 40)
        btnSearch.TabIndex = 11
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' cbBranch
        ' 
        cbBranch.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbBranch.BackColor = Color.White
        cbBranch.BorderColor = Color.DarkGray
        cbBranch.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbBranch.Font = New Font("Segoe UI", 10F)
        cbBranch.ForeColor = Color.Black
        cbBranch.Location = New Point(348, 59)
        cbBranch.Name = "cbBranch"
        cbBranch.PlaceholderText = "Select Branch"
        cbBranch.Size = New Size(219, 40)
        cbBranch.TabIndex = 12
        cbBranch.Text = "CheckedComboBox1"
        ' 
        ' Itemcode
        ' 
        Itemcode.HeaderText = "Itemcode"
        Itemcode.Name = "Itemcode"
        ' 
        ' Itemname
        ' 
        Itemname.HeaderText = "Itemname"
        Itemname.Name = "Itemname"
        ' 
        ' Owner
        ' 
        Owner.HeaderText = "Owner"
        Owner.Name = "Owner"
        ' 
        ' Branch
        ' 
        Branch.HeaderText = "Branch"
        Branch.Name = "Branch"
        ' 
        ' SecName
        ' 
        SecName.HeaderText = "Section Name"
        SecName.Name = "SecName"
        ' 
        ' SupID
        ' 
        SupID.HeaderText = "SupplierID"
        SupID.Name = "SupID"
        ' 
        ' SupName
        ' 
        SupName.HeaderText = "Supplier Name"
        SupName.Name = "SupName"
        ' 
        ' Classification
        ' 
        Classification.HeaderText = "Classification"
        Classification.Name = "Classification"
        ' 
        ' Ass_Class
        ' 
        Ass_Class.HeaderText = "Class"
        Ass_Class.Name = "Ass_Class"
        ' 
        ' repStatus
        ' 
        repStatus.HeaderText = "Repair Status"
        repStatus.Name = "repStatus"
        ' 
        ' PMStatus
        ' 
        PMStatus.HeaderText = "PM Status"
        PMStatus.Name = "PMStatus"
        ' 
        ' frmAsset
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cbBranch)
        Controls.Add(btnSearch)
        Controls.Add(GroupBox1)
        Controls.Add(txtSearch)
        Controls.Add(cbStatus)
        Controls.Add(cbClass)
        Controls.Add(cbClassification)
        Controls.Add(dview)
        Controls.Add(btnFilter)
        Name = "frmAsset"
        Size = New Size(1129, 478)
        CType(dview, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents btnFilter As RoundedButton
    Friend WithEvents cbClassification As CheckedComboBox
    Friend WithEvents dview As ModernDataGridView
    Friend WithEvents cbClass As CheckedComboBox
    Friend WithEvents cbStatus As RoundedComboBox
    Friend WithEvents txtSearch As RoundedTextBox.RoundedTextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As RoundedButton
    Friend WithEvents Label2 As Label
    Friend WithEvents cbBranch As CheckedComboBox
    Friend WithEvents Itemcode As DataGridViewTextBoxColumn
    Friend WithEvents Itemname As DataGridViewTextBoxColumn
    Friend WithEvents Owner As DataGridViewTextBoxColumn
    Friend WithEvents Branch As DataGridViewTextBoxColumn
    Friend WithEvents SecName As DataGridViewTextBoxColumn
    Friend WithEvents SupID As DataGridViewTextBoxColumn
    Friend WithEvents SupName As DataGridViewTextBoxColumn
    Friend WithEvents Classification As DataGridViewTextBoxColumn
    Friend WithEvents Ass_Class As DataGridViewTextBoxColumn
    Friend WithEvents repStatus As DataGridViewTextBoxColumn
    Friend WithEvents PMStatus As DataGridViewTextBoxColumn


End Class
