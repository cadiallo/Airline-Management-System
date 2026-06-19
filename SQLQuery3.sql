CREATE PROCEDURE uspListPassengerPastFlights(
	@intCurrentCustomer_ID AS INTEGER,
	@Date AS DATE
)
AS
BEGIN

SELECT TF.strFlightNumber
		,TF.dtmFlightDate
		,TF.dtmTimeofDeparture
		,TF.dtmTimeOfLanding
		,TF.intMilesFlown
		,TFP.strSeat 
FROM TFlightPassengers TFP
JOIN TFlights TF 
	ON TFP.intFlightID = TF.intFlightID
WHERE TFP.intPassengerID = @intCurrentCustomer_ID
	AND TF.dtmFlightDate < @Date
ORDER BY TF.dtmFlightDate DESC

END