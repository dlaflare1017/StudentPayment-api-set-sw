using Microsoft.EntityFrameworkCore;
using StudentPaymentApi;
using StudentPaymentApi.Models;
using StudentPaymentApi.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Use SQLite instead of InMemoryDatabase
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<StudentService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
    // Ensure database is created
    context.Database.EnsureCreated();

    var priceLists = new List<PriceList>
    {
        new() { SpecialtyCode = "01", SpecialtyName = "Math", AnnualFee = 1000 },
        new() { SpecialtyCode = "02", SpecialtyName = "Physics", AnnualFee = 1200 },
        new() { SpecialtyCode = "03", SpecialtyName = "Chemistry", AnnualFee = 1100 },
        new() { SpecialtyCode = "04", SpecialtyName = "Biology", AnnualFee = 900 },
        new() { SpecialtyCode = "05", SpecialtyName = "History", AnnualFee = 950 },
        new() { SpecialtyCode = "06", SpecialtyName = "Computer Science", AnnualFee = 1300 },
        new() { SpecialtyCode = "07", SpecialtyName = "English", AnnualFee = 1050 }
    };
    if (!context.PriceLists.Any())
        context.PriceLists.AddRange(priceLists);

    var students = new List<Student>
    {
        new() { Id = 1, FullName = "Ivanov I.I.", AdmissionYear = 2020, SpecialtyCode = "01", PaidAmount = 1100 },
        new() { Id = 2, FullName = "Petrov P.P.", AdmissionYear = 2021, SpecialtyCode = "01", PaidAmount = 800 },
        new() { Id = 3, FullName = "Sidorov S.S.", AdmissionYear = 2022, SpecialtyCode = "02", PaidAmount = 1300 },
        new() { Id = 4, FullName = "Smirnova A.A.", AdmissionYear = 2023, SpecialtyCode = "02", PaidAmount = 1000 },
        new() { Id = 5, FullName = "Volkova V.V.", AdmissionYear = 2020, SpecialtyCode = "03", PaidAmount = 1200 },
        new() { Id = 6, FullName = "Kozlov D.D.", AdmissionYear = 2021, SpecialtyCode = "03", PaidAmount = 1000 },
        new() { Id = 7, FullName = "Nikolaev E.E.", AdmissionYear = 2022, SpecialtyCode = "04", PaidAmount = 850 },
        new() { Id = 8, FullName = "Lebedeva L.L.", AdmissionYear = 2020, SpecialtyCode = "04", PaidAmount = 1000 },
        new() { Id = 9, FullName = "Pavlov N.N.", AdmissionYear = 2023, SpecialtyCode = "05", PaidAmount = 900 },
        new() { Id = 10, FullName = "Morozov K.K.", AdmissionYear = 2021, SpecialtyCode = "05", PaidAmount = 1000 },
        new() { Id = 11, FullName = "Fedorova F.F.", AdmissionYear = 2023, SpecialtyCode = "06", PaidAmount = 1400 },
        new() { Id = 12, FullName = "Egorov A.A.", AdmissionYear = 2020, SpecialtyCode = "06", PaidAmount = 1100 },
        new() { Id = 13, FullName = "Danilova D.D.", AdmissionYear = 2022, SpecialtyCode = "07", PaidAmount = 950 },
        new() { Id = 14, FullName = "Baranov V.V.", AdmissionYear = 2021, SpecialtyCode = "07", PaidAmount = 1100 },
        new() { Id = 15, FullName = "Kuznetsova K.K.", AdmissionYear = 2023, SpecialtyCode = "07", PaidAmount = 1000 }
    };
    if (!context.Students.Any())
        context.Students.AddRange(students);

    context.SaveChanges();
}

app.UseRouting();

if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
