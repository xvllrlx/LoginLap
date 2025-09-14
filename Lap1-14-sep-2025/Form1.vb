Public Class Form1
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim c As DialogResult
        c = MessageBox.Show("your is now successfull cloused", "Thank you")
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "admin" Then
            If TextBox2.Text = "admin" Then
                Dim a As DialogResult
                a = MessageBox.Show("Login Successfull", "Login Form", MessageBoxButtons.OK)
            End If
        Else
            Dim b As DialogResult
            b = MessageBox.Show("Password or user name is wrong", "Login Error", MessageBoxButtons.AbortRetryIgnore)

        End If
    End Sub
End Class
