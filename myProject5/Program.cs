using myProject5.api.cache;
using service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// הגדרות
builder.Services.Configure<GithubOptions>(builder.Configuration.GetSection("GitHub"));

// Cache
builder.Services.AddMemoryCache();

// השירות האמיתי, ואחריו העטיפה עם ה-Cache
builder.Services.AddScoped<IGithubService, GithubService>();
builder.Services.Decorate<IGithubService, GithubCachedService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();