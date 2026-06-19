Public Class frmCustomerPastFlights
    Private Sub frmCustomerPastFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand
            Dim drSourceTable As OleDb.OleDbDataReader
            Dim objParam As OleDb.OleDbParameter           ' this will be used to add parameters needed for stored procedures


            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Me.Text + " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand("uspListPassengerPastFlights", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@intCurrentCustomer_ID", OleDb.OleDbType.Integer)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = intCurrentCustomerID

            objParam = cmdSelect.Parameters.Add("@Date", OleDb.OleDbType.Date)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = "11/20/2025"

            drSourceTable = cmdSelect.ExecuteReader

            lstShowResults.Items.Clear()
            lstShowResults.Items.Add("Customer's Past Flights")
            lstShowResults.Items.Add("  ")
            lstShowResults.Items.Add("=======================================")

            Dim intTotalMiles As Integer = 0

            While drSourceTable.Read()
                lstShowResults.Items.Add("  ")
                lstShowResults.Items.Add("Flight Number: " & vbTab & drSourceTable("strFlightNumber"))
                lstShowResults.Items.Add("Flight Date: " & vbTab & drSourceTable("dtmFlightDate"))
                lstShowResults.Items.Add("Departure: " & vbTab & drSourceTable("dtmTimeofDeparture"))
                lstShowResults.Items.Add("Arrival: " & vbTab & vbTab & drSourceTable("dtmTimeOfLanding"))
                lstShowResults.Items.Add("Miles: " & vbTab & vbTab & drSourceTable("intMilesFlown"))
                lstShowResults.Items.Add("Seat: " & vbTab & vbTab & drSourceTable("strSeat"))
                lstShowResults.Items.Add("  ")
                lstShowResults.Items.Add("=======================================")

                intTotalMiles += CInt(drSourceTable("intMilesFlown"))
            End While

            ' Display total miles in a label
            lblTotalPastMiles.Text = "Total Miles Flown: " & intTotalMiles.ToString()

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

        Dim frmCustomerMainMenu As New frmCustomerMainMenu()

        frmCustomerMainMenu.ShowDialog()

    End Sub
End Class