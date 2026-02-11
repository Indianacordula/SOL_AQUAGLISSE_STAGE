using API_AQUAGLISSE.Models;
using LIB_AQUAGLISSE;
using LIB_AQUAGLISSE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace API_AQUAGLISSE.Controllers
{
    [ApiController]
    [Route("/DEMANDE_RESERVATION")]
    
    public class Demande_reservationController : ControllerBase
    {
        private BDD_AQUAGLISSE _la_base;
        public Demande_reservationController(BDD_AQUAGLISSE la_base)
        {
            _la_base = la_base; 
        }

        [Authorize]
        [HttpPost("GetCreneau")]
        public async Task<IEnumerable<CreneauDto>> On_Get_crenaux_dispo([FromBody] CRENEAU P_creneau)
        {
            return await _la_base.Get_Creneau_dipo(P_creneau.id_bateau, P_creneau.date_choisis, P_creneau.dureeHeure);
        }

        [Authorize]
        [HttpPost("Add")] 
        public async Task<DEMANDE_RESERVATION> On_Ajoute_demande_reservation([FromBody] DEMANDE_RESERVATION P_demande)
        {
            return await _la_base.Ajoute_Demande_reservation(P_demande);
        }

        [Authorize(Roles = "True")]
        [HttpGet("Get")]
        public async Task<IEnumerable<INFO_DEMANDE_RESERVATION>> On_Get_All_Info()
        {
            return await _la_base.Get_Info_demande_reservation();   
        }

        [Authorize]
        [HttpGet("info")]
        public async Task<IActionResult> GetInfo([FromQuery(Name = "guid")]Guid guid)
        {
            var infos = await _la_base.Get_Info_demande_reservation(guid);

            if (infos == null || !infos.Any())
                return NotFound();

            return Ok(infos);
        }


        [Authorize (Roles = "True")]
        [HttpDelete("Delete")]
        public async Task<bool> On_Delete_demande([FromQuery(Name = "id")] int P_Id)
        {
            return await _la_base.Delete_reservation(P_Id);
        }

        [Authorize]
        [HttpDelete("DeleteByUser")]

        public async Task<ActionResult<bool>> On_delete_resrvation_bu_user([FromQuery(Name = "id")]int P_Id)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );
            var res = await _la_base.Delete_Reservation_by_idUser_id(userId, P_Id);
            if (res==false) return BadRequest();
            return Ok(res);
        }

        [Authorize(Roles = "True")]
        [HttpPut("Update/Statut")]
        public async Task<bool> On_Update_Statut([FromQuery(Name = "id")] int P_Id, [FromQuery(Name = "statut")] string P_statut)
        {
            return await _la_base.Validation_demande(P_Id, P_statut);  
        }


    }
}
