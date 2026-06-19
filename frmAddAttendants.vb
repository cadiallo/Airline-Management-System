Public Class frmAddAttendants
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim strSelect As String
        Dim strInsert As String
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As String
        Dim dteDateofHire As Date
        Dim dteDateofTermination As Date
        Dim strUsername As String
        Dim strPassword As String

        Dim cmdSelect As OleDb.OleDbCommand ' select command object
        Dim cmdInsert As OleDb.OleDbCommand ' insert command object
        Dim drSourceTable As OleDb.OleDbDataReader ' data reader for pulling info
        Dim intNextPrimaryKey As Integer ' holds next highest PK value
        Dim intRowsAffected As Integer  ' how many rows were affected when sql executed

        Try

            ' validate data is entered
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

            ' open database this is in module
            If OpenDatabaseConnectionSQLServer() = False Then

                ' No, warn the user ...
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                        "The application will now close.",
                                        Me.Text + " Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)

                ' and close the form/application
                Me.Close()

            End If


            ' put values into strings
            strFirstName = txtFirstName.Text
            strLastName = txtLastName.Text
            strEmployeeID = txtEmployeeID.Text
            dteDateofHire = dtmDateOfHire.Value
            dteDateofTermination = dtmDateOfTermination.Value
            strUsername = txtUsername.Text
            strPassword = txtPassword.Text

            strSelect = "SELECT MAX(intAttendantID) + 1 AS intNextPrimaryKey " &
                            " FROM TAttendants"

            ' Execute command
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            ' Read result( highest ID )
            drSourceTable.Read()

            ' Null? (empty table)
            If drSourceTable.IsDBNull(0) = True Then

                ' Yes, start numbering at 1
                intNextPrimaryKey = 1

            Else

                ' No, get the next highest ID
                intNextPrimaryKey = CInt(drSourceTable("intNextPrimaryKey"))

            End If
            ' build insert statement (columns must match DB columns in name and the # of columns)

            strInsert = "INSERT INTO TAttendants (intAttendantID, strFirstName, strLastName, strEmployeeID, dtmDateofHire, dtmDateofTermination, strUsername, strPassword)" &
                " VALUES (" & intNextPrimaryKey & ", '" & strFirstName & "', '" & strLastName & "', '" & strEmployeeID & "', '" & dteDateofHire & "', '" & dteDateofTermination & "', '" & strUsername & "', '" & strPassword & "')"

            MessageBox.Show(strInsert)

            ' use insert command with sql string and connection object
            cmdInsert = New OleDb.OleDbCommand(strInsert, m_conAdministrator)

            ' execute query to insert data
            intRowsAffected = cmdInsert.ExecuteNonQuery()

            ' If not 0 insert successful
            If intRowsAffected > 0 Then
                MessageBox.Show("Attendant has been added")    ' let user know success
                ' close new Pilot form
            End If

            ' close the database connection
            CloseDatabaseConnection()

            Close()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub
End Class