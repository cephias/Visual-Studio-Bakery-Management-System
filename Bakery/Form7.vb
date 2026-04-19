Imports System.Data.OleDb
Imports System.Windows.Forms.Design
Public Class Form7
    Dim cmd As OleDbCommand
    Dim sql As String
    Dim dr As OleDbDataReader
    Public Sub LoadData()
        Try
            ConB()
            sql = "Select * From Orders"
            cmd = New OleDbCommand(sql, conn)
            dr = cmd.ExecuteReader()
            DataGridView1.Rows.Clear()

            Do While dr.Read = True
                DataGridView1.Rows.Add(dr(0), dr(1), dr(2), dr(3), dr(4), dr(5), dr(6))
            Loop
        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim iExit As DialogResult
        iExit = MessageBox.Show("Confirm if you want to exit", "Datagridview System", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If iExit = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Form7_Load(sender As Object, e As EventArgs)
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim Product, Quantity, Size, Customizatin, Price, DueDate As String


            Product = TextBox1.Text
            Quantity = TextBox2.Text
            Size = TextBox3.Text
            Customizatin = TextBox4.Text
            Price = TextBox5.Text
            DueDate = TextBox6.Text



            sql = "Insert Into Orders(Product,Quantity,Size,Customization,Price,DueDate)Values(?,?,?,?,?,?)"
            ConB()
            cmd = New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("?", TextBox1.Text)
            cmd.Parameters.AddWithValue("?", TextBox2.Text)
            cmd.Parameters.AddWithValue("?", TextBox3.Text)
            cmd.Parameters.AddWithValue("?", TextBox4.Text)
            cmd.Parameters.AddWithValue("?", TextBox5.Text)
            cmd.Parameters.AddWithValue("?", TextBox6.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Order placed")
            LoadData()
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()
            TextBox4.Clear()
            TextBox5.Clear()
            TextBox6.Clear()

            TextBox1.Focus()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()

        TextBox1.Focus()
    End Sub


End Class