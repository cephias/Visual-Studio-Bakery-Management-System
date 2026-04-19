Imports System.Windows.Forms.VisualStyles.VisualStyleElement


Imports System.Windows.Forms

Public Class Form10
    Private cart As New DataTable
    Private totalAmount As Decimal

    Public Sub New()
        ' Initialize the form components
        InitializeComponent()
        InitializeCart()
        LoadProducts()
    End Sub

    Private Sub InitializeCart()
        ' Set up the DataTable for the cart
        cart.Columns.Add("Product", GetType(String))
        cart.Columns.Add("Quantity", GetType(Integer))
        cart.Columns.Add("Price", GetType(Decimal))
        cart.Columns.Add("Total", GetType(Decimal))

        DataGridView1.DataSource = cart
    End Sub

    Private Sub LoadProducts()
        ' Load products into the ComboBox (in a real application, this could come from a database)
        ComboBox1.Items.Add(New BakeryProduct("Bread", 1.5D))
        ComboBox1.Items.Add(New BakeryProduct("Croissant", 2D))
        ComboBox1.Items.Add(New BakeryProduct("Cake", 15D))
        ComboBox1.Items.Add(New BakeryProduct("Cookies", 0.5D))
    End Sub

    Private Sub ButtonAddToCart_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Add selected product to the cart
        Dim selectedProduct As BakeryProduct = CType(ComboBox1.SelectedItem, BakeryProduct)
        Dim quantity As Integer

        If selectedProduct IsNot Nothing AndAlso Integer.TryParse(TextBox1.Text, quantity) AndAlso quantity > 0 Then
            Dim total As Decimal = selectedProduct.Price * quantity
            cart.Rows.Add(selectedProduct.Name, quantity, selectedProduct.Price, total)
            totalAmount += total
            Label1.Text = $"Total Amount: {totalAmount:C}"
            TextBox1.Clear()
        Else
            MessageBox.Show("Please select a product and enter a valid quantity.")
        End If
    End Sub

    Private Sub ButtonFinalizeSale_Click(sender As Object, e As EventArgs)
        ' Finalize the sale (in a real application, this would include saving to a database)
        If cart.Rows.Count > 0 Then
            MessageBox.Show($"Sale finalized! Total Amount: {totalAmount:C}")
            cart.Clear()
            totalAmount = 0
            Label1.Text = "Total Amount: $0.00"
        Else
            MessageBox.Show("No items in the cart to finalize the sale.")
        End If
    End Sub

    Private Sub ButtonClearCart_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' Clear the cart
        cart.Clear()
        totalAmount = 0
        Label2.Text = "Total Amount: $0.00"
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class

Public Class BakeryProduct
    Public Property Name As String
    Public Property Price As Decimal

    Public Sub New(name As String, price As Decimal)
        Me.Name = name
        Me.Price = price
    End Sub

    Public Overrides Function ToString() As String
        Return Name ' Display the product name in the ComboBox
    End Function
End Class