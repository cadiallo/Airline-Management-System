CREATE PROCEDURE uspListTotalMilesperPilot
AS
BEGIN

SELECT SUM(TF.intMilesFlown) as TotalperPilot, TP.strFirstName, TP.strLastName
FROM TPilots as TP 
	LEFT JOIN TPilotFlights as TPF
	ON TP.intPilotID = TPF.intPilotID
    LEFT JOIN TFlights as TF
    ON TF.intFlightID = TPF.intFlightID
Group By TP.strFirstName, TP.strLastName

END