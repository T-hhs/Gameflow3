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

SELECT TK.Id, TK.TeamId, TK.RondeId, K.Naam
FROM TeamKeuzes TK
JOIN Keuzes K ON TK.KeuzeId = K.Id
WHERE TK.TeamId = 1 AND TK.RondeId = 2;