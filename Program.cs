using CrudAPI.AppDataContext;
using CrudAPI.Interface;
using CrudAPI.Middleware;
using CrudAPI.Models;
using CrudAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>(); 
builder.Services.AddProblemDetails();  
builder.Services.AddLogging();

builder.Services.Configure<DbSettings>(builder.Configuration.GetSection("DbSettings")); 

builder.Services.AddDbContext<CrudDbContext>();

builder.Services.AddScoped<ICrudServices, CrudServices>();

var app = builder.Build();

{
    using var scope = app.Services.CreateScope(); 
    var context = scope.ServiceProvider; 
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();
app.UseAuthorization();

app.MapControllers();

app.Run();