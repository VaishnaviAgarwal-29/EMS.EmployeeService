using EMS.EmployeeService.Infrastructure;
using EMS.EmployeeService.Application;
using EMS.EmployeeService.API.Exceptions;


var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddControllers();
//builder.Services.AddOpenApi();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Register Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("LocalSwagger", policy =>
//    {
//        policy.WithOrigins(
//                "http://localhost:5267",
//                "https://localhost:7131")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

var app = builder.Build();


//app.UseExceptionHandler();

////if (app.Environment.IsDevelopment())
////{
////    app.MapOpenApi();
////}


//// Enable Swagger in Development
////if (app.Environment.IsDevelopment())
////{
////    app.UseSwagger();
////    app.UseSwaggerUI();
////}




//// app.UseSwagger();
////app.UseSwaggerUI();





//app.UseSwagger();
//app.UseSwaggerUI(options =>
//{
//    options.SwaggerEndpoint("/swagger/v1/swagger.json", "EMS EmployeeService API v1");
//    options.RoutePrefix = string.Empty;
//});











app.UseExceptionHandler();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint(
//            "swagger/v1/swagger.json",
//            "EMS EmployeeService API v1");

//        options.RoutePrefix = string.Empty;
//    });
//}



    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "swagger/v1/swagger.json",
            "EMS EmployeeService API v1");

        options.RoutePrefix = string.Empty;
    });



//app.UseCors("LocalSwagger");


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
