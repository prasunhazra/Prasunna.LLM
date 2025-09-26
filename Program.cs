using Prasunna.LLM.Services;
using Prasunna.LLM.Services.Extractors;
using Prasunna.LLM.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<FileDiscoveryService>();
builder.Services.AddSingleton<DataExtractorFactory>();
builder.Services.AddSingleton<IDataExtractor, TextDataExtractor>();
builder.Services.AddSingleton<TrainingDataRepository>();
builder.Services.AddSingleton<TrainingService>();
builder.Services.AddSingleton<ModelTrainerService>();
builder.Services.AddSingleton<PredictionService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
