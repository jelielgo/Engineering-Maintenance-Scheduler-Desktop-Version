Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Reflection
Imports System.Windows.Forms

Public Class SidebarMenuEventArgs
    Inherits EventArgs

    Public Property ItemKey As String

    Public Sub New(itemKey As String)
        Me.ItemKey = itemKey
    End Sub

End Class

Public Class SidebarNavItem

    Public Property Key As String
    Public Property Text As String
    Public Property Icon As Image
    Public Property Glyph As String

    ' Para sa submenu: kung may laman, child item ito ng nasabing parent.
    Public Property ParentKey As String = ""
    ' Para sa parent: bukas ba ang kanyang mga child?
    Public Property IsExpanded As Boolean = False

    Friend Property ButtonPanel As Panel

End Class

Public Class CollapsibleSidebar
    Inherits UserControl

    Public Event MenuItemSelected As EventHandler(Of SidebarMenuEventArgs)
    Public Event ExpandedChanged As EventHandler

    Private Class BufferedPanel
        Inherits Panel

        Public Sub New()
            Me.SetStyle(
                ControlStyles.AllPaintingInWmPaint Or
                ControlStyles.UserPaint Or
                ControlStyles.OptimizedDoubleBuffer Or
                ControlStyles.ResizeRedraw,
                True
            )
            Me.UpdateStyles()
            Me.DoubleBuffered = True
        End Sub

    End Class

    Private ReadOnly _menuItems As New List(Of SidebarNavItem)()
    Private ReadOnly _toolTip As New ToolTip()
    Private ReadOnly _pnlHeader As New BufferedPanel()
    Private ReadOnly _btnToggle As New BufferedPanel()
    Private ReadOnly _lblTitle As New Label()
    Private ReadOnly _pnlMenu As New BufferedPanel()
    Private ReadOnly _tmrAnimate As New Timer()
    Private ReadOnly _glyphFont As New Font("Segoe UI", 12.0F, FontStyle.Regular)

    Private _expandedWidth As Integer = 220
    Private _collapsedWidth As Integer = 64
    Private _isExpanded As Boolean = True
    Private _targetWidth As Integer = 220
    Private _currentWidth As Integer = 220
    Private _isAnimating As Boolean = False
    Private _showText As Boolean = True
    Private _animationStartWidth As Integer = 220
    Private _animationStartTick As Integer = 0
    Private _selectedKey As String = String.Empty
    Private _hoveredKey As String = String.Empty

    Private _sidebarColor As Color = Color.FromArgb(32, 33, 36)
    Private _itemHoverColor As Color = Color.FromArgb(55, 58, 64)
    Private _itemSelectedColor As Color = Color.FromArgb(0, 120, 215)
    Private _itemTextColor As Color = Color.FromArgb(230, 230, 230)
    Private _headerTextColor As Color = Color.White

    Private Const ItemHeight As Integer = 44
    Private Const IconSize As Integer = 22
    Private Const SidePadding As Integer = 12
    Private Const AnimationDurationMs As Integer = 320

    Public Sub New()

        Me.SetStyle(
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.UserPaint Or
            ControlStyles.ResizeRedraw Or
            ControlStyles.OptimizedDoubleBuffer,
            True
        )

        Me.DoubleBuffered = True
        Me.Dock = DockStyle.Left
        Me.Width = _expandedWidth
        Me.BackColor = _sidebarColor
        Me.Font = New Font("Segoe UI", 10.0F)

        SetControlDoubleBuffered(_lblTitle)

        _pnlHeader.Dock = DockStyle.Top
        _pnlHeader.Height = 52
        _pnlHeader.BackColor = _sidebarColor

        _btnToggle.Size = New Size(32, 32)
        _btnToggle.Location = New Point(SidePadding, 10)
        _btnToggle.Cursor = Cursors.Hand
        _btnToggle.BackColor = Color.Transparent

        _lblTitle.AutoSize = False
        _lblTitle.Text = "Menu"
        _lblTitle.ForeColor = _headerTextColor
        _lblTitle.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        _lblTitle.Location = New Point(52, 14)
        _lblTitle.Size = New Size(150, 24)
        _lblTitle.BackColor = _sidebarColor

        _pnlMenu.Dock = DockStyle.Fill
        _pnlMenu.BackColor = _sidebarColor
        _pnlMenu.AutoScroll = False

        _tmrAnimate.Interval = 8
        AddHandler _tmrAnimate.Tick, AddressOf tmrAnimate_Tick
        AddHandler _btnToggle.Click, AddressOf btnToggle_Click
        AddHandler _btnToggle.Paint, AddressOf btnToggle_Paint
        AddHandler _btnToggle.MouseEnter, Sub() _btnToggle.Invalidate()
        AddHandler _btnToggle.MouseLeave, Sub() _btnToggle.Invalidate()

        _pnlHeader.Controls.Add(_btnToggle)
        _pnlHeader.Controls.Add(_lblTitle)

        Me.Controls.Add(_pnlMenu)
        Me.Controls.Add(_pnlHeader)

    End Sub

