IF NOT EXISTS(SELECT name FROM sys.database_principals WHERE name = 'USER_LOGIN') BEGIN 
	CREATE USER USER_LOGIN WITH password = 'TON_MOT_DE_PASSE';
	EXEC sp_addrolemember 'db_datareader', 'USER_LOGIN';
	EXEC sp_addrolemember 'db_datawriter', 'USER_LOGIN';
END


DELETE FROM TARIF;
DBCC CHECKIDENT ('TARIF', RESEED, 0);

DELETE FROM BATEAU;
DBCC CHECKIDENT ('BATEAU', RESEED, 0);

DELETE FROM FORMULE;
DBCC CHECKIDENT ('FORMULE', RESEED, 0);



INSERT INTO FORMULE (Libelle, Temps, Carburant) 
VALUES ('2h', 2, 1);

INSERT INTO FORMULE (Libelle, Temps, Carburant) 
VALUES ('4h', 4, 0);

INSERT INTO FORMULE (Libelle, Temps, Carburant) 
VALUES ('1j', 8, 0);


INSERT INTO BATEAU (Nom, Place, Taille, Type, Image)
VALUES ('Bateau CAPELLI', 7, 6.25, '150cv YAMAHA','CAPELLI.jpeg');

INSERT INTO BATEAU (Nom, Place, Taille, Type, Image)
VALUES ('Bateau Nova Joly', 9, 7, '200cv YAMAHA','NOVAJOLY.jpeg');

INSERT INTO TARIF (Prix, Id_bateau, Id_formule)
VALUES (220, 1, 1);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule)
VALUES (240, 1, 2);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule)
VALUES (350, 1, 3);

INSERT INTO TARIF (Prix, Id_bateau, Id_formule)
VALUES (260, 2, 1);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule)
VALUES (295, 2, 2);
INSERT INTO TARIF (Prix, Id_bateau, Id_formule)
VALUES (460, 2, 3);





