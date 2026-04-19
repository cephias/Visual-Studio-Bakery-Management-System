Imports System.Data.OleDb
Public Class Form3
    Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Downloads\Project\Bakery\bin\Debug\net6.0-windows\Bakery Database.accdb"
    Dim connection As New OleDbConnection(connectionString)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try

            connection.Open()


            Dim insertSQL As String = "INSERT INTO Logins (Username, PIN, Email, [Phone no]) VALUES (?, ?, ?, ?)"
            Dim myCommand As New OleDbCommand(insertSQL, connection)


            myCommand.Parameters.AddWithValue("?", TextBox1.Text)
            myCommand.Parameters.AddWithValue("?", TextBox2.Text)
            myCommand.Parameters.AddWithValue("?", TextBox3.Text)
            myCommand.Parameters.AddWithValue("?", TextBox4.Text)


            Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()
            MessageBox.Show(rowsAffected.ToString() & " Registration complete.")
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()
            TextBox4.Clear()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally

            connection.Close()
        End Try
    End Sub
End Class