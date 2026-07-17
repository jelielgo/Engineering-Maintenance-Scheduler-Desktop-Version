<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddUser))
        txtEmpID = New RoundedTextBox.RoundedTextBox()
        txtEmpName = New RoundedTextBox.RoundedTextBox()
        cbAccess = New RoundedComboBox()
        Label1 = New Label()
        Label2 = New Label()
        Label4 = New Label()
        btnAdd = New RoundedButton()
        btnCancel = New RoundedButton()
        SuspendLayout()
        ' 
        ' txtEmpID
        ' 
        txtEmpID.BackColor = Color.White
        txtEmpID.BorderColor = Color.DarkGray
        txtEmpID.BorderRadius = 15
        txtEmpID.BorderSize = 1
        txtEmpID.DrawShadow = True
        txtEmpID.EyeClosedIcon = Nothing
        txtEmpID.EyeOpenIcon = Nothing
        txtEmpID.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtEmpID.Font = New Font("Segoe UI", 10F)
        txtEmpID.ForeColor = Color.Black
        txtEmpID.LeftIcon = Nothing
        txtEmpID.Location = New Point(113, 35)
        txtEmpID.Name = "txtEmpID"
        txtEmpID.PasswordCharacter = ChrW(0)
        txtEmpID.PlaceholderColor = Color.Gray
        txtEmpID.PlaceholderText = "Enter EmpID..."
        txtEmpID.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtEmpID.ShowEyeButton = False
        txtEmpID.Size = New Size(250, 40)
        txtEmpID.TabIndex = 0
        ' 
        ' txtEmpName
        ' 
        txtEmpName.BackColor = Color.White
        txtEmpName.BorderColor = Color.DarkGray
        txtEmpName.BorderRadius = 15
        txtEmpName.BorderSize = 1
        txtEmpName.DrawShadow = True
        txtEmpName.EyeClosedIcon = Nothing
        txtEmpName.EyeOpenIcon = Nothing
        txtEmpName.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtEmpName.Font = New Font("Segoe UI", 10F)
        txtEmpName.ForeColor = Color.Black
        txtEmpName.LeftIcon = Nothing
        txtEmpName.Location = New Point(113, 81)
        txtEmpName.Name = "txtEmpName"
        txtEmpName.PasswordCharacter = ChrW(0)
        txtEmpName.PlaceholderColor = Color.Gray
        txtEmpName.PlaceholderText = "Enter Name..."
        txtEmpName.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtEmpName.ShowEyeButton = False
        txtEmpName.Size = New Size(250, 40)
        txtEmpName.TabIndex = 1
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
        cbAccess.Location = New Point(113, 127)
        cbAccess.Name = "cbAccess"
        cbAccess.PlaceholderColor = Color.Gray
        cbAccess.PlaceholderText = ""
        cbAccess.Size = New Size(250, 40)
        cbAccess.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(31, 47)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 15)
        Label1.TabIndex = 4
        Label1.Text = "Employee ID :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(7, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 15)
        Label2.TabIndex = 5
        Label2.Text = "Employee Name :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(28, 141)
        Label4.Name = "Label4"
        Label4.Size = New Size(79, 15)
        Label4.TabIndex = 7
        Label4.Text = "Access Level :"
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnAdd.BorderRadius = 5
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.ForeColor = Color.White
        btnAdd.HoverColor = Color.Empty
        btnAdd.HoverForeColor = Color.Empty
        btnAdd.Location = New Point(31, 186)
        btnAdd.Name = "btnAdd"
        btnAdd.PressedColor = Color.Empty
        btnAdd.PressedForeColor = Color.Empty
        btnAdd.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnAdd.Size = New Size(106, 45)
        btnAdd.TabIndex = 8
        btnAdd.Text = "Add User"
        btnAdd.UseVisualStyleBackColor = False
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
        btnCancel.Location = New Point(140, 186)
        btnCancel.Name = "btnCancel"
        btnCancel.PressedColor = Color.Empty
        btnCancel.PressedForeColor = Color.Empty
        btnCancel.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnCancel.Size = New Size(106, 45)
        btnCancel.TabIndex = 9
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' frmAddUser
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(402, 260)
        Controls.Add(btnCancel)
        Controls.Add(btnAdd)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(cbAccess)
        Controls.Add(txtEmpName)
        Controls.Add(txtEmpID)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmAddUser"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AddUser"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtEmpID As RoundedTextBox.RoundedTextBox
    Friend WithEvents txtEmpName As RoundedTextBox.RoundedTextBox
    Friend WithEvents cbAccess As RoundedComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnAdd As RoundedButton
    Friend WithEvents btnCancel As RoundedButton
End Class