#Region "Properties"

    <Category("Appearance")>
    <DefaultValue(220)>
    Public Property ExpandedWidth As Integer
        Get
            Return _expandedWidth
        End Get
        Set(value As Integer)
            _expandedWidth = Math.Max(_collapsedWidth + 40, value)

            If _isExpanded AndAlso Not _isAnimating Then
                ApplySidebarWidth(_expandedWidth)
            End If

            UpdateMenuLayout(False)
        End Set
    End Property

    <Category("Appearance")>
    <DefaultValue(64)>
    Public Property CollapsedWidth As Integer
        Get
            Return _collapsedWidth
        End Get
        Set(value As Integer)
            _collapsedWidth = Math.Max(48, value)

            If Not _isExpanded AndAlso Not _isAnimating Then
                ApplySidebarWidth(_collapsedWidth)
            End If

            UpdateMenuLayout(False)
        End Set
    End Property

    <Category("Behavior")>
    <DefaultValue(True)>
    Public Property IsExpanded As Boolean
        Get
            Return _isExpanded
        End Get
        Set(value As Boolean)
            If _isExpanded = value Then
                Return
            End If

            _isExpanded = value
            _targetWidth = If(_isExpanded, _expandedWidth, _collapsedWidth)
            BeginAnimation()
            RaiseEvent ExpandedChanged(Me, EventArgs.Empty)
        End Set
    End Property

    <Category("Appearance")>
    Public Property SidebarColor As Color
        Get
            Return _sidebarColor
        End Get
        Set(value As Color)
            _sidebarColor = value
            ApplyColors()
        End Set
    End Property

    <Category("Appearance")>
    Public Property ItemHoverColor As Color
        Get
            Return _itemHoverColor
        End Get
        Set(value As Color)
            _itemHoverColor = value
        End Set
    End Property

    <Category("Appearance")>
    Public Property ItemSelectedColor As Color
        Get
            Return _itemSelectedColor
        End Get
        Set(value As Color)
            _itemSelectedColor = value
            RefreshMenuItems()
        End Set
    End Property

    <Category("Appearance")>
    Public Property HeaderTitle As String
        Get
            Return _lblTitle.Text
        End Get
        Set(value As String)
            _lblTitle.Text = value
            UpdateHeaderLayout()
        End Set
    End Property

    <Browsable(False)>
    Public Property SelectedItemKey As String
        Get
            Return _selectedKey
        End Get
        Set(value As String)
            _selectedKey = value
            RefreshMenuItems()
        End Set
    End Property

#End Region

#Region "Public Methods"

    Public Sub AddMenuItem(
        key As String,
        text As String,
        Optional icon As Image = Nothing,
        Optional glyph As String = "",
        Optional parentKey As String = ""
    )

        Dim item As New SidebarNavItem With {
            .Key = key,
            .Text = text,
            .Icon = icon,
            .Glyph = glyph,
            .ParentKey = parentKey
        }

        Dim itemPanel As New BufferedPanel With {
            .Height = ItemHeight,
            .Width = Me.Width,
            .BackColor = _sidebarColor,
            .Cursor = Cursors.Hand,
            .Tag = item
        }

        item.ButtonPanel = itemPanel

        AddHandler itemPanel.Click, AddressOf MenuItem_Click
        AddHandler itemPanel.Paint, AddressOf MenuItem_Paint
        AddHandler itemPanel.MouseEnter, AddressOf MenuItem_MouseEnter
        AddHandler itemPanel.MouseLeave, AddressOf MenuItem_MouseLeave

        _menuItems.Add(item)
        _pnlMenu.Controls.Add(itemPanel)

        _toolTip.SetToolTip(itemPanel, text)

        UpdateMenuLayout(False)

    End Sub

    Public Sub ClearMenuItems()

        For Each item In _menuItems
            If item.ButtonPanel IsNot Nothing Then
                _pnlMenu.Controls.Remove(item.ButtonPanel)
                item.ButtonPanel.Dispose()
            End If
        Next

        _menuItems.Clear()
        _selectedKey = String.Empty

    End Sub

#End Region

