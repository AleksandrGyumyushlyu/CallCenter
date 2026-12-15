// using CallCenter.Components;
//
// var builder = WebApplication.CreateBuilder(args);
//
// // Add services to the container.
// builder.Services.AddRazorComponents()
//     .AddInteractiveServerComponents();
//
// var app = builder.Build();
//
// // Configure the HTTP request pipeline.
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Error", createScopeForErrors: true);
//     // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//     app.UseHsts();
// }
// app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
// app.UseHttpsRedirection();
//
// app.UseAntiforgery();
//
// app.MapStaticAssets();
// app.MapRazorComponents<App>()
//     .AddInteractiveServerRenderMode();
//
// app.Run();

namespace CallCenter
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Customer usr = new Customer("chp", "alk", "1234");
            // bool isSuccess = await usr.Register();
            // Console.WriteLine(isSuccess);

            Customer usr;

            usr = new Customer("chp2", "", "1234");
            if (await usr.Login())
            {
                Console.WriteLine(usr.UserName);
            }
            else
            {
                Console.WriteLine("Failed to log in");
            }

            usr = new Customer("chp3", "", "1234");
            if (await usr.Login())
            {
                Console.WriteLine(usr.UserName);
            }
            else
            {
                Console.WriteLine("Null lol");
            }

            // Console.WriteLine(usr.IsRightPassword("1234"));
            // Console.WriteLine(usr.IsRightPassword("123"));

            Console.Write("\n\n\nPress any key...................................");
            Console.ReadKey();
        }
    }
}
