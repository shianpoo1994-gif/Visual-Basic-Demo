Imports System.IO
Imports System.Net.Mail
Imports System.Runtime.Serialization
Imports System.Text
Imports System.Windows.Forms
Imports Visual_Basic_Demo.Data
Imports Visual_Basic_Demo.Logging


Namespace UI
    Public Class MainForm
        Inherits Form

        Private ReadOnly _repo As New CaseRepository()
        Private ReadOnly _fileLog As New FileLogger()

        Private txtCustomer As TextBox
        Private txtInvoiceNo As TextBox
        Private cmbStatus As ComboBox
        Private btnSearch As Button
        Private btnEdit As Button
        Private btnExport As Button
        Private dgv As DataGridView
        Private lblCount As Label

        Public Sub New()
            Me.Text = "Demo Visual Basic - Case & Invoice Manager(VB.NET WinForms)"
            Me.Width = 1200
            Me.Height = 700
            Me.StartPosition = FormStartPosition.CenterScreen

            BuildUi()
        End Sub


        Private Sub BuildUi()
            Dim panel As New Panel With {.Dock = DockStyle.Top, .Height = 90}
            Me.Controls.Add(panel)

            Dim lbl1 As New Label With {.Text = "Customer:", .Left = 12, .Top = 15, .AutoSize = True}
            txtCustomer = New TextBox With {.Left = 90, .Top = 12, .Width = 220}

            Dim lbl2 As New Label With {.Text = "InvoiceNo:", .Left = 330, .Top = 15, .AutoSize = True}
            txtInvoiceNo = New TextBox With {.Left = 410, .Top = 12, .Width = 180}

            Dim lbl3 As New Label With {.Text = "Status:", .Left = 610, .Top = 15, .AutoSize = True}
            cmbStatus = New ComboBox With {.Left = 665, .Top = 12, .Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList}
            cmbStatus.Items.AddRange(New Object() {"", "Draft", "Checked", "Released"})
            cmbStatus.SelectedIndex = 0

            btnSearch = New Button With {.Text = "Search:", .Left = 840, .Top = 10, .Width = 100, .Height = 30}
            AddHandler btnSearch.Click, AddressOf OnEdit

            btnExport = New Button With {.Text = "Export CSV", .Left = 1080, .Top = 10, .Width = 100, .Height = 30}
            AddHandler btnExport.Click, AddressOf OnExport

            lblCount = New Label With {.Text = "Rows: 0", .Left = 12, .Top = 52, .AutoSize = True}

            panel.Controls.AddRange(New Control() {lbl1, txtCustomer, lbl2, txtInvoiceNo, lbl3, cmbStatus, btnSearch, btnEdit, btnExport, lblCount})

            dgv = New DataGridView With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            }

            Me.Controls.Add(dgv)
            OnSearch(Me, EventArgs.Empty)


        End Sub

        Private Sub OnSearch(sender As Object, e As EventArgs)
            Try
                Dim Status = CStr(cmbStatus.SelectedItem)
                Dim dt = _repo.SearchCases(txtCustomer.Text, txtInvoiceNo.Text, Status)
                dgv.DataSource = dt
                lblCount.Text = $"Rows: {dt.Rows.Count}"
            Catch ex As Exception
                _fileLog.Error("Search failed:", ex)
                MessageBox.Show("Search failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub OnEdit(sender As Object, e As EventArgs)
            Try
                If dgv.CurrentRow Is Nothing Then
                    MessageBox.Show("Please select a row first.")
                    Return
                End If

                Dim caseId As Integer = CInt(dgv.CurrentRow.Cells("CaseId").Value)

                Using f As New EditCaseForm(caseId)
                    If f.ShowDialog(Me) = DialogResult.OK Then
                        OnSearch(Me, EventArgs.Empty)
                    End If
                End Using
            Catch ex As Exception
                _fileLog.Error("Edit open failed.", ex)
                MessageBox.Show("Edit failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub OnExport(sender As Object, e As EventArgs)
            If dgv.DataSource Is Nothing OrElse dgv.Rows.Count = 0 Then
                MessageBox.Show("Nothing to Export.")
                Return
            End If

            Using sfd As New SaveFileDialog()
                sfd.Filter = "CSV (*.csv)|*.csv"
                sfd.FileName = $"cases-{DateTime.Now:yyyyMMdd-HHmm}.csv"
                If sfd.ShowDialog(Me) = DialogResult.OK Then
                    Try
                        ExportDataGridViewToCsv(dgv, sfd.FileName)
                        MessageBox.Show("Exported: " & sfd.FileName)
                    Catch ex As Exception
                        _fileLog.Error("Export failed.", ex)
                        MessageBox.Show("Export failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    End Try
                End If
            End Using
        End Sub

        Private Sub ExportDataGridViewToCsv(grid As DataGridView, filePath As String)
            Using sw As New StreamWriter(filePath, False, Encoding.UTF8)
                'header
                Dim headers As New List(Of String)
                For Each c As DataGridViewColumn In grid.Columns
                    headers.Add(EscapeCsv(c.HeaderText))
                Next
                sw.WriteLine(String.Join(",", headers))

                ' rows
                For Each row As DataGridViewRow In grid.Rows
                    If row.IsNewRow Then Continue For
                    Dim values As New List(Of String)
                    For Each c As DataGridViewColumn In grid.Columns
                        Dim v = row.Cells(c.Index).Value
                        values.Add(EscapeCsv(If(v Is Nothing, "", v.ToString())))
                    Next
                    sw.WriteLine(String.Join(",", values))
                Next
            End Using
        End Sub

        Private Function EscapeCsv(s As String) As String
            If s Is Nothing Then Return """"""
            Dim t = s.Replace("""", """""")
            Return $"""{t}"""
        End Function
    End Class
End Namespace
