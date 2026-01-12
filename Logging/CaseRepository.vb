Imports System.ComponentModel.DataAnnotations
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports Visual_Basic_Demo.Data


Namespace Data
    Public Class CaseDto
        Public Property CaseId As Integer
        Public Property InvoiceNo As String
        Public Property CustomerName As String
        Public Property Amount As Decimal
        Public Property Currency As String
        Public Property IssueDate As Date
        Public Property Status As String
        Public Property Note As String
        Public Property UpdatedAt As DateTime

    End Class

    Public Class CaseRepository
        Public Function SearchCases(customerName As String, invoiceNo As String, status As String) As DataTable
            Dim dt As New DataTable()

            Dim sql As String =
           "SELECT c.CaseId,
        i.InvoiceNo,
        cu.[Name] AS CustomerName,
        i.Amount,
        i.Currency,
        i.IssueDate,
        c.[Status],
        c.Note,
        c.UpdatedAt
 FROM [dbo].[Case] AS c
 JOIN [dbo].[Invoice] AS i ON c.InvoiceId = i.InvoiceId
 JOIN [dbo].[Customer] AS cu ON i.CustomerId = cu.CustomerId
 WHERE (@customerName IS NULL OR cu.[Name] LIKE @customerName)
   AND (@invoiceNo   IS NULL OR i.InvoiceNo LIKE @invoiceNo)
   AND (@status      IS NULL OR c.[Status] = @status)
 ORDER BY c.UpdatedAt DESC;"

            Using conn = Db.OpenConn()
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@customerName", If(String.IsNullOrWhiteSpace(customerName), CType(DBNull.Value, Object), "%" & customerName & "%"))
                    cmd.Parameters.AddWithValue("@invoiceNo", If(String.IsNullOrWhiteSpace(invoiceNo), CType(DBNull.Value, Object), "%" & invoiceNo & "%"))
                    cmd.Parameters.AddWithValue("@status", If(String.IsNullOrWhiteSpace(status), CType(DBNull.Value, Object), "%" & status & "%"))

                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using


                End Using
            End Using
            Return dt
        End Function

        Public Function GetCaseById(caseId As Integer) As CaseDto
            Dim sql As String =
                "SELECT c.CaseId, i.invoiceNo, cu.Name AS CustomerName, i.Amount, i.Currency, i.issueDate, c.Status, c.Note, c.UpdatedAt
                 FROM [Case] c
                 JOIN Invoice i ON c.InvoiceId = i.InvoiceId
                 JOIN Customer cu ON i.CustomerId = cu.CustomerId
                 WHERE c.CaseId = @id;"

            Using conn = Db.OpenConn()
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", caseId)
                    Using r = cmd.ExecuteReader()
                        If Not r.Read() Then
                            Throw New KeyNotFoundException("Case not found: " & caseId)
                        End If

                        Dim dto As New CaseDto() With {
                        .CaseId = CInt(r("CaseId")),
                        .InvoiceNo = CStr(r("InvoicNo")),
                        .CustomerName = CStr(r("CustomerName")),
                        .Amount = CDec(r("Amount")),
                        .Currency = CStr(r("Currency")),
                        .IssueDate = CDate(r("IsueDate")),
                        .Status = CStr(r("Status")),
                        .Note = If(IsDBNull(r("Note")), Nothing, CStr(r("Note"))),
                        .UpdatedAt = CDate(r("UpdatedAt"))
                        }
                        Return dto
                    End Using
                End Using
            End Using

        End Function
    End Class
End Namespace