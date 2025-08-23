using testRestApi.Entities;

namespace testRestApi.Application.Interfaces
{
    public interface ILogsRepoInterface
    {
        public List<InfrastructureTransaction> GetAllLogs();
        public List<InfrastructureTransaction> GetLogsByTable(string tablename);
        public List<InfrastructureTransaction> GetLogsByUser(string userName);


    }
}
