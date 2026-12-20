
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using TrainingApi.Train.Controllers.Models;
using TrainingApi.Train.DbContexts;
using TrainingApi.Train.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(

    options => {

        options.ReturnHttpNotAcceptable = true;// in case iam handling the response to be application/json and the header come with apllication/xml for example whitch is not supported formate
    }

    ).AddXmlDataContractSerializerFormatters();// if i want to add xml formate as a content type

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<FileExtensionContentTypeProvider>();
builder.Services.AddSingleton<CitiesDataStore>();// i can use singleton because the data is static and will not change so no need to create new instance for each request
                                                 // builder.Services.AddDbContext<CityInfoContext>(dbContext=>  dbContext.UseSqlServer("Data Source=CityInfo.db"));
builder.Services.AddDbContext<CityInfoDbContext>(dbContext =>
   dbContext.UseSqlite(builder.Configuration["ConnectionStrings:CityInfoDBConnectionString"]));

builder.Services.AddScoped<ICityInfoRepository, CityInfoRepository>();// i can use scoped because the data is dynamic and will change so i need to create new instance for each request
builder.Services.AddAutoMapper(
    _ => { },
    AppDomain.CurrentDomain.GetAssemblies()
);// to add automapper to the project and scan all the assemblies in the current domain for profiles

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
