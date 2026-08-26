
using Brumam.Repositories.Interfaces;
using Bruman.Repositories;
using Bruman.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ITallaRepository, ITallaRepository>();
builder.Services.AddScoped<IRolRepository, IRolRepository>();
builder.Services.AddScoped<IProveedorRepository, IProveedorRepository>();
builder.Services.AddScoped<IProductoRepository, IProductoRepository>();
builder.Services.AddScoped<IPedidoRepository, IPedidoRepository>();
builder.Services.AddScoped<IPagoRepository, IPagoRepository>();
builder.Services.AddScoped<INotificacionRepository, INotificacionRepository>();
builder.Services.AddScoped<IMovimientoInventarioRepository, IMovimientoInventarioRepository>();
builder.Services.AddScoped<IModelo3DRepository, IModelo3DRepository>();
builder.Services.AddScoped<IMedidasCorporalesRepository, IMedidasCorporalesRepository>();
builder.Services.AddScoped<IListaDeseosRepository, IListaDeseosRepository>();
builder.Services.AddScoped<IListaDeseosProductoRepository, IListaDeseosProductoRepository>();
builder.Services.AddScoped<IInventarioRepository, IInventarioRepository>();
builder.Services.AddScoped<IImagenProductoRepository, IImagenProductoRepository>();
builder.Services.AddScoped<IEnvioRepository, IEnvioRepository>();
builder.Services.AddScoped<IDireccionRepository, IDireccionRepository>();
builder.Services.AddScoped<IDevolucionRepository, IDevolucionRepository>();
builder.Services.AddScoped<IDetalleProductoRepository, IDetalleProductoRepository>();
builder.Services.AddScoped<IDetallePedidoRepository, IDetallePedidoRepository>();
builder.Services.AddScoped<IDetalleCarritoRepository, IDetalleCarritoRepository>();
builder.Services.AddScoped<IColorRepository, IColorRepository>();
builder.Services.AddScoped<ICategoriaRepository, ICategoriaRepository>();
builder.Services.AddScoped<ICarritoRepository, ICarritoRepository>();
builder.Services.AddScoped<IAjuste3DRepository, IAjuste3DRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            )
        };
    });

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
