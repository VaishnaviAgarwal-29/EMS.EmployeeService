

using EMS.SkillService.API.Exceptions;
using EMS.SkillService.Application;
using EMS.SkillService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("LocalSwagger", policy =>
//    {
//        policy.WithOrigins(
//                "http://localhost:5170",
//                "https://localhost:7186")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});



builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}


//app.UseSwagger();

//app.UseSwaggerUI(options =>
//{
//    options.SwaggerEndpoint("/swagger/v1/swagger.json","EMS SkillService API v1");

//    options.RoutePrefix = string.Empty;
//});


//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint(
//            "swagger/v1/swagger.json",
//            "EMS SkillService API v1");

//        options.RoutePrefix = string.Empty;
//    });
//}



  app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "swagger/v1/swagger.json",
            "EMS SkillService API v1");

        options.RoutePrefix = string.Empty;
    });









//app.UseCors("LocalSwagger");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();















