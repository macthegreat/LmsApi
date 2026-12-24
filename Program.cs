using Microsoft.EntityFrameworkCore;
using LmsApi.Data;
using LmsApi.models;
using LmsApi.Services.BookServices;
using LmsApi.Services.AuthorServices;
using LmsApi.Services.UserServices;
using LmsApi.Services.CategoryServices;
using LmsApi.Services.NotificationServices;
using LmsApi.Configurations;
using LmsApi.Services.AuthServices;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    Options =>
    {
        Options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name ="Authorization",
            Type =SecuritySchemeType.Http,
            Scheme ="Bearer",
            BearerFormat="JWT",
            In=ParameterLocation.Header,
            Description =" enter your jwt token only with out Bearer prefix"
        });
        Options.AddSecurityRequirement(Document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer" ,Document )]= []
        });
    }
);
builder.Services.AddDbContext<LmsDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("LmsDatabase")));
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService , AuthorService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INotificationServicce, NotificationService>();
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("JWT")
);

//cors configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//jwt configuration
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
?? throw new InvalidOperationException("Jwt configuration section is missing or invalid.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(Options =>
{
    Options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,

        ValidateAudience = true,
        ValidAudience = jwt.Audience,

        ValidateLifetime = true,

        ClockSkew = TimeSpan.FromSeconds(30),

        ValidateIssuerSigningKey = true,

        IssuerSigningKey =new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(jwt.SigningKey)
        ) 
    };
}
);

builder.Services.AddScoped<AuthService>();
//
builder.Services.AddScoped<IPasswordHasher<User> , PasswordHasher<User>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}  

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
