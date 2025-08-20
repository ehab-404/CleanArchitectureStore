using testRestApi.Application.Interfaces;
using testRestApi.Entities;
using testRestApi.DbContexts;
using testRestApi.Presentation.Dtos;
using Microsoft.EntityFrameworkCore;
  using System.Runtime.InteropServices;


namespace testRestApi.Infrastructure.Repositories
{

    public class ItemRepo : IItemRepoInterface
    {
        private readonly AppDbContext db;
        public ItemRepo(AppDbContext dbi) { db = dbi;  }
        public List<ItemDto> GetAllItems()
        {
            List<ItemDto> items = new List<ItemDto>();
            var result =  db.items.ToList();

            foreach (var item in result)
            {
                if (item.IsDeleted) continue;
                else
                {
                    ItemDto x = new ItemDto() { name = item.name, notes = item.notes, price = item.price, image = item.image, categoryId = item.categoryId };
                    items.Add(x);

                }

            }

            return items;
        }


        public  List<ItemDto> GetItemsWithDeleted()
        {
            List<ItemDto> items = new List<ItemDto>();

            var result =  db.items.ToList();
            foreach (var item in result)
            {
                ItemDto x = new ItemDto() { name = item.name, notes = item.notes, price = item.price, image = item.image, categoryId = item.categoryId };
                items.Add(x);



            }

            return items;
        }


        public ItemDto GetItemById(int id)
        {
            var item =  db.items.Find(id);


            if (item == null) { return null; }
            return new ItemDto() { name=item.name,price=item.price,notes=item.notes,categoryId=item.categoryId,image=item.image};
        }



        public  List<ItemDto> Getbycategory(int id)
        {


            var items =   db.items.Where(i=>i.categoryId==id).ToList();
            if(items is null) { return null; }
            List<ItemDto> itemDtos = new List<ItemDto>();
            foreach (var item in items)
            {
                ItemDto x = new ItemDto() { name = item.name, notes = item.notes, price = item.price, image = item.image, categoryId = item.categoryId };
                itemDtos.Add(x);



            }

            return itemDtos;

        }



        public  void  AddItem(ItemDto item)
        {
          

            Item NewItem = new Item() { name = item.name, notes = item.notes, price = item.price, image = item.image, categoryId = item.categoryId, CreatedAt = DateTime.UtcNow, imagepath = "" };


            if (NewItem.imagepath != null && NewItem.image != null)
            {
                // create container folder 
                //string folderpath = Path.Combine(_WebHostEnvironment.WebRootPath, "items images");
                string folderpath = "D:\\photos";
                if (!Directory.Exists(folderpath)) { Directory.CreateDirectory(folderpath); }
               ;

                //create new image unique name
                string imgname = Guid.NewGuid().ToString() + "_" + item.image.FileName;
                //create image path
                string imgpath = Path.Combine(folderpath, imgname);
                //store image path
                NewItem.imagepath = imgpath;

                //coping the img

                using (var stream = new FileStream(NewItem.imagepath, FileMode.Create))
                {
                    item.image.CopyTo(stream);
                    stream.Dispose();

                }

                db.items.Add(NewItem);
                db.SaveChangesAsync();



            }
        }

        public   void  UpdateItem(ItemDto item, int id)
        {
            var Old =  db.items.Find(id);
            if (Old != null)
            {
                Old.name = item.name;
                Old.notes = item.notes;
                Old.price = item.price;
                Old.categoryId = item.categoryId;
                Old.image = item.image;

                if (item.image != null)
                {

                    if (Old.imagepath != "" && Old.imagepath != null)
                    {
                        FileInfo x = new FileInfo(Old.imagepath);
                        if (x.Exists) { x.Delete(); }
                        ;
                        Old.imagepath = "";

                    }
               ;

                    if (Old.imagepath != null)
                    {

                        string folderpath = "D:\\photos";
                        if (!Directory.Exists(folderpath)) { Directory.CreateDirectory(folderpath); }
                       ;

                        //create new image unique name
                        string imgname = Guid.NewGuid().ToString() + "_" + item.image.FileName;
                        //create image path
                        string imgpath = Path.Combine(folderpath, imgname);
                        //store image path
                        Old.imagepath = imgpath;

                        //coping the img

                        using (var stream = new FileStream(Old.imagepath, FileMode.Create))
                        {
                            item.image.CopyTo(stream);
                            stream.Dispose();
                        }


                    }
                }
                db.SaveChangesAsync();

            }
        }

        public  void  DeleteItem(int id)
        {
            var item = db.items.Find(id);
            if (item is not null && item.IsDeleted == false) { 
                
                db.items.Remove(item);

                //item.IsDeleted = true; 
            
            }
            db.SaveChangesAsync();
        }

        public void  UnDeleteItem(int id)
        {
            var item =  db.items.Find(id);
            if (item is not null && item.IsDeleted == true) { 
                
                item.IsDeleted = false; 
            
            
            }
            db.SaveChangesAsync();
        }

        

        
    }
}
