using testRestApi.Application.Interfaces;
using testRestApi.Entities;
using testRestApi.DbContexts;
using Microsoft.EntityFrameworkCore;
using testRestApi.Presentation.Dtos;
using System.Threading.Tasks;
namespace testRestApi.Infrastructure.Repositories
{
    public class CategoryRepo : ICategoryRepoInterface
    {
        private readonly AppDbContext db;


        public CategoryRepo(AppDbContext dbi) { db = dbi;    }



        public  List<CategoryDto> GetAllCategories()
        {
            List<CategoryDto> categories = new List<CategoryDto>();
            
            var result =  db.categories.Where(p=>p.IsDeleted==false).ToList();
            

            if (result is null)
                return null;



            foreach (var category in result)
            {
                
                
                    CategoryDto x = new CategoryDto() { name = category.name, notes = category.notes };
                    categories.Add(x);

                

            }

            return categories;

        }

        public List<CategoryDto> GetCategoriesWithDeleted()
        {
            List<CategoryDto> categories = new List<CategoryDto>();

            var result =  db.categories.ToList();

            if (result is null)
                return null;




            foreach (var category in result)
            {


                CategoryDto x = new CategoryDto() { name = category.name, notes = category.notes };
                categories.Add(x);



            }

            return categories;
        }

        public  CategoryDto GetCategoryById(int id)
        {


            var category =  db.categories.FirstOrDefault(p => p.IsDeleted == false&&p.Id==id);
            // var category = db.categories.Find(id);
            if (category is not null)
            { return new CategoryDto() { name = category.name, notes = category.notes }; }

            else { return null; }
        }



        public  void  AddCategory(CategoryDto category)
        {
            Category NewCategory = new Category() { name=category.name,notes=category.notes,CreatedAt=DateTime.UtcNow};

            db.categories.Add(NewCategory);
             db.SaveChangesAsync();
        }

        public void UpdateCategory(CategoryDto category, int id)
        {
            var OldCategory =   db.categories.FirstOrDefault(p=>p.Id==id&&p.IsDeleted!=true);
            if (OldCategory != null)
            {

                OldCategory.name = category.name;
                OldCategory.notes = category.notes;
                OldCategory.UpdatedAt = DateTime.UtcNow;

                db.SaveChangesAsync();

            }





        }


        public void DeleteCategory(int id)
        {
            var category =  db.categories.FirstOrDefault(p=>p.Id==id && p.IsDeleted==false);
            //category.IsDeleted = true;
            db.categories.Remove(category);
            db.SaveChangesAsync();
                
        }


            
        

        
        public void UnDeleteCategory(int id)
        {
            var category =  db.categories.FirstOrDefault(p => p.Id == id && p.IsDeleted == true);
            if (category is not null ) { category.IsDeleted = false; }
            db.SaveChangesAsync();
        }

       
    }
}
