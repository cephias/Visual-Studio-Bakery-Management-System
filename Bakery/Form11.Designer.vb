<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form11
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form11))
        Panel12 = New Panel()
        Label6 = New Label()
        Button11 = New Button()
        btnAddToCart = New Button()
        btnRemove = New Button()
        btnSave = New Button()
        Panel12.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel12
        ' 
        Panel12.BackgroundImageLayout = ImageLayout.Stretch
        Panel12.Controls.Add(Label6)
        Panel12.Controls.Add(Button11)
        Panel12.Location = New Point(306, 142)
        Panel12.Name = "Panel12"
        Panel12.Size = New Size(189, 167)
        Panel12.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(42, 11)
        Label6.Name = "Label6"
        Label6.Size = New Size(79, 25)
        Label6.TabIndex = 3
        Label6.Text = "Cupcake"
        ' 
        ' Button11
        ' 
        Button11.BackgroundImage = CType(resources.GetObject("Button11.BackgroundImage"), Image)
        Button11.BackgroundImageLayout = ImageLayout.Stretch
        Button11.Location = New Point(8, 47)
        Button11.Name = "Button11"
        Button11.Size = New Size(174, 108)
        Button11.TabIndex = 1
        Button11.UseVisualStyleBackColor = True
        ' 
        ' btnAddToCart
        ' 
        btnAddToCart.Location = New Point(338, 343)
        btnAddToCart.Name = "btnAddToCart"
        btnAddToCart.Size = New Size(112, 34)
        btnAddToCart.TabIndex = 8
        btnAddToCart.Text = "Add to cart"
        btnAddToCart.UseVisualStyleBackColor = True
        ' 
        ' btnRemove
        ' 
        btnRemove.Location = New Point(338, 399)
        btnRemove.Name = "btnRemove"
        btnRemove.Size = New Size(112, 34)
        btnRemove.TabIndex = 9
        btnRemove.Text = "remove"
        btnRemove.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(338, 460)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(112, 34)
        btnSave.TabIndex = 11
        btnSave.Text = "save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' Form11
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1161, 623)
        Controls.Add(btnSave)
        Controls.Add(btnRemove)
        Controls.Add(btnAddToCart)
        Controls.Add(Panel12)
        Name = "Form11"
        Text = "Form11"
        Panel12.ResumeLayout(False)
        Panel12.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel12 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Button11 As Button
    Friend WithEvents btnAddToCart As Button
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnSave As Button
End Class
