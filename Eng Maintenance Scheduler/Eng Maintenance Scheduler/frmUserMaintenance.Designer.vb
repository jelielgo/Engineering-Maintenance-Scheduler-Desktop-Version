<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUserMaintenance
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
        txtSearch = New RoundedTextBox.RoundedTextBox()
        btnSearch = New RoundedButton()
        dview = New ModernDataGridView()
        EmpID = New DataGridViewTextBoxColumn()
        EmpName = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        access = New DataGridViewTextBoxColumn()
        colEdit = New DataGridViewButtonColumn()
        colDelete = New DataGridViewButtonColumn()
        btnAddUser = New RoundedButton()
        CType(dview, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtSearch
        ' 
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
        txtSearch.Location = New Point(22, 43)
        txtSearch.Name = "txtSearch"
        txtSearch.PasswordCharacter = ChrW(0)
        txtSearch.PlaceholderColor = Color.Gray
        txtSearch.PlaceholderText = "Search..."
        txtSearch.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtSearch.ShowEyeButton = False
        txtSearch.Size = New Size(250, 40)
        txtSearch.TabIndex = 1
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnSearch.FlatAppearance.BorderSize = 0
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.ForeColor = Color.White
        btnSearch.HoverColor = Color.Empty
        btnSearch.HoverForeColor = Color.Empty
        btnSearch.Location = New Point(278, 43)
        btnSearch.Name = "btnSearch"
        btnSearch.PressedColor = Color.Empty
        btnSearch.PressedForeColor = Color.Empty
        btnSearch.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSearch.Size = New Size(120, 40)
        btnSearch.TabIndex = 2
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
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
        dview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dview.Columns.AddRange(New DataGridViewColumn() {EmpID, EmpName, Status, access, colEdit, colDelete})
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
        dview.Location = New Point(22, 89)
        dview.Name = "dview"
        dview.RowHeadersVisible = False
        dview.RowTemplate.Height = 36
        dview.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        dview.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        dview.Size = New Size(758, 340)
        dview.TabIndex = 3
        ' 
        ' EmpID
        ' 
        EmpID.HeaderText = "Employee ID"
        EmpID.Name = "EmpID"
        ' 
        ' EmpName
        ' 
        EmpName.HeaderText = "Employee Name"
        EmpName.Name = "EmpName"
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.Name = "Status"
        ' 
        ' access
        ' 
        access.HeaderText = "Account Access"
        access.Name = "access"
        '
        ' colEdit
        '
        colEdit.HeaderText = "Edit"
        colEdit.Name = "colEdit"
        colEdit.Text = "Edit"
        colEdit.UseColumnTextForButtonValue = True
        '
        ' colDelete
        '
        colDelete.HeaderText = "Delete"
        colDelete.Name = "colDelete"
        colDelete.Text = "Delete"
        colDelete.UseColumnTextForButtonValue = True
        '
        ' btnAddUser
        '
        btnAddUser.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnAddUser.FlatAppearance.BorderSize = 0
        btnAddUser.FlatStyle = FlatStyle.Flat
        btnAddUser.ForeColor = Color.White
        btnAddUser.HoverColor = Color.Empty
        btnAddUser.HoverForeColor = Color.Empty
        btnAddUser.Location = New Point(404, 43)
        btnAddUser.Name = "btnAddUser"
        btnAddUser.PressedColor = Color.Empty
        btnAddUser.PressedForeColor = Color.Empty
        btnAddUser.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnAddUser.Size = New Size(120, 40)
        btnAddUser.TabIndex = 4
        btnAddUser.Text = "Add User"
        btnAddUser.UseVisualStyleBackColor = False
        ' 
        ' frmUserMaintenance
        ' 
        Controls.Add(btnAddUser)
        Controls.Add(dview)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Name = "frmUserMaintenance"
        CType(dview, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents txtSearch As RoundedTextBox.RoundedTextBox
    Friend WithEvents btnSearch As RoundedButton
    Friend WithEvents dview As ModernDataGridView
    Friend WithEvents EmpID As DataGridViewTextBoxColumn
    Friend WithEvents EmpName As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents access As DataGridViewTextBoxColumn
    Friend WithEvents colEdit As DataGridViewButtonColumn
    Friend WithEvents colDelete As DataGridViewButtonColumn
    Friend WithEvents btnAddUser As RoundedButton
End Class
