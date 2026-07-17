<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddClass_Classification
    Inherits System.Windows.Forms.Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddClass_Classification))
        btnCancel = New RoundedButton()
        btnSave = New RoundedButton()
        cbStatus = New RoundedComboBox()
        lblStatus = New Label()
        txtClass = New RoundedTextBox.RoundedTextBox()
        lblName = New Label()
        lblEdit = New Label()
        SuspendLayout()
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(176), CByte(228), CByte(204))
        btnCancel.BorderRadius = 5
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.ForeColor = Color.Black
        btnCancel.HoverColor = Color.Empty
        btnCancel.HoverForeColor = Color.Empty
        btnCancel.Location = New Point(196, 217)
        btnCancel.Name = "btnCancel"
        btnCancel.PressedColor = Color.Empty
        btnCancel.PressedForeColor = Color.Empty
        btnCancel.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnCancel.Size = New Size(140, 43)
        btnCancel.TabIndex = 13
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnSave.BorderRadius = 5
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.ForeColor = Color.White
        btnSave.HoverColor = Color.Empty
        btnSave.HoverForeColor = Color.Empty
        btnSave.Location = New Point(36, 217)
        btnSave.Name = "btnSave"
        btnSave.PressedColor = Color.Empty
        btnSave.PressedForeColor = Color.Empty
        btnSave.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSave.Size = New Size(140, 43)
        btnSave.TabIndex = 12
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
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
        cbStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        cbStatus.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbStatus.Location = New Point(36, 154)
        cbStatus.Name = "cbStatus"
        cbStatus.PlaceholderColor = Color.Gray
        cbStatus.PlaceholderText = ""
        cbStatus.Size = New Size(300, 40)
        cbStatus.TabIndex = 11
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(36, 132)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(39, 15)
        lblStatus.TabIndex = 10
        lblStatus.Text = "Status"
        ' 
        ' txtClass
        ' 
        txtClass.BackColor = Color.White
        txtClass.BorderColor = Color.DarkGray
        txtClass.BorderRadius = 15
        txtClass.BorderSize = 1
        txtClass.DrawShadow = True
        txtClass.EyeClosedIcon = Nothing
        txtClass.EyeOpenIcon = Nothing
        txtClass.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtClass.Font = New Font("Segoe UI", 10F)
        txtClass.ForeColor = Color.Black
        txtClass.LeftIcon = Nothing
        txtClass.Location = New Point(36, 79)
        txtClass.Name = "txtClass"
        txtClass.PasswordCharacter = ChrW(0)
        txtClass.PlaceholderColor = Color.Gray
        txtClass.PlaceholderText = "Enter name..."
        txtClass.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtClass.ShowEyeButton = False
        txtClass.Size = New Size(300, 40)
        txtClass.TabIndex = 9
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(36, 57)
        lblName.Name = "lblName"
        lblName.Size = New Size(39, 15)
        lblName.TabIndex = 8
        lblName.Text = "Name"
        ' 
        ' lblEdit
        ' 
        lblEdit.AutoSize = True
        lblEdit.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        lblEdit.Location = New Point(36, 17)
        lblEdit.Name = "lblEdit"
        lblEdit.Size = New Size(37, 20)
        lblEdit.TabIndex = 7
        lblEdit.Text = "Add"
        ' 
        ' frmAddClass_Classification
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(373, 308)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(cbStatus)
        Controls.Add(lblStatus)
        Controls.Add(txtClass)
        Controls.Add(lblName)
        Controls.Add(lblEdit)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmAddClass_Classification"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AddClass_Classification"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnCancel As RoundedButton
    Friend WithEvents btnSave As RoundedButton
    Friend WithEvents cbStatus As RoundedComboBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents txtClass As RoundedTextBox.RoundedTextBox
    Friend WithEvents lblName As Label
    Friend WithEvents lblEdit As Label
End Class
