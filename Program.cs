using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Proyecto_Final_CapyGames_Back.Data;
using Proyecto_Final_CapyGames_Back.Repositories;
using Proyecto_Final_CapyGames_Back.Services;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    // Configuración de autenticación JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa tu token JWT."
    });

    // Requisito de seguridad para los endpoints
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// Configuración CORS para el frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000",
                "http://localhost:5173",
                "https://proyecto-final-capy-games-frontend.vercel.app"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddOpenApi();

// CONFIGURACIÓN DE POSTGRESQL

var connectionString = builder.Configuration
    .GetConnectionString("PostgreSql");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión PostgreSql."
    );
}

builder.Services.AddDbContext<PostgreSqlDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// REPOSITORIOS

// ---------- JSON (DESACTIVADO) ----------

// builder.Services.AddScoped<IUsuarioRepository, UsuarioJsonRepository>();
// builder.Services.AddScoped<ICategoriaRepository, CategoriaJsonRepository>();
// builder.Services.AddScoped<IProductoRepository, ProductoJsonRepository>();
// builder.Services.AddScoped<IDireccionRepository, DireccionJsonRepository>();
// builder.Services.AddScoped<ICarritoRepository, CarritoJsonRepository>();
// builder.Services.AddScoped<IDetalleCarritoRepository, DetalleCarritoJsonRepository>();
// builder.Services.AddScoped<IPedidoRepository, PedidoJsonRepository>();
// builder.Services.AddScoped<IDetallePedidoRepository, DetallePedidoJsonRepository>();

// ---------- POSTGRESQL (ACTIVO) ----------

builder.Services.AddScoped<IUsuarioRepository, UsuarioPostgreSqlRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaPostgreSqlRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoPostgreSqlRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionPostgreSqlRepository>();
builder.Services.AddScoped<ICarritoRepository, CarritoPostgreSqlRepository>();
builder.Services.AddScoped<IDetalleCarritoRepository, DetalleCarritoPostgreSqlRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoPostgreSqlRepository>();
builder.Services.AddScoped<IDetallePedidoRepository, DetallePedidoPostgreSqlRepository>();

// ==========================================
// SERVICIOS DE LA APLICACIÓN
// ==========================================

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IDetalleCarritoService, DetalleCarritoService>();
builder.Services.AddScoped<IDetallePedidoService, DetallePedidoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

// CONFIGURACIÓN JWT

var jwt = builder.Configuration.GetSection("Jwt");

var keyBase64 = jwt["Key"]
    ?? throw new InvalidOperationException(
        "Falta configurar Jwt:Key."
    );

byte[] key;

try
{
    key = Convert.FromBase64String(keyBase64);
}
catch (FormatException)
{
    throw new InvalidOperationException(
        "Jwt:Key no contiene una clave válida en Base64."
    );
}

if (key.Length < 32)
{
    throw new InvalidOperationException(
        "La clave JWT debe contener al menos 32 bytes."
    );
}

var issuer = jwt["Issuer"]
    ?? throw new InvalidOperationException(
        "Falta configurar Jwt:Issuer."
    );

var audience = jwt["Audience"]
    ?? throw new InvalidOperationException(
        "Falta configurar Jwt:Audience."
    );

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),

                ValidateLifetime = true,
                RequireExpirationTime = true,
                RequireSignedTokens = true,

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

// CONSTRUCCIÓN DE LA APLICACIÓN

var app = builder.Build();

// Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();