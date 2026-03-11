var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
         opt.SwaggerEndpoint("/swagger/v1/swagger.json", "MyApi v1");
    });
}
app.MapControllers();

app.UseHttpsRedirection();




app.Run();

