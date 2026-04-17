Imports System.Windows.Forms

Public Class HelpDialog
    Inherits Form

    Private helpTextBox As TextBox

    Public Sub New()
        Me.Text = "Rab Android - Help"
        Me.Size = New Drawing.Size(600, 600)
        Me.StartPosition = FormStartPosition.CenterParent
        helpTextBox = New TextBox()
        helpTextBox.Multiline = True
        helpTextBox.ReadOnly = True
        helpTextBox.ScrollBars = ScrollBars.Vertical
        helpTextBox.Dock = DockStyle.Fill
        helpTextBox.Font = New Drawing.Font("Arial", 11, Drawing.FontStyle.Regular)
        ' Load help text from file at runtime (only from output directory)
        Dim helpFile As String = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HelpDialog.txt")
        If System.IO.File.Exists(helpFile) Then
            helpTextBox.Text = System.IO.File.ReadAllText(helpFile)
        Else
            helpTextBox.Text = "Help file not found."
        End If
        Me.Controls.Add(helpTextBox)
    End Sub
End Class
''''''''
