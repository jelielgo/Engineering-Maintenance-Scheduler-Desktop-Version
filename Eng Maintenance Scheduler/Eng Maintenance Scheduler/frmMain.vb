Public Class frmMain

    Private _activePage As Control = Nothing
    Private _frmDashboard As frmDashboard = Nothing
    Private _frmUserMaintenance As frmUserMaintenance = Nothing
    Private _frmAsset As frmAsset = Nothing
    Private _frmClassMaintenance As frmClassMaintenance = Nothing

    Private Sub frmMain_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        SetupSidebar()
        ShowPage("dashboard")
    End Sub


    Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    ' Log out: i-restart ang buong app — malinis lahat ng globals at cached pages,
    ' balik sa sariwang login screen.
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MsgBox("Are you sure you want to log out?",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = MsgBoxResult.No Then
            Return
        End If
        Application.Restart()
    End Sub

    Private Sub SetupSidebar()

        sidebarMain.ClearMenuItems()

        sidebarMain.AddMenuItem("dashboard", "Dashboard", 'glyph:="⌂"
                                icon:=ToImage(My.Resources.dashboard))

        sidebarMain.AddMenuItem("assets", "Asset", glyph:="📦")

        If vAccessType = "ADMIN" Then
            ' Parent na "Maintenance" — accordion: may dalawang child sa ilalim
            sidebarMain.AddMenuItem("maintenance", "Maintenance", glyph:="🛠")
            sidebarMain.AddMenuItem("users", "User Maintenance",
                                    icon:=ToImage(My.Resources.group), parentKey:="maintenance")
            sidebarMain.AddMenuItem("classmaint", "Classification / Class",
                                    glyph:="🏷", parentKey:="maintenance")
        End If

        sidebarMain.SelectedItemKey = "dashboard"

    End Sub

    Private Sub sidebarMain_MenuItemSelected(
        sender As Object,
        e As SidebarMenuEventArgs
    ) Handles sidebarMain.MenuItemSelected

        ShowPage(e.ItemKey)

    End Sub

    Private Sub ShowPage(pageKey As String)

        Select Case pageKey

            Case "dashboard"
                lblPageTitle.Text = "Dashboard"
                Me.Text = "Eng Maintenance Scheduler - Dashboard"
                ShowEmbeddedPage(GetDashboardPage())

            Case "users"
                If vAccessType <> "ADMIN" Then
                    MsgBox("Access Denied. Admin Only", MsgBoxStyle.Exclamation)
                    Return
                End If
                lblPageTitle.Text = "User Maintenance"
                Me.Text = "Eng Maintenance Scheduler - User Maintenance"
                ShowEmbeddedPage(GetUserMaintenancePage())

            Case "assets"
                lblPageTitle.Text = "Asset"
                Me.Text = "Eng Maintenance Scheduler - Asset"
                ShowEmbeddedPage(GetAssetPage())

            Case "classmaint"
                If vAccessType <> "ADMIN" Then
                    MsgBox("Access Denied. Admin Only", MsgBoxStyle.Exclamation)
                    Return
                End If
                lblPageTitle.Text = "Classification / Class Maintenance"
                Me.Text = "Eng Maintenance Scheduler - Classification / Class"
                ShowEmbeddedPage(GetClassMaintenancePage())

        End Select

        sidebarMain.SelectedItemKey = pageKey

    End Sub

    Private Function GetDashboardPage() As frmDashboard

        If _frmDashboard Is Nothing OrElse _frmDashboard.IsDisposed Then
            _frmDashboard = New frmDashboard()
        End If

        Return _frmDashboard

    End Function

    Private Function GetUserMaintenancePage() As frmUserMaintenance

        If _frmUserMaintenance Is Nothing OrElse _frmUserMaintenance.IsDisposed Then
            _frmUserMaintenance = New frmUserMaintenance()
        End If

        Return _frmUserMaintenance

    End Function

    Private Function GetAssetPage() As frmAsset
        If _frmAsset Is Nothing OrElse _frmAsset.IsDisposed Then
            _frmAsset = New frmAsset()
        End If
        Return _frmAsset
    End Function

    Private Function GetClassMaintenancePage() As frmClassMaintenance
        If _frmClassMaintenance Is Nothing OrElse _frmClassMaintenance.IsDisposed Then
            _frmClassMaintenance = New frmClassMaintenance()
        End If
        Return _frmClassMaintenance
    End Function

    Private Sub ShowEmbeddedPage(page As Control)

        If _activePage Is page Then
            Return
        End If

        pnlPageHost.SuspendLayout()
        pnlPageHost.Controls.Clear()

        If page IsNot Nothing Then
            page.Dock = DockStyle.Fill
            pnlPageHost.Controls.Add(page)
            page.Visible = True
            page.BringToFront()

            ' I-(re)load ang data tuwing ipinapakita ang page
            If TypeOf page Is PageUserControl Then
                CType(page, PageUserControl).ReloadPage()
            End If
        End If

        pnlPageHost.ResumeLayout(True)

        _activePage = page

    End Sub

    ' Decodes a resource PNG and pre-scales it once at high quality.
    ' Stored at 2x the sidebar's 22px draw size so it stays sharp on scaled displays.
    Private Function ToImage(data As Byte(), Optional size As Integer = 44) As Image
        Using src As Image = Image.FromStream(New IO.MemoryStream(data))
            Dim bmp As New Bitmap(size, size)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
                g.DrawImage(src, 0, 0, size, size)
            End Using
            Return bmp
        End Using
    End Function
End Class
