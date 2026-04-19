Imports System.Data.OleDb
Imports System.Data
Imports System.Configuration
Public Class Form1
    Dim connectionString As String = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Downloads\Project\Bakery\bin\Debug\net6.0-windows\Bakery Database.accdb"
    Dim connection As New OleDbConnection(connectionString)

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox1.Focus()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If TextBox1.Text = Nothing And TextBox2.Text = Nothing Then
            MessageBox.Show("Log Denied")
        Else
            Try
                connection.Open()
                Dim command As New OleDbCommand("SELECT COUNT(*) FROM Logins WHERE Username = @username AND Password = @password", connection)
                command.Parameters.AddWithValue("@username", TextBox1.Text)
                command.Parameters.AddWithValue("@password", TextBox2.Text)

                Dim userCount As Integer = Convert.ToInt32(command.ExecuteScalar())

                If userCount > 0 Then
                    TextBox1.Clear()
                    TextBox2.Clear()
                    Form8.Show()

                Else
                    MessageBox.Show("Invalid Username or Password")
                End If
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            Finally
                connection.Close()
            End Try
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub



    Private Sub AdminLoginToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AdminLoginToolStripMenuItem.Click
        Form4.Show()
    End Sub
End Class
