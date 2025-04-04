using UrbanApi.Context;
using Microsoft.EntityFrameworkCore;
using UrbanApi.Repositories.Usuarios;
using UrbanApi.Services.Cateogorias;
using UrbanApi.Repositories.Categorias;
using UrbanApi.Services.Usuarios;
using UrbanApi.Repositories.Setores;
using UrbanApi.Services.Setores;
using System.Text.Json.Serialization;
using UrbanApi.Repositories.Chamados;
using UrbanApi.Services.Chamados;
using UrbanApi.Repositories.KPIS;
using UrbanApi.Services.KPIS;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string mySqlConnection = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
builder.Services.AddDbContextPool<AppDbContext>(op => op.UseNpgsql(mySqlConnection));
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ISetorRepository, SetorRepository>();
builder.Services.AddScoped<ISetorService, SetorService>();
builder.Services.AddScoped<IChamadoRepository, ChamadoRepository>();
builder.Services.AddScoped<IChamadoService, ChamadoService>();
builder.Services.AddScoped<IKpiRepository, KpiRepository>();
builder.Services.AddScoped<IKpiService, KpiService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
    });

var app = builder.Build();

app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

/*if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}*/

//app.UseAuthorization();

app.MapControllers();

app.Run();
