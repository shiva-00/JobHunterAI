using Microsoft.EntityFrameworkCore;
using JobHunter.API.Models;

namespace JobHunter.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Resume> Resumes => Set<Resume>();

    public DbSet<Job> Jobs => Set<Job>();

    public DbSet<MatchScore> MatchScores => Set<MatchScore>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<AppliedJob> AppliedJobs { get; set; }
    public DbSet<AnswerMemory> AnswerMemories { get; set; }
    public DbSet<PendingQuestion>PendingQuestions { get; set; }
    public DbSet<FieldLearning>FieldLearnings { get; set; }
}