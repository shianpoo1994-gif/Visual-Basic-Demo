Imports System.IO
Imports System.Text

Namespace Logging
    Public Class FileLogger
        Private ReadOnly _logDir As String

        Public Sub New()
            _logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DemoVisualBasic",
                "logs"
                )
            Directory.CreateDirectory(_logDir)
        End Sub

        Public Sub Info(message As String, ex As Exception)
            WriteLine("ERROR", message, ex)
        End Sub

        Public Sub [Error](message As String, ex As Exception)
            WriteLine("ERROR", message, ex)
        End Sub

        Private Sub WriteLine(level As String, message As String, ex As Exception)
            Dim filePath = Path.Combine(_logDir, $"app-{DateTime.Now:yyyyMMdd}.log")
            Using sw As New StreamWriter(filePath, True, Encoding.UTF8)
                sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}")
                If ex IsNot Nothing Then
                    sw.WriteLine(ex.ToString())
                End If
            End Using
        End Sub

    End Class
End Namespace