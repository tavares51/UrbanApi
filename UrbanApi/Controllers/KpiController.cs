using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrbanApi.Services.KPIS;

namespace UrbanApi.Controllers
{
    [Route("api/kpis/[controller]")]
    [ApiController]
    public class KpiController : ControllerBase
    {
        private readonly IKpiService _kpiService;

        public KpiController(IKpiService kpiService)
        {
            _kpiService = kpiService;
        }

        /// <summary>
        /// Retorna KPIs de desempenho dos chamados
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetKPIs()
        {
            var kpis = await _kpiService.GetKPIsAsync();
            return Ok(kpis);
        }
    }
}
