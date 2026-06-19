
Public Class frmUpdateAttendant
    Private Sub frmUpdateAttendant_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Me.Text + " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            'Get attendant data with login info from TEmployeeLogins
            strSelect = "SELECT A.strFirstName, A.strLastName, A.strEmployeeID, A.dtmDateofHire, " &
                       "A.dtmDateofTermination, " &
                       "EL.strEmployeeUsername, EL.strEmployeePassword " &
                       "FROM TAttendants as A " &
                       "INNER JOIN TEmployeeLogins as EL ON A.intEmployeeLoginID = EL.intEmployeeLoginID " &
                       "WHERE A.intAttendantID = " & intCurrentAttendantID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            If drSourceTable.Read() Then
                ' Populate the text boxes with the data
                txtFirstName.Text = drSourceTable("strFirstName")
                txtLastName.Text = drSourceTable("strLastName")
                txtEmployeeID.Text = drSourceTable("strEmployeeID")
                dtmDateOfHire.Value = CDate(drSourceTable("dtmDateofHire"))
                dtmDateOfTermination.Value = CDate(drSourceTable("dtmDateofTermination"))
                txtUsername.Text = drSourceTable("strEmployeeUsername")
                txtPassword.Text = drSourceTable("strEmployeePassword")
            End If

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show("Error loading attendant: " & ex.Message)
        End Try

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim strUpdateAttendant As String
        Dim strUpdateLogin As String
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As String
        Dim dteDateofHire As Date
        Dim dteDateofTermination As Date
        Dim strUsername As String
        Dim strPassword As String
        Dim intRowsAffected As Integer

        Dim cmdUpdate As OleDb.OleDbCommand

        Try
            ' Validate data
            If txtFirstName.Text.Trim() = "" Then
                MessageBox.Show("First Name is required")
                txtFirstName.Focus()
                Return
            End If

            If txtLastName.Text.Trim() = "" Then
                MessageBox.Show("Last Name is required")
                txtLastName.Focus()
                Return
            End If

            If txtEmployeeID.Text.Trim() = "" Then
                MessageBox.Show("Employee ID is required")
                txtEmployeeID.Focus()
                Return
            End If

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

            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                        "The application will now close.",
                                        Me.Text + " Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Get values from form
            strFirstName = txtFirstName.Text.Trim()
            strLastName = txtLastName.Text.Trim()
            strEmployeeID = txtEmployeeID.Text.Trim()
            dteDateofHire = dtmDateOfHire.Value
            dteDateofTermination = dtmDateOfTermination.Value
            strUsername = txtUsername.Text.Trim()
            strPassword = txtPassword.Text.Trim()

            'Update TAttendants table (missing commas)
            strUpdateAttendant = "UPDATE TAttendants SET " &
                        "strFirstName = '" & strFirstName & "', " &
                        "strLastName = '" & strLastName & "', " &
                        "strEmployeeID = " & strEmployeeID & ", " &
                        "dtmDateofHire = '" & dteDateofHire & "', " &
                        "dtmDateofTermination = '" & dteDateofTermination & "' " &
                        "WHERE intAttendantID = " & intCurrentAttendantID

            cmdUpdate = New OleDb.OleDbCommand(strUpdateAttendant, m_conAdministrator)
            intRowsAffected = cmdUpdate.ExecuteNonQuery()

            'Update TEmployeeLogins table
            strUpdateLogin = "UPDATE TEmployeeLogins SET " &
                            "strEmployeeUsername = '" & strUsername & "', " &
                            "strEmployeePassword = '" & strPassword & "' " &
                            "WHERE intEmployeeLoginID = (SELECT intEmployeeLoginID FROM TAttendants WHERE intAttendantID = " & intCurrentAttendantID & ")"

            cmdUpdate = New OleDb.OleDbCommand(strUpdateLogin, m_conAdministrator)
            cmdUpdate.ExecuteNonQuery()

            If intRowsAffected = 1 Then
                MessageBox.Show("Attendant updated successfully!")
            Else
                MessageBox.Show("Update failed")
            End If

            CloseDatabaseConnection()
            Close()

        Catch ex As Exception
            MessageBox.Show("Error updating attendant: " & ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub
End Class