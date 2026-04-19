Imports System.Data.OleDb

Public Class Form11
    Private conn As New OleDbConnection
    Private cmd As New OleDbCommand
    Private cartItems As New List(Of String)
    Private listBox1 As New ListBox  ' Cart display

    Private Sub Form11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set form properties
        Me.Text = "Cupcake Sales"
        Me.Size = New Size(800, 600)

        ' Initialize database connection
        conn.ConnectionString = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\User\Downloads\Project\Bakery\bin\Debug\net6.0-windows\Bakery Database.accdb"

        ' Set up the ListBox for cart
        listBox1.Location = New Point(580, 50)
        listBox1.Size = New Size(200, 400)
        Me.Controls.Add(listBox1)

        ' Set up Labels
        Dim lblCupcake As New Label
        lblCupcake.Text = "Cupcake"
        lblCupcake.Location = New Point(360, 20)
        lblCupcake.AutoSize = True
        Me.Controls.Add(lblCupcake)

        ' Set up PictureBox
        Dim picCupcake As New PictureBox
        picCupcake.Size = New Size(100, 100)
        picCupcake.Location = New Point(320, 50)
        picCupcake.SizeMode = PictureBoxSizeMode.StretchImage
        picCupcake.Image = My.Resources.cupcake  ' Make sure to add cupcake image to resources
        picCupcake.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(picCupcake)

        ' Set up Buttons
        Dim btnAddToCart As New Button
        btnAddToCart.Text = "Add to cart"
        btnAddToCart.Location = New Point(320, 170)
        btnAddToCart.Size = New Size(100, 30)
        AddHandler btnAddToCart.Click, AddressOf AddToCart_Click
        Me.Controls.Add(btnAddToCart)

        Dim btnRemove As New Button
        btnRemove.Text = "remove"
        btnRemove.Location = New Point(320, 210)
        btnRemove.Size = New Size(100, 30)
        AddHandler btnRemove.Click, AddressOf btnRemove_Click
        Me.Controls.Add(btnRemove)

        Dim btnSave As New Button
        btnSave.Text = "save"
        btnSave.Location = New Point(320, 250)
        btnSave.Size = New Size(100, 30)
        AddHandler btnSave.Click, AddressOf Save_Click
        Me.Controls.Add(btnSave)
    End Sub

    Private Sub AddToCart_Click(sender As Object, e As EventArgs)
        cartItems.Add("Cupcake - $3.99")
        UpdateCartDisplay()
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs)
        If listBox1.SelectedIndex >= 0 Then
            cartItems.RemoveAt(listBox1.SelectedIndex)
            UpdateCartDisplay()
        End If
    End Sub

    Private Sub Save_Click(sender As Object, e As EventArgs)
        Try
            If cartItems.Count > 0 Then
                conn.Open()

                For Each item In cartItems
                    ' Insert each cart item into the database
                    Dim query As String = "INSERT INTO Sales (Product, Price, SaleDate) VALUES (?, ?, ?)"
                    cmd = New OleDbCommand(query, conn)

                    cmd.Parameters.AddWithValue("?", "Cupcake")
                    cmd.Parameters.AddWithValue("?", 3.99)
                    cmd.Parameters.AddWithValue("?", DateTime.Now)

                    cmd.ExecuteNonQuery()
                Next

                MessageBox.Show("Sale(s) saved successfully!")
                cartItems.Clear()
                UpdateCartDisplay()
            Else
                MessageBox.Show("Cart is empty. Please add items before saving.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error saving sale: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub UpdateCartDisplay()
        listBox1.Items.Clear()
        For Each item In cartItems
            listBox1.Items.Add(item)
        Next
    End Sub
End Class