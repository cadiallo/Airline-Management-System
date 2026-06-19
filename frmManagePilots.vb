Public Class frmManagePilots
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub btnAddPilots_Click(sender As Object, e As EventArgs) Handles btnAddPilots.Click

        Dim frmAddPilots As New frmAddPilots

        frmAddPilots.ShowDialog()

    End Sub

    Private Sub btnDeletePilots_Click(sender As Object, e As EventArgs) Handles btnDeletePilots.Click

        Dim frmDeletePilots As New frmDeletePilots

        frmDeletePilots.ShowDialog()

    End Sub

    Private Sub btnAddPilotstoFlights_Click(sender As Object, e As EventArgs) Handles btnAddPilotstoFlights.Click

        Dim frmAddPilottoFlight As New frmAddPilottoFlight

        frmAddPilottoFlight.ShowDialog()

    End Sub

    Private Sub btnUpdatePilot_Click(sender As Object, e As EventArgs) Handles btnUpdatePilot.Click

        Dim frmAdminPilotUpdate As New frmUpdatePilot

        frmAdminPilotUpdate.ShowDialog()

    End Sub
End Class