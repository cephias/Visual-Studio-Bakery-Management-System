Imports System.Data.OleDb
Public Class Form2
    Private conn As New OleDbConnection
    Private cmd As New OleDbCommand
    Private da As New OleDbDataAdapter
    Private dt As New DataTable

    ' Form Load Event
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set up database connection
        conn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Downloads\Project\Bakery\bin\Debug\net6.0-windows\Bakery Database.accdb"
        LoadData()

        ' Configure form appearance
        Me.Text = "Sales"
        Me.BackColor = Color.Turquoise
    End Sub

    ' Load data into DataGridView
    Private Sub LoadData()
        Try
            conn.Open()
            dt.Clear()
            da = New OleDbDataAdapter("SELECT * FROM Sales", conn)
            da.Fill(dt)
            DataGridView1.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    ' Save Button Click
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If ValidateInputs() Then
                conn.Open()
                ' Fixed INSERT query with proper MS Access parameter syntax
                Dim query As String = "INSERT INTO Sales (Product, Quantity, Size, Customization, Price) VALUES (?, ?, ?, ?, ?)"
                cmd = New OleDbCommand(query, conn)

                cmd.Parameters.AddWithValue("?", txtProduct.Text)
                cmd.Parameters.AddWithValue("?", txtQuantity.Text)
                cmd.Parameters.AddWithValue("?", txtSize.Text)
                cmd.Parameters.AddWithValue("?", txtCustomization.Text)
                cmd.Parameters.AddWithValue("?", CDec(txtPrice.Text))

                cmd.ExecuteNonQuery()
                MessageBox.Show("Record saved successfully!")
                ClearInputs()
                LoadData()
            End If
        Catch ex As Exception
            MessageBox.Show("Error saving record: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Update Button Click
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If DataGridView1.SelectedRows.Count > 0 And ValidateInputs() Then
                conn.Open()
                Dim id As Integer = CInt(DataGridView1.SelectedRows(0).Cells(0).Value)
                ' Fixed UPDATE query with proper MS Access parameter syntax
                Dim query As String = "UPDATE Sales SET Product=?, Quantity=?, Size=?, Customization=?, Price=? WHERE ID=?"
                cmd = New OleDbCommand(query, conn)

                cmd.Parameters.AddWithValue("?", txtProduct.Text)
                cmd.Parameters.AddWithValue("?", txtQuantity.Text)
                cmd.Parameters.AddWithValue("?", txtSize.Text)
                cmd.Parameters.AddWithValue("?", txtCustomization.Text)
                cmd.Parameters.AddWithValue("?", CDec(txtPrice.Text))
                cmd.Parameters.AddWithValue("?", id)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Record updated successfully!")
                LoadData()
            End If
        Catch ex As Exception
            MessageBox.Show("Error updating record: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Delete Button Click
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If DataGridView1.SelectedRows.Count > 0 Then
                If MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete",
                                 MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    conn.Open()
                    Dim id As Integer = CInt(DataGridView1.SelectedRows(0).Cells(0).Value)
                    cmd = New OleDbCommand("DELETE FROM Sales WHERE ID=?", conn)
                    cmd.Parameters.AddWithValue("?", id)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record deleted successfully!")
                    LoadData()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting record: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Clear Button Click
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    ' Exit Button Click
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MessageBox.Show("Are you sure you want to exit?", "Confirm Exit",
                          MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    ' Clear input fields
    Private Sub ClearInputs()
        txtProduct.Clear()
        txtQuantity.Clear()
        txtSize.Clear()
        txtCustomization.Clear()
        txtPrice.Clear()
        txtProduct.Focus()
    End Sub

    ' Validate input fields
    Private Function ValidateInputs() As Boolean
        If String.IsNullOrEmpty(txtProduct.Text) Or
           String.IsNullOrEmpty(txtQuantity.Text) Or
           String.IsNullOrEmpty(txtSize.Text) Or
           String.IsNullOrEmpty(txtPrice.Text) Then
            MessageBox.Show("Please fill in all required fields")
            Return False
        End If

        Dim price As Decimal
        If Not Decimal.TryParse(txtPrice.Text, price) Then
            MessageBox.Show("Please enter a valid price")
            Return False
        End If

        Return True
    End Function
End Class