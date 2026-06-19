Public Class frmAddCustomer
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub
    Private Sub frmAddPassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand                 ' this will be used for our Select statement
        Dim drSourceTable As OleDb.OleDbDataReader          ' this will be where our data is retrieved to
        Dim dts As DataTable = New DataTable                ' this is the table we will load from our reader

        Try


            ' open the DB this is in module
            If OpenDatabaseConnectionSQLServer() = False Then

                ' No, warn the user ...
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.",
                                Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)

                ' and close the form/application
                Me.Close()

            End If


            ' Build the select statement to obtain State Names from Tstates
            strSelect = "SELECT intStateID, strState FROM TStates"

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dts.Load(drSourceTable)

            'load the LastNames result set into the combobox.  For VB, we do this by binding the data to the combobox

            cboStates.ValueMember = "intStateID"
            cboStates.DisplayMember = "strState"
            cboStates.DataSource = dts
            cboStates.SelectedIndex = -1

            ' Clean up
            drSourceTable.Close()

            ' close the database connection
            CloseDatabaseConnection()

        Catch excError As Exception

            ' Log and display error message
            MessageBox.Show(excError.Message)

        End Try

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' variables for new passenger data and select and insert statements
        Dim strSelect As String
        Dim strInsert As String
        Dim strFirstName As String
        Dim strLastName As String
        Dim strAddress As String
        Dim strCity As String
        Dim intState As Integer
        Dim strZip As String
        Dim strPhoneNumber As String
        Dim strEmail As String
        Dim strUsername As String
        Dim strPassword As String
        Dim dteDateofBirth As String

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

            If txtAddress.Text.Trim() = "" Then
                MessageBox.Show("Address is required")
                txtAddress.Focus()
                Return
            End If

            If txtCity.Text.Trim() = "" Then
                MessageBox.Show("City is required")
                txtCity.Focus()
                Return
            End If

            If cboStates.SelectedIndex = -1 Then
                MessageBox.Show("State is required")
                cboStates.Focus()
                Return
            End If

            If txtZip.Text.Trim() = "" Then
                MessageBox.Show("Zip code is required")
                txtZip.Focus()
                Return
            End If

            If txtPhoneNumber.Text.Trim() = "" Then
                MessageBox.Show("Phone Number is required")
                txtPhoneNumber.Focus()
                Return
            End If

            If txtEmail.Text.Trim() = "" Then
                MessageBox.Show("Email is required")
                txtEmail.Focus()
                Return
            End If

            If txtEmail.Text.Contains("@") = False Then
                MessageBox.Show("Email is invalid")
                txtEmail.Focus()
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

            ' put values into strings
            strFirstName = txtFirstName.Text
            strLastName = txtLastName.Text
            strAddress = txtAddress.Text
            strCity = txtCity.Text
            intState = cboStates.SelectedValue
            strZip = txtZip.Text
            strPhoneNumber = txtPhoneNumber.Text
            strEmail = txtEmail.Text
            strUsername = txtUsername.Text
            strPassword = txtPassword.Text
            dteDateofBirth = dtmDateofBirth.Value

            If OpenDatabaseConnectionSQLServer() = False Then

                ' No, warn the user ...
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                        "The application will now close.",
                                        Me.Text + " Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)

                ' and close the form/application
                Me.Close()

            End If

            strSelect = "SELECT MAX(intPassengerID) + 1 AS intNextPrimaryKey " &
                            " FROM TPassengers"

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

            strInsert = "INSERT INTO TPassengers (intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail, strUsername, strPassword, dtmDateOfBirth)" &
                " VALUES (" & intNextPrimaryKey & ", '" & strFirstName & "', '" & strLastName & "', '" & strAddress & "', '" & strCity & "', " & intState & ", '" & strZip & "', '" & strPhoneNumber & "', '" & strEmail & "', '" & strUsername & "', '" & strPassword & "', '" & dteDateofBirth & "')"

            MessageBox.Show(strInsert)

            ' use insert command with sql string and connection object
            cmdInsert = New OleDb.OleDbCommand(strInsert, m_conAdministrator)

            ' execute query to insert data
            intRowsAffected = cmdInsert.ExecuteNonQuery()

            ' If not 0 insert successful
            If intRowsAffected > 0 Then
                MessageBox.Show("Passenger has been added")    ' let user know success
                ' close new Passenger form
            End If


            CloseDatabaseConnection()       ' close connection if insert didn't work
            Close()



        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

End Class