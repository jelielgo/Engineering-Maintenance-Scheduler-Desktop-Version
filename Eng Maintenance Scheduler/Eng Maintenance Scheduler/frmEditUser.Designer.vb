<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEditUser
    Inherits System.Windows.Forms.Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEditUser))
        lblUser = New Label()
        lblAccess = New Label()
        cbAccess = New RoundedComboBox()
        lblStatus = New Label()
        cbStatus = New RoundedComboBox()
        btnSave = New RoundedButton()
        btnCancel = New RoundedButton()
        SuspendLayout()
        ' 
        ' lblUser
        ' 
        lblUser.AutoSize = True
        lblUser.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        lblUser.Location = New Point(28, 25)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(40, 20)
        lblUser.TabIndex = 0
        lblUser.Text = "User"
        ' 
        ' lblAccess
        ' 
        lblAccess.AutoSize = True
        lblAccess.Location = New Point(28, 70)
        lblAccess.Name = "lblAccess"
        lblAccess.Size = New Size(91, 15)
        lblAccess.TabIndex = 1
        lblAccess.Text = "Account Access"
        ' 
        ' cbAccess
        ' 
        cbAccess.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbAccess.BackColor = Color.White
        cbAccess.BorderColor = Color.DarkGray
        cbAccess.DrawMode = DrawMode.OwnerDrawFixed
        cbAccess.DropDownStyle = ComboBoxStyle.DropDownList
        cbAccess.FlatStyle = FlatStyle.Flat
        cbAccess.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbAccess.Font = New Font("Segoe UI", 10F)
        cbAccess.ForeColor = Color.Black
        cbAccess.FormattingEnabled = True
        cbAccess.ItemHeight = 34
        cbAccess.Items.AddRange(New Object() {"ADMIN", "ENGINEER", "LABORATORY", "USER"})
        cbAccess.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbAccess.Location = New Point(28, 92)
        cbAccess.Name = "cbAccess"
        cbAccess.PlaceholderColor = Color.Gray
        cbAccess.PlaceholderText = ""
        cbAccess.Size = New Size(300, 40)
        cbAccess.TabIndex = 2
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(28, 145)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(39, 15)
        lblStatus.TabIndex = 5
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
        cbStatus.Font = New Font("Segoe UI", 10F)
        cbStatus.ForeColor = Color.Black
        cbStatus.FormattingEnabled = True
        cbStatus.ItemHeight = 34
        cbStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        cbStatus.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbStatus.Location = New Point(28, 167)
        cbStatus.Name = "cbStatus"
        cbStatus.PlaceholderColor = Color.Gray
        cbStatus.PlaceholderText = ""
        cbStatus.Size = New Size(300, 40)
        cbStatus.TabIndex = 3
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
        btnSave.Location = New Point(28, 235)
        btnSave.Name = "btnSave"
        btnSave.PressedColor = Color.Empty
        btnSave.PressedForeColor = Color.Empty
        btnSave.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnSave.Size = New Size(140, 43)
        btnSave.TabIndex = 3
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
        btnCancel.Location = New Point(188, 235)
        btnCancel.Name = "btnCancel"
        btnCancel.PressedColor = Color.Empty
        btnCancel.PressedForeColor = Color.Empty
        btnCancel.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnCancel.Size = New Size(140, 43)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' frmEditUser
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(356, 305)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(cbStatus)
        Controls.Add(lblStatus)
        Controls.Add(cbAccess)
        Controls.Add(lblAccess)
        Controls.Add(lblUser)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmEditUser"
        StartPosition = FormStartPosition.CenterParent
        Text = "Edit User Access"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblUser As Label
    Friend WithEvents lblAccess As Label
    Friend WithEvents cbAccess As RoundedComboBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cbStatus As RoundedComboBox
    Friend WithEvents btnSave As RoundedButton
    Friend WithEvents btnCancel As RoundedButton
End Class
