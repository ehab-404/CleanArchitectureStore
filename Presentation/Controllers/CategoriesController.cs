using Microsoft.AspNetCore.Mvc;

using testRestApi.Presentation.Dtos;

using testRestApi.Application.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace testRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepoInterface repo;
        public CategoriesController(ICategoryRepoInterface _repo)
        {
            repo =_repo;

        }
        // GET: api/<Categories>
        [HttpGet]

        public IActionResult GetCategories()
        {
            var result = repo.GetAllCategories();
            if (result == null) { NotFound(); }
            return Ok(result);
        }
        // GET: api/<CategoriesController/GetCategoriesWithDeleted>


        [HttpGet("/GetCategoriesWithDeleted")]

        public IActionResult GetCategoriesWithDeleted()
        {
            var result =repo.GetCategoriesWithDeleted();
            if (result == null) { NotFound(); }
            return Ok(result);
        }

        // GET api/<CategoriesController>/5
        [HttpGet("{id}")] 
        public IActionResult GetCategory(int id)
        {
            var result = repo.GetCategoryById(id);
            if (result == null) { NotFound(); }
            return Ok(result);
        }

        // POST api/<CategoriesController>
        [HttpPost]
        public IActionResult AddCategory(CategoryDto category)
        {
            if (category == null) { BadRequest(); }
            repo.AddCategory(category);
            return Ok();
            

        }
        // PUT api/<CategoriesController>/5
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(CategoryDto category,int id)
        {
            var c =repo.GetCategoryById(id);
            if (c == null){ return NotFound($"category of id :{id} not exist"); }
            

            else
            {
                repo.UpdateCategory(category, id);
            }

            return Ok();
        }

        [HttpPut("/restore{id}")]
        public IActionResult RestoreCategory( int id)
        {
            
            
                repo.UnDeleteCategory(id);
                return Ok();
            
        }



        // DELETE api/<CategoriesController>/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var c =repo.GetCategoryById(id);
            if (c == null) { return NotFound($"category of id :{id} not exist"); }
            else
            {
                repo.DeleteCategory(id);
                return Ok(c);
            }
        }




        // DELETE bulk
        [HttpDelete("/bulk delete")]
        public IActionResult BulkDeleteCategory(List<int> ids)
        {
            if(ids is null) { return BadRequest(); }

            foreach (var id in ids)
            {
                repo.DeleteCategory(id);    

            }
            
            return Ok();


        }


    } }
