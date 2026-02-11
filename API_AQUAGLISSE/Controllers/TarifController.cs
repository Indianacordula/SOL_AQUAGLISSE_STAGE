using LIB_AQUAGLISSE;
using LIB_AQUAGLISSE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AQUAGLISSE.Controllers
{
    [ApiController]
    [Route("/TARIF")]
    public class TarifController : ControllerBase
    {
        private BDD_AQUAGLISSE _la_base;
        public TarifController(BDD_AQUAGLISSE la_base) 
        {
            _la_base = la_base;
        }

        [HttpGet("GetAllInfo")]
        public async Task<IEnumerable<INFO_TARIF>> On_Get_All_Info()
        {
            return await _la_base.Get_All_Tarif();
        }

        [Authorize(Roles = "True")]
        [HttpDelete("Delete")]
        public async Task<bool> On_Delete_Tarif([FromQuery(Name = "id")] int P_Id)
        {
            return await _la_base.Delete_tarif(P_Id);
        }

        [Authorize(Roles = "True")]
        [HttpPost("Add")]
        public async Task<TARIF> On_Add_Tarif([FromBody] TARIF P_Tarif)
        {
            return await _la_base.Ajoute_tarif(P_Tarif.Prix, P_Tarif.Id_bateau, P_Tarif.Id_formule);
        }
    }
}
