Public Class frmPassengerLogin
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim frmAddCustomer As New frmAddCustomer

        frmAddCustomer.ShowDialog()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click


        Dim strUsername As String
        Dim strPassword As String
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim strSelect As String

        Try
            ' Validating inputs
            If txtUsername.Text.Trim() = "" Then
                MessageBox.Show("Please enter a username")
                txtUsername.Focus()
                Return
            End If

            If txtPassword.Text.Trim() = "" Then
                MessageBox.Show("Please enter a password")
                txtPassword.Focus()
                Return
            End If

            ' Get values from textboxes
            strUsername = txtUsername.Text.Trim()
            strPassword = txtPassword.Text.Trim()

            ' Open database connection
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.",
                                Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            'Query with WHERE clause and correct column names
            strSelect = "SELECT intPassengerID, strFirstName, strLastName, strUsername, strPassword " &
                       "FROM TPassengers " &
                       "WHERE strUsername = ? AND strPassword = ?"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)

            'Actually add the parameters
            cmdSelect.Parameters.Add("@Username", OleDb.OleDbType.VarChar, 255).Value = strUsername
            cmdSelect.Parameters.Add("@Password", OleDb.OleDbType.VarChar, 255).Value = strPassword

            drSourceTable = cmdSelect.ExecuteReader()

            ' Check if user exists
            If drSourceTable.Read() Then
                ' Login successful
                intCurrentCustomerID = CInt(drSourceTable("intPassengerID"))
                Dim strFirstName As String = drSourceTable("strFirstName").ToString()
                Dim strLastName As String = drSourceTable("strLastName").ToString()

                MessageBox.Show("Welcome back, " & strFirstName & " " & strLastName & "!")

                drSourceTable.Close()
                CloseDatabaseConnection()

                'Hide login form before showing menu
                Me.Hide()
                Dim frmCustomerMainMenu As New frmCustomerMainMenu()
                frmCustomerMainMenu.ShowDialog()
                Me.Close()

            Else
                ' Login failed
                MessageBox.Show("Username and/or Password are not valid.",
                              "Login Failed",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning)

                txtPassword.Clear()
                txtUsername.Focus()

                drSourceTable.Close()
                CloseDatabaseConnection()
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

    End Sub

End Class