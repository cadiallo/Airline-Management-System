Public Class frmUpdateCustomer
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub frmUpdateCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strSelect As String = ""
        Dim strName As String = ""
        Dim cmdSelect As OleDb.OleDbCommand                  ' this will be used for our Select statement
        Dim drSourceTable As OleDb.OleDbDataReader           ' this will be where our data is retrieved to
        Dim dt As DataTable = New DataTable                  ' this is the table we will load from our reader
        Dim dts As DataTable = New DataTable                ' this is the table we will load from our reader for State

        Try


            ' open the database this is in module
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

            'load the States result set into the combobox. 

            cboStates.ValueMember = "intStateID"
            cboStates.DisplayMember = "strState"
            cboStates.DataSource = dts
            cboStates.SelectedIndex = -1

            ' Build the select statement using PK from name selected
            strSelect = "SELECT strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail, strUsername, strPassword, dtmDateOfBirth " &
                        " FROM TPassengers Where intPassengerID = " & intCurrentCustomerID

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()


            ' populate the text boxes with the data
            txtFirstName.Text = drSourceTable("strFirstName")
            txtLastName.Text = drSourceTable("strLastName")
            txtAddress.Text = drSourceTable("strAddress")
            txtCity.Text = drSourceTable("strCity")
            cboStates.SelectedValue = drSourceTable("intStateID")
            txtZip.Text = drSourceTable("strZip")
            txtPhoneNumber.Text = drSourceTable("strPhoneNumber")
            txtEmail.Text = drSourceTable("strEmail")
            txtUsername.Text = drSourceTable("strUsername")
            txtPassword.Text = drSourceTable("strPassword")
            dtmDateofBirth.Value = drSourceTable("dtmDateOfBirth")

            ' close the database connection
            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim strSelect As String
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
        Dim dteDateOfBirth As Date
        Dim intRowsAffected As Integer

        ' thie will hold our Update statement
        Dim cmdUpdate As OleDb.OleDbCommand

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
            strAddress = txtAddress.Text
            strCity = txtCity.Text
            intState = cboStates.SelectedValue
            strZip = txtZip.Text
            strPhoneNumber = txtPhoneNumber.Text
            strEmail = txtEmail.Text
            strUsername = txtUsername.Text
            strPassword = txtPassword.Text
            dteDateOfBirth = dtmDateofBirth.Value

            ' Build the select statement using PK from name selected
            strSelect = "Update TPassengers Set " &
                        "strFirstName = '" & strFirstName & "', " &
                        "strLastName = '" & strLastName & "', " &
                        "strAddress = '" & strAddress & "', " &
                        "strCity = '" & strCity & "', " &
                        "intStateID = " & intState & ", " &
                        "strZip = '" & strZip & "', " &
                        "strPhoneNumber = '" & strPhoneNumber & "', " &
                        "strEmail = '" & strEmail & "', " &
                        "strUsername = '" & strUsername & "', " &
                        "strPassword = '" & strPassword & "', " &
                        "dtmDateOfBirth = '" & dteDateOfBirth & "'" &
                        "Where intPassengerID = " & intCurrentCustomerID.ToString


            MessageBox.Show(strSelect)


            ' make the connection
            cmdUpdate = New OleDb.OleDbCommand(strSelect, m_conAdministrator)

            ' IUpdate the row with execute the statement
            intRowsAffected = cmdUpdate.ExecuteNonQuery()

            ' have to let the user know what happened 
            If intRowsAffected = 1 Then
                MessageBox.Show("Update successful")
            Else
                MessageBox.Show("Update failed")
            End If

            ' close the database connection
            CloseDatabaseConnection()

            Close()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

End Class