using ITAssetManagementApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true).AddEnvironmentVariables();

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()// add suport for our two roles
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();


            //automaticall assign any account registered as IT support
            builder.Services.ConfigureApplicationCookie(options
                =>
            {
                options.Events.OnSignedIn = async context =>
                {
                    var userManager = context.HttpContext.RequestServices
                    .GetRequiredService<UserManager<IdentityUser>>();

                    //create a variable that will get the user account
                    var user = await userManager.GetUserAsync(context.Principal);

                    if(user != null  && !await userManager.IsInRoleAsync(user, "ITManager") 
                    && !await userManager.IsInRoleAsync(user, "ITSupport"))
                    {
                        await userManager.AddToRoleAsync(user, "ITSupport");
                    }
                };
            });


            //Create a temporary scope to access services like role and user managers
            // Continue
            
            



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();


            if (builder.Configuration.GetValue<bool>("InitializeRoles"))
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.
                    GetRequiredService<RoleManager<IdentityRole>>();

                //get access to be able use usermanger to be able to manage users
                var userManager = scope.ServiceProvider.
                    GetRequiredService<UserManager<IdentityUser>>();


                //define the roles that must exist in your APP
                string[] roles = { "ITManager", "ITSupport", "ITIntern"}; //optional third role

                foreach (var role in roles)
                {
                   if(!await roleManager.RoleExistsAsync(role))
                   {
                       await roleManager.CreateAsync(new IdentityRole(role));
                   }
                }

                //set up a default admin account
                string? adminEmail = builder.Configuration["BootstrapAdmin:Email"];
                string? adminPassword = builder.Configuration["BootstrapAdmin:Password"];
                if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
                {

                //check if an admin account exist
                var adminUser = await userManager.FindByEmailAsync(adminEmail);

                if(adminUser == null)
                {
                    //if not create that user
                    var user = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    //add the user to the system with a password
                    var result = await userManager.CreateAsync(user, adminPassword);

                    //if this is successful the assign the role of ITManager

                    if(result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "ITManager");
                    }

                }

                

                }
            }



            app.Run();

        }
    }
}
