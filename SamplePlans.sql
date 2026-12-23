-- Optional manual equivalent of the automatic Session 07 JSON seed.
-- Startup already seeds these plans if GymDbSession07.Plans is empty.
IF NOT EXISTS (SELECT 1 FROM Plans)
BEGIN
    INSERT INTO Plans (Name, Description, DurationDays, Price, IsActive)
    VALUES
    ('Basic Plan', 'Access to gym equipment during staffed hours', 30, 300.0, 1),
    ('Standard Plan', 'Includes gym equipment and 2 group classes per week', 60, 500.0, 1),
    ('Premium Plan', 'Unlimited access to equipment, classes, and sauna', 90, 900.0, 1),
    ('Annual Plan', 'Full year access with personal trainer sessions', 365, 3000.0, 1);
END;
