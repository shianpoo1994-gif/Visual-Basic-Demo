Imports Microsoft.Data.SqlClient
Imports Visual_Basic_Demo.Data

Namespace Logging
    Public Class DbLogger
        Public Sub Audit(entityName As String, entityId As Integer, actionName As String, detail As String, userName As String)
            Dim sql =
                "INSERT INTO AuditLog(Entity, EntityId, Action, Detail, UserName)
                 VALUES(@e, @id, @a, @d, @u);"

            Using conn = Db.OpenConn()
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@e", entityName)
                    cmd.Parameters.AddWithValue("@id", entityId)
                    cmd.Parameters.AddWithValue("@a", actionName)
                    cmd.Parameters.AddWithValue("@d", If(detail, CType(DBNull.Value, Object)))
                    cmd.Parameters.AddWithValue("@u", If(userName, CType(DBNull.Value, Object)))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        End Sub
    End Class
End Namespace