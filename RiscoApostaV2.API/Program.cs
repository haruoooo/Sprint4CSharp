using Microsoft.EntityFrameworkCore;
using RiscoApostaV2.API.Mapping;
using RiscoApostaV2.Business.Services;
using RiscoApostaV2.Data.Context;
using RiscoApostaV2.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var conn = builder.Configuration.GetConnectionString("Oracle");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(conn));


builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAtendimentoConsultaRepository, AtendimentoConsultaRepository>();
builder.Services.AddScoped<IAtendimentoConsultaService, AtendimentoConsultaService>();
builder.Services.AddScoped<IRelatoriosService, RelatoriosService>();
builder.Services.AddHttpClient<IFeriadosService, FeriadosService>(client =>
{
    client.BaseAddress = new Uri("https://date.nager.at/");
    client.Timeout = TimeSpan.FromSeconds(10);
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();


app.Run();
