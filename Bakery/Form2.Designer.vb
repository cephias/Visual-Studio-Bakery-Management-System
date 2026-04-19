<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form2))
        DataGridView1 = New DataGridView()
        btnSave = New Button()
        Panel1 = New Panel()
        btnUpdate = New Button()
        btnView = New Button()
        btnPrint = New Button()
        btnExit = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        Label2 = New Label()
        Label3 = New Label()
        txtProduct = New TextBox()
        txtQuantity = New TextBox()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        SaveToolStripMenuItem = New ToolStripMenuItem()
        PrintToolStripMenuItem = New ToolStripMenuItem()
        NewToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        Label4 = New Label()
        txtSize = New TextBox()
        Label5 = New Label()
        Label6 = New Label()
        txtCustomization = New TextBox()
        txtPrice = New TextBox()
        Label7 = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(1, 313)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.RowTemplate.Height = 33
        DataGridView1.Size = New Size(950, 249)
        DataGridView1.TabIndex = 0
        ' 
        ' btnSave
        ' 
        btnSave.FlatStyle = FlatStyle.Popup
        btnSave.Location = New Point(59, 80)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(112, 34)
        btnSave.TabIndex = 1
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(btnUpdate)
        Panel1.Controls.Add(btnView)
        Panel1.Controls.Add(btnPrint)
        Panel1.Controls.Add(btnExit)
        Panel1.Controls.Add(btnDelete)
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(btnSave)
        Panel1.Location = New Point(1040, 81)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(233, 445)
        Panel1.TabIndex = 4
        ' 
        ' btnUpdate
        ' 
        btnUpdate.FlatStyle = FlatStyle.Popup
        btnUpdate.Location = New Point(60, 21)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(112, 34)
        btnUpdate.TabIndex = 7
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnView
        ' 
        btnView.FlatStyle = FlatStyle.Popup
        btnView.Location = New Point(59, 137)
        btnView.Name = "btnView"
        btnView.Size = New Size(112, 34)
        btnView.TabIndex = 6
        btnView.Text = "View"
        btnView.UseVisualStyleBackColor = True
        ' 
        ' btnPrint
        ' 
        btnPrint.FlatStyle = FlatStyle.Popup
        btnPrint.Location = New Point(59, 315)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(112, 34)
        btnPrint.TabIndex = 5
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Red
        btnExit.FlatStyle = FlatStyle.Popup
        btnExit.Location = New Point(59, 383)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(112, 34)
        btnExit.TabIndex = 4
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.FlatStyle = FlatStyle.Popup
        btnDelete.Location = New Point(59, 251)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(112, 34)
        btnDelete.TabIndex = 3
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.Location = New Point(59, 193)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(112, 34)
        btnClear.TabIndex = 2
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(50, 112)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 25)
        Label2.TabIndex = 5
        Label2.Text = "Product"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(50, 171)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 25)
        Label3.TabIndex = 6
        Label3.Text = "Quantity"
        ' 
        ' txtProduct
        ' 
        txtProduct.Location = New Point(137, 106)
        txtProduct.Name = "txtProduct"
        txtProduct.Size = New Size(150, 31)
        txtProduct.TabIndex = 12
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Location = New Point(137, 165)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(150, 31)
        txtQuantity.TabIndex = 13
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(24, 24)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1318, 33)
        MenuStrip1.TabIndex = 19
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {SaveToolStripMenuItem, PrintToolStripMenuItem, NewToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(54, 29)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' SaveToolStripMenuItem
        ' 
        SaveToolStripMenuItem.Name = "SaveToolStripMenuItem"
        SaveToolStripMenuItem.Size = New Size(151, 34)
        SaveToolStripMenuItem.Text = "New"
        ' 
        ' PrintToolStripMenuItem
        ' 
        PrintToolStripMenuItem.Name = "PrintToolStripMenuItem"
        PrintToolStripMenuItem.Size = New Size(151, 34)
        PrintToolStripMenuItem.Text = "Save"
        ' 
        ' NewToolStripMenuItem
        ' 
        NewToolStripMenuItem.Name = "NewToolStripMenuItem"
        NewToolStripMenuItem.Size = New Size(151, 34)
        NewToolStripMenuItem.Text = "Print"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(151, 34)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(70, 228)
        Label4.Name = "Label4"
        Label4.Size = New Size(43, 25)
        Label4.TabIndex = 20
        Label4.Text = "Size"
        ' 
        ' txtSize
        ' 
        txtSize.Location = New Point(137, 222)
        txtSize.Name = "txtSize"
        txtSize.Size = New Size(150, 31)
        txtSize.TabIndex = 21
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(449, 81)
        Label5.Name = "Label5"
        Label5.Size = New Size(126, 25)
        Label5.TabIndex = 22
        Label5.Text = "Customization"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(449, 150)
        Label6.Name = "Label6"
        Label6.Size = New Size(49, 25)
        Label6.TabIndex = 23
        Label6.Text = "Price"
        ' 
        ' txtCustomization
        ' 
        txtCustomization.Location = New Point(595, 81)
        txtCustomization.Name = "txtCustomization"
        txtCustomization.Size = New Size(150, 31)
        txtCustomization.TabIndex = 24
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(595, 150)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(150, 31)
        txtPrice.TabIndex = 25
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point)
        Label7.Location = New Point(351, 33)
        Label7.Name = "Label7"
        Label7.Size = New Size(73, 36)
        Label7.TabIndex = 26
        Label7.Text = "Sales"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Turquoise
        ClientSize = New Size(1318, 617)
        Controls.Add(Label7)
        Controls.Add(txtPrice)
        Controls.Add(txtCustomization)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(txtSize)
        Controls.Add(Label4)
        Controls.Add(txtQuantity)
        Controls.Add(txtProduct)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Controls.Add(DataGridView1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = " "
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtProduct As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents btnExit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PrintToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnPrint As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSize As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCustomization As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnView As Button
End Class
