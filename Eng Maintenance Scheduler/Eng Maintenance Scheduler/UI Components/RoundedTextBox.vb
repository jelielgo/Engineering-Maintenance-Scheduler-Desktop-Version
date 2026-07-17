Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace RoundedTextBox

    <DefaultEvent("TextChanged")>
    Public Class RoundedTextBox
        Inherits UserControl

#Region "Fields"

        Private WithEvents txtInput As New TextBox()
        Private WithEvents btnEye As New Panel()

        Private _borderRadius As Integer = 15
        Private _borderSize As Integer = 1

        Private _borderColor As Color = Color.DarkGray
        Private _focusBorderColor As Color = Color.FromArgb(0, 120, 215)

        Private _placeholderText As String = "Enter text..."
        Private _placeholderColor As Color = Color.Gray
        Private _isPlaceholderActive As Boolean = True

        Private _drawShadow As Boolean = True
        Private _shadowColor As Color = Color.FromArgb(40, Color.Black)

        Private _leftIcon As Image = Nothing
        Private _leftIconSize As Integer = 20

        Private _showEyeButton As Boolean = False
        Private _eyeButtonHovered As Boolean = False
        Private _eyeOpenIcon As Image = Nothing
        Private _eyeClosedIcon As Image = Nothing
        Private _eyeIconSize As Integer = 20

        Private Const IconSideMargin As Integer = 10
        Private Const IconTextGap As Integer = 8
        Private Const EyeButtonPadding As Integer = 4

        Private _passwordChar As Char = ChrW(0)
        Private _usePasswordMask As Boolean = False

        Private _isFocused As Boolean = False

#End Region

#Region "Constructor"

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

            txtInput.BorderStyle = BorderStyle.None
            txtInput.BackColor = Me.BackColor
            txtInput.ForeColor = Me.ForeColor
            txtInput.Font = Me.Font
            txtInput.Multiline = False

            btnEye.Size = New Size(24, 24)
            btnEye.Cursor = Cursors.Hand
            btnEye.Visible = False
            btnEye.BackColor = Color.Transparent

            Me.Controls.Add(txtInput)
            Me.Controls.Add(btnEye)

            ResetPlaceholder()
            UpdateLayout()

        End Sub

#End Region

