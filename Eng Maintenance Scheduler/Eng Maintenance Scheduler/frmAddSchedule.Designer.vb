<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddSchedule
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddSchedule))
        dpDate = New RoundedDatePicker()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Schedule = New Label()
        SchedType = New Label()
        Label4 = New Label()
        txtItemCode = New RoundedTextBox.RoundedTextBox()
        txtItemName = New RoundedTextBox.RoundedTextBox()
        txtWhsCode = New RoundedTextBox.RoundedTextBox()
        cbSched = New RoundedComboBox()
        txtAssign = New RoundedTextBox.RoundedTextBox()
        btnAdd = New RoundedButton()
        btnCancel = New RoundedButton()
        Label5 = New Label()
        txtClass = New RoundedTextBox.RoundedTextBox()
        Label6 = New Label()
        txtClassification = New RoundedTextBox.RoundedTextBox()
        lblFiles = New Label()
        btnUpload = New RoundedButton()
        lstFiles = New ListBox()
        txtOwner = New RoundedTextBox.RoundedTextBox()
        Label7 = New Label()
        SuspendLayout()
        ' 
        ' dpDate
        ' 
        dpDate.BorderColor = Color.DarkGray
        dpDate.DrawShadow = False
        dpDate.FillColor = Color.White
        dpDate.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        dpDate.Font = New Font("Segoe UI", 10F)
        dpDate.Format = DateTimePickerFormat.Short
        dpDate.IconColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        dpDate.Location = New Point(123, 270)
        dpDate.MinimumSize = New Size(0, 40)
        dpDate.Name = "dpDate"
        dpDate.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        dpDate.Size = New Size(250, 40)
        dpDate.TabIndex = 4
        dpDate.TextColor = Color.Black
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(45, 48)
        Label1.Name = "Label1"
        Label1.Size = New Size(59, 15)
        Label1.TabIndex = 2
        Label1.Text = "ItemCode"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(45, 94)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 3
        Label2.Text = "ItemName"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(45, 144)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 15)
        Label3.TabIndex = 4
        Label3.Text = "WhsCode"
        ' 
        ' Schedule
        ' 
        Schedule.AutoSize = True
        Schedule.Location = New Point(41, 286)
        Schedule.Name = "Schedule"
        Schedule.Size = New Size(55, 15)
        Schedule.TabIndex = 5
        Schedule.Text = "Schedule"
        ' 
        ' SchedType
        ' 
        SchedType.AutoSize = True
        SchedType.Location = New Point(41, 330)
        SchedType.Name = "SchedType"
        SchedType.Size = New Size(63, 15)
        SchedType.TabIndex = 6
        SchedType.Text = "SchedType"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(45, 238)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 15)
        Label4.TabIndex = 7
        Label4.Text = "Assign"
        ' 
        ' txtItemCode
        ' 
        txtItemCode.BackColor = Color.White
        txtItemCode.BorderColor = Color.DarkGray
        txtItemCode.BorderRadius = 15
        txtItemCode.BorderSize = 1
        txtItemCode.DrawShadow = True
        txtItemCode.EyeClosedIcon = Nothing
        txtItemCode.EyeOpenIcon = Nothing
        txtItemCode.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtItemCode.Font = New Font("Segoe UI", 10F)
        txtItemCode.ForeColor = Color.Black
        txtItemCode.LeftIcon = Nothing
        txtItemCode.Location = New Point(123, 35)
        txtItemCode.Name = "txtItemCode"
        txtItemCode.PasswordCharacter = ChrW(0)
        txtItemCode.PlaceholderColor = Color.Gray
        txtItemCode.PlaceholderText = "Enter itemcode..."
        txtItemCode.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtItemCode.ShowEyeButton = False
        txtItemCode.Size = New Size(632, 40)
        txtItemCode.TabIndex = 0
        ' 
        ' txtItemName
        ' 
        txtItemName.BackColor = Color.White
        txtItemName.BorderColor = Color.DarkGray
        txtItemName.BorderRadius = 15
        txtItemName.BorderSize = 1
        txtItemName.DrawShadow = True
        txtItemName.EyeClosedIcon = Nothing
        txtItemName.EyeOpenIcon = Nothing
        txtItemName.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtItemName.Font = New Font("Segoe UI", 10F)
        txtItemName.ForeColor = Color.Black
        txtItemName.LeftIcon = Nothing
        txtItemName.Location = New Point(123, 81)
        txtItemName.Name = "txtItemName"
        txtItemName.PasswordCharacter = ChrW(0)
        txtItemName.PlaceholderColor = Color.Gray
        txtItemName.PlaceholderText = "Enter itemname.."
        txtItemName.ReadOnly = True
        txtItemName.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtItemName.ShowEyeButton = False
        txtItemName.Size = New Size(632, 40)
        txtItemName.TabIndex = 1
        ' 
        ' txtWhsCode
        ' 
        txtWhsCode.BackColor = Color.White
        txtWhsCode.BorderColor = Color.DarkGray
        txtWhsCode.BorderRadius = 15
        txtWhsCode.BorderSize = 1
        txtWhsCode.DrawShadow = True
        txtWhsCode.EyeClosedIcon = Nothing
        txtWhsCode.EyeOpenIcon = Nothing
        txtWhsCode.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtWhsCode.Font = New Font("Segoe UI", 10F)
        txtWhsCode.ForeColor = Color.Black
        txtWhsCode.LeftIcon = Nothing
        txtWhsCode.Location = New Point(123, 127)
        txtWhsCode.Name = "txtWhsCode"
        txtWhsCode.PasswordCharacter = ChrW(0)
        txtWhsCode.PlaceholderColor = Color.Gray
        txtWhsCode.PlaceholderText = "WhsCode"
        txtWhsCode.ReadOnly = True
        txtWhsCode.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtWhsCode.ShowEyeButton = False
        txtWhsCode.Size = New Size(130, 40)
        txtWhsCode.TabIndex = 2
        ' 
        ' cbSched
        ' 
        cbSched.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbSched.BackColor = Color.White
        cbSched.BorderColor = Color.DarkGray
        cbSched.DisplayMember = "Weekly"
        cbSched.DrawMode = DrawMode.OwnerDrawFixed
        cbSched.DropDownStyle = ComboBoxStyle.DropDownList
        cbSched.FlatStyle = FlatStyle.Flat
        cbSched.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbSched.Font = New Font("Segoe UI", 10F)
        cbSched.ForeColor = Color.Black
        cbSched.FormattingEnabled = True
        cbSched.ItemHeight = 34
        cbSched.Items.AddRange(New Object() {"Weekly", "Monthly", "Quarterly", "Semi Annual", "Annual"})
        cbSched.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbSched.Location = New Point(123, 316)
        cbSched.Name = "cbSched"
        cbSched.PlaceholderColor = Color.Gray
        cbSched.PlaceholderText = "Choose Schedule"
        cbSched.Size = New Size(250, 40)
        cbSched.TabIndex = 5
        cbSched.ValueMember = "Weekly"
        ' 
        ' txtAssign
        ' 
        txtAssign.BackColor = Color.White
        txtAssign.BorderColor = Color.DarkGray
        txtAssign.BorderRadius = 15
        txtAssign.BorderSize = 1
        txtAssign.DrawShadow = True
        txtAssign.EyeClosedIcon = Nothing
        txtAssign.EyeOpenIcon = Nothing
        txtAssign.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtAssign.Font = New Font("Segoe UI", 10F)
        txtAssign.ForeColor = Color.Black
        txtAssign.LeftIcon = Nothing
        txtAssign.Location = New Point(123, 224)
        txtAssign.Name = "txtAssign"
        txtAssign.PasswordCharacter = ChrW(0)
        txtAssign.PlaceholderColor = Color.Gray
        txtAssign.PlaceholderText = "Enter name..."
        txtAssign.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtAssign.ShowEyeButton = False
        txtAssign.Size = New Size(250, 40)
        txtAssign.TabIndex = 3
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
        btnAdd.Location = New Point(41, 379)
        btnAdd.Name = "btnAdd"
        btnAdd.PressedColor = Color.Empty
        btnAdd.PressedForeColor = Color.Empty
        btnAdd.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnAdd.Size = New Size(105, 43)
        btnAdd.TabIndex = 13
        btnAdd.Text = "Add"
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
        btnCancel.Location = New Point(152, 379)
        btnCancel.Name = "btnCancel"
        btnCancel.PressedColor = Color.Empty
        btnCancel.PressedForeColor = Color.Empty
        btnCancel.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnCancel.Size = New Size(101, 43)
        btnCancel.TabIndex = 14
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(273, 144)
        Label5.Name = "Label5"
        Label5.Size = New Size(34, 15)
        Label5.TabIndex = 15
        Label5.Text = "Class"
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
        txtClass.Location = New Point(313, 127)
        txtClass.Name = "txtClass"
        txtClass.PasswordCharacter = ChrW(0)
        txtClass.PlaceholderColor = Color.Gray
        txtClass.PlaceholderText = "Class"
        txtClass.ReadOnly = True
        txtClass.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtClass.ShowEyeButton = False
        txtClass.Size = New Size(130, 40)
        txtClass.TabIndex = 16
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(449, 144)
        Label6.Name = "Label6"
        Label6.Size = New Size(77, 15)
        Label6.TabIndex = 17
        Label6.Text = "Classification"
        ' 
        ' txtClassification
        ' 
        txtClassification.BackColor = Color.White
        txtClassification.BorderColor = Color.DarkGray
        txtClassification.BorderRadius = 15
        txtClassification.BorderSize = 1
        txtClassification.DrawShadow = True
        txtClassification.EyeClosedIcon = Nothing
        txtClassification.EyeOpenIcon = Nothing
        txtClassification.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtClassification.Font = New Font("Segoe UI", 10F)
        txtClassification.ForeColor = Color.Black
        txtClassification.LeftIcon = Nothing
        txtClassification.Location = New Point(532, 127)
        txtClassification.Name = "txtClassification"
        txtClassification.PasswordCharacter = ChrW(0)
        txtClassification.PlaceholderColor = Color.Gray
        txtClassification.PlaceholderText = "Classification"
        txtClassification.ReadOnly = True
        txtClassification.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtClassification.ShowEyeButton = False
        txtClassification.Size = New Size(223, 40)
        txtClassification.TabIndex = 18
        ' 
        ' lblFiles
        ' 
        lblFiles.AutoSize = True
        lblFiles.Location = New Point(450, 180)
        lblFiles.Name = "lblFiles"
        lblFiles.Size = New Size(75, 15)
        lblFiles.TabIndex = 19
        lblFiles.Text = "Attachments"
        ' 
        ' btnUpload
        ' 
        btnUpload.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnUpload.BorderRadius = 5
        btnUpload.FlatAppearance.BorderSize = 0
        btnUpload.FlatStyle = FlatStyle.Flat
        btnUpload.ForeColor = Color.White
        btnUpload.HoverColor = Color.Empty
        btnUpload.HoverForeColor = Color.Empty
        btnUpload.Location = New Point(650, 174)
        btnUpload.Name = "btnUpload"
        btnUpload.PressedColor = Color.Empty
        btnUpload.PressedForeColor = Color.Empty
        btnUpload.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnUpload.Size = New Size(105, 30)
        btnUpload.TabIndex = 20
        btnUpload.Text = "Upload"
        btnUpload.UseVisualStyleBackColor = False
        ' 
        ' lstFiles
        ' 
        lstFiles.BorderStyle = BorderStyle.FixedSingle
        lstFiles.Font = New Font("Segoe UI", 9F)
        lstFiles.FormattingEnabled = True
        lstFiles.ItemHeight = 15
        lstFiles.Location = New Point(450, 210)
        lstFiles.Name = "lstFiles"
        lstFiles.Size = New Size(305, 122)
        lstFiles.TabIndex = 21
        ' 
        ' txtOwner
        ' 
        txtOwner.BackColor = Color.White
        txtOwner.BorderColor = Color.DarkGray
        txtOwner.BorderRadius = 15
        txtOwner.BorderSize = 1
        txtOwner.DrawShadow = True
        txtOwner.EyeClosedIcon = Nothing
        txtOwner.EyeOpenIcon = Nothing
        txtOwner.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtOwner.Font = New Font("Segoe UI", 10F)
        txtOwner.ForeColor = Color.Black
        txtOwner.LeftIcon = Nothing
        txtOwner.Location = New Point(123, 173)
        txtOwner.Name = "txtOwner"
        txtOwner.PasswordCharacter = ChrW(0)
        txtOwner.PlaceholderColor = Color.Gray
        txtOwner.PlaceholderText = "WhsCode"
        txtOwner.ReadOnly = True
        txtOwner.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtOwner.ShowEyeButton = False
        txtOwner.Size = New Size(184, 40)
        txtOwner.TabIndex = 22
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(46, 189)
        Label7.Name = "Label7"
        Label7.Size = New Size(42, 15)
        Label7.TabIndex = 23
        Label7.Text = "Owner"
        ' 
        ' frmAddSchedule
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(800, 450)
        Controls.Add(Label7)
        Controls.Add(txtOwner)
        Controls.Add(lstFiles)
        Controls.Add(btnUpload)
        Controls.Add(lblFiles)
        Controls.Add(txtClassification)
        Controls.Add(Label6)
        Controls.Add(txtClass)
        Controls.Add(Label5)
        Controls.Add(btnCancel)
        Controls.Add(btnAdd)
        Controls.Add(txtAssign)
        Controls.Add(cbSched)
        Controls.Add(txtWhsCode)
        Controls.Add(txtItemName)
        Controls.Add(txtItemCode)
        Controls.Add(Label4)
        Controls.Add(SchedType)
        Controls.Add(Schedule)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(dpDate)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmAddSchedule"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AddSchedule"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents dpDate As RoundedDatePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Schedule As Label
    Friend WithEvents SchedType As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtItemCode As RoundedTextBox.RoundedTextBox
    Friend WithEvents txtItemName As RoundedTextBox.RoundedTextBox
    Friend WithEvents txtWhsCode As RoundedTextBox.RoundedTextBox
    Friend WithEvents cbSched As RoundedComboBox
    Friend WithEvents txtAssign As RoundedTextBox.RoundedTextBox
    Friend WithEvents btnAdd As RoundedButton
    Friend WithEvents btnCancel As RoundedButton
    Friend WithEvents Label5 As Label
    Friend WithEvents txtClass As RoundedTextBox.RoundedTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtClassification As RoundedTextBox.RoundedTextBox
    Friend WithEvents lblFiles As Label
    Friend WithEvents btnUpload As RoundedButton
    Friend WithEvents lstFiles As ListBox
    Friend WithEvents txtOwner As RoundedTextBox.RoundedTextBox
    Friend WithEvents Label7 As Label
End Class
