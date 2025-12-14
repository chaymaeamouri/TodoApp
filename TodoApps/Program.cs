using TodoApps.services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//injection de dependance
builder.Services.AddSession();
builder.Services.AddScoped<ISessionManagerService , SessionManagerService>();
//possibilite que nous pouvons  donner a une classe A de travailler avec une instance de classe B , sans instancier 
var app = builder.Build();
//MiddleWare

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Todos/Index");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();//verifier la presence de cookie et session ID dans la requette
//si exist ----> recuperer la session
//sinon creer une nouvelle session----> session_start()(equivalent en php)
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
