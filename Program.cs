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

            usr = await Customer.GetCustomerAsync("customerID", "7");
            if (usr != null)
            {
                Console.WriteLine(usr.UserName);
            }
            else
            {
                Console.WriteLine("Null lol");
            }

            usr = await Customer.GetCustomerAsync("customerEmail", "chp3");
            if (usr != null)
            {
                Console.WriteLine(usr.UserName);
            }
            else
            {
                Console.WriteLine("Null lol");
            }
            Console.ReadKey();
        }
    }
}
