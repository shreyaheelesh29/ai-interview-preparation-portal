using AIInterviewPreparationPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace AIInterviewPreparationPortal.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        var migrations = db.Database.GetMigrations();
        if (migrations.Any())
        {
            await db.Database.MigrateAsync();
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
        }

        if (await db.InterviewQuestions.AnyAsync())
        {
            return;
        }

        db.InterviewQuestions.AddRange(
            new InterviewQuestion
            {
                Title = "Two Sum With Explanation",
                Category = QuestionCategory.Coding,
                Difficulty = DifficultyLevel.Beginner,
                Topic = "Arrays",
                Prompt = "Given an array of integers and a target, explain and implement an approach to return two indices whose values add up to the target.",
                StarterCode = "public int[] TwoSum(int[] nums, int target)\n{\n    // Your code here\n}",
                SampleAnswer = "Use a dictionary to remember values already seen. For each value, check whether target - value exists."
            },
            new InterviewQuestion
            {
                Title = "Design a Rate Limiter",
                Category = QuestionCategory.Coding,
                Difficulty = DifficultyLevel.Advanced,
                Topic = "System Design",
                Prompt = "Design a distributed API rate limiter. Cover storage, consistency, edge cases, and observability.",
                SampleAnswer = "Discuss token bucket or sliding window counters backed by Redis, key design, TTLs, and graceful degradation."
            },
            new InterviewQuestion
            {
                Title = "Behavioral STAR Story",
                Category = QuestionCategory.HumanResources,
                Difficulty = DifficultyLevel.Beginner,
                Topic = "Behavioral",
                Prompt = "Tell me about a time you solved a difficult problem under pressure. Use the STAR method.",
                SampleAnswer = "A strong answer names the situation, task, concrete actions, measurable result, and a lesson learned."
            },
            new InterviewQuestion
            {
                Title = "Conflict With a Teammate",
                Category = QuestionCategory.HumanResources,
                Difficulty = DifficultyLevel.Intermediate,
                Topic = "Collaboration",
                Prompt = "Describe a conflict with a teammate and how you handled it.",
                SampleAnswer = "Show empathy, ownership, communication, and a positive outcome without blaming the other person."
            },
            new InterviewQuestion
            {
                Title = "Optimize a Slow Query",
                Category = QuestionCategory.Coding,
                Difficulty = DifficultyLevel.Expert,
                Topic = "Databases",
                Prompt = "A production SQL query became slow after data growth. How would you diagnose and fix it?",
                SampleAnswer = "Mention execution plans, indexes, statistics, query shape, pagination, and measuring before and after."
            },
            new InterviewQuestion
            {
                Title = "Why This Role",
                Category = QuestionCategory.HumanResources,
                Difficulty = DifficultyLevel.Beginner,
                Topic = "Motivation",
                Prompt = "Why are you interested in this role and company?",
                SampleAnswer = "Connect your skills and goals to the role's responsibilities and the company's mission or product."
            });

        await db.SaveChangesAsync();
    }
}
