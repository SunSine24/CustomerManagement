using Microsoft.EntityFrameworkCore;
using CustomerManagement.DbContext;
// WebApplication class aur application builder create karta hai
// CreateBuilder(args) application ki configuration, services aur environment setup karta hai
var builder = WebApplication.CreateBuilder(args);





// MVC Configuration

// MVC services register karta hai
// Controllers aur Views ko application mein enable karta hai
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


// Builder ki configuration ke according WebApplication object create karta hai
// Iske baad hum middleware aur routing configure karte hain
var app = builder.Build();


// Middleware

// Check karta hai ki application Development environment mein nahi chal rahi hai
if (!app.Environment.IsDevelopment())
{
    // Production environment mein unhandled exceptions hone par
    // user ko /Home/Error page par redirect karta hai
    app.UseExceptionHandler("/Home/Error");

    // HTTP Strict Transport Security enable karta hai
    // Browser ko HTTPS use karne ke liye instruct karta hai
    app.UseHsts();
}


// HTTP request ko automatically HTTPS par redirect karta hai
app.UseHttpsRedirection();


// wwwroot folder ki static files access karne deta hai
// Jaise CSS, JavaScript aur Images
app.UseStaticFiles();


// Incoming request ke URL ko check karke appropriate endpoint select karne ke liye
app.UseRouting();


// Authorization middleware enable karta hai
// User ko resource access karne ki permission hai ya nahi, ye check karta hai
app.UseAuthorization();


// Controller Routing

// Attribute routing wale Controllers aur Actions ke endpoints register karta hai
// Jaise [Route("Customer/Create")]
app.MapControllers();


// Conventional MVC routing configure karta hai
app.MapControllerRoute(

    // Is routing ka naam default rakha gaya hai
    name: "default",

    // URL ka pattern define karta hai
    // controller=Customer : Default Controller Customer hoga
    // action=Index : Default Action Index hoga
    // id? : ID optional hai, dena zaroori nahi
    pattern: "{controller=Customer}/{action=Index}/{id?}"
);


// Application ko run karta hai aur incoming HTTP requests accept karna start karta hai
app.Run();