#Region "Properties"

        <Category("Appearance")>
        Public Property BorderRadius As Integer
            Get
                Return _borderRadius
            End Get
            Set(value As Integer)
                _borderRadius = Math.Max(0, value)
                Me.Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property BorderSize As Integer
            Get
                Return _borderSize
            End Get
            Set(value As Integer)
                _borderSize = Math.Max(1, value)
                Me.Invalidate()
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
        Public Property PlaceholderText As String
            Get
                Return _placeholderText
            End Get
            Set(value As String)
                _placeholderText = value
                ResetPlaceholder()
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

        <Category("Appearance")>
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
        Public Property LeftIcon As Image
            Get
                Return _leftIcon
            End Get
            Set(value As Image)
                _leftIcon = value
                UpdateLayout()
                Me.Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DefaultValue(20)>
        Public Property LeftIconSize As Integer
            Get
                Return _leftIconSize
            End Get
            Set(value As Integer)
                _leftIconSize = Math.Max(8, value)
                UpdateLayout()
                Me.Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        Public Property ShowEyeButton As Boolean
            Get
                Return _showEyeButton
            End Get
            Set(value As Boolean)
                _showEyeButton = value
                UpdateLayout()
                Me.Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <Description("Eye icon shown when password is visible (click to hide).")>
        Public Property EyeOpenIcon As Image
            Get
                Return _eyeOpenIcon
            End Get
            Set(value As Image)
                _eyeOpenIcon = value
                btnEye.Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <Description("Eye icon shown when password is masked (click to show).")>
        Public Property EyeClosedIcon As Image
            Get
                Return _eyeClosedIcon
            End Get
            Set(value As Image)
                _eyeClosedIcon = value
                btnEye.Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DefaultValue(20)>
        Public Property EyeIconSize As Integer
            Get
                Return _eyeIconSize
            End Get
            Set(value As Integer)
                _eyeIconSize = Math.Max(8, value)
                UpdateLayout()
                btnEye.Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        <Description("Character used to mask password input (e.g. ●). Set to empty to disable password mode.")>
        Public Property PasswordCharacter As Char
            Get
                Return _passwordChar
            End Get
            Set(value As Char)
                _passwordChar = value

                Dim isPasswordMode As Boolean = (value <> ChrW(0))

                If isPasswordMode Then
                    _usePasswordMask = True
                    _showEyeButton = True
                Else
                    _usePasswordMask = False
                End If

                If Not _isPlaceholderActive Then
                    txtInput.PasswordChar =
                        If(_usePasswordMask, _passwordChar, ChrW(0))
                End If

                UpdateLayout()
                btnEye.Invalidate()
            End Set
        End Property

        <Browsable(False)>
        Public ReadOnly Property IsPasswordMasked As Boolean
            Get
                Return _usePasswordMask
            End Get
        End Property

        <Category("Behavior")>
        <DefaultValue(False)>
        <Description("Kapag True, hindi makakapag-type ang user pero mababasa at mako-copy pa rin ang laman.")>
        Public Property [ReadOnly] As Boolean
            Get
                Return txtInput.ReadOnly
            End Get
            Set(value As Boolean)
                txtInput.ReadOnly = value
            End Set
        End Property

        <Category("Behavior")>
        <DefaultValue(False)>
        <Description("Kapag True, pwedeng maraming linya ang teksto. Palakihin ang Height ng control para makita ang mga linya.")>
        Public Property Multiline As Boolean
            Get
                Return txtInput.Multiline
            End Get
            Set(value As Boolean)
                txtInput.Multiline = value
                UpdateLayout()
                Me.Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        <DefaultValue(True)>
        <Description("Kapag True (at Multiline), susunod sa bagong linya ang mahabang teksto sa halip na mag-scroll pahalang.")>
        Public Property WordWrap As Boolean
            Get
                Return txtInput.WordWrap
            End Get
            Set(value As Boolean)
                txtInput.WordWrap = value
            End Set
        End Property

        <Category("Behavior")>
        <DefaultValue(CharacterCasing.Normal)>
        <Description("Awtomatikong pag-convert ng teksto sa Upper, Lower, o Normal habang nagta-type.")>
        Public Property CharacterCasing As CharacterCasing
            Get
                Return txtInput.CharacterCasing
            End Get
            Set(value As CharacterCasing)
                txtInput.CharacterCasing = value
            End Set
        End Property

        <Browsable(True)>
        Public Overrides Property Text As String
            Get
                If _isPlaceholderActive Then
                    Return String.Empty
                End If

                Return txtInput.Text
            End Get

            Set(value As String)

                If String.IsNullOrWhiteSpace(value) Then
                    ResetPlaceholder()
                Else

                    _isPlaceholderActive = False

                    txtInput.Text = value
                    txtInput.ForeColor = Me.ForeColor

                    txtInput.PasswordChar =
                        If(_usePasswordMask, _passwordChar, ChrW(0))

                End If

                Me.Invalidate()

            End Set
        End Property

#End Region

#Region "AutoComplete"

        ''' <summary>
        ''' Enables type-ahead suggestions: while the user types, a dropdown
        ''' shows the entries that start with the typed text.
        ''' </summary>
        Public Sub SetAutoComplete(suggestions As AutoCompleteStringCollection)
            txtInput.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtInput.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtInput.AutoCompleteCustomSource = suggestions
        End Sub

        ''' <summary>
        ''' Convenience overload so callers can pass any list or array of strings.
        ''' </summary>
        Public Sub SetAutoComplete(suggestions As IEnumerable(Of String))
            Dim collection As New AutoCompleteStringCollection()
            collection.AddRange(suggestions.ToArray())
            SetAutoComplete(collection)
        End Sub

        ''' <summary>
        ''' Raised when a key goes down inside the inner textbox. The regular
        ''' KeyDown event never fires on this UserControl because focus sits on
        ''' the inner TextBox, so suggestion dropdowns hook this instead.
        ''' </summary>
        Public Event InputKeyDown As KeyEventHandler

        Private Sub txtInput_KeyDown(
            sender As Object,
            e As KeyEventArgs
        ) Handles txtInput.KeyDown

            RaiseEvent InputKeyDown(Me, e)

        End Sub

#End Region

