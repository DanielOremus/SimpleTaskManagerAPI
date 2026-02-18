using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Data;
using SimpleTaskManager.Models.DBModels;
using SimpleTaskManager.Models.DBModels.BaseModels;
using SimpleTaskManager.Repositories;
using SimpleTaskManager.Repositories.IRepositories;
using SimpleTaskManager.Services;
using SimpleTaskManager.Services.IServices;

var builder = WebApplication.CreateBuilder(args);
var connectioString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection String 'DefaultConnection' not found.");
// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectioString));
//Repositories
builder.Services.AddScoped<IBaseRepository<TaskItem>, TaskRepository>();
//Services
builder.Services.AddScoped<ICRUDService<TaskItem>, CRUDService<TaskItem>>();
builder.Services.AddScoped<ITaskService, TaskService>();
//------
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
