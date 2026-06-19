CREATE PROCEDURE uspSelectFutureFlights(
	@Date AS DATE
)
AS
BEGIN

SELECT intFlightID, strFlightNumber 
FROM TFlights 
where dtmFlightDate > @Date

END