#Region "Layout"

        Private Sub UpdateLayout()

            Dim leftPadding As Integer = 12
            Dim rightPadding As Integer = 12

            If _leftIcon IsNot Nothing Then
                leftPadding = IconSideMargin + _leftIconSize + IconTextGap
            End If

            If _showEyeButton Then

                Dim eyeButtonSize As Integer =
                    _eyeIconSize + (EyeButtonPadding * 2)

                rightPadding = IconSideMargin + _eyeIconSize + IconTextGap

                btnEye.Size = New Size(eyeButtonSize, eyeButtonSize)
                btnEye.Visible = True

                btnEye.Location = New Point(
                    Me.Width - IconSideMargin - eyeButtonSize,
                    (Me.Height \ 2) - (btnEye.Height \ 2)
                )

            Else
                btnEye.Visible = False
            End If

            txtInput.Width =
                Me.Width - leftPadding - rightPadding

            If txtInput.Multiline Then

                ' Punuin ang taas ng control para makita ang mga linya
                Dim verticalPadding As Integer = 8

                txtInput.Location = New Point(leftPadding, verticalPadding)

                txtInput.Height =
                    Math.Max(txtInput.PreferredHeight, Me.Height - (verticalPadding * 2))

            Else

                ' Single-line: i-center pataas-pababa
                Dim topPadding As Integer =
                    Math.Max(0, (Me.Height - txtInput.PreferredHeight) \ 2)

                txtInput.Location = New Point(leftPadding, topPadding)

                txtInput.Height =
                    txtInput.PreferredHeight

            End If

        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            UpdateLayout()
        End Sub

#End Region

#Region "Placeholder"

        Private Sub ResetPlaceholder()

            _isPlaceholderActive = True

            txtInput.Text = _placeholderText
            txtInput.ForeColor = _placeholderColor
            txtInput.PasswordChar = ChrW(0)

        End Sub

#End Region

#Region "Textbox Events"

        Private Sub txtInput_Enter(
            sender As Object,
            e As EventArgs
        ) Handles txtInput.Enter

            _isFocused = True

            If _isPlaceholderActive Then

                _isPlaceholderActive = False

                txtInput.Text = ""
                txtInput.ForeColor = Me.ForeColor

                txtInput.PasswordChar =
                    If(_usePasswordMask, _passwordChar, ChrW(0))

            End If

            Me.Invalidate()

        End Sub

        Private Sub txtInput_Leave(
            sender As Object,
            e As EventArgs
        ) Handles txtInput.Leave

            _isFocused = False

            If String.IsNullOrWhiteSpace(txtInput.Text) Then
                ResetPlaceholder()
            End If

            Me.Invalidate()

        End Sub

        Private Sub txtInput_TextChanged(
            sender As Object,
            e As EventArgs
        ) Handles txtInput.TextChanged

            If Not _isPlaceholderActive Then
                MyBase.OnTextChanged(e)
            End If

        End Sub

#End Region

#Region "Eye Button"

        Private Sub btnEye_Click(
            sender As Object,
            e As EventArgs
        ) Handles btnEye.Click

            If _isPlaceholderActive Then
                Exit Sub
            End If

            _usePasswordMask = Not _usePasswordMask

            txtInput.PasswordChar =
                If(_usePasswordMask, _passwordChar, ChrW(0))

            btnEye.Invalidate()

        End Sub

        Private Sub btnEye_MouseEnter(
            sender As Object,
            e As EventArgs
        ) Handles btnEye.MouseEnter

            _eyeButtonHovered = True
            btnEye.Invalidate()

        End Sub

        Private Sub btnEye_MouseLeave(
            sender As Object,
            e As EventArgs
        ) Handles btnEye.MouseLeave

            _eyeButtonHovered = False
            btnEye.Invalidate()

        End Sub

        Private Sub btnEye_Paint(
            sender As Object,
            e As PaintEventArgs
        ) Handles btnEye.Paint

            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias

            Dim icon As Image =
                If(_usePasswordMask, _eyeClosedIcon, _eyeOpenIcon)

            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            If icon IsNot Nothing Then

                Dim iconX As Integer = (btnEye.Width - _eyeIconSize) \ 2
                Dim iconY As Integer = (btnEye.Height - _eyeIconSize) \ 2

                g.DrawImage(
                    icon,
                    iconX,
                    iconY,
                    _eyeIconSize,
                    _eyeIconSize
                )

                Return

            End If

            Dim iconColor As Color =
                If(_eyeButtonHovered, Color.Black, Color.Gray)

            Dim scale As Single = _eyeIconSize / 20.0F
            Dim penWidth As Single = 1.8F * scale

            Using pen As New Pen(iconColor, penWidth)

                g.DrawArc(
                    pen,
                    2.0F * scale,
                    6.0F * scale,
                    20.0F * scale,
                    12.0F * scale,
                    0,
                    -180
                )
                g.DrawArc(
                    pen,
                    2.0F * scale,
                    6.0F * scale,
                    20.0F * scale,
                    12.0F * scale,
                    0,
                    180
                )

                Using brush As New SolidBrush(iconColor)
                    g.FillEllipse(
                        brush,
                        9.0F * scale,
                        10.0F * scale,
                        6.0F * scale,
                        6.0F * scale
                    )
                End Using

                If _usePasswordMask Then
                    g.DrawLine(
                        pen,
                        4.0F * scale,
                        6.0F * scale,
                        20.0F * scale,
                        18.0F * scale
                    )
                End If

            End Using

        End Sub

