-- SP_MOM_Department_SelectAll
CREATE PROC SP_MOM_Department_SelectAll
AS
BEGIN
    SELECT
        [dbo].MOM_Department.[DepartmentID],
        [dbo].MOM_Department.[DepartmentName],
        [dbo].MOM_Department.[Created],
        [dbo].MOM_Department.[Modified]
    FROM MOM_Department
END

create proc SP_MOM_Department_DropDown
as 
begin
 select 
        [dbo].MOM_Department.[DepartmentID],
        [dbo].MOM_Department.[DepartmentName]
    from MOM_Department
end

-- SP_MOM_Department_Insert "hrrrr", '2025/01/12', '2025/01/21'
alter PROC SP_MOM_Department_Insert
    @DepartmentName NVARCHAR(100)
AS
BEGIN
    INSERT INTO MOM_Department
        (DepartmentName , Created , Modified)
    VALUES
        (@DepartmentName , GETDATE(), GETDATE())
END


    -- SP_MOM_Department_Delete 7
    CREATE PROC SP_MOM_Department_Delete
        @DepartmentID INT
    AS
    BEGIN
        DELETE FROM MOM_Department
        WHERE DepartmentID = @DepartmentID
    END


-- SP_MOM_Department_Update 2, "Finance", '2025/01/12', '2025/01/21'
alter PROC SP_MOM_Department_Update
    @DepartmentID INT,
    @DepartmentName NVARCHAR(100)
AS
BEGIN
    UPDATE MOM_Department
    SET
        DepartmentName = @DepartmentName,
        Modified = GETDATE()
    WHERE DepartmentID = @DepartmentID
END


-- SP_MOM_Department_SelectbyID 2
CREATE PROC SP_MOM_Department_SelectbyID
    @DepartmentID INT
AS
BEGIN
    SELECT
        [dbo].MOM_Department.[DepartmentID],
        [dbo].MOM_Department.[DepartmentName],
        [dbo].MOM_Department.[Created],
        [dbo].MOM_Department.[Modified]
    FROM MOM_Department
    WHERE DepartmentID = @DepartmentID
END

