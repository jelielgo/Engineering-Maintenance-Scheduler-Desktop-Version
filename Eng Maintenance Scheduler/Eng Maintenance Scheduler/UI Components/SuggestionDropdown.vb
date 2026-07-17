Imports System.Drawing
Imports System.Windows.Forms

Public Class SuggestionPickedEventArgs
    Inherits EventArgs

    ''' <summary>Buong row na pinili ng user. Values(0) = unang column, atbp.</summary>
    Public ReadOnly Property Values As String()

    Public Sub New(values As String())
        Me.Values = values
    End Sub

End Class

''' <summary>
''' Suggestion dropdown na ikinakabit sa isang RoundedTextBox.
''' Bawat suggestion ay isang row na kahit ilang columns ang laman —
''' walang babaguhin sa class na ito kahit magdagdag ka pa ng columns.
'''
''' Habang nagta-type, fini-filter ang rows base sa FilterColumnIndex
''' (default 0 = unang column). Pag pumili ang user, yung filter column
''' ang mapupunta sa textbox, at ibibigay ang BUONG row sa ItemPicked.
'''
''' Gamit:
'''   _suggest = New SuggestionDropdown(Me, txtItemCode)
'''   _suggest.SetItems(rows)   'rows = List(Of String()), hal. {code, name, whs}
'''   AddHandler _suggest.ItemPicked,
'''       Sub(s, ev)
'''           txtItemName.Text = ev.Values(1)
'''           txtWhsCode.Text = ev.Values(2)
'''       End Sub
''' </summary>
Public Class SuggestionDropdown

    Public Event ItemPicked As EventHandler(Of SuggestionPickedEventArgs)

    Private ReadOnly _host As Control
    Private WithEvents _textBox As RoundedTextBox.RoundedTextBox
    Private ReadOnly _list As ListBox

    Private ReadOnly _rows As New List(Of String())
    Private _suppress As Boolean = False

    Private ReadOnly _mainFont As New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
    Private ReadOnly _restFont As New Font("Segoe UI", 9.5F)

    ''' <summary>Aling column ang pagbabasehan ng filter at ilalagay sa textbox pag pinili. Default 0 (unang column).</summary>
    Public Property FilterColumnIndex As Integer = 0

    ''' <summary>Kapag True, buburahin ang textbox pag-alis kung ang laman
    ''' ay wala sa suggestions — para pick-only ang field.</summary>
    Public Property RestrictToList As Boolean = False

    ''' <summary>Maximum na bilang ng suggestions na ipapakita.</summary>
    Public Property MaxResults As Integer = 8

    ''' <summary>Dagdag na lapad (px) ng list lampas sa lapad ng textbox. 0 = same width sa textbox.</summary>
    Public Property ExtraWidth As Integer = 0

    Public Sub New(host As Control, textBox As RoundedTextBox.RoundedTextBox)

        _host = host
        _textBox = textBox

        _list = New ListBox With {
            .Visible = False,
            .DrawMode = DrawMode.OwnerDrawFixed,
            .ItemHeight = 32,
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = Color.White,
            .IntegralHeight = False
        }

        _host.Controls.Add(_list)

        AddHandler _list.DrawItem, AddressOf List_DrawItem
        AddHandler _list.Click, Sub() ApplySelection()
        AddHandler _list.LostFocus, Sub() Hide()
        AddHandler _host.Disposed, Sub() CleanUp()

    End Sub

    ''' <summary>Ipasa ang rows — bawat row ay String() na kahit ilang columns.</summary>
    Public Sub SetItems(rows As IEnumerable(Of String()))
        _rows.Clear()
        _rows.AddRange(rows)
    End Sub

#Region "Textbox events"

    Private Sub TextBox_TextChanged(sender As Object, e As EventArgs) Handles _textBox.TextChanged

        If _suppress Then
            Return
        End If

        ' Magpakita lang kapag ang user mismo ang nag-type. Gamitin ang
        ' ContainsFocus (hindi Focused) dahil UserControl ang RoundedTextBox —
        ' ang inner TextBox ang naka-focus, hindi ang UserControl mismo.
        ' Kapag programmatically na-set (cross-fill), walang focus — walang popup.
        If Not _textBox.ContainsFocus Then
            Return
        End If

        Dim term As String = _textBox.Text.Trim()

        If term.Length = 0 Then
            Hide()
            Return
        End If

        'Contains matching sa filter column lang, hindi case-sensitive
        Dim matches = _rows.
            Where(Function(row) FilterColumnIndex < row.Length AndAlso
                                row(FilterColumnIndex).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0).
            Take(MaxResults).
            ToList()

        If matches.Count = 0 Then
            Hide()
            Return
        End If

        _list.BeginUpdate()
        _list.Items.Clear()

        For Each row In matches
            _list.Items.Add(row)
        Next

        _list.EndUpdate()

        'Position below the textbox, in host coordinates kahit nasa panel pa ito
        Dim screenPos As Point = _textBox.Parent.PointToScreen(
            New Point(_textBox.Left, _textBox.Bottom + 2))
        _list.Location = _host.PointToClient(screenPos)

        _list.Width = _textBox.Width + ExtraWidth
        _list.Height = matches.Count * _list.ItemHeight + 4
        _list.Visible = True
        _list.BringToFront()

    End Sub

    Private Sub TextBox_InputKeyDown(sender As Object, e As KeyEventArgs) Handles _textBox.InputKeyDown

        If Not _list.Visible Then
            Return
        End If

        Select Case e.KeyCode

            Case Keys.Down
                If _list.SelectedIndex < _list.Items.Count - 1 Then
                    _list.SelectedIndex += 1
                End If
                e.Handled = True
                e.SuppressKeyPress = True

            Case Keys.Up
                If _list.SelectedIndex > 0 Then
                    _list.SelectedIndex -= 1
                End If
                e.Handled = True
                e.SuppressKeyPress = True

            Case Keys.Enter
                ApplySelection()
                e.Handled = True
                e.SuppressKeyPress = True

            Case Keys.Escape
                Hide()
                e.Handled = True
                e.SuppressKeyPress = True

        End Select

    End Sub

    Private Sub TextBox_Leave(sender As Object, e As EventArgs) Handles _textBox.Leave

        'Saglit na antalahin para umabot pa yung click sa list bago magtago
        _host.BeginInvoke(Sub()
                              If Not _list.Focused Then
                                  Hide()
                                  EnforceRestriction()
                              End If
                          End Sub)

    End Sub

    ' Kapag RestrictToList: burahin ang textbox kung ang laman ay wala sa listahan.
    ' Ang existing na blangko-check sa Save ng bawat form ang magiging harang.
    Private Sub EnforceRestriction()

        If Not RestrictToList Then Return
        If _rows.Count = 0 Then Return   ' wala pang na-load na items — huwag galawin

        Dim term As String = _textBox.Text.Trim()
        If term = "" Then Return

        Dim valid As Boolean = _rows.Any(Function(row) FilterColumnIndex < row.Length AndAlso
            String.Equals(row(FilterColumnIndex), term, StringComparison.OrdinalIgnoreCase))

        If Not valid Then
            _suppress = True
            _textBox.Text = ""
            _suppress = False
        End If

    End Sub

#End Region

#Region "Selection"

    Private Sub ApplySelection()

        If _list.SelectedIndex < 0 Then
            If _list.Items.Count = 0 Then
                Return
            End If
            _list.SelectedIndex = 0
        End If

        Dim row As String() = DirectCast(_list.SelectedItem, String())

        _suppress = True
        If FilterColumnIndex < row.Length Then
            _textBox.Text = row(FilterColumnIndex)
        End If
        _suppress = False

        Hide()

        RaiseEvent ItemPicked(Me, New SuggestionPickedEventArgs(row))

    End Sub

    Private Sub Hide()
        _list.Visible = False
        _list.Items.Clear()
    End Sub

#End Region

#Region "Drawing"

    Private Sub List_DrawItem(sender As Object, e As DrawItemEventArgs)

        If e.Index < 0 Then
            Return
        End If

        Dim row As String() = DirectCast(_list.Items(e.Index), String())

        Dim isSelected As Boolean =
            (e.State And DrawItemState.Selected) = DrawItemState.Selected

        Dim backColor As Color =
            If(isSelected, Color.FromArgb(217, 236, 255), Color.White)

        Using b As New SolidBrush(backColor)
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using

        Dim textRect As New Rectangle(
            e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height)

        'Unang column: bold at itim. Mga sumunod: gray, pinagdugtong.
        Dim main As String = If(row.Length > 0, row(0), "")
        Dim rest As String = String.Join("   ", row.Skip(1).Where(Function(v) v <> ""))

        TextRenderer.DrawText(
            e.Graphics, main, _mainFont, textRect,
            Color.FromArgb(20, 20, 20),
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)

        If rest <> "" Then

            Dim mainWidth As Integer =
                TextRenderer.MeasureText(e.Graphics, main, _mainFont).Width

            Dim restRect As New Rectangle(
                textRect.X + mainWidth + 10, textRect.Y,
                textRect.Width - mainWidth - 10, textRect.Height)

            If restRect.Width > 20 Then
                TextRenderer.DrawText(
                    e.Graphics, rest, _restFont, restRect,
                    Color.FromArgb(120, 124, 130),
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                    TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
            End If

        End If

    End Sub

#End Region

    Private Sub CleanUp()
        _mainFont.Dispose()
        _restFont.Dispose()
    End Sub

End Class
