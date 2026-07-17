<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        sidebarMain = New CollapsibleSidebar()
        pnlContent = New Panel()
        btnLogout = New RoundedButton()
        lblPageTitle = New Label()
        pnlPageHost = New Panel()
        pnlContent.SuspendLayout()
        SuspendLayout()
        ' 
        ' sidebarMain
        ' 
        sidebarMain.BackColor = Color.FromArgb(CByte(32), CByte(33), CByte(36))
        sidebarMain.Dock = DockStyle.Left
        sidebarMain.Font = New Font("Segoe UI", 10F)
        sidebarMain.HeaderTitle = "Eng MS"
        sidebarMain.ItemHoverColor = Color.FromArgb(CByte(55), CByte(58), CByte(64))
        sidebarMain.ItemSelectedColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        sidebarMain.Location = New Point(0, 0)
        sidebarMain.Name = "sidebarMain"
        sidebarMain.SelectedItemKey = ""
        sidebarMain.SidebarColor = Color.FromArgb(CByte(32), CByte(33), CByte(36))
        sidebarMain.Size = New Size(220, 476)
        sidebarMain.TabIndex = 0
        ' 
        ' pnlContent
        ' 
        pnlContent.BackColor = Color.White
        pnlContent.Controls.Add(btnLogout)
        pnlContent.Controls.Add(lblPageTitle)
        pnlContent.Controls.Add(pnlPageHost)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(220, 0)
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(16)
        pnlContent.Size = New Size(801, 476)
        pnlContent.TabIndex = 1
        ' 
        ' btnLogout
        ' 
        btnLogout.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnLogout.BackColor = Color.FromArgb(CByte(176), CByte(228), CByte(204))
        btnLogout.BorderRadius = 5
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.ForeColor = Color.Black
        btnLogout.HoverColor = Color.Empty
        btnLogout.HoverForeColor = Color.Empty
        btnLogout.Location = New Point(685, 16)
        btnLogout.Name = "btnLogout"
        btnLogout.PressedColor = Color.Empty
        btnLogout.PressedForeColor = Color.Empty
        btnLogout.ShadowColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        btnLogout.Size = New Size(100, 40)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Log Out"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblPageTitle
        ' 
        lblPageTitle.Dock = DockStyle.Top
        lblPageTitle.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPageTitle.Location = New Point(16, 16)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Padding = New Padding(0, 0, 0, 12)
        lblPageTitle.Size = New Size(769, 40)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Text = "Dashboard"
        ' 
        ' pnlPageHost
        ' 
        pnlPageHost.Dock = DockStyle.Fill
        pnlPageHost.Location = New Point(16, 16)
        pnlPageHost.Name = "pnlPageHost"
        pnlPageHost.Size = New Size(769, 444)
        pnlPageHost.TabIndex = 1
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1021, 476)
        Controls.Add(pnlContent)
        Controls.Add(sidebarMain)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Eng Maintenance Scheduler"
        WindowState = FormWindowState.Maximized
        pnlContent.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents sidebarMain As CollapsibleSidebar
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlPageHost As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents btnLogout As RoundedButton

End Class
