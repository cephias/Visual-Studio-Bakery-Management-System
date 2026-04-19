Imports System.Data.OleDb
Module ConnDb

    Public conn As OleDbConnection
    Public connstr As String = System.Environment.CurrentDirectory.ToString & "\Bakery Database.accdb"
    Public Sub ConB()
        Try
            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & connstr & "")
            conn.Open()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Module
