
using Microsoft.AspNetCore.Mvc;

using testRestApi.Application.Interfaces;


namespace testRestApi.Controllers  
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogsController : ControllerBase
    {

        private readonly ILogsRepoInterface repo;
        
        public AuditLogsController(ILogsRepoInterface _repo)
        {
            
           repo=_repo;
        }

        

        [HttpGet]
        public IActionResult GetAllLogs(ILogsRepoInterface repo)
        {
            var logs =  repo.GetAllLogs();
            if(logs != null) 
            { 
               
               
                 return Ok(logs);



            }
            else { return NotFound($"no logs "); }


        }

        [HttpGet("by-table/{tablename}")]
        public async Task<IActionResult> GetLogsByTable(string tablename) {


            var logs = repo.GetLogsByTable(tablename);

            if (logs == null)
                return NotFound("not found ");


            return Ok(logs);


        }






        [HttpGet("by-user/{username}")]
        public  IActionResult GetLogsByUser(string userName)
        {


            var logs = repo.GetLogsByUser(userName);
            if(logs == null )
                return NotFound("not found ");

            return Ok(logs);


        }

    }


 }

