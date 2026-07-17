<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmScheduleDetails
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmScheduleDetails))
        RoundedButton2 = New RoundedButton()
        txtAssignDet = New RoundedTextBox.RoundedTextBox()
        cbSchedDet = New RoundedComboBox()
        txtWhsCodeDet = New RoundedTextBox.RoundedTextBox()
        txtItemNameDet = New RoundedTextBox.RoundedTextBox()
        txtItemCodeDet = New RoundedTextBox.RoundedTextBox()
        Label4 = New Label()
        SchedType = New Label()
        Schedule = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        dpDateDet = New RoundedDatePicker()
        btnDone = New RoundedButton()
        dpNextDate = New RoundedDatePicker()
        Label5 = New Label()
        txtRemarks = New RoundedTextBox.RoundedTextBox()
        Label6 = New Label()
        lblFilesDet = New Label()
        btnUploadDet = New RoundedButton()
        lstFilesDet = New ListBox()
        txtOwner = New RoundedTextBox.RoundedTextBox()
        label = New Label()
        SuspendLayout()
        ' 
        ' RoundedButton2
        ' 
        RoundedButton2.BackColor = Color.FromArgb(CByte(176), CByte(228), CByte(204))
        RoundedButton2.BorderRadius = 5
        RoundedButton2.FlatAppearance.BorderSize = 0
        RoundedButton2.FlatStyle = FlatStyle.Flat
        RoundedButton2.ForeColor = Color.Black
        RoundedButton2.HoverColor = Color.Empty
        RoundedButton2.HoverForeColor = Color.Empty
        RoundedButton2.Location = New Point(150, 393)
        RoundedButton2.Name = "RoundedButton2"
        RoundedButton2.PressedColor = Color.Empty
        RoundedButton2.PressedForeColor = Color.Empty
        RoundedButton2.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        RoundedButton2.Size = New Size(101, 43)
        RoundedButton2.TabIndex = 28
        RoundedButton2.Text = "Cancel"
        RoundedButton2.UseVisualStyleBackColor = False
        ' 
        ' txtAssignDet
        ' 
        txtAssignDet.BackColor = Color.White
        txtAssignDet.BorderColor = Color.DarkGray
        txtAssignDet.BorderRadius = 15
        txtAssignDet.BorderSize = 1
        txtAssignDet.DrawShadow = True
        txtAssignDet.EyeClosedIcon = Nothing
        txtAssignDet.EyeOpenIcon = Nothing
        txtAssignDet.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtAssignDet.Font = New Font("Segoe UI", 10F)
        txtAssignDet.ForeColor = Color.Black
        txtAssignDet.LeftIcon = Nothing
        txtAssignDet.Location = New Point(125, 238)
        txtAssignDet.Name = "txtAssignDet"
        txtAssignDet.PasswordCharacter = ChrW(0)
        txtAssignDet.PlaceholderColor = Color.Gray
        txtAssignDet.PlaceholderText = "Enter name..."
        txtAssignDet.ReadOnly = True
        txtAssignDet.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtAssignDet.ShowEyeButton = False
        txtAssignDet.Size = New Size(250, 40)
        txtAssignDet.TabIndex = 19
        ' 
        ' cbSchedDet
        ' 
        cbSchedDet.ArrowColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        cbSchedDet.BackColor = Color.White
        cbSchedDet.BorderColor = Color.DarkGray
        cbSchedDet.DisplayMember = "Weekly"
        cbSchedDet.DrawMode = DrawMode.OwnerDrawFixed
        cbSchedDet.DropDownStyle = ComboBoxStyle.DropDownList
        cbSchedDet.FlatStyle = FlatStyle.Flat
        cbSchedDet.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        cbSchedDet.Font = New Font("Segoe UI", 10F)
        cbSchedDet.ForeColor = Color.Black
        cbSchedDet.FormattingEnabled = True
        cbSchedDet.ItemHeight = 34
        cbSchedDet.Items.AddRange(New Object() {"Weekly", "Monthly", "Quarterly", "Semi-Annual", "Annual"})
        cbSchedDet.ItemSelectedColor = Color.FromArgb(CByte(217), CByte(236), CByte(255))
        cbSchedDet.Location = New Point(125, 330)
        cbSchedDet.Name = "cbSchedDet"
        cbSchedDet.PlaceholderColor = Color.Gray
        cbSchedDet.PlaceholderText = ""
        cbSchedDet.ReadOnly = True
        cbSchedDet.Size = New Size(250, 40)
        cbSchedDet.TabIndex = 23
        cbSchedDet.ValueMember = "Weekly"
        ' 
        ' txtWhsCodeDet
        ' 
        txtWhsCodeDet.BackColor = Color.White
        txtWhsCodeDet.BorderColor = Color.DarkGray
        txtWhsCodeDet.BorderRadius = 15
        txtWhsCodeDet.BorderSize = 1
        txtWhsCodeDet.DrawShadow = True
        txtWhsCodeDet.EyeClosedIcon = Nothing
        txtWhsCodeDet.EyeOpenIcon = Nothing
        txtWhsCodeDet.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtWhsCodeDet.Font = New Font("Segoe UI", 10F)
        txtWhsCodeDet.ForeColor = Color.Black
        txtWhsCodeDet.LeftIcon = Nothing
        txtWhsCodeDet.Location = New Point(125, 140)
        txtWhsCodeDet.Name = "txtWhsCodeDet"
        txtWhsCodeDet.PasswordCharacter = ChrW(0)
        txtWhsCodeDet.PlaceholderColor = Color.Gray
        txtWhsCodeDet.PlaceholderText = "Enter text..."
        txtWhsCodeDet.ReadOnly = True
        txtWhsCodeDet.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtWhsCodeDet.ShowEyeButton = False
        txtWhsCodeDet.Size = New Size(130, 40)
        txtWhsCodeDet.TabIndex = 17
        ' 
        ' txtItemNameDet
        ' 
        txtItemNameDet.BackColor = Color.White
        txtItemNameDet.BorderColor = Color.DarkGray
        txtItemNameDet.BorderRadius = 15
        txtItemNameDet.BorderSize = 1
        txtItemNameDet.DrawShadow = True
        txtItemNameDet.EyeClosedIcon = Nothing
        txtItemNameDet.EyeOpenIcon = Nothing
        txtItemNameDet.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtItemNameDet.Font = New Font("Segoe UI", 10F)
        txtItemNameDet.ForeColor = Color.Black
        txtItemNameDet.LeftIcon = Nothing
        txtItemNameDet.Location = New Point(125, 94)
        txtItemNameDet.Name = "txtItemNameDet"
        txtItemNameDet.PasswordCharacter = ChrW(0)
        txtItemNameDet.PlaceholderColor = Color.Gray
        txtItemNameDet.PlaceholderText = "Enter itemname.."
        txtItemNameDet.ReadOnly = True
        txtItemNameDet.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtItemNameDet.ShowEyeButton = False
        txtItemNameDet.Size = New Size(663, 40)
        txtItemNameDet.TabIndex = 16
        ' 
        ' txtItemCodeDet
        ' 
        txtItemCodeDet.BackColor = Color.White
        txtItemCodeDet.BorderColor = Color.DarkGray
        txtItemCodeDet.BorderRadius = 15
        txtItemCodeDet.BorderSize = 1
        txtItemCodeDet.DrawShadow = True
        txtItemCodeDet.EyeClosedIcon = Nothing
        txtItemCodeDet.EyeOpenIcon = Nothing
        txtItemCodeDet.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtItemCodeDet.Font = New Font("Segoe UI", 10F)
        txtItemCodeDet.ForeColor = Color.Black
        txtItemCodeDet.LeftIcon = Nothing
        txtItemCodeDet.Location = New Point(125, 48)
        txtItemCodeDet.Name = "txtItemCodeDet"
        txtItemCodeDet.PasswordCharacter = ChrW(0)
        txtItemCodeDet.PlaceholderColor = Color.Gray
        txtItemCodeDet.PlaceholderText = "Enter itemcode..."
        txtItemCodeDet.ReadOnly = True
        txtItemCodeDet.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtItemCodeDet.ShowEyeButton = False
        txtItemCodeDet.Size = New Size(663, 40)
        txtItemCodeDet.TabIndex = 15
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(43, 252)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 15)
        Label4.TabIndex = 26
        Label4.Text = "Assign"
        ' 
        ' SchedType
        ' 
        SchedType.AutoSize = True
        SchedType.Location = New Point(43, 344)
        SchedType.Name = "SchedType"
        SchedType.Size = New Size(63, 15)
        SchedType.TabIndex = 25
        SchedType.Text = "SchedType"
        ' 
        ' Schedule
        ' 
        Schedule.AutoSize = True
        Schedule.Location = New Point(43, 300)
        Schedule.Name = "Schedule"
        Schedule.Size = New Size(62, 15)
        Schedule.TabIndex = 24
        Schedule.Text = "Done Date"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(43, 156)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 15)
        Label3.TabIndex = 21
        Label3.Text = "WhsCode"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(43, 107)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 20
        Label2.Text = "ItemName"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(43, 62)
        Label1.Name = "Label1"
        Label1.Size = New Size(59, 15)
        Label1.TabIndex = 18
        Label1.Text = "ItemCode"
        ' 
        ' dpDateDet
        ' 
        dpDateDet.BorderColor = Color.DarkGray
        dpDateDet.DrawShadow = False
        dpDateDet.FillColor = Color.White
        dpDateDet.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        dpDateDet.Font = New Font("Segoe UI", 10F)
        dpDateDet.Format = DateTimePickerFormat.Short
        dpDateDet.IconColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        dpDateDet.Location = New Point(125, 284)
        dpDateDet.MinimumSize = New Size(0, 40)
        dpDateDet.Name = "dpDateDet"
        dpDateDet.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        dpDateDet.Size = New Size(250, 40)
        dpDateDet.TabIndex = 22
        dpDateDet.TextColor = Color.Black
        ' 
        ' btnDone
        ' 
        btnDone.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnDone.BorderRadius = 5
        btnDone.FlatAppearance.BorderSize = 0
        btnDone.FlatStyle = FlatStyle.Flat
        btnDone.ForeColor = Color.White
        btnDone.HoverColor = Color.Empty
        btnDone.HoverForeColor = Color.Empty
        btnDone.Location = New Point(43, 393)
        btnDone.Name = "btnDone"
        btnDone.PressedColor = Color.Empty
        btnDone.PressedForeColor = Color.Empty
        btnDone.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnDone.Size = New Size(101, 43)
        btnDone.TabIndex = 29
        btnDone.Text = "Done PM"
        btnDone.UseVisualStyleBackColor = False
        ' 
        ' dpNextDate
        ' 
        dpNextDate.BorderColor = Color.DarkGray
        dpNextDate.DrawShadow = False
        dpNextDate.FillColor = Color.White
        dpNextDate.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        dpNextDate.Font = New Font("Segoe UI", 10F)
        dpNextDate.Format = DateTimePickerFormat.Short
        dpNextDate.IconColor = Color.FromArgb(CByte(90), CByte(92), CByte(96))
        dpNextDate.Location = New Point(538, 251)
        dpNextDate.MinimumSize = New Size(0, 40)
        dpNextDate.Name = "dpNextDate"
        dpNextDate.ReadOnly = True
        dpNextDate.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        dpNextDate.Size = New Size(250, 40)
        dpNextDate.TabIndex = 30
        dpNextDate.TextColor = Color.Black
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(452, 267)
        Label5.Name = "Label5"
        Label5.Size = New Size(80, 15)
        Label5.TabIndex = 31
        Label5.Text = "Next PM Date"
        ' 
        ' txtRemarks
        ' 
        txtRemarks.BackColor = Color.White
        txtRemarks.BorderColor = Color.DarkGray
        txtRemarks.BorderRadius = 15
        txtRemarks.BorderSize = 1
        txtRemarks.DrawShadow = True
        txtRemarks.EyeClosedIcon = Nothing
        txtRemarks.EyeOpenIcon = Nothing
        txtRemarks.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtRemarks.Font = New Font("Segoe UI", 10F)
        txtRemarks.ForeColor = Color.Black
        txtRemarks.LeftIcon = Nothing
        txtRemarks.Location = New Point(538, 156)
        txtRemarks.Multiline = True
        txtRemarks.Name = "txtRemarks"
        txtRemarks.PasswordCharacter = ChrW(0)
        txtRemarks.PlaceholderColor = Color.Gray
        txtRemarks.PlaceholderText = "Enter Remarks..."
        txtRemarks.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtRemarks.ShowEyeButton = False
        txtRemarks.Size = New Size(250, 78)
        txtRemarks.TabIndex = 32
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(452, 183)
        Label6.Name = "Label6"
        Label6.Size = New Size(52, 15)
        Label6.TabIndex = 33
        Label6.Text = "Remarks"
        ' 
        ' lblFilesDet
        ' 
        lblFilesDet.AutoSize = True
        lblFilesDet.Location = New Point(452, 306)
        lblFilesDet.Name = "lblFilesDet"
        lblFilesDet.Size = New Size(75, 15)
        lblFilesDet.TabIndex = 34
        lblFilesDet.Text = "Attachments"
        ' 
        ' btnUploadDet
        ' 
        btnUploadDet.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnUploadDet.BorderRadius = 5
        btnUploadDet.FlatAppearance.BorderSize = 0
        btnUploadDet.FlatStyle = FlatStyle.Flat
        btnUploadDet.ForeColor = Color.White
        btnUploadDet.HoverColor = Color.Empty
        btnUploadDet.HoverForeColor = Color.Empty
        btnUploadDet.Location = New Point(656, 300)
        btnUploadDet.Name = "btnUploadDet"
        btnUploadDet.PressedColor = Color.Empty
        btnUploadDet.PressedForeColor = Color.Empty
        btnUploadDet.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnUploadDet.Size = New Size(132, 28)
        btnUploadDet.TabIndex = 35
        btnUploadDet.Text = "Upload File"
        btnUploadDet.UseVisualStyleBackColor = False
        ' 
        ' lstFilesDet
        ' 
        lstFilesDet.BorderStyle = BorderStyle.FixedSingle
        lstFilesDet.Font = New Font("Segoe UI", 9F)
        lstFilesDet.FormattingEnabled = True
        lstFilesDet.ItemHeight = 15
        lstFilesDet.Location = New Point(452, 330)
        lstFilesDet.Name = "lstFilesDet"
        lstFilesDet.Size = New Size(336, 62)
        lstFilesDet.TabIndex = 36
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
        txtOwner.Location = New Point(125, 183)
        txtOwner.Name = "txtOwner"
        txtOwner.PasswordCharacter = ChrW(0)
        txtOwner.PlaceholderColor = Color.Gray
        txtOwner.PlaceholderText = "Enter text..."
        txtOwner.ReadOnly = True
        txtOwner.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtOwner.ShowEyeButton = False
        txtOwner.Size = New Size(250, 40)
        txtOwner.TabIndex = 37
        ' 
        ' label
        ' 
        label.AutoSize = True
        label.Location = New Point(43, 199)
        label.Name = "label"
        label.Size = New Size(42, 15)
        label.TabIndex = 38
        label.Text = "Owner"
        ' 
        ' frmScheduleDetails
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.White
        ClientSize = New Size(800, 450)
        Controls.Add(txtOwner)
        Controls.Add(label)
        Controls.Add(lstFilesDet)
        Controls.Add(btnUploadDet)
        Controls.Add(lblFilesDet)
        Controls.Add(Label6)
        Controls.Add(txtRemarks)
        Controls.Add(Label5)
        Controls.Add(dpNextDate)
        Controls.Add(btnDone)
        Controls.Add(RoundedButton2)
        Controls.Add(txtAssignDet)
        Controls.Add(cbSchedDet)
        Controls.Add(txtWhsCodeDet)
        Controls.Add(txtItemNameDet)
        Controls.Add(txtItemCodeDet)
        Controls.Add(Label4)
        Controls.Add(SchedType)
        Controls.Add(Schedule)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(dpDateDet)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmScheduleDetails"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ScheduleDetails"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents RoundedButton2 As RoundedButton
    Friend WithEvents txtAssignDet As RoundedTextBox.RoundedTextBox
    Friend WithEvents cbSchedDet As RoundedComboBox
    Friend WithEvents txtWhsCodeDet As RoundedTextBox.RoundedTextBox
    Friend WithEvents txtItemNameDet As RoundedTextBox.RoundedTextBox
    Friend WithEvents txtItemCodeDet As RoundedTextBox.RoundedTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents SchedType As Label
    Friend WithEvents Schedule As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dpDateDet As RoundedDatePicker
    Friend WithEvents btnDone As RoundedButton
    Friend WithEvents dpNextDate As RoundedDatePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents txtRemarks As RoundedTextBox.RoundedTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents lblFilesDet As Label
    Friend WithEvents btnUploadDet As RoundedButton
    Friend WithEvents lstFilesDet As ListBox
    Friend WithEvents txtOwner As RoundedTextBox.RoundedTextBox
    Friend WithEvents label As Label
End Class
