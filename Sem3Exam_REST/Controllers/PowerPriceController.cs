using Microsoft.AspNetCore.Mvc;
using Sem3Exam_REST.Models;
using Sem3Exam_REST.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sem3Exam_REST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PowerPriceController : ControllerBase
    {
        private EFCPowerPriceRepo repo;
        public PowerPriceController(EFCPowerPriceRepo repo)
        {
            this.repo = repo;
        }
        // GET: api/<PowerPrice>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<PowerPrice>/5
        [HttpGet("{area}/{date}")]
        public List<PowerPrice> Get(DateTime date,string area)
        {
            
            return repo.Read(date, area);
        }

        // POST api/<PowerPrice>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<PowerPrice>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PowerPrice>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
