using Microsoft.EntityFrameworkCore.Metadata.Internal;
using testRestApi.Application.Interfaces;
using testRestApi.Entities;
using testRestApi.DbContexts;
using testRestApi.Presentation.Dtos;
using Microsoft.EntityFrameworkCore;

namespace testRestApi.Infrastructure.Repositories
{
    public class LogsRepo : ILogsRepoInterface
    {

        private readonly AppDbContext db;

        public LogsRepo(AppDbContext dbi)
        {
            db= dbi;
        }

        public List<InfrastructureTransaction> GetAllLogs()
        {
            return  db.InfrastructureTransactions.OrderByDescending(l => l.Timestamp).ToList();
            
        }

        public List<InfrastructureTransaction> GetLogsByTable(string tablename)
        {
            return  db.InfrastructureTransactions.Where(x => x.TableName == tablename)
                .OrderByDescending(l => l.Timestamp).ToList();

        }

        public  List<InfrastructureTransaction> GetLogsByUser(string userName)
        {
            return  db.InfrastructureTransactions.Where(x => x.UserName == userName).OrderByDescending(l => l.Timestamp)
                .ToList();
        }
    }
} 
