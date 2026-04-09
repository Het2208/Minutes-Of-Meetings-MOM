-- SP_MOM_Meetings_SelectAll info
alter PROC SP_MOM_Meetings_SelectAll
    @SearchText VARCHAR(255) = NULL
AS
BEGIN
    SELECT
        mm.MeetingID,
        mm.MeetingDate,
        mv.MeetingVenueName,
        mt.MeetingTypeName,
        d.DepartmentName,
        mm.MeetingDescription,
        mm.DocumentPath,
        mm.Created,
        mm.Modified,
        mm.IsCancelled,
        mm.CancellationDateTime,
        mm.CancellationReason
    FROM MOM_Meetings mm 
    inner join MOM_MeetingVenue mv
    on mm.MeetingVenueID = mv.MeetingVenueID
    inner join MOM_Department d
    on mm.DepartmentID = d.DepartmentID
    inner join MOM_MeetingType mt
    on mm.MeetingTypeID = mt.MeetingTypeID
    WHERE (@SearchText IS NULL 
           OR d.DepartmentName LIKE '%' + @SearchText + '%') or 
           (@SearchText IS NULL 
           OR mv.MeetingVenueName LIKE '%' + @SearchText + '%') or 
           (@SearchText IS NULL 
           OR mt.MeetingTypeName LIKE '%' + @SearchText + '%') 
END


-- SP_MOM_Meetings_Insert
alter PROC SP_MOM_Meetings_Insert
    @MeetingDate DATETIME,
    @MeetingVenueID INT,
    @MeetingTypeID INT,
    @DepartmentID INT,
    @MeetingDescription NVARCHAR(250),
    @DocumentPath NVARCHAR(250),
    @IsCancelled BIT,
    @CancellationDateTime DATETIME,
    @CancellationReason NVARCHAR(250)
AS
BEGIN
    INSERT INTO MOM_Meetings
    (
        MeetingDate,
        MeetingVenueID,
        MeetingTypeID,
        DepartmentID,
        MeetingDescription,
        DocumentPath,
        Created,
        Modified,
        IsCancelled,
        CancellationDateTime,
        CancellationReason
    )
    VALUES
    (
        @MeetingDate,
        @MeetingVenueID,
        @MeetingTypeID,
        @DepartmentID,
        @MeetingDescription,
        @DocumentPath,
        GETDATE(),
        GETDATE(),
        @IsCancelled,
        @CancellationDateTime,
        @CancellationReason
    )
END


-- SP_MOM_Meetings_Update
alter PROC SP_MOM_Meetings_Update
    @MeetingID INT,
    @MeetingDate DATETIME,
    @MeetingVenueID INT,
    @MeetingTypeID INT,
    @DepartmentID INT,
    @MeetingDescription NVARCHAR(250),
    @DocumentPath NVARCHAR(250),
    @Modified DATETIME,
    @IsCancelled BIT,
    @CancellationDateTime DATETIME,
    @CancellationReason NVARCHAR(250)
AS
BEGIN
    UPDATE MOM_Meetings
    SET
        MeetingDate = @MeetingDate,
        MeetingVenueID = @MeetingVenueID,
        MeetingTypeID = @MeetingTypeID,
        DepartmentID = @DepartmentID,
        MeetingDescription = @MeetingDescription,
        DocumentPath = @DocumentPath,
        Modified = GETDATE(),
        IsCancelled = @IsCancelled,
        CancellationDateTime = @CancellationDateTime,
        CancellationReason = @CancellationReason
    WHERE MeetingID = @MeetingID
END


-- SP_MOM_Meetings_Delete
CREATE PROC SP_MOM_Meetings_Delete
    @MeetingID INT
AS
BEGIN
    DELETE FROM MOM_Meetings
    WHERE MeetingID = @MeetingID
END


-- SP_MOM_Meetings_SelectByID
CREATE PROC SP_MOM_Meetings_SelectByID
    @MeetingID INT
AS
BEGIN
    SELECT
        [dbo].MOM_Meetings.[MeetingID],
        [dbo].MOM_Meetings.[MeetingDate],
        [dbo].MOM_Meetings.[MeetingVenueID],
        [dbo].MOM_Meetings.[MeetingTypeID],
        [dbo].MOM_Meetings.[DepartmentID],
        [dbo].MOM_Meetings.[MeetingDescription],
        [dbo].MOM_Meetings.[DocumentPath],
        [dbo].MOM_Meetings.[Created],
        [dbo].MOM_Meetings.[Modified],
        [dbo].MOM_Meetings.[IsCancelled],
        [dbo].MOM_Meetings.[CancellationDateTime],
        [dbo].MOM_Meetings.[CancellationReason]
    FROM MOM_Meetings
    WHERE MeetingID = @MeetingID
END

