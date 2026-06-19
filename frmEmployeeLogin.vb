
Public Class frmEmployeeLogin
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim strUsername As String
        Dim strPassword As String
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim strSelect As String

        Try
            ' Validate inputs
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

            ' Query WITH intEmployeeID
            strSelect = "SELECT intEmployeeLoginID, strEmployeeUsername, strEmployeeRole, intEmployeeID " &
                       "FROM TEmployeeLogins " &
                       "WHERE strEmployeeUsername = ? AND strEmployeePassword = ?"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)

            ' Add parameters
            cmdSelect.Parameters.Add("@Username", OleDb.OleDbType.VarChar, 255).Value = strUsername
            cmdSelect.Parameters.Add("@Password", OleDb.OleDbType.VarChar, 255).Value = strPassword

            drSourceTable = cmdSelect.ExecuteReader()

            ' Check if user exists
            If drSourceTable.Read() Then
                ' Login successful
                Dim intEmployeeLoginID As Integer = CInt(drSourceTable("intEmployeeLoginID"))
                Dim strEmployeeRole As String = drSourceTable("strEmployeeRole").ToString()
                Dim intEmployeeID As Integer = CInt(drSourceTable("intEmployeeID"))

                ' Store in global variables
                intCurrentEmployeeLoginID = intEmployeeLoginID
                strCurrentEmployeeRole = strEmployeeRole

                MessageBox.Show("Welcome, " & strUsername & "!" & vbNewLine &
                              "Role: " & strEmployeeRole,
                              "Login Successful",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information)

                drSourceTable.Close()
                CloseDatabaseConnection()

                ' Route based on role and store appropriate ID
                Me.Hide()

                Select Case strEmployeeRole
                    Case "Admin"
                        ' Admin doesn't need ID stored (it's 0)
                        Dim frmAdministrationMain As New frmAdministrationMain
                        frmAdministrationMain.ShowDialog()

                    Case "Pilot"
                        ' Store PilotID in global variable
                        intCurrentPilotID = intEmployeeID
                        Dim frmPilotMainMenu As New frmPilotMainMenu
                        frmPilotMainMenu.ShowDialog()

                    Case "Attendant"
                        ' Store AttendantID in global variable
                        intCurrentAttendantID = intEmployeeID
                        Dim frmAttendantMainMenu As New frmAttendantMainMenu
                        frmAttendantMainMenu.ShowDialog()

                    Case Else
                        MessageBox.Show("Unknown employee role")
                End Select

                Me.Close()

            Else
                ' Login failed - EXACT message from requirements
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