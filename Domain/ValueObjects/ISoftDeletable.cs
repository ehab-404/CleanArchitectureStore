namespace testRestApi.Domain.ValueObjects
{

    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }
    }


}