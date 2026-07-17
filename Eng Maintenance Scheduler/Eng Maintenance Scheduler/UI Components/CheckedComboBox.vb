Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Combo box na may checkbox kada item (multi-select). Pagbukas, lalabas
''' ang listahan na may check boxes; ang mga naka-check ay ipinapakita sa
''' kahon na pinaghihiwalay ng comma.
'''
''' Gamit:
'''   CheckedComboBox1.SetItems({"ADMIN", "ENGINEER", "LABORATORY", "USER"})
'''   Dim picked As List(Of String) = CheckedComboBox1.CheckedItems
'''   Dim text As String = CheckedComboBox1.CheckedText
''' </summary>
Public Class CheckedComboBox
    Inherits Control

    Public Event SelectionChanged As EventHandler

    Private ReadOnly _listBox As New CheckedListBox()
    Private ReadOnly _panel As New Panel()
    Private ReadOnly _dropDown As New ToolStripDropDown()
    Private ReadOnly _host As ToolStripControlHost

    Private _borderRadius As Integer = 15
    Private _borderColor As Color = Color.DarkGray
    Private _focusBorderColor As Color = Color.FromArgb(0, 120, 215)
    Private _arrowColor As Color = Color.FromArgb(90, 92, 96)
    Private _placeholderText As String = "Select..."
    Private _placeholderColor As Color = Color.Gray

    Private _isOpen As Boolean = False
    Private _lastCloseTick As Integer = 0

    Public Sub New()

        Me.SetStyle(
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.UserPaint Or
            ControlStyles.ResizeRedraw Or
            ControlStyles.OptimizedDoubleBuffer,
            True
        )

        Me.DoubleBuffered = True
        Me.Size = New Size(250, 40)
        Me.BackColor = Color.White
        Me.ForeColor = Color.Black
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.Cursor = Cursors.Hand

        _listBox.CheckOnClick = True
        _listBox.BorderStyle = BorderStyle.None
        _listBox.Font = Me.Font
        _listBox.IntegralHeight = False
        _listBox.Dock = DockStyle.Fill

        AddHandler _listBox.ItemCheck, AddressOf ListBox_ItemCheck

        ' Panel na may padding para hindi nakadikit ang checkbox sa gilid ng popup
        _panel.BackColor = Color.White
        _panel.Padding = New Padding(8, 4, 8, 4)
        _panel.Controls.Add(_listBox)

        _host = New ToolStripControlHost(_panel) With {
            .AutoSize = False,
            .Margin = Padding.Empty,
            .Padding = Padding.Empty
        }

        _dropDown.AutoSize = False
        _dropDown.Padding = Padding.Empty
        _dropDown.DropShadowEnabled = True
        _dropDown.Items.Add(_host)

        AddHandler _dropDown.Closed, Sub() OnDropDownClosed()

    End Sub

#Region "Properties"

    <Category("Appearance")>
    <DefaultValue(15)>
    Public Property BorderRadius As Integer
        Get
            Return _borderRadius
        End Get
        Set(value As Integer)
            If value >= 0 Then
                _borderRadius = value
                UpdateRegion()
                Me.Invalidate()
            End If
        End Set
    End Property

    <Category("Appearance")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property FocusBorderColor As Color
        Get
            Return _focusBorderColor
        End Get
        Set(value As Color)
            _focusBorderColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property ArrowColor As Color
        Get
            Return _arrowColor
        End Get
        Set(value As Color)
            _arrowColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property PlaceholderText As String
        Get
            Return _placeholderText
        End Get
        Set(value As String)
            _placeholderText = value
            Me.Invalidate()
        End Set
    End Property

    ''' <summary>Listahan ng mga naka-check na item.</summary>
    <Browsable(False)>
    Public ReadOnly Property CheckedItems As List(Of String)
        Get
            Dim result As New List(Of String)
            For Each item In _listBox.CheckedItems
                result.Add(item.ToString())
            Next
            Return result
        End Get
    End Property

    ''' <summary>Mga naka-check, pinagsama ng comma.</summary>
    <Browsable(False)>
    Public ReadOnly Property CheckedText As String
        Get
            Return String.Join(", ", CheckedItems)
        End Get
    End Property

#End Region

