using LIB_AQUAGLISSE.Models;
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using System.ComponentModel;

namespace LIB_AQUAGLISSE;
public class BDD_AQUAGLISSE
{
    private readonly string _chaineConnexion;
    public BDD_AQUAGLISSE(string chaineConnexion)
    {
        _chaineConnexion = chaineConnexion;
    }
    //PARTIE INTERFACE ET LOGIQUE 


    //BATEAU
    public async Task<IEnumerable<BATEAU>> Get_All_Bateau()
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT * FROM BATEAU";
        var res = await la_base.QueryAsync<BATEAU>(SQL);
        return res;
    }

    public async Task<BATEAU> Ajoute_Bateau(BATEAU P_Bateau)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL =   "INSERT INTO BATEAU (Nom, Taille, Type, Place, Image) " +
                    "OUTPUT Inserted.* " +
                    "VALUES (@NOM, @TAILLE, @TYPE, @PLACE, @IMAGE)";
        var res = await la_base.QueryFirstOrDefaultAsync<BATEAU>(SQL, new
        {
            NOM = P_Bateau.Nom,
            TAILLE = P_Bateau.Taille,
            TYPE = P_Bateau.Type,
            PLACE = P_Bateau.Place,
            IMAGE = P_Bateau.Image
        });
        return res;
    }

    public async Task<bool> Delete_Bateau(int P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT 1 FROM BATEAU WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new
        {
            ID = P_Id
        });
        if(ok == 0) return false;

        SQL = "DELETE FROM BATEAU WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL,new
        {
            ID = P_Id
        });
        return res > 0;
    }

    public async Task<bool> Update_Bateau_Nom(int P_Id, string P_Nom)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        var SQL = "SELECT 1 FROM BATEAU WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { ID = P_Id });
        if (ok == 0) return false;

        SQL = "UPDATE BATEAU SET Nom = @NOM WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
            NOM = P_Nom
        });

        return res > 0;
    }

    public async Task<bool> Update_Bateau_Taille(int P_Id, decimal P_Taille)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        var SQL = "SELECT 1 FROM BATEAU WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { ID = P_Id });
        if (ok == 0) return false;

        SQL = "UPDATE BATEAU SET Taille = @TAILLE WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
            TAILLE = P_Taille
        });

        return res > 0;
    }

    public async Task<bool> Update_Bateau_Type(int P_Id, string P_Type)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        var SQL = "SELECT 1 FROM BATEAU WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { ID = P_Id });
        if (ok == 0) return false;

        SQL = "UPDATE BATEAU SET Type = @TYPE WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
            TYPE = P_Type
        });

        return res > 0;
    }

    public async Task<bool> Update_Bateau_Place(int P_Id, int P_Place)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        var SQL = "SELECT 1 FROM BATEAU WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { ID = P_Id });
        if (ok == 0) return false;

        SQL = "UPDATE BATEAU SET Place = @PLACE WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
            PLACE = P_Place
        });

        return res > 0;
    }

    public async Task<bool> Update_Bateau_Image(int P_Id, string P_Image)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        var SQL = "SELECT 1 FROM BATEAU WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { ID = P_Id });
        if (ok == 0) return false;

        SQL = "UPDATE BATEAU SET Image = @IMAGE WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
            IMAGE = P_Image
        });

        return res > 0;
    }

    //TARIF
    public async Task<IEnumerable<INFO_TARIF>> Get_All_Tarif()
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "EXEC sp_affiche_tarifs";
        var res = await la_base.QueryAsync<INFO_TARIF>(SQL, CommandType.StoredProcedure);
        return res;
    }


    public async Task<TARIF> Ajoute_tarif(int P_Prix, int P_Id_bateau, int P_Id_formule)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT 1 FROM TARIF WHERE Id_bateau = @ID_BATEAU " +
            "AND Id_formule = @ID_FORMULE";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new
        {
            ID_BATEAU = P_Id_bateau,
            ID_FORMULE = P_Id_formule
        });
        if(ok == 1) return null;
        SQL = "sp_ajoute_tarif";
        var res = await la_base.QueryFirstOrDefaultAsync<TARIF>(SQL, new
        {
            PRIX = P_Prix,
            ID_BATEAU = P_Id_bateau,
            ID_FORMULE = P_Id_formule
        }, commandType: CommandType.StoredProcedure);
        return res;
    }

    public async Task<bool> Delete_tarif(int P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT 1 FROM TARIF WHERE Id = @ID";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { ID = P_Id });
        if (ok == 0) return false;
        SQL = "DELETE FROM TARIF WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new { ID = P_Id });
        return res > 0;
    }

    //DEMANDE RESERVATION  

    public async Task<bool> Validation_demande(int P_Id, string P_statut)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = @"UPDATE DEMANDE_RESERVATION 
                    SET Statut = @STATUT
                    WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
            STATUT = P_statut,
        });
        return res > 0; 
    }

    public async Task<bool> Delete_reservation(int P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = @"SELECT 1 FROM DEMANDE_RESERVATION WHERE ID = @ID";
        var res = await la_base.ExecuteScalarAsync<int>(SQL, new
        {
            ID = P_Id,
        });
        if(res == 0) return false;
        SQL = "DELETE FROM DEMANDE_RESERVATION WHERE ID = @ID";
        res = await la_base.ExecuteAsync(SQL, new {ID =  P_Id});
        return res > 0; 
    }
    public async Task<List<CreneauDto>> Get_Creneau_dipo(int P_Id_bateau, DateTime P_jours, int dureeHeures)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        var SQL = @"
        SELECT * FROM DEMANDE_RESERVATION d
        JOIN TARIF t ON d.Id_tarif = t.Id
        WHERE d.Statut = 'confirme'
        AND CAST(d.Debut_reservation AS DATE) = @JOURS
        AND t.Id_bateau = @ID_BATEAU
        ORDER BY d.Debut_reservation 
    ";

        var reservations = await la_base.QueryAsync<DEMANDE_RESERVATION>(SQL, new
        {
            JOURS = P_jours.Date,
            ID_BATEAU = P_Id_bateau
        });

        // Plage horaire du jour
        DateTime jourDebut = P_jours.Date.AddHours(10);
        DateTime jourFin = P_jours.Date.AddHours(18);

        // Construire les intervalles occupés
        var intervalsOcc = reservations
            .Select(r => (
                Start: r.Debut_reservation,
                End: r.Fin_reservation.AddHours(1) // +1h préparation
            ))
            .OrderBy(i => i.Start)
            .ToList();

        // Ajouter un intervalle fictif de début et fin
        intervalsOcc.Insert(0, (jourDebut, jourDebut));
        intervalsOcc.Add((jourFin, jourFin));

        var dispo = new List<CreneauDto>();

        // Trouver les intervalles libres
        for (int i = 0; i < intervalsOcc.Count - 1; i++)
        {
            var endCurrent = intervalsOcc[i].End;
            var startNext = intervalsOcc[i + 1].Start;

            // Intervalle libre
            if (startNext > endCurrent)
            {
                var libreStart = endCurrent;
                var libreEnd = startNext;

                // Générer les créneaux possibles dans cet intervalle
                DateTime creneauStart = libreStart;

                while (creneauStart.AddHours(dureeHeures) <= libreEnd)
                {
                    var creneaux = new CreneauDto()
                    {
                        Debut = creneauStart,
                        Fin = creneauStart.AddHours(dureeHeures)
                    };
                    dispo.Add(creneaux);
                    creneauStart = creneauStart.AddMinutes(30); // pas de 30 min si tu veux
                }
            }
        }

        return dispo;
    }


    public async Task<IEnumerable<INFO_DEMANDE_RESERVATION>> Get_Info_demande_reservation()
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT * FROM vw_demande_reservation";
        var res = await la_base.QueryAsync<INFO_DEMANDE_RESERVATION>(SQL);
        return res;
    }
    public async Task<IEnumerable<INFO_DEMANDE_RESERVATION>> Get_Info_demande_reservation(Guid P_user)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT * FROM vw_demande_reservation WHERE Guid = @Guid";
        var res = await la_base.QueryAsync<INFO_DEMANDE_RESERVATION>(SQL, new {Guid = P_user});
        return res;
    }
    public async Task<DEMANDE_RESERVATION> Ajoute_Demande_reservation(DEMANDE_RESERVATION P_Reservation)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "INSERT INTO DEMANDE_RESERVATION (Statut, Debut_reservation, Fin_reservation, Id_utilisateur, Id_tarif) " +
                    "OUTPUT Inserted.* " +
                    "VALUES (@STATUT, @DATE_RESERVATION, @FIN_RESERVATION, @ID_UTILISATEUR, @ID_TARIF)";
        var res = await la_base.QueryFirstOrDefaultAsync<DEMANDE_RESERVATION>(SQL, new
        {
            STATUT = "en_attente",
            DATE_RESERVATION = P_Reservation.Debut_reservation,
            FIN_RESERVATION = P_Reservation.Fin_reservation,
            ID_UTILISATEUR = P_Reservation.Id_utilisateur,
            ID_TARIF = P_Reservation.Id_tarif
        });
        return res;
    }
    //FORMULE 

    public async Task<IEnumerable<FORMULE>> Get_All_Formule()
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT * FROM FORMULE";
        var res = await la_base.QueryAsync<FORMULE>(SQL);
        return res;
    }

    public async Task<UTILISATEUR_DTO> Phase_Login(string P_Email, string P_Password)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        string SQL = "SELECT * FROM UTILISATEUR WHERE Email=@EMAIL";
        var User_trouver = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new { EMAIL = P_Email });
        if (User_trouver == null) return null;
        bool OK = CRYPTO.Atteste_identiter(P_Password, User_trouver.Sel, User_trouver.Hash);

        if (OK != true) return null;
        return new UTILISATEUR_DTO()
        {
            Guid = User_trouver.Guid,
            Username = User_trouver.Username,
            Role = User_trouver.Role,
            Enabled = User_trouver.Enabled
        };
    }

    public async Task<UTILISATEUR_DTO> Ajoute_user(AJOUTE_USER P_User)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT 1 FROM UTILISATEUR WHERE Email = @EMAIL";
        var user = await la_base.ExecuteScalarAsync<int>(SQL, new { EMAIL = P_User.Email });
        if (user == 1) return null;

        var Info_securite = CRYPTO.Genere_Hash_Sel(P_User.Password);
        SQL = "INSERT INTO UTILISATEUR (Username, Hash, Sel, Role, Email, Nom, Prenom, Numero, Photo_permis) " +
                  "OUTPUT Inserted.* " +
                  "VALUES (@USERNAME, @HASH, @SEL, @ROLE, @EMAIL, @NOM, @PRENOM, @NUMERO, @PHOTO_PERMIS)";
        var Utilisateur = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            USERNAME = P_User.Username,
            HASH = Info_securite.Hash,
            SEL = Info_securite.Sel,
            ROLE = 0,
            EMAIL = P_User.Email,
            NOM = P_User.Nom,
            PRENOM = P_User.Prenom,
            NUMERO = P_User.Numero, 
            PHOTO_PERMIS = P_User.Photos_permis

        });
        return new UTILISATEUR_DTO()
        {
            Username = Utilisateur.Username,
            Role = Utilisateur.Role,
            Guid = Utilisateur.Guid,
        };
    }

    public async Task<UTILISATEUR_DTO> Modifier_username(string P_Username, Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "UPDATE UTILISATEUR SET Username = @USERNAME OUTPUT Inserted.* WHERE Guid = @GUID";
        var res = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            USERNAME = P_Username,
            GUID = P_Id
        });
        if (res == null) return null;
        return new UTILISATEUR_DTO()
        {
            Guid = res.Guid,
            Username = res.Username,
            Role = res.Role,
            Email = res.Email,
            Nom = res.Nom,
            Numero = res.Numero,
            Prenom = res.Prenom
        };
    }
    public async Task<UTILISATEUR_DTO> Modifier_email(string P_Email, Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "UPDATE UTILISATEUR SET Email = @EMAIL OUTPUT Inserted.* WHERE Guid = @GUID";
        var res = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            EMAIL = P_Email,
            GUID = P_Id
        });
        if (res == null) return null;
        return new UTILISATEUR_DTO()
        {
            Guid = res.Guid,
            Username = res.Username,
            Role = res.Role,
            Email = res.Email,
            Nom = res.Nom,
            Numero = res.Numero,
            Prenom = res.Prenom
        };
    }

    public async Task<UTILISATEUR_DTO> Modifier_Prenom(string P_Prenom, Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "UPDATE UTILISATEUR SET Prenom = @PRENOM OUTPUT Inserted.* WHERE Guid = @GUID";
        var res = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            PRENOM = P_Prenom,
            GUID = P_Id
        });

        if (res == null) return null;

        return new UTILISATEUR_DTO()
        {
            Guid = res.Guid,
            Username = res.Username,
            Role = res.Role,
            Email = res.Email,
            Nom = res.Nom,
            Numero = res.Numero,
            Prenom = res.Prenom
        };
    }

    public async Task<UTILISATEUR_DTO> Modifier_Nom(string P_Nom, Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "UPDATE UTILISATEUR SET Nom = @NOM OUTPUT Inserted.* WHERE Guid = @GUID";
        var res = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            NOM = P_Nom,
            GUID = P_Id
        });

        if (res == null) return null;

        return new UTILISATEUR_DTO()
        {
            Guid = res.Guid,
            Username = res.Username,
            Role = res.Role,
            Email = res.Email,
            Nom = res.Nom,
            Numero = res.Numero,
            Prenom = res.Prenom
        };
    }


    public async Task<UTILISATEUR_DTO> Modifier_info_Password(Guid P_Guid, string Ancien_Password, string Nouveau_Password)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        string SQL = "SELECT Email FROM UTILISATEUR Where Guid=@GUID";
        var res = await la_base.QuerySingleOrDefaultAsync<string>(SQL, new { GUID = P_Guid });

        if (res == null) return null;

        var login = await Phase_Login(res, Ancien_Password);
        if (login == null) return null;

        SQL = "UPDATE UTILISATEUR SET Hash = @HASH, Sel = @SEL " +
            "OUTPUT Inserted.* " +
            "WHERE Guid = @GUID";

        var Info_securite = CRYPTO.Genere_Hash_Sel(Nouveau_Password);
        var Changement = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            GUID = P_Guid,
            HASH = Info_securite.Hash,
            SEL = Info_securite.Sel
        });

        return new UTILISATEUR_DTO
        {
            Guid = Changement.Guid,
            Username = Changement.Username,
            Role = Changement.Role,
            Email = Changement.Email,
            Nom = Changement.Nom,
            Numero = Changement.Numero,
            Prenom = Changement.Prenom
        };
    }
    public async Task<UTILISATEUR_DTO> Modifier_photo(string P_photo, Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "UPDATE UTILISATEUR SET Photo_profile = @PHOTO_PROFILE OUTPUT Inserted.* WHERE Guid = @GUID";
        var res = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR>(SQL, new
        {
            PHOTO_PROFILE = P_photo,
            GUID = P_Id
        });
        if (res == null) return null;
        return new UTILISATEUR_DTO()
        {
            Guid = res.Guid,
            Username = res.Username,
            Role = res.Role,
            Email = res.Email,
            Nom = res.Nom,
            Numero = res.Numero,
            Prenom = res.Prenom
        };

    }

    public async Task<bool> Disable_User(Guid P_guid)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        
        string SQL = "SELECT 1 FROM UTILISATEUR WHERE Guid = @Guid";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new {Guid = P_guid});
        
        if(ok == 0) return false;
        SQL = "UPDATE UTILISATEUR SET Enabled = 0 WHERE Guid = @Guid";
        
        var res = await la_base.ExecuteAsync(SQL, new {Guid = P_guid});
        return res > 0;
    }

    public async Task<bool> Enable_User(Guid P_guid)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        string SQL = "SELECT 1 FROM UTILISATEUR WHERE Guid = @Guid";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new { Guid = P_guid });

        if (ok == 0) return false;

        SQL = "UPDATE UTILISATEUR SET Enabled = 1 WHERE Guid = @Guid";
        var res = await la_base.ExecuteAsync(SQL, new { Guid = P_guid });

        return res > 0;
    }

    public async Task<bool> Supp_User(Guid P_Guid)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        string SQL = "SELECT 1 FROM UTILISATEUR WHERE Guid = @GUID AND Role = @Role";
        int res = await la_base.ExecuteScalarAsync<int>(SQL, new
        {
            GUID = P_Guid,
            Role = false
        });
        if (res == 0) return false;

        SQL = "DELETE FROM UTILISATEUR WHERE Guid = @GUID";
        res = await la_base.ExecuteAsync(SQL, new { GUID = P_Guid });
        return res > 0;


    }

    public async Task<IEnumerable<UTILISATEUR_DTO>> Get_All_Utilisateur()
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT * FROM UTILISATEUR";
        var les_utilisateurs = await la_base.QueryAsync<UTILISATEUR>(SQL);
        var les_user_dto = les_utilisateurs.Select(u => new UTILISATEUR_DTO
        {
            Guid = u.Guid,
            Username = u.Username,
            Role = u.Role,
            Email = u.Email,
            Nom = u.Nom,
            Numero = u.Numero,
            Prenom = u.Prenom,
            Enabled = u.Enabled,    
        });
        return les_user_dto;
    }
    public async Task<UTILISATEUR_DTO> Get_User_By_Id(Guid P_guid)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT * FROM UTILISATEUR WHERE Guid = @GUID";
        var utilisateurs = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR_DTO>(SQL, new
        {
            GUID = P_guid
        });
        return utilisateurs;
    }

    public async Task<Uri> Reset_Password(string P_email)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        // Vérifier si l'utilisateur existe
        var SQL = "SELECT Guid FROM UTILISATEUR WHERE Email = @EMAIL";
        var res = await la_base.QueryFirstOrDefaultAsync<Guid>(SQL, new { EMAIL = P_email });
        if (res == Guid.Empty) return null;

        // Vérifier si un token récent existe déjà
        var sqlCheck = @"SELECT Expire FROM RESET_PASSWORD 
                     WHERE Id_User = @Id_User 
                     ORDER BY Expire DESC";

        var lastExpire = await la_base.QueryFirstOrDefaultAsync<DateTime?>(sqlCheck, new { Id_User = res });

        if (lastExpire != null && lastExpire > DateTime.UtcNow)
        {
            // Un token existe déjà et n'est pas expiré
            return null;
        }

        // Générer un nouveau token
        var token = Guid.NewGuid();

        SQL = @"INSERT INTO RESET_PASSWORD (Id_User, Token, Expire)
            VALUES (@Id_User, @Token, @Expire)";

        var insert = await la_base.ExecuteAsync(SQL, new
        {
            Id_User = res,
            Token = token,
            Expire = DateTime.UtcNow.AddMinutes(5)
        });

        if (insert == 0) return null;

        var link_reset = new Uri($"https://localhost:7204/reset-password/{token}");
        return link_reset;
    }

    public async Task<bool> ApplyResetPassword(Guid token, string newPassword)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);

        // 1. Vérifier si le token existe et n'est pas expiré
        var SQL = @"SELECT Id_User 
                FROM RESET_PASSWORD 
                WHERE Token = @Token 
                AND Expire > GETUTCDATE()";

        var userId = await la_base.QueryFirstOrDefaultAsync<Guid>(SQL, new { Token = token });

        if (userId == Guid.Empty)
            return false; // token invalide ou expiré

        // 2. Modifier le mot de passe de l'utilisateur
        SQL = "UPDATE UTILISATEUR SET Hash = @HASH, Sel = @SEL " +
            "WHERE Guid = @GUID";

        var Info_securite = CRYPTO.Genere_Hash_Sel(newPassword);
        var update = await la_base.ExecuteAsync(SQL, new
        {
            HASH = Info_securite.Hash,
            SEL = Info_securite.Sel,
            GUID = userId
        });

        if (update == 0)
            return false;

        // 3. Supprimer le token pour éviter réutilisation
        SQL = "DELETE FROM RESET_PASSWORD WHERE Token = @Token";
        await la_base.ExecuteAsync(SQL, new { Token = token });

        return true;
    }


    //InsertRefreshToken (RefreshToken refresh, string Username) 
    public async Task<bool> InsertRefreshToken(RefreshToken P_refresh, Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var hash = CRYPTO.HashToken(P_refresh.Token);
        string SQL = "INSERT INTO RefreshToken (Token, CreateDate, Expires, Enabled, Id_user) " +
                    "VALUES (@TOKEN, @CREATEDATE, @EXPIRES, @ENABLED, @ID_USER)";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            TOKEN = hash,
            CREATEDATE = P_refresh.CreateDate,
            EXPIRES = P_refresh.Expires,
            ENABLED = P_refresh.Enabled,
            ID_USER = P_Id

        });

        return res > 0;
    }

    //DisableUserToken(string token)

    public async Task<bool> DisableUserToken(string P_token)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        string hash_token = CRYPTO.HashToken(P_token);
        string SQL = "UPDATE RefreshToken SET Enabled = 0 WHERE Token = @TOKEN";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            TOKEN = hash_token
        });
        return res > 0;
    }
    //DisableUserTokenByEmail(string email)

    public async Task<bool> DisableUserTokenById(Guid P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        string SQL = "UPDATE RefreshToken SET Enabled = 0 WHERE Id_user = @ID_USER";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID_USER = P_Id
        });
        return res > 0;
    }

    //IsRefreshTokenValid(string token)
    public async Task<bool> IsRefreshTokenValid(string P_token)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var hash_token = CRYPTO.HashToken(P_token);
        string SQL = "SELECT 1 FROM RefreshToken WHERE Token = @TOKEN " +
            "AND Enabled = 1 " +
            "AND Expires >= GETUTCDATE()";
        var res = await la_base.ExecuteScalarAsync<int>(SQL, new
        {
            TOKEN = hash_token
        });
        return res > 0;
    }

    //FindUserByToken(string token) 
    public async Task<UTILISATEUR_DTO> GetUserByToken(string P_Token)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var hash_token = CRYPTO.HashToken(P_Token);
        string SQL = "SELECT UTILISATEUR.* FROM UTILISATEUR " +
            "JOIN RefreshToken ON UTILISATEUR.Guid = RefreshToken.Id_user " +
            "WHERE Token = @TOKEN";
        var res = await la_base.QueryFirstOrDefaultAsync<UTILISATEUR_DTO>(SQL, new
        {
            TOKEN = hash_token
        });
        return res;
    }

    public async Task<bool> Delete_Reservation_by_idUser_id(Guid P_Guid, int P_Id)
    {
        using SqlConnection la_base = new SqlConnection(_chaineConnexion);
        var SQL = "SELECT 1 FROM DEMANDE_RESERVATION WHERE Id = @ID AND Id_utilisateur = @Guid";
        var ok = await la_base.ExecuteScalarAsync<int>(SQL, new
        {
            ID = P_Id,
            Guid = P_Guid,
        });
        if(ok == 0) return false;
        SQL = "DELETE FROM DEMANDE_RESERVATION WHERE Id = @ID";
        var res = await la_base.ExecuteAsync(SQL, new
        {
            ID = P_Id,
        });
        return res > 0;
    }


}
