Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedComboBox
    Inherits ComboBox

    Private Const WM_PAINT As Integer = &HF
    Private Const WM_KEYDOWN As Integer = &H100
    Private Const WM_KEYUP As Integer = &H101
    Private Const WM_CHAR As Integer = &H102
    Private Const WM_SYSKEYDOWN As Integer = &H104
    Private Const WM_LBUTTONDOWN As Integer = &H201
    Private Const WM_LBUTTONUP As Integer = &H202
    Private Const WM_LBUTTONDBLCLK As Integer = &H203
    Private Const WM_RBUTTONDOWN As Integer = &H204
    Private Const WM_MOUSEWHEEL As Integer = &H20A

    Private _borderRadius As Integer = 15
    Private _borderColor As Color = Color.DarkGray
    Private _focusBorderColor As Color = Color.FromArgb(0, 120, 215)
    Private _arrowColor As Color = Color.FromArgb(90, 92, 96)
    Private _itemSelectedColor As Color = Color.FromArgb(217, 236, 255)
    Private _readOnly As Boolean = False
    Private _placeholderText As String = ""
    Private _placeholderColor As Color = Color.Gray

    Public Sub New()

        Me.DrawMode = DrawMode.OwnerDrawFixed
        Me.FlatStyle = FlatStyle.Flat
        Me.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.ItemHeight = 34
        Me.BackColor = Color.White
        Me.ForeColor = Color.Black
        Me.DoubleBuffered = True

    End Sub

#Region "Properties"

    <Category("Appearance")>
    <Description("Tekstong ipinapakita kapag walang piniling item.")>
    Public Property PlaceholderText As String
        Get
            Return _placeholderText
        End Get
        Set(value As String)
            _placeholderText = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property PlaceholderColor As Color
        Get
            Return _placeholderColor
        End Get
        Set(value As Color)
            _placeholderColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Behavior")>
    <DefaultValue(False)>
    <Description("Kapag True, hindi mababago ng user ang piniling item (di mabubuksan ang dropdown), pero normal pa rin ang itsura.")>
    Public Property [ReadOnly] As Boolean
        Get
            Return _readOnly
        End Get
        Set(value As Boolean)
            _readOnly = value
        End Set
    End Property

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
    <Description("Border color while the control has focus or the list is open.")>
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
    <Description("Background color of the highlighted item in the dropdown list.")>
    Public Property ItemSelectedColor As Color
        Get
            Return _itemSelectedColor
        End Get
        Set(value As Color)
            _itemSelectedColor = value
            Me.Invalidate()
        End Set
    End Property

#End Region

#Region "Item Drawing"

    Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)

        MyBase.OnDrawItem(e)

        If e.Index < 0 Then
            Return
        End If

        Dim isSelected As Boolean =
            (e.State And DrawItemState.Selected) = DrawItemState.Selected

        Dim isEditArea As Boolean =
            (e.State And DrawItemState.ComboBoxEdit) = DrawItemState.ComboBoxEdit

        Dim backColor As Color = Me.BackColor

        If isSelected AndAlso Not isEditArea Then
            backColor = _itemSelectedColor
        End If

        Using brush As New SolidBrush(backColor)
            e.Graphics.FillRectangle(brush, e.Bounds)
        End Using

        Dim textRect As New Rectangle(
            e.Bounds.X + 8,
            e.Bounds.Y,
            e.Bounds.Width - 16,
            e.Bounds.Height
        )

        TextRenderer.DrawText(
            e.Graphics,
            Me.GetItemText(Me.Items(e.Index)),
            Me.Font,
            textRect,
            Me.ForeColor,
            TextFormatFlags.Left Or
            TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or
            TextFormatFlags.NoPrefix
        )

    End Sub

#End Region

#Region "Border and Arrow Overpaint"

    Protected Overrides Sub WndProc(ByRef m As Message)

        'Kapag ReadOnly, sawayin ang mga mouse/keyboard message na
        'magbubukas ng dropdown o magbabago ng selection. Hindi naapektuhan
        'ang pag-pinta, kaya normal pa rin ang itsura (hindi grayed out).
        If _readOnly Then
            Select Case m.Msg
                Case WM_LBUTTONDOWN, WM_LBUTTONUP, WM_LBUTTONDBLCLK,
                     WM_RBUTTONDOWN, WM_KEYDOWN, WM_KEYUP, WM_CHAR,
                     WM_SYSKEYDOWN, WM_MOUSEWHEEL
                    Return
            End Select
        End If

        MyBase.WndProc(m)

        If m.Msg = WM_PAINT Then
            DrawSkin()
        End If

    End Sub

    Private Sub DrawSkin()

        Using g As Graphics = Graphics.FromHwnd(Me.Handle)

            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            ' Cover the native flat dropdown button with our own arrow.
            Dim buttonWidth As Integer = 28

            Dim buttonRect As New Rectangle(
                Me.Width - buttonWidth - 1,
                1,
                buttonWidth,
                Me.Height - 2
            )

            Using backBrush As New SolidBrush(Me.BackColor)
                g.FillRectangle(backBrush, buttonRect)
            End Using

            Dim centerX As Integer = buttonRect.X + buttonRect.Width \ 2
            Dim centerY As Integer = buttonRect.Y + buttonRect.Height \ 2

            Using arrowPen As New Pen(_arrowColor, 1.8F)
                arrowPen.StartCap = LineCap.Round
                arrowPen.EndCap = LineCap.Round
                g.DrawLine(arrowPen, centerX - 5, centerY - 2, centerX, centerY + 3)
                g.DrawLine(arrowPen, centerX, centerY + 3, centerX + 5, centerY - 2)
            End Using

            Dim borderShade As Color =
                If(Me.Focused OrElse Me.DroppedDown, _focusBorderColor, _borderColor)

            Using path As GraphicsPath =
                GetRoundPath(
                    New RectangleF(0.5F, 0.5F, Me.Width - 1.0F, Me.Height - 1.0F),
                    _borderRadius
                )

                Using borderPen As New Pen(borderShade, 1.4F)
                    borderPen.Alignment = PenAlignment.Center
                    borderPen.LineJoin = LineJoin.Round
                    g.DrawPath(borderPen, path)
                End Using

            End Using

            ' Placeholder kapag walang piniling item
            If Me.SelectedIndex < 0 AndAlso Not String.IsNullOrEmpty(_placeholderText) Then
                Dim textRect As New Rectangle(8, 0, Me.Width - 8 - 28, Me.Height)
                TextRenderer.DrawText(
                    g,
                    _placeholderText,
                    Me.Font,
                    textRect,
                    _placeholderColor,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                    TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
                )
            End If

        End Using

    End Sub

#End Region

#Region "State Changes"

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRegion()
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnDropDown(e As EventArgs)
        MyBase.OnDropDown(e)
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnDropDownClosed(e As EventArgs)
        MyBase.OnDropDownClosed(e)
        Me.Invalidate()
    End Sub

#End Region

#Region "Helpers"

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

    Private Shared Function GetRoundPath(
        rect As RectangleF,
        radius As Integer
    ) As GraphicsPath

        Dim path As New GraphicsPath()

        If radius <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If

        Dim diameter As Single = radius * 2.0F

        If diameter > rect.Width Then
            diameter = rect.Width
        End If

        If diameter > rect.Height Then
            diameter = rect.Height
        End If

        Dim bounds As New RectangleF(
            rect.X,
            rect.Y,
            diameter,
            diameter
        )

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

End Class
