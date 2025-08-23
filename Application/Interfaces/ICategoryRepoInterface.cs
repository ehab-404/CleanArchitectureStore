using testRestApi.Entities;
using testRestApi.Presentation.Dtos;

namespace testRestApi.Application.Interfaces
{
    public interface ICategoryRepoInterface
    {
        public List<CategoryDto> GetAllCategories();
        public List<CategoryDto> GetCategoriesWithDeleted();
        public CategoryDto GetCategoryById(int id);

        public void AddCategory(CategoryDto category );
        public void UpdateCategory(CategoryDto category , int id );

        public void DeleteCategory(int id);

        public void UnDeleteCategory(int id);


        



    }
}
