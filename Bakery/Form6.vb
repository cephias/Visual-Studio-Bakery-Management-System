Imports System.Data.OleDb
Imports System.Windows.Forms.Design
Public Class Form6
    Dim cmd As OleDbCommand
    Dim sql As String
    Dim dr As OleDbDataReader
    Public Sub LoadData()
        Try
            ConB()
            sql = "Select * From Inventory"
            cmd = New OleDbCommand(sql, conn)
            dr = cmd.ExecuteReader()
            DataGridView1.Rows.Clear()

            Do While dr.Read = True
                DataGridView1.Rows.Add(dr(0), dr(1), dr(2))
            Loop
        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try

    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim iExit As DialogResult
        iExit = MessageBox.Show("Confirm if you want to exit", "Datagridview System", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If iExit = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs)
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim Item, Quantity As String
            Item = TextBox1.Text
            Quantity = TextBox2.Text

            sql = "Insert into Inventory(Item,Quantity)Values(?,?)"
            ConB()
            cmd = New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("?", TextBox1.Text)
            cmd.Parameters.AddWithValue("?", TextBox2.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Record added")
            LoadData()
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox1.Focus()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form9.Show()
    End Sub
End Class