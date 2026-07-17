Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedButton
    Inherits Button

    Private _borderRadius As Integer = 20

    Private _drawShadow As Boolean = True
    Private _shadowColor As Color = Color.FromArgb(40, Color.Black)

    Private _hoverColor As Color = Color.Empty
    Private _pressedColor As Color = Color.Empty
    Private _hoverForeColor As Color = Color.Empty
    Private _pressedForeColor As Color = Color.Empty

    Private _isHovered As Boolean = False
    Private _isPressed As Boolean = False

    Public Sub New()

        Me.SetStyle(
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.UserPaint Or
            ControlStyles.ResizeRedraw Or
            ControlStyles.OptimizedDoubleBuffer,
            True
        )

        Me.DoubleBuffered = True
        Me.FlatStyle = FlatStyle.Flat
        Me.FlatAppearance.BorderSize = 0
        Me.Cursor = Cursors.Hand
        Me.UseVisualStyleBackColor = False

        Me.BackColor = Color.FromArgb(0, 120, 215)
        Me.ForeColor = Color.White

    End Sub

#Region "Properties"

    <Category("Appearance")>
    <DefaultValue(20)>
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

    <Category("Appearance")>
    <Description("Background color when the mouse is over the button. Leave empty to auto-lighten.")>
    Public Property HoverColor As Color
        Get
            Return _hoverColor
        End Get
        Set(value As Color)
            _hoverColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    <Description("Background color while the button is pressed. Leave empty to auto-darken.")>
    Public Property PressedColor As Color
        Get
            Return _pressedColor
        End Get
        Set(value As Color)
            _pressedColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    <Description("Text color on hover. Leave empty to keep ForeColor.")>
    Public Property HoverForeColor As Color
        Get
            Return _hoverForeColor
        End Get
        Set(value As Color)
            _hoverForeColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    <Description("Text color while pressed. Leave empty to keep ForeColor.")>
    Public Property PressedForeColor As Color
        Get
            Return _pressedForeColor
        End Get
        Set(value As Color)
            _pressedForeColor = value
            Me.Invalidate()
        End Set
    End Property

#End Region

#Region "Mouse State"

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _isHovered = True
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _isHovered = False
        _isPressed = False
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)

        If e.Button = MouseButtons.Left Then
            _isPressed = True
            Me.Invalidate()
        End If

    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        _isPressed = False
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Me.Invalidate()
    End Sub

#End Region

#Region "Painting"

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)

        Dim g As Graphics = pevent.Graphics

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.CompositingQuality = CompositingQuality.HighQuality
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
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

        Using mainPath As GraphicsPath =
            GetRoundPath(rect, _borderRadius)

            Using fillBrush As New SolidBrush(GetCurrentBackColor())
                g.FillPath(fillBrush, mainPath)
            End Using

            Using borderPen As New Pen(GetCurrentBackColor(), 1.0F)
                borderPen.Alignment = PenAlignment.Center
                borderPen.LineJoin = LineJoin.Round
                g.DrawPath(borderPen, mainPath)
            End Using

            Dim textRect As New Rectangle(
                CInt(rect.X),
                CInt(rect.Y),
                CInt(rect.Width),
                CInt(rect.Height)
            )

            Dim flags As TextFormatFlags =
                TextFormatFlags.HorizontalCenter Or
                TextFormatFlags.VerticalCenter Or
                TextFormatFlags.WordBreak

            TextRenderer.DrawText(
                g,
                Me.Text,
                Me.Font,
                textRect,
                GetCurrentForeColor(),
                flags
            )

        End Using

    End Sub

    Private Function GetCurrentBackColor() As Color

        If Not Me.Enabled Then
            Return ControlPaint.Light(Me.BackColor, 0.45F)
        End If

        If _isPressed Then
            If _pressedColor <> Color.Empty Then
                Return _pressedColor
            End If

            Return ControlPaint.Dark(Me.BackColor, 0.08F)
        End If

        If _isHovered Then
            If _hoverColor <> Color.Empty Then
                Return _hoverColor
            End If

            Return ControlPaint.Light(Me.BackColor, 0.08F)
        End If

        Return Me.BackColor

    End Function

    Private Function GetCurrentForeColor() As Color

        If Not Me.Enabled Then
            Return ControlPaint.Light(Me.ForeColor, 0.45F)
        End If

        If _isPressed AndAlso _pressedForeColor <> Color.Empty Then
            Return _pressedForeColor
        End If

        If _isHovered AndAlso _hoverForeColor <> Color.Empty Then
            Return _hoverForeColor
        End If

        Return Me.ForeColor

    End Function

    Private Function GetRoundPath(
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
