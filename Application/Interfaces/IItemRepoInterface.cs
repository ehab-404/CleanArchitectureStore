
using testRestApi.Presentation.Dtos;
namespace testRestApi.Application.Interfaces
{
    public interface IItemRepoInterface
    {
        public List<ItemDto> GetAllItems();
        public List<ItemDto> GetItemsWithDeleted();
        public ItemDto GetItemById(int id);
        public List<ItemDto> Getbycategory(int id);
        public void AddItem(ItemDto item);
        public void UpdateItem(ItemDto item,int id);

        public void DeleteItem(int id);

        public void UnDeleteItem (int id);


      



        




    }
}
