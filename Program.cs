using routingProject.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuring the Custom Route Constraint Service using AddRouting Method
builder.Services.AddRouting(options =>
{
    options.ConstraintMap.Add("alphanumeric", typeof(AlphaNumericConstraint));
}
);

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Routing
//https://localhost:44359/Student/All
// app.MapControllerRoute(
//     name: "StudentAll",
//     pattern: "Student/All",
//     defaults: new { controller = "Student", action = "Index" }
// );

//https://localhost:44359/StudentDetails/10
// app.MapControllerRoute(
//     name: "StudentDetails",
//     pattern: "StudentDetails/{ID}",
//     defaults: new { controller = "Student", action = "Details" }
// );

// Custom Routing Without Default Values 
// https://localhost:44359/Student/Details
// https://localhost:44359/Student/Index
// app.MapControllerRoute(
//     name: "CustomRoute",
//     pattern: "{controller}/{action}/{id:int?}" //“id:int?” says that id is an optional parameter 
// );


// Default Home Controller Index
app.MapControllerRoute(
    name: "default",
    // pattern: "{controller}/{action}/{id:alphanumeric?}", //Custom Routing Constraint
    pattern: "{controller}/{action}/{id:int?}",

    defaults: new {controller="Home",action="Index"}

    )
    .WithStaticAssets();




app.Run();
