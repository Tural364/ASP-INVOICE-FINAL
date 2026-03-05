using InvoiceManager.Extensions;
using InvoiceManager.Mappings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase(builder.Configuration) 
                .AddApplicationServices()
                .AddValidationServices()
                .AddSwaggerServices()
                .AddAutoMapper(typeof(MappingProfile));

builder.Services.AddControllers();

var app = builder.Build();

app.UseSwaggerServices();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();