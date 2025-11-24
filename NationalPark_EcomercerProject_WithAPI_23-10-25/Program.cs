using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NationalPark_EcomercerProject_WithAPI_23_10_25;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Data_Access;
using NationalPark_EcomercerProject_WithAPI_23_10_25.DtoMapping;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//  Database Connection
string cs = builder.Configuration.GetConnectionString("conStr");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(cs));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  Register Repositories
builder.Services.AddScoped<INationalParkRepostary, NationalParkRepostary>();
builder.Services.AddScoped<ITrailRepostary, TrailRepostary>();
builder.Services.AddScoped<IUserRepostary, UserRepostary>();
builder.Services.AddScoped<IBookingRepostary, BookingRepostary>();

//  AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

//  JWT Authentication
var appSettingSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingSection);
var appSetting = appSettingSection.Get<AppSettings>();
var key = Encoding.ASCII.GetBytes(appSetting.Secret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigurSwagger>();
    

var app = builder.Build();

//  Swagger (for dev)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//  Important for JWT Authentication
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
