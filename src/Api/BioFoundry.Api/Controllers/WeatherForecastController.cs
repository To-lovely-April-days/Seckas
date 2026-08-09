using BioFoundry.Common.GlobalVar;
using BioFoundry.Model;
using BioFoundry.Model.Models;
using BioFoundry.Repository.BASE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IBaseRepository<SysUserInfo> _baseRepository;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IBaseRepository<SysUserInfo> baseRepository)
        {
            _logger = logger;
            _baseRepository = baseRepository;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet(Name = "GetInfo")]
        public async Task<MessageModel<List<SysUserInfo>>> GetInfo()
        {
            List<SysUserInfo> sys = new List<SysUserInfo>();
            var data = new MessageModel<string>();
            var cc =  _baseRepository.Query().Result;
            sys = cc;
            return MessageModel<List<SysUserInfo>>.Message(true, "获取成功", cc);
        }
    }
}