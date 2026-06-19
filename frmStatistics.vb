Public Class frmStatistics
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub frmStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand            ' this will be used for our Select statement
            Dim drSourceTable As OleDb.OleDbDataReader     ' this will be where our result set will 
            Dim dt As DataTable = New DataTable            ' this is the table we will load from our reader
            Dim objParam As OleDb.OleDbParameter           ' this will be used to add parameters needed for stored procedures


            ' open the DB
            If OpenDatabaseConnectionSQLServer() = False Then

                ' No, warn the user ...
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Me.Text + " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)

                ' and close the form/application
                Me.Close()

            End If

            ' Build the select statement
            strSelect = "SELECT Count(*) as TotalCustomers " &
                        "FROM TPassengers as TP"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            ' Read result( highest ID )
            drSourceTable.Read()

            ' Null? (empty table)
            If drSourceTable.IsDBNull(0) = True Then

                ' Yes, start numbering at 1
                lblTotalCustomers.Text = 0

            Else

                ' No, get the next highest ID
                lblTotalCustomers.Text = CInt(drSourceTable("TotalCustomers"))

            End If

            ' Build the select statement
            strSelect = "SELECT Count(*) as TotalFlights " &
                        "FROM TFlights as TF"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            ' Read result( highest ID )
            drSourceTable.Read()

            ' Null? (empty table)
            If drSourceTable.IsDBNull(0) = True Then

                ' Yes, start numbering at 1
                lblTotalFlights.Text = 0

            Else

                ' No, get the next highest ID
                lblTotalFlights.Text = CInt(drSourceTable("TotalFlights"))

            End If

            '' Build the select statement
            'strSelect = "SELECT AVG(TF.intMilesFlown) as AverageMilesFlown " &
            '            "FROM TFlights as TF where TF.dtmFlightDate < '11/17/2025'"

            cmdSelect = New OleDb.OleDbCommand("uspAverageMile", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@Date", OleDb.OleDbType.Date)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = "11/20/2025"

            drSourceTable = cmdSelect.ExecuteReader

            ' Read result( highest ID )
            drSourceTable.Read()

            lblAverageMiles.Text = CInt(drSourceTable("AverageMilesFlown"))

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand("uspListTotalMilesperPilot", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            drSourceTable = cmdSelect.ExecuteReader

            'loop through result set and display in Listbox

            lstPilotStats.Items.Add("Total Miles flown Per Pilot")
            lstPilotStats.Items.Add("  ")
            lstPilotStats.Items.Add("=======================================")

            While drSourceTable.Read()

                lstPilotStats.Items.Add("  ")

                lstPilotStats.Items.Add("First Name: " & vbTab & drSourceTable("strFirstName"))
                lstPilotStats.Items.Add("Last Name: " & vbTab & drSourceTable("strLastName"))
                lstPilotStats.Items.Add("Has flown : " & vbTab & drSourceTable("TotalperPilot") & " Miles.")


                lstPilotStats.Items.Add("  ")
                lstPilotStats.Items.Add("=======================================")

            End While

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand("uspShowTotalMilesPerAttendant", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            drSourceTable = cmdSelect.ExecuteReader

            'loop through result set and display in Listbox

            lstAttendantStats.Items.Add("Total Miles flown Per Attendant")
            lstAttendantStats.Items.Add("  ")
            lstAttendantStats.Items.Add("=======================================")

            While drSourceTable.Read()

                lstAttendantStats.Items.Add("  ")

                lstAttendantStats.Items.Add("First Name: " & vbTab & drSourceTable("strFirstName"))
                lstAttendantStats.Items.Add("Last Name: " & vbTab & drSourceTable("strLastName"))
                lstAttendantStats.Items.Add("Has flown : " & vbTab & drSourceTable("TotalPerAttendant") & " Miles.")


                lstAttendantStats.Items.Add("  ")
                lstAttendantStats.Items.Add("=======================================")

            End While


            ' Clean up
            drSourceTable.Close()

            ' close the database connection
            CloseDatabaseConnection()

        Catch ex As Exception

            ' Log and display error message
            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class