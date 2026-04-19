Imports System.Data.OleDb

Public Class Form9
    Dim cmd As OleDbCommand
    Dim sql As String
    Dim dr As OleDbDataReader
    Dim adapter As OleDbDataAdapter
    Dim dt As New DataTable

    ' Method to load data from the Inventory table into the DataGridView
    Public Sub LoadData()
        Try
            ConB() ' Establish connection
            sql = "Select * From Inventory"
            adapter = New OleDbDataAdapter(sql, conn)
            dt.Clear()
            adapter.Fill(dt)
            DataGridView2.DataSource = dt ' Bind DataGridView to DataTable
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Method triggered when form is loaded
    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData() ' Load data when form loads
    End Sub

    ' Button to save any changes made to the DataGridView
    Private Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Try
            ' Create an OleDbCommandBuilder to generate SQL commands for updates
            Dim cb As New OleDbCommandBuilder(adapter)
            adapter.Update(dt) ' Save changes from DataTable to the database
            MessageBox.Show("Changes saved successfully.")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try
            If DataGridView2.SelectedRows.Count > 0 Then

                DataGridView2.Rows.RemoveAt(DataGridView2.SelectedRows(0).Index)
                Dim cb As New OleDbCommandBuilder(adapter)
                adapter.Update(dt)
                MessageBox.Show("Record deleted successfully.")
            Else
                MessageBox.Show("Please select a row to delete.")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub ButtonExit_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim iExit As DialogResult
        iExit = MessageBox.Show("Confirm if you want to exit", "Datagridview System", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If iExit = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
