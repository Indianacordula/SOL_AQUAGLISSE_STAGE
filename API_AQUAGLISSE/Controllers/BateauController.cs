using LIB_AQUAGLISSE;
using LIB_AQUAGLISSE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AQUAGLISSE.Controllers
{
    [ApiController]
    [Route("/BATEAU")]
    public class BateauController : ControllerBase
    {
        private readonly BDD_AQUAGLISSE _la_base;

        public BateauController(BDD_AQUAGLISSE la_base)
        {
            _la_base = la_base;
        }

        // ========================
        // GET
        // ========================
        [HttpGet("GetAll")]
        public async Task<IEnumerable<BATEAU>> On_Get_All_Bateau()
        {
            return await _la_base.Get_All_Bateau();
        }

        // ========================
        // ADD
        // ========================
        [Authorize(Roles = "True")]
        [HttpPost("Add")]
        public async Task<BATEAU> On_Add_Bateau([FromBody] BATEAU P_bateau)
        {
            return await _la_base.Ajoute_Bateau(P_bateau);
        }

        // ========================
        // DELETE
        // ========================
        [Authorize(Roles = "True")]
        [HttpDelete("Delete")]
        public async Task<bool> On_Supp_Bateau([FromQuery(Name = "id")] int P_Id)
        {
            return await _la_base.Delete_Bateau(P_Id);
        }

        // ========================
        // UPDATE 
        // ========================
        
        [Authorize(Roles = "True")]
        [HttpPut("Update/Nom")]
        public async Task<bool> Update_Nom(
            [FromQuery] int id,
            [FromQuery] string nom)
        {
            return await _la_base.Update_Bateau_Nom(id, nom);
        }

        [Authorize(Roles = "True")]
        [HttpPut("Update/Taille")]
        public async Task<bool> Update_Taille(
            [FromQuery] int id,
            [FromQuery] decimal taille)
        {
            return await _la_base.Update_Bateau_Taille(id, taille);
        }

        [Authorize(Roles = "True")]
        [HttpPut("Update/Type")]
        public async Task<bool> Update_Type(
            [FromQuery] int id,
            [FromQuery] string type)
        {
            return await _la_base.Update_Bateau_Type(id, type);
        }

        [Authorize(Roles = "True")]
        [HttpPut("Update/Place")]
        public async Task<bool> Update_Place(
            [FromQuery] int id,
            [FromQuery] int place)
        {
            return await _la_base.Update_Bateau_Place(id, place);
        }
        [Authorize(Roles = "True")]
        [HttpPut("Update/Image")]
        public async Task<bool> Update_Image(
            [FromQuery] int id,
            [FromQuery] string image)
        {
            return await _la_base.Update_Bateau_Image(id, image);
        }
    }
}
