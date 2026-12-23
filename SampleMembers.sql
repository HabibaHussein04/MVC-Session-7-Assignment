-- Optional fictional sample data for testing the Session 07 Member module.
-- Run in GymDbSession07 after startup seeds plans.
-- Inserts only into an empty Members table. No real member data is used.
IF NOT EXISTS (SELECT 1 FROM Members)
BEGIN
    INSERT INTO Members
        (Name, Email, Phone, Gender, DateOfBirth, Address_BuildingNumber, Address_Street, Address_City)
    VALUES
        ('Demo Member Active', 'active@example.test', '01000000001', 1, '2000-05-10', 10, 'Demo Street', 'Cairo'),
        ('Demo Member Upcoming', 'upcoming@example.test', '01100000002', 2, '2001-06-15', 20, 'Demo Street', 'Cairo'),
        ('Demo Member No Membership', 'none@example.test', '01200000003', 1, '2002-07-20', 30, 'Demo Street', 'Cairo'),
        ('Demo Member Expired', 'expired@example.test', '01500000004', 2, '2003-08-25', 40, 'Demo Street', 'Cairo');

    DECLARE @Now datetime2 = GETDATE();
    DECLARE @Basic int = (SELECT TOP (1) Id FROM Plans WHERE Name = 'Basic Plan' ORDER BY Id);
    DECLARE @Standard int = (SELECT TOP (1) Id FROM Plans WHERE Name = 'Standard Plan' ORDER BY Id);
    DECLARE @Premium int = (SELECT TOP (1) Id FROM Plans WHERE Name = 'Premium Plan' ORDER BY Id);

    IF @Basic IS NOT NULL
        INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate)
        SELECT Id, @Basic, DATEADD(day,-5,@Now), DATEADD(day,25,@Now) FROM Members WHERE Email = 'active@example.test';
    IF @Standard IS NOT NULL
        INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate)
        SELECT Id, @Standard, DATEADD(day,7,@Now), DATEADD(day,97,@Now) FROM Members WHERE Email = 'upcoming@example.test';
    IF @Premium IS NOT NULL
        INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate)
        SELECT Id, @Premium, DATEADD(day,-200,@Now), DATEADD(day,-20,@Now) FROM Members WHERE Email = 'expired@example.test';
END;
