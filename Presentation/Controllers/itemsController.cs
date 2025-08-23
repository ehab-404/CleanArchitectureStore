using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using testRestApi.data;
//using testRestApi.data.models;
//using testRestApi.dto;

using testRestApi.Presentation.Dtos;

using testRestApi.Application.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;


namespace testRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class itemsController : ControllerBase

    {
        private readonly IItemRepoInterface repo;
        public itemsController(IItemRepoInterface _repo)
        {
            repo = _repo;
        }

        // GET: api/<itemsController>
        [HttpGet]
        public IActionResult Getitems()
        {
            var result =  repo.GetAllItems();
            if (result == null)
                return NotFound("not found ");

            return Ok(result);
        }


        // GET: api/<itemsController/GetitemsWithDeleted>
        [HttpGet("/GetitemsWithDeleted")]
        public IActionResult GetitemsWithDeleted()
        {

            var result = repo.GetItemsWithDeleted();


            if (result == null)
                return NotFound("not found ");


            
            return Ok(result);
        }

        // GET api/<itemsController>/5
        [HttpGet("{id}")]
        public IActionResult GetItemById(int id)
        {
            var result = repo.GetItemById(id);
            if (result == null) { return NotFound($"item of id {id} not exist"); }
            else { return Ok(result); }

        }

        // POST api/<itemsController>
        [HttpPost]
        public IActionResult Post([FromForm] ItemDto item)
        {

            if (item == null)
                return BadRequest();


            repo.AddItem(item);

            return Ok();


        }

        // PUT api/<itemsController>/5
        [HttpPut("{id}")]
        public IActionResult UpdateItem(int id, [FromForm] ItemDto item)
        {
            if(item == null)
                return BadRequest();



            repo.UpdateItem(item,id);

            return Ok();

        }
        
        //search by category id   , extension route


        [HttpGet("/bycategory{id}")]
        public IActionResult Getbycategory(int id)
        {
            var result = repo.Getbycategory(id);
            if (result == null) { return NotFound($"items relate to category of id {id} not exist"); }
            else { return Ok(result); }

        }


        // DELETE api/<itemsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            var result = repo.GetItemById(id);
            if (result == null) { return NotFound($"item of id {id} not exist"); }
            else
            {
                repo.DeleteItem(id);

                return Ok(result);
            }
        }



        //bulk delete


        // DELETE api/<itemsController>/5
        [HttpDelete("/BulkDelete")]
        public IActionResult BulkDelete(List<int> ids)
        {
            if(ids is null) { return BadRequest(); }

            foreach (var id in ids)
            {

                var result = repo.GetItemById(id);
                if (result == null) { return NotFound($"item of id {id} not exist"); }
                else
                {


                    


                    repo.DeleteItem(id);

                }

            }

            
            return Ok();


            
        }

            [HttpPut("/restore/{id}")]
        public  IActionResult RestoreItem(int id)
        {
            if (repo.GetItemById(id) == null) { return NotFound("not found "); }
            repo.UnDeleteItem(id);
            return Ok();
        }
    }
}
