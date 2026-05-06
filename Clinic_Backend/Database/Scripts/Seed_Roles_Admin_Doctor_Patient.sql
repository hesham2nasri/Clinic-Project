-- Seed roles required by Policy-Based Authorization.
-- Run once if these roles do not already exist.

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Admin')
    INSERT INTO Roles (RoleName) VALUES ('Admin');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Doctor')
    INSERT INTO Roles (RoleName) VALUES ('Doctor');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Patient')
    INSERT INTO Roles (RoleName) VALUES ('Patient');

-- Example role assignment:
-- INSERT INTO UserRoles (UserID, RoleID)
-- SELECT 1, RoleID FROM Roles WHERE RoleName = 'Admin';
