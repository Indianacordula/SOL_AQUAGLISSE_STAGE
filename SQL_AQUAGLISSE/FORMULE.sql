CREATE TABLE [dbo].[FORMULE]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Libelle] NVARCHAR(3) NOT NULL 
         CHECK (Libelle IN ('2h', '4h', '1j')),
	[Temps] INT NOT NULL,
	[Carburant] BIT NOT NULL

)