#Region "Animation"

    Private Sub BeginAnimation()

        _isAnimating = True
        _showText = False
        _lblTitle.Visible = False
        _animationStartWidth = _currentWidth
        _animationStartTick = Environment.TickCount

        _tmrAnimate.Start()

    End Sub

    Private Sub EndAnimation()

        _tmrAnimate.Stop()
        _isAnimating = False
        _showText = _isExpanded

        UpdateHeaderLayout()
        UpdateMenuLayout(True)

    End Sub

    Private Sub tmrAnimate_Tick(sender As Object, e As EventArgs)

        Dim elapsedMs As Integer =
            Environment.TickCount - _animationStartTick

        Dim progress As Double =
            Math.Min(1.0R, elapsedMs / AnimationDurationMs)

        Dim easedProgress As Double = EaseInOutCubic(progress)

        Dim widthDelta As Double =
            (_targetWidth - _animationStartWidth) * easedProgress

        Dim newWidth As Integer =
            CInt(Math.Round(_animationStartWidth + widthDelta))

        If progress >= 1.0R Then
            ApplySidebarWidth(_targetWidth)
            EndAnimation()
            Return
        End If

        ApplySidebarWidth(newWidth)
        UpdateMenuLayout(False)
        _pnlMenu.Invalidate(True)

    End Sub

    Private Shared Function EaseInOutCubic(t As Double) As Double

        If t < 0.5R Then
            Return 4.0R * t * t * t
        End If

        Return 1.0R - Math.Pow(-2.0R * t + 2.0R, 3.0R) / 2.0R

    End Function

    Private Sub ApplySidebarWidth(width As Integer)

        _currentWidth = width
        Me.Width = width

    End Sub

#End Region

