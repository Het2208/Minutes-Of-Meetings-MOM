-- SP_MOM_MeetingVenue_SelectAll
CREATE PROC SP_MOM_MeetingVenue_SelectAll
AS
BEGIN
    SELECT
        [dbo].MOM_MeetingVenue.[MeetingVenueID],
        [dbo].MOM_MeetingVenue.[MeetingVenueName],
        [dbo].MOM_MeetingVenue.[Created],
        [dbo].MOM_MeetingVenue.[Modified]
    FROM MOM_MeetingVenue
END


-- SP_MOM_MeetingVenue_Insert "Conference Hall", '2025/01/12', '2025/01/21'
CREATE PROC SP_MOM_MeetingVenue_Insert
    @MeetingVenueName NVARCHAR(100),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    INSERT INTO MOM_MeetingVenue
        (MeetingVenueName, Created, Modified)
    VALUES
        (@MeetingVenueName, @Created, @Modified)
END


-- SP_MOM_MeetingVenue_Delete 1
CREATE PROC SP_MOM_MeetingVenue_Delete
    @MeetingVenueID INT
AS
BEGIN
    DELETE FROM MOM_MeetingVenue
    WHERE MeetingVenueID = @MeetingVenueID
END


-- SP_MOM_MeetingVenue_Update 1, "Board Room", '2025/01/12', '2025/01/21'
CREATE PROC SP_MOM_MeetingVenue_Update
    @MeetingVenueID INT,
    @MeetingVenueName NVARCHAR(100),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    UPDATE MOM_MeetingVenue
    SET
        MeetingVenueName = @MeetingVenueName,
        Created = @Created,
        Modified = @Modified
    WHERE MeetingVenueID = @MeetingVenueID
END


-- SP_MOM_MeetingVenue_SelectbyID 1
CREATE PROC SP_MOM_MeetingVenue_SelectbyID
    @MeetingVenueID INT
AS
BEGIN
    SELECT
        [dbo].MOM_MeetingVenue.[MeetingVenueID],
        [dbo].MOM_MeetingVenue.[MeetingVenueName],
        [dbo].MOM_MeetingVenue.[Created],
        [dbo].MOM_MeetingVenue.[Modified]
    FROM MOM_MeetingVenue
    WHERE MeetingVenueID = @MeetingVenueID
END

