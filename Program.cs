using System;
using Microsoft.EntityFrameworkCore;
using testRestApi.Application.Interfaces;
using testRestApi.DomainServices;

using testRestApi.DbContexts;
using testRestApi.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);


//make dependency injection


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditSaveChangesInterceptor>();
builder.Services.AddScoped<ICategoryRepoInterface,CategoryRepo>();
builder.Services.AddScoped<IItemRepoInterface,ItemRepo>();
builder.Services.AddScoped<ILogsRepoInterface,LogsRepo>();

//builder.Services.AddSingleton<AuditSaveChangesInterceptor>();




builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();

    });


});

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    //options.UseSqlServer("DefaultConnection");
    // Add the interceptor
    var interceptor = new AuditSaveChangesInterceptor(); //serviceProvider.GetRequiredService<AuditSaveChangesInterceptor>();
    options = options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

    options.AddInterceptors(interceptor);

});




// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowAll");
// Configure the HTTP request pipeline.
//app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
