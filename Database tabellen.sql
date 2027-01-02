CREATE TABLE Spelleider (
spelleidernr INT NOT NULL,
accountnaam VARCHAR(20) NOT NULL,
wachtwoord VARCHAR(20) NOT NULL,
PRIMARY KEY (spelleidernr));

CREATE TABLE Serious_game (
sg_code VARCHAR(10) NOT NULL,
begeleider INT NOT NULL,
PRIMARY KEY (sg_code),
FOREIGN KEY (begeleider) REFERENCES Spelleider(spelleidernr)
ON UPDATE CASCADE ON DELETE NO ACTION);

CREATE TABLE Marktsegment (
marktsegmentnr INT NOT NULL,
naam VARCHAR(20) NOT NULL,
openingsuren INT NOT NULL,
factorPersoneelsbezetting DECIMAL(10,4) NOT NULL,
omzetPerKlant DECIMAL(18,2) NOT NULL,
PRIMARY KEY (marktsegmentnr),
CHECK (openingsuren > 0),
CHECK (factorPersoneelsbezetting > 0));

CREATE TABLE SupermarktType (
supermarktTypenr INT NOT NULL,
naam VARCHAR(20) NOT NULL,
startgeld DECIMAL(18,2) NOT NULL,
startschuld DECIMAL(18,2) NOT NULL,
winkeloppervlakte INT NOT NULL,
vulgraad DECIMAL(5,4) NOT NULL,
startAantalPersoneel INT NOT NULL,
startKlanttevredenheid DECIMAL(4,2) NOT NULL,
startDervingspercentage DECIMAL(5,4) NOT NULL, 
marketingbudgetPerJaar Decimal(18,2) NOT NULL,
segment INT NOT NULL,
PRIMARY KEY (supermarktTypenr),
FOREIGN KEY (segment) REFERENCES Marktsegment(marktsegmentnr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
CHECK (vulgraad BETWEEN 0 AND 1),
CHECK (startKlanttevredenheid BETWEEN 0 AND 10),
CHECK (startAantalPersoneel >= 0),
CHECK (winkeloppervlakte > 0),
CHECK (startDervingspercentage BETWEEN 0 AND 1));

CREATE TABLE Supermarkt (
supermarktnr INT NOT NULL,
naam VARCHAR(30) NOT NULL,
informatie VARCHAR(100) NOT NULL,
vaste_lasten DECIMAL(10,2) NOT NULL,
type INT NOT NULL,
PRIMARY KEY (supermarktnr),
FOREIGN KEY (type) REFERENCES SupermarktType(supermarktTypenr)
ON UPDATE NO ACTION ON DELETE NO ACTION);

CREATE TABLE Team (
groepscode VARCHAR(10) NOT NULL,
teamnaam VARCHAR(30) NOT NULL,
wachtwoord VARCHAR(20) NOT NULL,
hint VARCHAR(60) NULL,
teamscore DECIMAL(10,4) NOT NULL DEFAULT 0,
game VARCHAR(10) NOT NULL,
besturing INT NOT NULL UNIQUE,
PRIMARY KEY (groepscode),
FOREIGN KEY (game) REFERENCES Serious_game(sg_code)
ON UPDATE NO ACTION ON DELETE NO ACTION,
FOREIGN KEY (besturing) REFERENCES Supermarkt(supermarktnr)
ON UPDATE NO ACTION ON DELETE NO ACTION);

CREATE TABLE Ronde (
rondenr INT NOT NULL,
tijdsduur INT NOT NULL,
seizoen CHAR(10) NOT NULL,
tussenscore DECIMAL(10,4) NOT NULL DEFAULT 0,
spel VARCHAR(10) NOT NULL,
PRIMARY KEY (rondenr),
FOREIGN KEY (spel) REFERENCES Serious_game(sg_code)
ON UPDATE NO ACTION ON DELETE NO ACTION,
CHECK (seizoen IN ('Zomer', 'Herfst', 'Winter', 'Lente')),
CHECK (tijdsduur > 0));

CREATE TABLE Event (
eventnr INT NOT NULL, 
type VARCHAR(50) NOT NULL,
beschrijving VARCHAR(200) NOT NULL,
PRIMARY KEY (eventnr),
CHECK (type IN ('algemeen', 'speciale_dagen')));

CREATE TABLE KPI (
KPI_code VARCHAR(10) NOT NULL,
beschrijving VARCHAR(200) NOT NULL,
PRIMARY KEY (KPI_code));

CREATE TABLE Doel (
doelcode VARCHAR(20) NOT NULL,
doelnaam VARCHAR(50) NOT NULL,
succesfactor VARCHAR(50) NOT NULL,
PRIMARY KEY (doelcode));

CREATE TABLE Keuze (
keuzenr INT NOT NULL, 
invloed VARCHAR(50) NOT NULL,
kosten DECIMAL(10,2) NOT NULL DEFAULT 0,
PRIMARY KEY (keuzenr));

CREATE TABLE TeamKeuze (
teamkeuzenr INT NOT NULL,
keuzenr INT NOT NULL,
groepscode VARCHAR(10) NOT NULL,
rondenr INT NOT NULL,
PRIMARY KEY (teamkeuzenr),
FOREIGN KEY (keuzenr) REFERENCES Keuze(keuzenr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
FOREIGN KEY (groepscode) REFERENCES Team(groepscode)
ON UPDATE NO ACTION ON DELETE NO ACTION,
FOREIGN KEY (rondenr) REFERENCES Ronde(rondenr)
ON UPDATE NO ACTION ON DELETE NO ACTION);

CREATE TABLE Doelrichting (
doelcode VARCHAR(20) NOT NULL,
groepscode VARCHAR(10) NOT NULL, 
PRIMARY KEY (doelcode, groepscode),
FOREIGN KEY (doelcode) REFERENCES Doel(doelcode)
ON UPDATE CASCADE ON DELETE CASCADE,
FOREIGN KEY (groepscode) REFERENCES Team(groepscode)
ON UPDATE CASCADE ON DELETE CASCADE);

CREATE TABLE Gebeurtenis (
eventnr INT NOT NULL,
rondenr INT NOT NULL,
PRIMARY KEY (eventnr, rondenr),
FOREIGN KEY (eventnr) REFERENCES Event(eventnr)
ON UPDATE CASCADE ON DELETE CASCADE,
FOREIGN KEY (rondenr) REFERENCES Ronde(rondenr)
ON UPDATE CASCADE ON DELETE CASCADE);

CREATE TABLE Bepaling (
KPI_code VARCHAR(10) NOT NULL,
supermarktnr INT NOT NULL,
waarde DECIMAL(10,2) NOT NULL DEFAULT 0,
PRIMARY KEY (KPI_code, supermarktnr),
FOREIGN KEY (KPI_code) REFERENCES KPI(KPI_code)
ON UPDATE CASCADE ON DELETE CASCADE,
FOREIGN KEY (supermarktnr) REFERENCES Supermarkt(supermarktnr)
ON UPDATE CASCADE ON DELETE CASCADE);

CREATE TABLE SupermarktRondeResultaat (
resultaatnr INT NOT NULL,
supermarktnr INT NOT NULL,
rondenr INT NOT NULL,
geld DECIMAL(18,2) NOT NULL,
schuld DECIMAL(18,2) NOT NULL,
aantalPersoneel INT NOT NULL,
aantalKlantenPerDag DECIMAL(18,4) NOT NULL,
omzet DECIMAL(18,2) NOT NULL,
kosten DECIMAL(18,2) NOT NULL,
winst DECIMAL(18,2) NOT NULL,
PRIMARY KEY (resultaatnr),
UNIQUE (supermarktnr, rondenr),
FOREIGN KEY (supermarktnr) REFERENCES Supermarkt(supermarktnr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
FOREIGN KEY (rondenr) REFERENCES Ronde(rondenr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
CHECK (aantalPersoneel >= 0),
CHECK (aantalKlantenPerDag >= 0));

CREATE TABLE SupermarktScoreResultaat (
scoreResultaatnr INT NOT NULL,
resultaatnr INT NOT NULL UNIQUE,
scoreEfficiency DECIMAL(10,4) NOT NULL,
scoreFinancieel DECIMAL(10,4) NOT NULL,
scoreKlantvriendelijkheid DECIMAL(10,4) NOT NULL,
scoreSucces DECIMAL(10,4) NOT NULL,
scoreDoelen DECIMAL(10,4) NOT NULL,
totaleScore DECIMAL(10,4) NOT NULL,
PRIMARY KEY (scoreResultaatnr),
FOREIGN KEY (resultaatnr) REFERENCES SupermarktRondeResultaat(resultaatnr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
CHECK (scoreEfficiency BETWEEN 0 AND 20),
CHECK (scoreFinancieel BETWEEN 0 AND 15),
CHECK (scoreKlantvriendelijkheid BETWEEN 0 AND 20),
CHECK (scoreSucces BETWEEN 0 AND 15),
CHECK (scoreDoelen BETWEEN 0 AND 30),
CHECK (totaleScore BETWEEN 0 AND 100));

CREATE TABLE ScoreRegel (
scoreRegelnr INT NOT NULL,
naam VARCHAR(100) NOT NULL,
categorie VARCHAR(50) NOT NULL,
minimum DECIMAL(18,4) NOT NULL,
maximum DECIMAL(18,4) NOT NULL,
factor DECIMAL(18,4) NOT NULL,
maxPunten DECIMAL(10,4) NOT NULL,
KPI_code VARCHAR(10) NULL,
PRIMARY KEY (scoreRegelnr),
FOREIGN KEY (KPI_code) REFERENCES KPI(KPI_code)
ON UPDATE NO ACTION ON DELETE NO ACTION,
CHECK (maximum > minimum),
CHECK (maxPunten >= 0));

CREATE TABLE ScoreOnderdeelResultaat (
scoreOnderdeelResultaatnr INT NOT NULL,
scoreResultaatnr INT NOT NULL,
scoreRegelnr INT NOT NULL,
berekendeWaarde DECIMAL(18,4) NOT NULL,
behaaldePunten DECIMAL(10,4) NOT NULL,
PRIMARY KEY (scoreOnderdeelResultaatnr),
UNIQUE (scoreResultaatnr, scoreRegelnr),
FOREIGN KEY (scoreResultaatnr) REFERENCES SupermarktScoreResultaat(scoreResultaatnr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
FOREIGN KEY (scoreRegelnr) REFERENCES ScoreRegel(scoreRegelnr)
ON UPDATE NO ACTION ON DELETE NO ACTION,
CHECK (behaaldePunten >= 0));

INSERT INTO Spelleider VALUES 
(1, 'Marijn', 'MR1234@$'),
(2, 'Christian', 'CR41jgr'),
(3, 'Jelle', 'JL43t89');

INSERT INTO Serious_game VALUES
('SG1', 1),
('SG2', 2),
('SG3', 3);
