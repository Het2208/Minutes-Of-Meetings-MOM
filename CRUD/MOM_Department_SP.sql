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


-- SP_MOM_Department_Insert "HR", '2025/01/12', '2025/01/21'
CREATE PROC SP_MOM_Department_Insert
    @DepartmentName NVARCHAR(100),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    INSERT INTO MOM_Department
        (DepartmentName, Created, Modified)
    VALUES
        (@DepartmentName, @Created, @Modified)
END


-- SP_MOM_Department_Delete 1
CREATE PROC SP_MOM_Department_Delete
    @DepartmentID INT
AS
BEGIN
    DELETE FROM MOM_Department
    WHERE DepartmentID = @DepartmentID
END


-- SP_MOM_Department_Update 2, "Finance", '2025/01/12', '2025/01/21'
CREATE PROC SP_MOM_Department_Update
    @DepartmentID INT,
    @DepartmentName NVARCHAR(100),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    UPDATE MOM_Department
    SET
        DepartmentName = @DepartmentName,
        Created = @Created,
        Modified = @Modified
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

