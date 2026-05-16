using CloudinaryDotNet;
using GestionVeterinaria.Api.Middelware;
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Application.Mapping;
using GestionVeterinaria.Application.Service;
using GestionVeterinaria.Domain.Entities;
using GestionVeterinaria.Infrastructure.Data;
using GestionVeterinaria.Infrastructure.Repository;
using GestionVeterinaria.Infrastructure.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Cargar Varaibles de enterno desde el archivo .env
DotNetEnv.Env.Load();
builder.Configuration.AddEnvironmentVariables();


// Leer las variables de enterno para la cadena de conexion 
var host = Environment.GetEnvironmentVariable("HOST");
var port = Environment.GetEnvironmentVariable("PORT");
var database = Environment.GetEnvironmentVariable("DATABASE");
var user = Environment.GetEnvironmentVariable("USER");
var password = Environment.GetEnvironmentVariable("PASSWORD");


//construir la cadena de conexion de la base de datos 

var connectionString =
    $"Host={host};" +
    $"Port={port};" +
    $"Database={database};" +
    $"Username={user};" +
    $"Password={password};" +
    $"SSL Mode=Require;" +
    $"Trust Server Certificate=true;";





// Agregar el DbContext al contenedor de servicios
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));



// Configuración de CORS
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.WithOrigins("http://localhost:4200", "http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            policy.AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});





//obtener las credenciales  de claudinary

var cloudName = Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME");
var apikey = Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY");
var apiSecret = Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET");

// 3. Crear cuenta de Cloudinary con las credenciales obtenidas
// Nota: El profesor escribió 'accont' (error de dedo), lo corregimos a 'account'
var account = new Account(cloudName, apikey, apiSecret);
var cloudinary = new Cloudinary(account) { Api = { Secure = true } };

// Agrégalo justo después de crear la variable 'cloudinary'
builder.Services.AddSingleton(cloudinary);


// Configuración de Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Aquí puedes configurar reglas de contraseña si quieres
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>() // Asegúrate que este sea el nombre de tu DbContext
.AddDefaultTokenProviders();






// Registrar tus repositorios con su interface
builder.Services.AddScoped<IMedicamentoRepository, MedicamentoRepository>();

builder.Services.AddScoped<IMascotaRepository, MascotaRepository>();

builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

builder.Services.AddScoped<ICitaRepository, CitaRepository>();




// Registrar tus repositorios con su interfac
builder.Services.AddScoped<IImageStorageService,ClodinaryImageStorageService>();
builder.Services.AddScoped<IMedicamentoService, MedicamentoService>();

builder.Services.AddScoped<IMascotaService, MascotaService>();
    

builder.Services.AddScoped<IPersonaService, PersonaService>();


builder.Services.AddScoped<ICategoriaService, CategoriaService>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddScoped<ICitaService, CitaService>();









// Registrar automper

builder.Services.AddAutoMapper(cgf => { },typeof(MappingProfile).Assembly);


builder.Services.AddControllers();


//  swagger / OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();




//registrar el midewor
app.UseMiddleware<ExceptionMiddleware>();






// Configure the HTTP request pipeline.
// Configuración para entornos de desarrollo y producción
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    // Cambia "Ecommerce API v1" por "Veterinaria API v1"
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Veterinaria API v1");
});

app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html");
    return Task.CompletedTask;
});

app.UseCors("FrontendPolicy"); // Importante: Activamos la política que creamos arriba

app.UseHttpsRedirection();
app.UseAuthorization();




app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.Run();
}
else
{
    // Render usa la variable de entorno "PORT"
    var apiPort = Environment.GetEnvironmentVariable("PORT") ?? "8080";
    app.Run($"http://0.0.0.0:{apiPort}");
}




