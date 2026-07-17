<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEditClass_Classification
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEditClass_Classification))
        lblEdit = New Label()
        lblName = New Label()
        txtClass = New RoundedTextBox.RoundedTextBox()
        lblStatus = New Label()
        cbStatus = New RoundedComboBox()
        btnSave = New RoundedButton()
        btnCancel = New RoundedButton()
        SuspendLayout()
        ' 
        ' lblEdit
        ' 
        lblEdit.AutoSize = True
        lblEdit.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblEdit.Location = New Point(28, 20)
        lblEdit.Name = "lblEdit"
        lblEdit.Size = New Size(35, 20)
        lblEdit.TabIndex = 0
        lblEdit.Text = "Edit"
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(28, 60)
        lblName.Name = "lblName"
        lblName.Size = New Size(39, 15)
        lblName.TabIndex = 1
        lblName.Text = "Name"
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
        txtClass.Font = New Font("Segoe UI", 10.0F)
        txtClass.ForeColor = Color.Black
        txtClass.LeftIcon = Nothing
        txtClass.Location = New Point(28, 82)
        txtClass.Name = "txtClass"
        txtClass.PasswordCharacter = ChrW(0)
        txtClass.PlaceholderColor = Color.Gray
        txtClass.PlaceholderText = "Enter name..."
        txtClass.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtClass.ShowEyeButton = False
        txtClass.Size = New Size(300, 40)
        txtClass.TabIndex = 2
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(28, 135)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(39, 15)
        lblStatus.TabIndex = 3
        lblStatus.Text = "Status"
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
        cbStatus.Font = New Font("Segoe UI", 10.0F)
        cbStatus.ForeColor = Color.Black
        cbStatus.FormattingEnabled = True
        cbStatus.ItemHeight = 34
        cbStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        cbStatus.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbStatus.Location = New Point(28, 157)
        cbStatus.Name = "cbStatus"
        cbStatus.PlaceholderColor = Color.Gray
        cbStatus.PlaceholderText = ""
        cbStatus.Size = New Size(300, 40)
        cbStatus.TabIndex = 4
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
        btnSave.Location = New Point(28, 220)
        btnSave.Name = "btnSave"
        btnSave.PressedColor = Color.Empty
        btnSave.PressedForeColor = Color.Empty
        btnSave.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSave.Size = New Size(140, 43)
        btnSave.TabIndex = 5
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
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
        btnCancel.Location = New Point(188, 220)
        btnCancel.Name = "btnCancel"
        btnCancel.PressedColor = Color.Empty
        btnCancel.PressedForeColor = Color.Empty
        btnCancel.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnCancel.Size = New Size(140, 43)
        btnCancel.TabIndex = 6
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' frmEditClass_Classification
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(356, 290)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(cbStatus)
        Controls.Add(lblStatus)
        Controls.Add(txtClass)
        Controls.Add(lblName)
        Controls.Add(lblEdit)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmEditClass_Classification"
        StartPosition = FormStartPosition.CenterParent
        Text = "Edit"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblEdit As Label
    Friend WithEvents lblName As Label
    Friend WithEvents txtClass As RoundedTextBox.RoundedTextBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cbStatus As RoundedComboBox
    Friend WithEvents btnSave As RoundedButton
    Friend WithEvents btnCancel As RoundedButton
End Class