#End Region

#Region "Painting"

        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            MyBase.OnPaint(e)

            Dim g As Graphics = e.Graphics

            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            g.CompositingQuality = CompositingQuality.HighQuality
            g.InterpolationMode = InterpolationMode.HighQualityBicubic

            Dim parentColor As Color =
                If(Me.Parent IsNot Nothing,
                   Me.Parent.BackColor,
                   Color.Transparent)

            g.Clear(parentColor)

            Dim shadowOffset As Integer =
                If(_drawShadow, 2, 0)

            Dim borderInset As Single = _borderSize / 2.0F

            Dim rect As New RectangleF(
                borderInset,
                borderInset,
                Me.Width - (_borderSize + shadowOffset),
                Me.Height - (_borderSize + shadowOffset)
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

                Using bodyBrush As New SolidBrush(Me.BackColor)

                    g.FillPath(bodyBrush, mainPath)

                End Using

                Dim currentBorderColor As Color =
                    If(_isFocused,
                       _focusBorderColor,
                       _borderColor)

                Using borderPen As New Pen(
                    currentBorderColor,
                    _borderSize
                )

                    borderPen.Alignment = PenAlignment.Center
                    borderPen.LineJoin = LineJoin.Round

                    g.DrawPath(borderPen, mainPath)

                End Using

            End Using

            If _leftIcon IsNot Nothing Then

                Dim iconY As Integer =
                    (Me.Height - _leftIconSize) \ 2

                g.DrawImage(
                    _leftIcon,
                    IconSideMargin,
                    iconY,
                    _leftIconSize,
                    _leftIconSize
                )

            End If

        End Sub

#End Region

#Region "Helpers"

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

            Dim arc As New RectangleF(
                rect.X,
                rect.Y,
                diameter,
                diameter
            )

            path.AddArc(arc, 180, 90)

            arc.X = rect.Right - diameter
            path.AddArc(arc, 270, 90)

            arc.Y = rect.Bottom - diameter
            path.AddArc(arc, 0, 90)

            arc.X = rect.Left
            path.AddArc(arc, 90, 90)

            path.CloseFigure()

            Return path

        End Function

#End Region

#Region "Overrides"

        Protected Overrides Sub OnClick(e As EventArgs)
            MyBase.OnClick(e)
            txtInput.Focus()
        End Sub

        Protected Overrides Sub OnFontChanged(e As EventArgs)

            MyBase.OnFontChanged(e)

            txtInput.Font = Me.Font

            UpdateLayout()

        End Sub

        Protected Overrides Sub OnForeColorChanged(e As EventArgs)

            MyBase.OnForeColorChanged(e)

            txtInput.ForeColor = Me.ForeColor

            Me.Invalidate()

        End Sub

        Protected Overrides Sub OnBackColorChanged(e As EventArgs)

            MyBase.OnBackColorChanged(e)

            txtInput.BackColor = Me.BackColor

            Me.Invalidate()

        End Sub

#End Region

    End Class

End Namespace