#Region "Public Methods"

    ''' <summary>Itakda ang mga pagpipilian sa loob ng dropdown.</summary>
    Public Sub SetItems(items As IEnumerable(Of String))
        _listBox.Items.Clear()
        For Each it In items
            _listBox.Items.Add(it)
        Next
        Me.Invalidate()
    End Sub

    ''' <summary>I-check (o i-uncheck) ang isang item ayon sa teksto nito.</summary>
    Public Sub SetChecked(itemText As String, value As Boolean)
        Dim idx As Integer = _listBox.Items.IndexOf(itemText)
        If idx >= 0 Then
            _listBox.SetItemChecked(idx, value)
            UpdateText()
        End If
    End Sub

    ''' <summary>I-uncheck lahat.</summary>
    Public Sub ClearChecks()
        For i As Integer = 0 To _listBox.Items.Count - 1
            _listBox.SetItemChecked(i, False)
        Next
        UpdateText()
    End Sub

#End Region

#Region "Dropdown"

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        ToggleDropDown()
    End Sub

    Private Sub ToggleDropDown()

        ' Iwasan ang agad na pag-bukas ulit kapag ang click ang nagsara nito
        If Environment.TickCount - _lastCloseTick < 250 Then
            Return
        End If

        If _isOpen Then
            _dropDown.Close()
            Return
        End If

        Dim visibleCount As Integer = Math.Min(Math.Max(_listBox.Items.Count, 1), 8)
        Dim listHeight As Integer = (visibleCount * _listBox.ItemHeight) + 4

        ' Sizein ang panel; ang listbox (Dock=Fill) ang susunod, may padding sa gilid
        Dim popupSize As New Size(Me.Width, listHeight + _panel.Padding.Vertical)
        _panel.Size = popupSize
        _host.Size = popupSize
        _dropDown.Size = popupSize

        _isOpen = True
        Me.Invalidate()
        _dropDown.Show(Me, New Point(0, Me.Height))

    End Sub

    Private Sub OnDropDownClosed()
        _isOpen = False
        _lastCloseTick = Environment.TickCount
        Me.Invalidate()
    End Sub

    Private Sub ListBox_ItemCheck(sender As Object, e As ItemCheckEventArgs)
        ' Ang check state ay i-aapply pa lang — antalahin nang konti bago basahin
        BeginInvoke(Sub() UpdateText())
    End Sub

    Private Sub UpdateText()
        Me.Invalidate()
        RaiseEvent SelectionChanged(Me, EventArgs.Empty)
    End Sub

#End Region

#Region "Painting"

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim parentColor As Color =
            If(Me.Parent IsNot Nothing, Me.Parent.BackColor, Color.White)
        g.Clear(parentColor)

        Dim rect As New RectangleF(0.5F, 0.5F, Me.Width - 1.0F, Me.Height - 1.0F)

        Using fillPath As GraphicsPath = GetRoundPath(rect, _borderRadius)
            Using fillBrush As New SolidBrush(Me.BackColor)
                g.FillPath(fillBrush, fillPath)
            End Using

            Dim borderShade As Color =
                If(_isOpen, _focusBorderColor, _borderColor)

            Using borderPen As New Pen(borderShade, 1.4F)
                borderPen.Alignment = PenAlignment.Center
                borderPen.LineJoin = LineJoin.Round
                g.DrawPath(borderPen, fillPath)
            End Using
        End Using

        ' Chevron arrow sa kanan
        Dim cx As Integer = Me.Width - 18
        Dim cy As Integer = Me.Height \ 2
        Using arrowPen As New Pen(_arrowColor, 1.8F)
            arrowPen.StartCap = LineCap.Round
            arrowPen.EndCap = LineCap.Round
            g.DrawLine(arrowPen, cx - 5, cy - 2, cx, cy + 3)
            g.DrawLine(arrowPen, cx, cy + 3, cx + 5, cy - 2)
        End Using

        ' Summary text (o placeholder kung walang naka-check)
        Dim display As String = CheckedText
        Dim showPlaceholder As Boolean = (display = "")
        If showPlaceholder Then
            display = _placeholderText
        End If

        Dim textRect As New Rectangle(12, 0, Me.Width - 12 - 28, Me.Height)

        TextRenderer.DrawText(
            g,
            display,
            Me.Font,
            textRect,
            If(showPlaceholder, _placeholderColor, Me.ForeColor),
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
        )

    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRegion()
    End Sub

    Private Sub UpdateRegion()

        If Me.Width <= 0 OrElse Me.Height <= 0 Then
            Return
        End If

        If _borderRadius <= 0 Then
            Me.Region = Nothing
            Return
        End If

        Using path As GraphicsPath =
            GetRoundPath(New RectangleF(0, 0, Me.Width, Me.Height), _borderRadius)
            Me.Region = New Region(path)
        End Using

    End Sub

    Private Shared Function GetRoundPath(rect As RectangleF, radius As Integer) As GraphicsPath

        Dim path As New GraphicsPath()

        If radius <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If

        Dim diameter As Single = radius * 2.0F
        If diameter > rect.Width Then diameter = rect.Width
        If diameter > rect.Height Then diameter = rect.Height

        Dim bounds As New RectangleF(rect.X, rect.Y, diameter, diameter)

        path.AddArc(bounds, 180, 90)
        bounds.X = rect.Right - diameter
        path.AddArc(bounds, 270, 90)
        bounds.Y = rect.Bottom - diameter
        path.AddArc(bounds, 0, 90)
        bounds.X = rect.X
        path.AddArc(bounds, 90, 90)
        path.CloseFigure()

        Return path

    End Function

#End Region

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _dropDown.Dispose()
            _listBox.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
