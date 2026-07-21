Imports System.Data.SqlClient
Imports System.Diagnostics

Module Module1


    'Global Variables
    Public cnMain As String = "Data Source=192.171.11.249 ;Initial Catalog= HPCommon;Integrated Security=False;TrustServerCertificate=True;UID=sapdb;PWD=sapdb"
    Public cnTest As String = "Data Source=172.30.0.129; Initial Catalog=HPCommon; Integrated Security= False;TrustServerCertificate=True; UID= sapdb; Pwd= sapdb"
    Public cnSap As String = "Data Source=172.30.0.17;Initial Catalog= HPCommon;Integrated Security=False;TrustServerCertificate=True;UID=sapdb;PWD=sapdb"
    Public cnLogin As String = "Data Source=192.171.10.51;Initial Catalog= HPCommon;Integrated Security=False;TrustServerCertificate=True;UID=sapdb;PWD=sapdb"
    Public cnHist As String = "Data Source=192.171.11.106;Initial Catalog= db_MacroHealth;Integrated Security=False;TrustServerCertificate=True;UID=sapdb;PWD=sapdb"
    Public cnHistTest As String = "Data Source=192.171.11.106;Initial Catalog= db_MacroHealth_DevEnv;Integrated Security=False;TrustServerCertificate=True;UID=sapdb;PWD=sapdb"

    Public isDebug As Boolean = False 'Set to true to enable debug mode, which will use the test database and show additional debug information

    'Global User Variables
    Public vUserID As String = ""
    Public vEmpName As String = ""
    Public vWhsCode As String = ""
    Public vWhsName As String = ""
    Public vDept As String = ""
    Public vAccessType As String = ""
    Public vAccessStatus As String = ""
    Public vVersionNum As String = My.Application.Info.Version.Major & "." & My.Application.Info.Version.Minor & "." & My.Application.Info.Version.Build

    'Branch na natukoy base sa IP gateway (para sa LABORATORY at USER)
    Public vBranchCode As String = ""
    Public vBranchName As String = ""

End Module
