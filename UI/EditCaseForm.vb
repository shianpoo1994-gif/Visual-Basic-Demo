Imports System.Windows.Forms
Imports Visual_Basic_Demo.Data
Imports Visual_Basic_Demo.Services
Imports Visual_Basic_Demo.Logging

Namespace UI
    Public Class EditCaseForm
        Inherits Form

        Private ReadOnly _caseId As Integer
        Private ReadOnly _repo As New CaseRepository()
        Private ReadOnly _svc As New CaseService()
        Private ReadOnly _fileLog As New FileLogger()

        Private lblInfo As Label
        Private cmbStatus As ComboBox
        Private txtNote As TextBox
        Private btnSave As Button
        Private btnCancel As Button

        Private _fromStatus As String

        Public Sub New(caseId As Integer)
            _caseId = caseId
            Me.Text = $"Edit Case #{caseId}"
            Me.Width = 700
            Me.Height = 350
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            BuildUi()
            LoadData()
        End Sub

        Private Sub BuildUi()
            lblInfo = New Label With {.Left = 12, .Top = 12, .Width = 650, .Height = 60}

            Dim lblStatus As New Label With {.Text = "Status:", .Left = 12, .Top = 85, .AutoSize = True}
            cmbStatus = New ComboBox With {.Left = 80, .Top = 80, .Width = 180, .DropDownStyle = ComboBoxStyle.DropDownList}
            cmbStatus.Items.AddRange(New Object() {"Draft", "Checked", "Released"})

            Dim lblNote As New Label With {.Text = "Note:", .Left = 12, .Top = 125, .AutoSize = True}
            txtNote = New TextBox With {.Left = 80, .Top = 120, .Width = 580, .Height = 120, .Multiline = True, .ScrollBars = ScrollBars.Vertical}

            btnSave = New Button With {.Text = "Save", .Left = 480, .Top = 255, .Width = 80}
            btnCancel = New Button With {.Text = "Cancel", .Left = 580, .Top = 255, .Width = 80}

            AddHandler btnSave.Click, AddressOf OnSave
            AddHandler btnCancel.Click, Sub() Me.DialogResult = DialogResult.Cancel

            Me.Controls.AddRange(New Control() {lblInfo, lblStatus, cmbStatus, lblNote, txtNote, btnSave, btnCancel})

        End Sub

        Private Sub LoadData()
            Try
                Dim dto = _repo.GetCaseById(_caseId)
                _fromStatus = dto.Status

                lblInfo.Text =
                    $"Customer: {dto.CustomerName}
                    Invoice : {dto.InvoiceNo} | Amount: {dto.Amount} {dto.Currency} | IssuDate: {dto.IssueDate:yyyy-MM-dd}
                    UpdatedAt: {dto.UpdatedAt:yyyy-MM-dd HH:MM:ss}"

                cmbStatus.SelectedItem = dto.Status
                txtNote.Text = dto.Note
            Catch ex As Exception
                _fileLog.Error("LoadData failde:", ex)
                MessageBox.Show("Load failed:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.DialogResult = DialogResult.Cancel
            End Try
        End Sub

        Private Sub OnSave(sender As Object, e As EventArgs)
            Try
                Dim toStatus = CStr(cmbStatus.SelectedItem)
                Dim note = txtNote.Text
                Dim userName = Environment.UserName

                _svc.UpdatCase(_caseId, _fromStatus, toStatus, note, userName)

                Me.DialogResult = DialogResult.OK
            Catch ex As Exception
                _fileLog.Error("Save failed.", ex)
                MessageBox.Show("Save failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

    End Class
End Namespace
