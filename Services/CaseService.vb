Imports Microsoft.Data.SqlClient
Imports Visual_Basic_Demo.Data
Imports Visual_Basic_Demo.Logging


Namespace Services
    Public Class CaseService
        Private ReadOnly _dbLog As New DbLogger()
        Private ReadOnly _fileLog As New FileLogger()

        Public Sub UpdatCase(caseId As Integer, fromStatus As String, toStatus As String, newNote As String, userName As String)
            ValidateTransition(fromStatus, toStatus)

            Dim updateSql As String =
                "UPDATE [Case]
                SET Status=@status, Note=@note, UpdatedAt=SYSDATETIME()
                WHERE CaseId=@id;"

            Dim auditSql As String =
                "INSERT INTO AuditLog(Entity, EntityId, Action, Detail, UserName) VALUES(@e,@id,@a,@d,@u);"

            Using conn = Db.OpenConn()
                Using tran = conn.BeginTransaction()
                    Try
                        '1) Update Case
                        Using cmd As New SqlCommand(updateSql, conn, tran)
                            cmd.Parameters.AddWithValue("@status", toStatus)
                            cmd.Parameters.AddWithValue("@note", If(String.IsNullOrWhiteSpace(newNote), CType(DBNull.Value, Object), newNote))
                            cmd.Parameters.AddWithValue("@id", caseId)
                            Dim n = cmd.ExecuteNonQuery()
                            If n <> 1 Then
                                Throw New InvalidOperationException("Update failed rows affected: " & n)
                            End If
                        End Using

                        '2) Audit
                        Dim detail = $"Status: {fromStatus} -> {toStatus}; NotChanged={Not String.IsNullOrWhiteSpace(newNote)}"
                        Using cmd As New SqlCommand(auditSql, conn, tran)
                            cmd.Parameters.AddWithValue("@e", "Case")
                            cmd.Parameters.AddWithValue("@id", caseId)
                            cmd.Parameters.AddWithValue("@a", If(fromStatus = toStatus, "Update", "StatusChange"))
                            cmd.Parameters.AddWithValue("@d", detail)
                            cmd.Parameters.AddWithValue("@u", userName)
                            cmd.ExecuteNonQuery()
                        End Using

                        tran.Commit()
                    Catch ex As Exception
                        tran.Rollback()

                        Try
                            _dbLog.Audit("System", caseId, "Error", ex.Message, userName)

                        Catch
                            ' ignore db log failure


                        End Try
                        _fileLog.Error($"UpdateCase failed. caseId={caseId}", ex)
                        Throw

                    End Try
                End Using
            End Using

        End Sub


        Private Sub ValidateTransition(fromStatus As String, toStatus As String)
            If String.IsNullOrWhiteSpace(fromStatus) OrElse String.IsNullOrWhiteSpace(toStatus) Then
                Throw New ArgumentException("Status must not be empty.")
            End If

            If fromStatus = "Released" AndAlso toStatus <> "Released" Then
                Throw New InvalidOperationException("Released cases cannt be reverted.")
            End If

            Dim allowed As New Dictionary(Of String, HashSet(Of String)) From {
                {"Draft", New HashSet(Of String) From {"Draft", "Checked"}},
                {"Checked", New HashSet(Of String) From {"Checked", "Released"}},
                {"Released", New HashSet(Of String) From {"Released"}}
                }
            If Not allowed.ContainsKey(fromStatus) OrElse Not allowed(fromStatus).Contains(toStatus) Then
                Throw New InvalidOperationException($"Invalid transition: {fromStatus} -> {toStatus}")
            End If
        End Sub

    End Class
End Namespace