#Region "Toggle"

    Private Sub btnToggle_Click(sender As Object, e As EventArgs)
        IsExpanded = Not _isExpanded
    End Sub

    Private Sub btnToggle_Paint(sender As Object, e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim color As Color = Color.FromArgb(220, 220, 220)
        Dim centerY As Integer = _btnToggle.Height \ 2

        Using pen As New Pen(color, 2.0F)

            g.DrawLine(pen, 10, centerY - 4, 22, centerY - 4)
            g.DrawLine(pen, 10, centerY, 22, centerY)
            g.DrawLine(pen, 10, centerY + 4, 22, centerY + 4)

            If Not _isExpanded Then
                g.DrawLine(pen, 22, centerY - 6, 22, centerY + 6)
            End If

        End Using

    End Sub

#End Region

#Region "Menu Items"

    Private Sub MenuItem_Click(sender As Object, e As EventArgs)

        Dim panel As Panel = TryCast(sender, Panel)

        If panel Is Nothing Then
            Return
        End If

        Dim item As SidebarNavItem = TryCast(panel.Tag, SidebarNavItem)

        If item Is Nothing Then
            Return
        End If

        ' Kung may children (parent), i-toggle lang ang expand — huwag pumili
        If HasChildItems(item.Key) Then
            item.IsExpanded = Not item.IsExpanded
            UpdateMenuLayout(True)
            RefreshMenuItems()
            Return
        End If

        _selectedKey = item.Key
        RefreshMenuItems()
        RaiseEvent MenuItemSelected(Me, New SidebarMenuEventArgs(item.Key))

    End Sub

    Private Function HasChildItems(key As String) As Boolean
        Return _menuItems.Any(Function(it) it.ParentKey = key)
    End Function

    Private Sub MenuItem_MouseEnter(sender As Object, e As EventArgs)

        Dim item As SidebarNavItem = DirectCast(DirectCast(sender, Panel).Tag, SidebarNavItem)
        _hoveredKey = item.Key
        DirectCast(sender, Panel).Invalidate()

    End Sub

    Private Sub MenuItem_MouseLeave(sender As Object, e As EventArgs)

        _hoveredKey = String.Empty
        DirectCast(sender, Panel).Invalidate()

    End Sub

    Private Sub MenuItem_Paint(sender As Object, e As PaintEventArgs)

        Dim panel As Panel = DirectCast(sender, Panel)
        Dim item As SidebarNavItem = DirectCast(panel.Tag, SidebarNavItem)
        Dim g As Graphics = e.Graphics

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        g.CompositingQuality = CompositingQuality.HighQuality
        g.InterpolationMode = InterpolationMode.HighQualityBicubic

        Dim isSelected As Boolean = (item.Key = _selectedKey)
        Dim isHovered As Boolean = (item.Key = _hoveredKey)

        Dim backColor As Color = _sidebarColor

        If isSelected Then
            backColor = _itemSelectedColor
        ElseIf isHovered Then
            backColor = _itemHoverColor
        End If

        Using brush As New SolidBrush(backColor)
            g.FillRectangle(brush, panel.ClientRectangle)
        End Using

        Dim showTextNow As Boolean =
            _showText AndAlso _isExpanded AndAlso Not _isAnimating

        ' Mas naka-indent ang child items
        Dim childIndent As Integer = If(item.ParentKey <> "", 18, 0)

        Dim iconX As Integer =
            If(showTextNow, SidePadding + childIndent, (panel.Width - IconSize) \ 2)

        Dim iconY As Integer = (panel.Height - IconSize) \ 2

        If item.Icon IsNot Nothing Then
            g.DrawImage(item.Icon, iconX, iconY, IconSize, IconSize)
        ElseIf Not String.IsNullOrEmpty(item.Glyph) Then
            TextRenderer.DrawText(
                g,
                item.Glyph,
                _glyphFont,
                New Rectangle(iconX, iconY - 1, IconSize, IconSize),
                _itemTextColor,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter
            )
        End If

        If showTextNow Then

            Dim textX As Integer = SidePadding + childIndent + IconSize + 10
            Dim textWidth As Integer = panel.Width - textX - SidePadding

            If textWidth > 20 Then

                Dim textRect As New Rectangle(textX, 0, textWidth, panel.Height)

                TextRenderer.DrawText(
                    g,
                    item.Text,
                    Me.Font,
                    textRect,
                    _itemTextColor,
                    TextFormatFlags.Left Or
                    TextFormatFlags.VerticalCenter Or
                    TextFormatFlags.EndEllipsis Or
                    TextFormatFlags.NoPrefix
                )

            End If

            ' Chevron para sa parent (may children): ▾ kung bukas, ▸ kung sarado
            If HasChildItems(item.Key) Then
                Dim arrow As String = If(item.IsExpanded, "▾", "▸")
                TextRenderer.DrawText(
                    g,
                    arrow,
                    Me.Font,
                    New Rectangle(panel.Width - 26, 0, 18, panel.Height),
                    _itemTextColor,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter
                )
            End If

        End If

    End Sub

    Private Sub RefreshMenuItems()

        For Each item In _menuItems
            item.ButtonPanel?.Invalidate()
        Next

    End Sub

#End Region

#Region "Layout"

    Private Sub UpdateHeaderLayout()

        _lblTitle.Visible = _showText AndAlso _isExpanded AndAlso Not _isAnimating

        If _lblTitle.Visible Then
            _lblTitle.Location = New Point(52, 14)
            _lblTitle.Width = Math.Max(0, Me.Width - 60)
        End If

        _btnToggle.Invalidate()

    End Sub

    Private Sub UpdateMenuLayout(invalidate As Boolean)

        Dim y As Integer = 8

        For Each item In _menuItems

            ' Child: lalabas lang kung bukas ang parent niya
            Dim visible As Boolean = True
            If item.ParentKey <> "" Then
                Dim parent As SidebarNavItem =
                    _menuItems.FirstOrDefault(Function(p) p.Key = item.ParentKey)
                visible = (parent IsNot Nothing AndAlso parent.IsExpanded)
            End If

            item.ButtonPanel.Visible = visible

            If visible Then
                item.ButtonPanel.Width = Me.Width
                item.ButtonPanel.Location = New Point(0, y)
                y += ItemHeight
            End If
        Next

        If invalidate Then
            _pnlMenu.Invalidate(True)
        End If

    End Sub

    Private Sub ApplyColors()

        Me.BackColor = _sidebarColor
        _pnlHeader.BackColor = _sidebarColor
        _pnlMenu.BackColor = _sidebarColor
        _lblTitle.BackColor = _sidebarColor
        _lblTitle.ForeColor = _headerTextColor
        RefreshMenuItems()

    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)

        If Not _isAnimating Then
            UpdateMenuLayout(False)
        End If

    End Sub

#End Region

#Region "Helpers"

    Private Shared Sub SetControlDoubleBuffered(ctrl As Control)

        Dim prop As PropertyInfo = GetType(Control).GetProperty(
            "DoubleBuffered",
            BindingFlags.Instance Or BindingFlags.NonPublic
        )

        prop?.SetValue(ctrl, True, Nothing)

    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)

        If disposing Then
            _tmrAnimate.Stop()
            _tmrAnimate.Dispose()
            _glyphFont.Dispose()
            _toolTip.Dispose()
        End If

        MyBase.Dispose(disposing)

    End Sub

#End Region

End Class
