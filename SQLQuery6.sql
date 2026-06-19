CREATE PROCEDURE uspSelectPilots(
	@intCurrentPilot_ID AS INTEGER
)

AS
BEGIN

SELECT strFirstName
		,strLastName
		,strEmployeeID
		,dtmDateofHire
		,dtmDateofTermination
		,dtmDateofLicense
		,intPilotRoleID
FROM TPilots 
Where intPilotID = @intCurrentPilot_ID

END