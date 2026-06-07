using Microsoft.EntityFrameworkCore;
using JobHunter.API.Data;
using JobHunter.API.Services;
using JobHunter.API.Services.V2;
using JobHunter.API.Services.V3;
using JobHunter.API.Services.V3.Memory;
using JobHunter.API.Services.V4;
using JobHunter.API.Services.V5;




var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddScoped<ResumeSkillService>();
builder.Services.AddScoped<JobMatchService>();
builder.Services.AddScoped<SearchKeywordGeneratorService>();
builder.Services.AddScoped<JobSearchService>();
builder.Services.AddScoped<PlaywrightJobSearchService>();
builder.Services.AddScoped<JobMatchingService>();

builder.Services.AddScoped<ResumeProfileService>();
builder.Services.AddScoped<DynamicKeywordService>();

builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<AnswerLibraryService>();
builder.Services.AddScoped<QuestionDetectionService>();

builder.Services.AddScoped<AnswerGeneratorService>();
builder.Services.AddScoped<ResumeProfileBuilderService>();
builder.Services.AddScoped<ResumeKnowledgeService>();
builder.Services.AddScoped<QuestionClassifierService>();
builder.Services.AddScoped<AnswerMemoryService>();
builder.Services.AddScoped<PendingQuestionService>();
builder.Services.AddScoped<FieldClassifierService>();
builder.Services.AddScoped<FieldValueResolverService>();
builder.Services.AddScoped<FormExtractionService>();
builder.Services.AddScoped<FieldLearningService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();