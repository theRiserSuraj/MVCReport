using MVCReportExample.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Register Repository for Dependency Injection
builder.Services.AddScoped<MVCReportExample.Repositories.ElectionRepository>();
builder.Services.AddScoped<VoterRepository>();
builder.Services.AddScoped<AgeWiseRepo>();
builder.Services.AddScoped<AgeGroupCountIndividualBooth>();
builder.Services.AddScoped<CasteVotesRepo>();
builder.Services.AddScoped<PartyWiseBoothRepository>();
builder.Services.AddScoped<VidhansabhaAllYearRepo>();
builder.Services.AddScoped<VoterDetailsRepo>();
var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Report}/{action=VidhansabhaReport}/{id?}");

app.Run();