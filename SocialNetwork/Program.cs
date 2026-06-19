/*using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization.JwtBearer;*/
using Microsoft.EntityFrameworkCore;

using SocialNetwork.Components;
using SocialNetwork.Repository;
using SocialNetwork.Repository.Interface;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

/*// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProvides();*/


builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IFriendRepository, FriendRepository>();
builder.Services.AddScoped<IGroupsRepository, GroupsRepository>();
builder.Services.AddControllers();

// Этот код заставляет C# отсканировать все ваши контроллеры и составить их список
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Этот код включает ту самую красивую веб-страницу, когда приложение запущено
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}
// middleware
/*app.MapGet("/", context =>
{
    context.Response.Redirect("api/friend");
    return Task.CompletedTask;
});*/

app.MapControllers();
app.UseDefaultFiles(); // ищет index.html
app.UseStaticFiles();
app.UseCors("AllowAll");
app.Run();