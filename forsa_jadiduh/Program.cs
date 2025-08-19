using forsa_jadiduh.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// إضافة خدمة قاعدة البيانات (مرة واحدة فقط)
builder.Services.AddDbContext<NewForsaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    sqlServerOptionsAction: sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    }));

// إضافة CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        builder =>
        {
            builder.WithOrigins("http://192.168.8.140:3000", "http://192.168.8.140:3001", "http://localhost:3001/", "http://localhost:3000/") // إضافة جميع المنافذ المحتملة
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();

// إنشاء مجلد الملفات إذا لم يكن موجوداً
var uploadsPath = Path.Combine(builder.Environment.WebRootPath, "uploads", "studyplans");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

// تحريك CORS قبل UseAuthorization
app.UseCors("AllowReactApp");

app.UseAuthorization();
app.MapControllers();

app.Run();