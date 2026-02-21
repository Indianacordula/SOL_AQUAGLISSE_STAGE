-- Création de l'utilisateur si nécessaire
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'CHOOSE ME')
BEGIN 
    CREATE USER USER_LOGIN WITH PASSWORD = 'choisr mdp';
    EXEC sp_addrolemember 'db_datareader', 'CHOOSE ME';
    EXEC sp_addrolemember 'db_datawriter', 'CHOOSE ME';
END

-- Vider les tables et réinitialiser les identités
DELETE FROM TARIF;
DBCC CHECKIDENT ('TARIF', RESEED, 0);

DELETE FROM BATEAU;
DBCC CHECKIDENT ('BATEAU', RESEED, 0);

DELETE FROM FORMULE;
DBCC CHECKIDENT ('FORMULE', RESEED, 0);

-- Insertion des formules
INSERT INTO FORMULE (Libelle, Temps, Carburant) VALUES ('2h', 2, 1);
INSERT INTO FORMULE (Libelle, Temps, Carburant) VALUES ('4h', 4, 0);
INSERT INTO FORMULE (Libelle, Temps, Carburant) VALUES ('1j', 8, 0);

-- Insertion des bateaux
INSERT INTO BATEAU (Nom, Place, Taille, Type, Image) VALUES ('Bateau CAPELLI', 7, 6.25, '150cv YAMAHA','CAPELLI.jpeg');
INSERT INTO BATEAU (Nom, Place, Taille, Type, Image) VALUES ('Bateau Nova Joly', 9, 7, '200cv YAMAHA','NOVAJOLY.jpeg');

-- Insertion des tarifs (en utilisant les Ids corrects)
INSERT INTO TARIF (Prix, Id_bateau, Id_formule) VALUES (220, 1, 1);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule) VALUES (240, 1, 2);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule) VALUES (350, 1, 3);

INSERT INTO TARIF (Prix, Id_bateau, Id_formule) VALUES (260, 2, 1);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule) VALUES (295, 2, 2);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule) VALUES (460, 2, 3);
