<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        btnLogIn = New RoundedButton()
        txtPass = New RoundedTextBox.RoundedTextBox()
        txtEmp = New RoundedTextBox.RoundedTextBox()
        Label4 = New Label()
        lblTesting = New Label()
        lblVersion = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Corbel", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(139, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(61, 24)
        Label1.TabIndex = 1
        Label1.Text = "Hello!"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Corbel", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(50, 131)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 19)
        Label2.TabIndex = 4
        Label2.Text = "Emp ID"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Corbel", 12F, FontStyle.Bold)
        Label3.Location = New Point(50, 209)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 19)
        Label3.TabIndex = 5
        Label3.Text = "Password"
        ' 
        ' btnLogIn
        ' 
        btnLogIn.BackColor = Color.FromArgb(CByte(64), CByte(138), CByte(113))
        btnLogIn.Cursor = Cursors.Hand
        btnLogIn.FlatAppearance.BorderSize = 0
        btnLogIn.FlatStyle = FlatStyle.Flat
        btnLogIn.Font = New Font("Corbel", 12F, FontStyle.Bold)
        btnLogIn.ForeColor = Color.White
        btnLogIn.HoverColor = Color.FromArgb(CByte(176), CByte(228), CByte(204))
        btnLogIn.HoverForeColor = Color.Black
        btnLogIn.Location = New Point(46, 291)
        btnLogIn.Name = "btnLogIn"
        btnLogIn.PressedColor = Color.Empty
        btnLogIn.PressedForeColor = Color.Empty
        btnLogIn.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnLogIn.Size = New Size(254, 37)
        btnLogIn.TabIndex = 2
        btnLogIn.Text = "Log In"
        btnLogIn.UseVisualStyleBackColor = False
        ' 
        ' txtPass
        ' 
        txtPass.BackColor = Color.White
        txtPass.BorderColor = Color.DarkGray
        txtPass.BorderRadius = 15
        txtPass.BorderSize = 1
        txtPass.DrawShadow = True
        txtPass.EyeClosedIcon = CType(resources.GetObject("txtPass.EyeClosedIcon"), Image)
        txtPass.EyeOpenIcon = CType(resources.GetObject("txtPass.EyeOpenIcon"), Image)
        txtPass.FocusBorderColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        txtPass.Font = New Font("Segoe UI", 10F)
        txtPass.ForeColor = Color.Black
        txtPass.LeftIcon = Nothing
        txtPass.Location = New Point(50, 231)
        txtPass.Name = "txtPass"
        txtPass.PasswordCharacter = "*"c
        txtPass.PlaceholderColor = Color.Gray
        txtPass.PlaceholderText = "Enter text..."
        txtPass.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtPass.ShowEyeButton = True
        txtPass.Size = New Size(250, 37)
        txtPass.TabIndex = 1
        ' 
        ' txtEmp
        ' 
        txtEmp.BackColor = Color.White
        txtEmp.BorderColor = Color.DarkGray
        txtEmp.BorderRadius = 15
        txtEmp.BorderSize = 1
        txtEmp.DrawShadow = True
        txtEmp.EyeClosedIcon = Nothing
        txtEmp.EyeOpenIcon = Nothing
        txtEmp.FocusBorderColor = SystemColors.Highlight
        txtEmp.Font = New Font("Segoe UI", 10F)
        txtEmp.ForeColor = Color.Black
        txtEmp.LeftIcon = Nothing
        txtEmp.Location = New Point(50, 160)
        txtEmp.Name = "txtEmp"
        txtEmp.PasswordCharacter = ChrW(0)
        txtEmp.PlaceholderColor = Color.Gray
        txtEmp.PlaceholderText = "Enter text..."
        txtEmp.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        txtEmp.ShowEyeButton = False
        txtEmp.Size = New Size(250, 38)
        txtEmp.TabIndex = 0
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Corbel", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(111, 49)
        Label4.Name = "Label4"
        Label4.Size = New Size(120, 49)
        Label4.TabIndex = 6
        Label4.Text = "Login"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTesting
        ' 
        lblTesting.AutoSize = True
        lblTesting.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTesting.ForeColor = Color.Red
        lblTesting.Location = New Point(245, 331)
        lblTesting.Name = "lblTesting"
        lblTesting.Size = New Size(96, 32)
        lblTesting.TabIndex = 7
        lblTesting.Text = "Testing"
        lblTesting.Visible = False
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.Location = New Point(12, 345)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(45, 15)
        lblVersion.TabIndex = 8
        lblVersion.Text = "Version"
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.None
        ClientSize = New Size(347, 370)
        Controls.Add(lblVersion)
        Controls.Add(lblTesting)
        Controls.Add(Label4)
        Controls.Add(txtEmp)
        Controls.Add(txtPass)
        Controls.Add(btnLogIn)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnLogIn As RoundedButton
    Friend WithEvents txtPass As RoundedTextBox.RoundedTextBox
    Friend WithEvents txtEmp As RoundedTextBox.RoundedTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents lblTesting As Label
    Friend WithEvents lblVersion As Label


End Class
