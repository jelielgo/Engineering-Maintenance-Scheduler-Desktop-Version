Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedDatePicker
    Inherits DateTimePicker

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
    Private _fillColor As Color = Color.White
    Private _textColor As Color = Color.Black
    Private _iconColor As Color = Color.FromArgb(90, 92, 96)

    Private _drawShadow As Boolean = True
    Private _shadowColor As Color = Color.FromArgb(40, Color.Black)

    Private _isDroppedDown As Boolean = False
    Private _readOnly As Boolean = False

    Public Sub New()

        Me.SetStyle(
            ControlStyles.UserPaint Or
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.OptimizedDoubleBuffer Or
            ControlStyles.ResizeRedraw,
            True
        )

        Me.DoubleBuffered = True
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.MinimumSize = New Size(0, 40)

    End Sub

#Region "Properties"

    <Category("Behavior")>
    <DefaultValue(False)>
    <Description("Kapag True, hindi mababago ng user ang petsa (di mabubuksan ang calendar at di mat-type), pero normal pa rin ang itsura.")>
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
    <Description("Border color while the control has focus or the calendar is open.")>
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
    Public Property FillColor As Color
        Get
            Return _fillColor
        End Get
        Set(value As Color)
            _fillColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property TextColor As Color
        Get
            Return _textColor
        End Get
        Set(value As Color)
            _textColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property IconColor As Color
        Get
            Return _iconColor
        End Get
        Set(value As Color)
            _iconColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    <DefaultValue(True)>
    Public Property DrawShadow As Boolean
        Get
            Return _drawShadow
        End Get
        Set(value As Boolean)
            _drawShadow = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property ShadowColor As Color
        Get
            Return _shadowColor
        End Get
        Set(value As Color)
            _shadowColor = value
            Me.Invalidate()
        End Set
    End Property

#End Region

#Region "State Changes"

    Protected Overrides Sub WndProc(ByRef m As Message)

        'Kapag ReadOnly, sawayin ang mga mouse/keyboard message na
        'magbubukas ng calendar o magbabago ng petsa. Hindi hinahadlangan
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

    End Sub

    Protected Overrides Sub OnDropDown(eventargs As EventArgs)
        MyBase.OnDropDown(eventargs)
        _isDroppedDown = True
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnCloseUp(eventargs As EventArgs)
        MyBase.OnCloseUp(eventargs)
        _isDroppedDown = False
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnValueChanged(eventargs As EventArgs)
        MyBase.OnValueChanged(eventargs)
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

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Me.Invalidate()
    End Sub

#End Region

#Region "Painting"

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim parentColor As Color =
            If(Me.Parent IsNot Nothing,
               Me.Parent.BackColor,
               Color.Transparent)

        g.Clear(parentColor)

        Dim shadowOffset As Integer =
            If(_drawShadow, 2, 0)

        Dim rect As New RectangleF(
            0.0F,
            0.0F,
            Me.Width - shadowOffset - 1.0F,
            Me.Height - shadowOffset - 1.0F
        )

        If _drawShadow Then

            Dim shadowRect As New RectangleF(
                rect.X + shadowOffset,
                rect.Y + shadowOffset,
                rect.Width,
                rect.Height
            )

            Using shadowPath As GraphicsPath =
                GetRoundPath(shadowRect, _borderRadius)

                Using shadowBrush As New SolidBrush(_shadowColor)
                    g.FillPath(shadowBrush, shadowPath)
                End Using

            End Using

        End If

        Dim fillShade As Color =
            If(Me.Enabled, _fillColor, Color.FromArgb(245, 245, 245))

        Dim borderShade As Color =
            If(Me.Focused OrElse _isDroppedDown, _focusBorderColor, _borderColor)

        Using mainPath As GraphicsPath =
            GetRoundPath(rect, _borderRadius)

            Using fillBrush As New SolidBrush(fillShade)
                g.FillPath(fillBrush, mainPath)
            End Using

            Using borderPen As New Pen(borderShade, 1.4F)
                borderPen.Alignment = PenAlignment.Center
                borderPen.LineJoin = LineJoin.Round
                g.DrawPath(borderPen, mainPath)
            End Using

        End Using

        DrawCalendarIcon(g, rect)

        Dim textShade As Color =
            If(Me.Enabled, _textColor, Color.Gray)

        Dim textRect As New Rectangle(
            12,
            0,
            CInt(rect.Width) - 12 - 38,
            CInt(rect.Height)
        )

        TextRenderer.DrawText(
            g,
            Me.Text,
            Me.Font,
            textRect,
            textShade,
            TextFormatFlags.Left Or
            TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or
            TextFormatFlags.NoPrefix
        )

    End Sub

    Private Sub DrawCalendarIcon(g As Graphics, rect As RectangleF)

        Dim iconShade As Color =
            If(Me.Enabled, _iconColor, Color.Gray)

        Dim iconSize As Integer = 16
        Dim iconX As Integer = CInt(rect.Right) - iconSize - 12
        Dim iconY As Integer = CInt(rect.Height - iconSize) \ 2

        Using iconPen As New Pen(iconShade, 1.5F)

            iconPen.StartCap = LineCap.Round
            iconPen.EndCap = LineCap.Round
            iconPen.LineJoin = LineJoin.Round

            ' Calendar body
            Dim body As New Rectangle(iconX, iconY + 2, iconSize, iconSize - 2)
            g.DrawRectangle(iconPen, body)

            ' Header line
            g.DrawLine(
                iconPen,
                iconX,
                iconY + 6,
                iconX + iconSize,
                iconY + 6
            )

            ' Binder rings
            g.DrawLine(iconPen, iconX + 4, iconY, iconX + 4, iconY + 3)
            g.DrawLine(iconPen, iconX + iconSize - 4, iconY, iconX + iconSize - 4, iconY + 3)

        End Using

        ' Date dots
        Using dotBrush As New SolidBrush(iconShade)

            For row As Integer = 0 To 1
                For col As Integer = 0 To 2
                    g.FillEllipse(
                        dotBrush,
                        iconX + 3 + col * 5,
                        iconY + 9 + row * 4,
                        1.8F,
                        1.8F
                    )
                Next
            Next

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
