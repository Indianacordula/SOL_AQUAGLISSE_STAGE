using API_CLIENT.Models;
using System;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace BLAZOR_AQUAGLISSE.Services
{
    public class ResourceService
    {
        public readonly APIService apiService;

        public ResourceService(APIService apiService)
        {
            this.apiService = apiService;
        }

        // ========================
        // DEMANDE RESERVATION
        // ========================
        public async Task<List<INFO_DEMANDE_RESERVATION>> Get_All_Info_Demande_Reservation()
        {
            try
            {
                var res = await apiService.GetAsync("/DEMANDE_RESERVATION/Get");
                var reponseString = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<INFO_DEMANDE_RESERVATION>>(reponseString) ?? new List<INFO_DEMANDE_RESERVATION>();
            }
            catch (Exception)
            {
                return new List<INFO_DEMANDE_RESERVATION>();
            }
        }
        public async Task<List<INFO_DEMANDE_RESERVATION>> Get_All_Info_Demande_Reservation_User(Guid Guid)
        {
            try
            {
                var res = await apiService.GetAsync($"/DEMANDE_RESERVATION/info?guid={Guid}");
                var reponseString = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<INFO_DEMANDE_RESERVATION>>(reponseString) ?? new List<INFO_DEMANDE_RESERVATION>();
            }
            catch (Exception)
            {
                return new List<INFO_DEMANDE_RESERVATION>();
            }
        }

        public async Task<List<INFO_DEMANDE_RESERVATION>> Get_All_Reservation()
        {
            try
            {
                var res = await apiService.GetAsync("/DEMANDE_RESERVATION/Get");
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<INFO_DEMANDE_RESERVATION>>(response) ?? new List<INFO_DEMANDE_RESERVATION>();
            }
            catch (Exception)
            {
                return new List<INFO_DEMANDE_RESERVATION>();
            }
        }

        public async Task<DEMANDE_RESERVATION> Add_Demande_Reservation(DEMANDE_RESERVATION P_demande)
        {
            try
            {
                var res = await apiService.PostAsync("/DEMANDE_RESERVATION/Add", P_demande);
                var reponse = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<DEMANDE_RESERVATION>(reponse);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> Delete_demande(int P_Id)
        {
            try
            {
                var res = await apiService.DeleteAsync($"/DEMANDE_RESERVATION/Delete?id={P_Id}");
                var responseString = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(responseString);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Delete_reservation(int P_Id)
        {
            try
            {
                var res = await apiService.DeleteAsync($"/DEMANDE_RESERVATION/Delete/{P_Id}");
                var reponseString = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(reponseString);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Modifie_Statut_reservation(int P_Id, string P_Statut)
        {
            try
            {
                var res = await apiService.PutAsync($"/DEMANDE_RESERVATION/Update/Statut?id={P_Id}&statut={P_Statut}", null);
                var reponseString = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(reponseString);
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ========================
        // CRENEAU
        // ========================

        public async Task<List<CreneauDto>> Get_All_Creneaux_bat_and_id(CRENEAU P_crenau)
        {
            try
            {
                var res = await apiService.PostAsync("/DEMANDE_RESERVATION/GetCreneau", P_crenau);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<CreneauDto>>(response) ?? new List<CreneauDto>();
            }
            catch (Exception)
            {
                return new List<CreneauDto>();
            }
        }

        // ========================
        // TARIF
        // ========================

        public async Task<List<INFO_TARIF>> Get_info_tarif()
        {
            try
            {
                var res = await apiService.GetAsync("/TARIF/GetAllInfo");
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<INFO_TARIF>>(json) ?? new List<INFO_TARIF>();
            }
            catch (Exception)
            {
                return new List<INFO_TARIF>();
            }
        }

        public async Task<TARIF> AddTarif(TARIF tarif)
        {
            try
            {
                var res = await apiService.PostAsync("/TARIF/Add", tarif);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<TARIF>(response);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteTarif(int id)
        {
            try
            {
                var res = await apiService.DeleteAsync($"/TARIF/Delete?id={id}");
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(response);
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ========================
        // FORMULE
        // ========================

        public async Task<List<FORMULE>> Get_infos_formule()
        {
            try
            {
                var res = await apiService.GetAsync("/FORMULE/GetAll");
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<FORMULE>>(json) ?? new List<FORMULE>();
            }
            catch (Exception)
            {
                return new List<FORMULE>();
            }
        }

        // ========================
        // BATEAU
        // ========================

        public async Task<List<BATEAU>> Get_info_bateau()
        {
            try
            {
                var res = await apiService.GetAsync("/BATEAU/GetAll");
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<BATEAU>>(json) ?? new List<BATEAU>();
            }
            catch (Exception)
            {
                return new List<BATEAU>();
            }
        }

        public async Task<BATEAU> AddBateau(BATEAU bateau)
        {
            try
            {
                var res = await apiService.PostAsync("/BATEAU/Add", bateau);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<BATEAU>(response);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteBateau(int id)
        {
            try
            {
                var res = await apiService.DeleteAsync($"/BATEAU/Delete?id={id}");
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(response);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateBateauNom(int id, string nom)
        {
            try
            {
                var res = await apiService.PutAsync($"/BATEAU/Update/Nom?id={id}&nom={nom}", null);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(response);
            }
            catch (Exception)
            {
                return false;
            }
        }

       

        public async Task<bool> UpdateBateauTaille(int id, decimal taille)
        {
        try
        {
            var tailleStr = taille.ToString(CultureInfo.InvariantCulture);

            var res = await apiService.PutAsync(
                $"/BATEAU/Update/Taille?id={id}&taille={tailleStr}",
                null
            );

            var response = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<bool>(response);
        }
        catch
        {
            return false;
        }
    }


    public async Task<bool> UpdateBateauType(int id, string type)
        {
            try
            {
                var res = await apiService.PutAsync($"/BATEAU/Update/Type?id={id}&type={type}", null);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(response);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateBateauPlace(int id, int place)
        {
            try
            {
                var res = await apiService.PutAsync($"/BATEAU/Update/Place?id={id}&place={place}", null);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(response);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateBateauImage(int id, string image)
        {
            try
            {
                var res = await apiService.PutAsync($"/BATEAU/Update/Image?id={id}&image={image}", null);
                var response = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(response);
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ========================
        // UTILISATEUR
        // ========================

        public async Task<UTILISATEUR_DTO> Add_User(AJOUTE_USER P_user)
        {
            try
            {
                var res = await apiService.PostAsync("/USER/Add", P_user);
                var reponse = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(reponse);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<UTILISATEUR_DTO>> Get_All_User()
        {
            try
            {
                var res = await apiService.GetAsync("/USER/GetAll");
                var reponse = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<UTILISATEUR_DTO>>(reponse) ?? new List<UTILISATEUR_DTO>(); ;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<UTILISATEUR_DTO> Get_User_By_Id(Guid P_guid)
        {
            try
            {
                var res = await apiService.GetAsync($"/USER/GetUser?id={P_guid}");
                var reponse = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(reponse) ?? new UTILISATEUR_DTO(); ;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // ========================
        // MODIFICATION UTILISATEUR
        // ========================

        public async Task<UTILISATEUR_DTO> Update_Username(string username)
        {
            try
            {
                var res = await apiService.PutAsync($"/USER/Update/Username?username={username}", null);
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task<UTILISATEUR_DTO> Update_Email(string email)
        {
            try
            {
                var res = await apiService.PutAsync($"/USER/Update/Email?email={email}", null);
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task<UTILISATEUR_DTO> Update_Prenom(string prenom)
        {
            try
            {
                var res = await apiService.PutAsync($"/USER/Update/Prenom?prenom={prenom}", null);
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task<UTILISATEUR_DTO> Update_Nom(string nom)
        {
            try
            {
                var res = await apiService.PutAsync($"/USER/Update/Nom?nom={nom}", null);
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task<UTILISATEUR_DTO> Update_Photo(string photo)
        {
            try
            {
                var res = await apiService.PutAsync($"/USER/Update/Photo?photo={photo}", null);
                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(json);
            }
            catch
            {
                return null;
            }
        }
        public class Modif_password()
        {
            public string ancienPassword {  get; set; }
            public string nouveauPassword {  get; set; }
        }
        public async Task<UTILISATEUR_DTO> Update_Password(Modif_password P_modif)
        {
            try
            {
                var res = await apiService.PutAsync(
                    $"/USER/Update/Password",
                    P_modif);

                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<UTILISATEUR_DTO>(json);
            }
            catch
            {
                return null;
            }
        }

        // ========================
        // SUPPRESSION UTILISATEUR
        // ========================

        public async Task<bool> Delete_User()
        {
            try
            {
                var res = await apiService.DeleteAsync("/USER/Delete");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }


        public async Task<ResetPasswordResponse> ForgotPassword(string email)
        {
            try
            {
                var res = await apiService.PostAsync("/USER/ForgotPassword", email);

                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ResetPasswordResponse>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> ResetPassword(Guid token, string newPassword)
        {
            try
            {
                var res = await apiService.PostAsync("/USER/ResetPassword", new
                {
                    Token = token,
                    NewPassword = newPassword
                });

                var json = await res.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<bool>(json);
            }
            catch
            {
                return false;
            }
        }
        // ========================
        // UTILISATEUR - DESACTIVER
        // ========================
        public async Task<bool> DisableUser(Guid userGuid)
        {
            try
            {
                // Appel au endpoint PUT /USER/DisableUser?guid=...
                var res = await apiService.PutAsync($"/USER/DisableUser?guid={userGuid}", null);

                // Lecture de la réponse
                var json = await res.Content.ReadAsStringAsync();

                // On renvoie true si succès
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // ========================
        // UTILISATEUR - ACTIVER
        // ========================
        public async Task<bool> EnableUser(Guid userGuid)
        {
            try
            {
                var res = await apiService.PutAsync($"/USER/EnableUser?guid={userGuid}", null);
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> Delete_Reservation_By_Guid_Id(int Id)
        {
            try
            {
                var res = await apiService.DeleteAsync($"/DEMANDE_RESERVATION/DeleteByUser?id={Id}");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

    }
}