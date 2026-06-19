Public Class frmManageAttendants
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub btnAddAttendants_Click(sender As Object, e As EventArgs) Handles btnAddAttendants.Click

        Dim frmAddAttendants As New frmAddAttendants

        frmAddAttendants.ShowDialog()

    End Sub

    Private Sub btnDeleteAttendants_Click(sender As Object, e As EventArgs) Handles btnDeleteAttendants.Click

        Dim frmDeleteAttendants As New frmDeleteAttendants

        frmDeleteAttendants.ShowDialog()

    End Sub

    Private Sub btnAddAttendantstoFlights_Click(sender As Object, e As EventArgs) Handles btnAddAttendantstoFlights.Click

        Dim frmAssignAttendanttoFlight As New frmAssignAttendanttoFlight

        frmAssignAttendanttoFlight.ShowDialog()

    End Sub

    Private Sub btnUpdateAttendant_Click(sender As Object, e As EventArgs) Handles btnUpdateAttendant.Click

        Dim frmAdminUpdateAttendant As New frmUpdateAttendant

        frmAdminUpdateAttendant.ShowDialog()

    End Sub
End Class