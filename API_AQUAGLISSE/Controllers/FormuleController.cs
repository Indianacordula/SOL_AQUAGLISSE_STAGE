using LIB_AQUAGLISSE;
using LIB_AQUAGLISSE.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_AQUAGLISSE.Controllers
{
    [ApiController]
    [Route("/FORMULE")]
    public class FormuleController : ControllerBase
    {
        private BDD_AQUAGLISSE _la_base;
        public FormuleController(BDD_AQUAGLISSE la_base)
        {
            _la_base = la_base;
        }

        [HttpGet("GetAll")]
        public async Task<IEnumerable<FORMULE>> On_Get_All_Formule()
        {
            return await _la_base.Get_All_Formule();
        }
    }
}
