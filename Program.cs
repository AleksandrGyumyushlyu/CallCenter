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

            // Customer cust;
            //
            // cust = new Customer(email: "chp1", password: "1234");
            // await cust.Login();
            // Console.WriteLine(cust.UserName);
            //
            // Console.ReadKey();
            //
            // await cust.UpdateData(name: "Liav");
            // Console.WriteLine(cust.UserName);
            //
            // Console.ReadKey();
            //
            // await cust.DeleteUser();

            // usr = new Customer("chp1", "alk1", "123");
            //
            // usr = new Customer("chp2", "", "1234");
            // if (await usr.Login())
            // {
            //     Console.WriteLine(usr.UserName);
            //     await usr.DeleteUser();
            // }
            // else
            // {
            //     Console.WriteLine("Failed to log in");
            // }

            // usr = new Customer("chp3", "", "1234");
            // if (await usr.Login())
            // {
            //     Console.WriteLine(usr.UserName);
            // }
            // else
            // {
            //     Console.WriteLine("Failed to log in");
            // }

            Technician tech;

            tech = new Technician(email: "LiavOved", password: "123");
            tech.Login();

            Console.Write("\n\n\nPress any key...................................");
            Console.ReadKey();
        }
    }
}
