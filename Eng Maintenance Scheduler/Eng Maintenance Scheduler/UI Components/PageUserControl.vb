Imports System.Windows.Forms

''' <summary>
''' Base class for pages hosted inside frmMain.pnlPageHost.
''' Drag controls freely in the Designer — use Anchor for resize behavior.
''' </summary>
Public Class PageUserControl
    Inherits UserControl

    Public Sub New()

        Me.AutoScaleMode = AutoScaleMode.None
        Me.BackColor = Color.White
        Me.DoubleBuffered = True
        Me.Size = New Size(800, 450)

    End Sub

    ''' <summary>
    ''' Tinatawag ng frmMain tuwing ipinapakita ang page. I-override ito ng
    ''' bawat page para mag-(re)load ng data. Default: walang ginagawa.
    ''' </summary>
    Public Overridable Sub ReloadPage()
    End Sub

End Class
