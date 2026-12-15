/* SELECT * FUSE Gameflow3;
GO

CREATE VIEW Tussenscore_ranglijst AS
SELECT T.groepscode, T.teamnaam, SUM(B.waarde) AS tussenscore
FROM Team T
JOIN Supermarkt S
ON T.groepscode = S.groep
JOIN Bepaling B
ON S.supermarktnr = B.supermarktnr
GROUP BY T.groepscode, T.teamnaam;

GO

CREATE VIEW Eindscore_ranglijst AS
SELECT T.groepscode, T.teamnaam, SUM(B.waarde) AS eindscore
FROM Team T
JOIN Supermarkt S
ON T.groepscode = S.groep
JOIN Bepaling B
ON S.supermarktnr = B.supermarktnr
GROUP BY T.groepscode, T.teamnaam; */

USE Gameflow3;

SELECT
    U.UserName,
    R.Name AS Rol
FROM AspNetUsers U
JOIN AspNetUserRoles UR ON U.Id = UR.UserId
JOIN AspNetRoles R ON UR.RoleId = R.Id
WHERE U.UserName IN (
    'admin@test.nl',
    'spelleider@test.nl'
);