-- SP_MOM_MeetingType_SelectAll
ALTER PROC SP_MOM_MeetingType_SelectAll
as
begin
	select 
     [dbo].MOM_MeetingType.[MeetingTypeID]
    ,[dbo].MOM_MeetingType.[MeetingTypeName]
    ,[dbo].MOM_MeetingType.[Remarks]
    ,[dbo].MOM_MeetingType.[Created]
    ,[dbo].MOM_MeetingType.[Modified]
    from MOM_MeetingType
end

-- SP_MOM_MeetingType_Insert "Parlament attack" , nice , '2025/01/12' , '2025/12/21'
CREATE PROC SP_MOM_MeetingType_Insert
    @MeetingTypeName NVARCHAR(50),
    @Remarks NVARCHAR(50),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    INSERT INTO MOM_MeetingType
        (MeetingTypeName, Remarks, Created, Modified)
    VALUES
        (@MeetingTypeName, @Remarks, @Created, @Modified);
END;

-- SP_MOM_MeetingType_Delete 1
CREATE PROC SP_MOM_MeetingType_Delete
@MeetingTypeID int
as
begin 
    delete from MOM_MeetingType where MeetingTypeID = @MeetingTypeID
end

-- SP_MOM_MeetingType_Update 2 , "PTM" , 'nice' ,'2025/01/21' , '2025/01/21'
CREATE PROC SP_MOM_MeetingType_Update
    @MeetingTypeID int,
    @MeetingTypeName NVARCHAR(50),
    @Remarks NVARCHAR(50),
    @Created DATETIME,
    @Modified DATETIME
as
begin
    update MOM_MeetingType
    set 
    MeetingTypeName = @MeetingTypeName,
    Remarks = @Remarks,
    Created = @Created,
    Modified = @Modified
    where MeetingTypeID = @MeetingTypeID
end


-- SP_MOM_MeetingType_SelectbyID 2
ALTER PROC SP_MOM_MeetingType_SelectbyID
@MeetingTypeID int
as
begin 
    select 
     [dbo].MOM_MeetingType.[MeetingTypeID]
    ,[dbo].MOM_MeetingType.[MeetingTypeName]
    ,[dbo].MOM_MeetingType.[Remarks]
    ,[dbo].MOM_MeetingType.[Created]
    ,[dbo].MOM_MeetingType.[Modified]
    from MOM_MeetingType 
    where MeetingTypeID = @MeetingTypeID
end