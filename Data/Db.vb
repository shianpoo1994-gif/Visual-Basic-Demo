Imports System.Configuration
Imports Microsoft.Data.SqlClient


Namespace Data
    Public Module Db
        Public Function OpenConn() As SqlConnection
            Dim cs = ConfigurationManager.ConnectionStrings("DemoDb").ConnectionString
            Dim conn As New SqlConnection(cs)
            conn.Open()
            Return conn
        End Function
    End Module
End Namespace