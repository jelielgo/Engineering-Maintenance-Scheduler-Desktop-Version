<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmClassMaintenance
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
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        dview = New ModernDataGridView()
        Classification = New DataGridViewTextBoxColumn()
        Active_Classification = New DataGridViewTextBoxColumn()
        Classs = New DataGridViewTextBoxColumn()
        Active_Class = New DataGridViewTextBoxColumn()
        Edit_Classification = New DataGridViewButtonColumn()
        Edit_Class = New DataGridViewButtonColumn()
        cbClass = New RoundedComboBox()
        btnAdd = New RoundedButton()
        CType(dview, ComponentModel.ISupportInitialize).BeginInit()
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
        dview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dview.Columns.AddRange(New DataGridViewColumn() {Classification, Active_Classification, Classs, Active_Class, Edit_Classification, Edit_Class})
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
        dview.Location = New Point(3, 131)
        dview.Name = "dview"
        dview.RowHeadersVisible = False
        dview.RowTemplate.Height = 36
        dview.SelectionBackColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        dview.SelectionForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        dview.Size = New Size(878, 322)
        dview.TabIndex = 0
        ' 
        ' Classification
        ' 
        Classification.HeaderText = "Classification"
        Classification.Name = "Classification"
        ' 
        ' Active_Classification
        ' 
        Active_Classification.HeaderText = "Active"
        Active_Classification.Name = "Active_Classification"
        ' 
        ' Classs
        ' 
        Classs.HeaderText = "Class"
        Classs.Name = "Classs"
        ' 
        ' Active_Class
        ' 
        Active_Class.HeaderText = "Active"
        Active_Class.Name = "Active_Class"
        ' 
        ' Edit_Classification
        ' 
        Edit_Classification.HeaderText = "Edit"
        Edit_Classification.Name = "Edit_Classification"
        Edit_Classification.Text = "Edit"
        Edit_Classification.UseColumnTextForButtonValue = True
        ' 
        ' Edit_Class
        ' 
        Edit_Class.HeaderText = "Edit"
        Edit_Class.Name = "Edit_Class"
        Edit_Class.Text = "Edit"
        Edit_Class.UseColumnTextForButtonValue = True
        ' 
        ' cbClass
        ' 
        cbClass.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbClass.BackColor = Color.White
        cbClass.BorderColor = Color.DarkGray
        cbClass.DrawMode = DrawMode.OwnerDrawFixed
        cbClass.DropDownStyle = ComboBoxStyle.DropDownList
        cbClass.FlatStyle = FlatStyle.Flat
        cbClass.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbClass.Font = New Font("Segoe UI", 10F)
        cbClass.ForeColor = Color.Black
        cbClass.FormattingEnabled = True
        cbClass.ItemHeight = 34
        cbClass.Items.AddRange(New Object() {"Class", "Classification"})
        cbClass.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbClass.Location = New Point(3, 85)
        cbClass.Name = "cbClass"
        cbClass.PlaceholderColor = Color.Gray
        cbClass.PlaceholderText = "Select..."
        cbClass.Size = New Size(193, 40)
        cbClass.TabIndex = 1
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.ForeColor = Color.White
        btnAdd.HoverColor = Color.Empty
        btnAdd.HoverForeColor = Color.Empty
        btnAdd.Location = New Point(202, 85)
        btnAdd.Name = "btnAdd"
        btnAdd.PressedColor = Color.Empty
        btnAdd.PressedForeColor = Color.Empty
        btnAdd.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnAdd.Size = New Size(102, 40)
        btnAdd.TabIndex = 2
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' frmClassMaintenance
        ' 
        Controls.Add(btnAdd)
        Controls.Add(cbClass)
        Controls.Add(dview)
        Name = "frmClassMaintenance"
        Size = New Size(884, 496)
        CType(dview, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dview As ModernDataGridView
    Friend WithEvents cbClass As RoundedComboBox
    Friend WithEvents btnAdd As RoundedButton
    Friend WithEvents Classification As DataGridViewTextBoxColumn
    Friend WithEvents Active_Classification As DataGridViewTextBoxColumn
    Friend WithEvents Classs As DataGridViewTextBoxColumn
    Friend WithEvents Active_Class As DataGridViewTextBoxColumn
    Friend WithEvents Edit_Classification As DataGridViewButtonColumn
    Friend WithEvents Edit_Class As DataGridViewButtonColumn

End Class
