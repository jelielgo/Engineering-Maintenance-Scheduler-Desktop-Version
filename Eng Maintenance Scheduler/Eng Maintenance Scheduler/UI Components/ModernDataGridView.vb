Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class ModernDataGridView
    Inherits DataGridView

    Private _borderRadius As Integer = 12
    Private _borderColor As Color = Color.FromArgb(225, 226, 230)
    Private _responsiveColumns As Boolean = True

    Public Sub New()

        Me.DoubleBuffered = True

        ApplyDefaultStyle()

    End Sub

#Region "Properties"

    <Category("Appearance")>
    <DefaultValue(12)>
    <Description("Corner radius of the grid. Set to 0 for square corners.")>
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

    <Category("Layout")>
    <DefaultValue(True)>
    <Description("When enabled, columns stretch to fill the grid width and resize with it. Disable to use fixed column widths like the default DataGridView.")>
    Public Property ResponsiveColumns As Boolean
        Get
            Return _responsiveColumns
        End Get
        Set(value As Boolean)
            _responsiveColumns = value
            ApplyColumnSizing()
        End Set
    End Property

    <Category("Appearance")>
    <Description("Color of the outer border drawn around the grid.")>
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
    <Description("Background color of the column headers.")>
    Public Property HeaderBackColor As Color
        Get
            Return Me.ColumnHeadersDefaultCellStyle.BackColor
        End Get
        Set(value As Color)
            Me.ColumnHeadersDefaultCellStyle.BackColor = value
            Me.ColumnHeadersDefaultCellStyle.SelectionBackColor = value
        End Set
    End Property

    <Category("Appearance")>
    <Description("Text color of the column headers.")>
    Public Property HeaderForeColor As Color
        Get
            Return Me.ColumnHeadersDefaultCellStyle.ForeColor
        End Get
        Set(value As Color)
            Me.ColumnHeadersDefaultCellStyle.ForeColor = value
            Me.ColumnHeadersDefaultCellStyle.SelectionForeColor = value
        End Set
    End Property

    <Category("Appearance")>
    <Description("Background color of alternating rows.")>
    Public Property AlternatingRowColor As Color
        Get
            Return Me.AlternatingRowsDefaultCellStyle.BackColor
        End Get
        Set(value As Color)
            Me.AlternatingRowsDefaultCellStyle.BackColor = value
        End Set
    End Property

    <Category("Appearance")>
    <Description("Background color of selected cells.")>
    Public Property SelectionBackColor As Color
        Get
            Return Me.DefaultCellStyle.SelectionBackColor
        End Get
        Set(value As Color)
            Me.DefaultCellStyle.SelectionBackColor = value
        End Set
    End Property

    <Category("Appearance")>
    <Description("Text color of selected cells.")>
    Public Property SelectionForeColor As Color
        Get
            Return Me.DefaultCellStyle.SelectionForeColor
        End Get
        Set(value As Color)
            Me.DefaultCellStyle.SelectionForeColor = value
        End Set
    End Property

#End Region

#Region "Default Style"

    Private Sub ApplyDefaultStyle()

        Me.BackgroundColor = Color.White
        Me.BorderStyle = BorderStyle.None
        Me.GridColor = Color.FromArgb(235, 236, 239)
        Me.Font = New Font("Segoe UI", 9.5F)

        Me.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        Me.RowHeadersVisible = False

        ' Alisin ang laging-blangkong "new row" sa baba (di tayo nag-aadd sa grid mismo)
        Me.AllowUserToAddRows = False

        Me.EnableHeadersVisualStyles = False
        Me.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        Me.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.ColumnHeadersHeight = 42

        Me.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(32, 33, 36)
        Me.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(32, 33, 36)
        Me.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        Me.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White
        Me.ColumnHeadersDefaultCellStyle.Font =
            New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        Me.ColumnHeadersDefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleLeft
        Me.ColumnHeadersDefaultCellStyle.Padding = New Padding(10, 0, 4, 0)

        Me.DefaultCellStyle.BackColor = Color.White
        Me.DefaultCellStyle.ForeColor = Color.FromArgb(45, 46, 50)
        Me.DefaultCellStyle.SelectionBackColor = Color.FromArgb(217, 236, 255)
        Me.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20)
        Me.DefaultCellStyle.Padding = New Padding(10, 0, 4, 0)

        Me.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 248, 250)

        Me.RowTemplate.Height = 36

        ApplyColumnSizing()

    End Sub

    Private Sub ApplyColumnSizing()

        If _responsiveColumns Then
            Me.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Else
            Me.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        End If

    End Sub

#End Region

#Region "Rounded Corners"

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRegion()
    End Sub

    ' Ang custom border sa OnPaint ay nabi-bitblt kasama ng rows tuwing
    ' nag-i-scroll, kaya naiiwang parang puting guhit sa gitna ng grid.
    ' I-repaint ang buo pagkatapos ng bawat scroll para mabura ang mga iyon.
    Protected Overrides Sub OnScroll(e As ScrollEventArgs)
        MyBase.OnScroll(e)
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        Me.Invalidate()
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

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        If _borderColor = Color.Empty OrElse _borderColor = Color.Transparent Then
            Return
        End If

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Using path As GraphicsPath =
            GetRoundPath(
                New RectangleF(0.5F, 0.5F, Me.Width - 1.0F, Me.Height - 1.0F),
                _borderRadius
            )

            Using borderPen As New Pen(_borderColor, 1.0F)
                borderPen.Alignment = PenAlignment.Center
                borderPen.LineJoin = LineJoin.Round
                g.DrawPath(borderPen, path)
            End Using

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
