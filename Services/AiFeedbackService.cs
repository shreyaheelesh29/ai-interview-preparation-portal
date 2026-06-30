using AIInterviewPreparationPortal.Models;

namespace AIInterviewPreparationPortal.Services;

public class AiFeedbackService
{
    public (int Score, string Feedback) EvaluateAnswer(InterviewQuestion question, string answer)
    {
        var normalized = answer.Trim();
        if (IsRandomOrTooWeakAnswer(question, normalized))
        {
            return (0, "This answer does not appear to address the question. Write a clear, relevant response with enough detail, reasoning, and examples to receive a score.");
        }

        var score = 25;
        var notes = new List<string>();

        if (normalized.Length > 120)
        {
            score += 20;
            notes.Add("Good depth: your answer gives enough detail to evaluate your thinking.");
        }
        else
        {
            notes.Add("Add more detail. Interviewers need context, tradeoffs, and a clear result.");
        }

        if (ContainsAny(normalized, "because", "tradeoff", "complexity", "measure", "result", "impact"))
        {
            score += 20;
            notes.Add("Strong reasoning: you explained why your approach works.");
        }
        else
        {
            notes.Add("Include the reasoning behind your choice, not only the final answer.");
        }

        if (question.Category == QuestionCategory.Coding && ContainsAny(normalized, "o(", "time", "space", "edge", "test"))
        {
            score += 15;
            notes.Add("Nice coding signal: you mentioned complexity, testing, or edge cases.");
        }

        if (question.Category == QuestionCategory.HumanResources && ContainsAny(normalized, "situation", "task", "action", "result", "learned"))
        {
            score += 15;
            notes.Add("Good behavioral structure: your response maps well to STAR.");
        }

        score = Math.Clamp(score, 20, 100);

        return (score, string.Join(" ", notes));
    }

    public (int Score, string Summary) AnalyzeResume(IFormFile resume)
    {
        var extension = Path.GetExtension(resume.FileName).ToLowerInvariant();
        var score = 72;
        var notes = new List<string>
        {
            "Resume uploaded successfully. Tailor your resume to each role by mirroring important keywords from the job description."
        };

        if (resume.Length is > 20_000 and < 2_000_000)
        {
            score += 10;
            notes.Add("The file size looks healthy for an ATS-friendly resume.");
        }

        if (extension is ".pdf" or ".doc" or ".docx")
        {
            score += 8;
            notes.Add("The file type is recruiter-friendly.");
        }
        else
        {
            score -= 12;
            notes.Add("Prefer PDF or DOCX for better recruiter and ATS compatibility.");
        }

        return (Math.Clamp(score, 0, 100), string.Join(" ", notes));
    }

    private static bool ContainsAny(string value, params string[] tokens)
    {
        return tokens.Any(token => value.Contains(token, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsRandomOrTooWeakAnswer(InterviewQuestion question, string answer)
    {
        var words = answer
            .Split([' ', '\r', '\n', '\t', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']'], StringSplitOptions.RemoveEmptyEntries)
            .Select(word => word.Trim().ToLowerInvariant())
            .Where(word => word.Length > 1)
            .ToList();

        if (answer.Length < 30 || words.Count < 6)
        {
            return true;
        }

        var alphabeticCharacters = answer.Count(char.IsLetter);
        if (alphabeticCharacters == 0)
        {
            return true;
        }

        var vowelCharacters = answer.Count(character => "aeiouAEIOU".Contains(character));
        var vowelRatio = (double)vowelCharacters / alphabeticCharacters;
        if (vowelRatio < 0.18)
        {
            return true;
        }

        var uniqueWordsRatio = (double)words.Distinct().Count() / words.Count;
        if (words.Count >= 8 && uniqueWordsRatio < 0.35)
        {
            return true;
        }

        var relevantTokens = BuildRelevantTokens(question);
        var hasRelevantSignal = relevantTokens.Any(token =>
            answer.Contains(token, StringComparison.OrdinalIgnoreCase) ||
            words.Any(word => word.Equals(token, StringComparison.OrdinalIgnoreCase)));

        var hasInterviewStructureSignal = question.Category == QuestionCategory.HumanResources &&
            ContainsAny(answer, "situation", "task", "action", "result", "learned", "challenge", "team", "worked", "handled", "resolved");

        var hasCodingSignal = question.Category == QuestionCategory.Coding &&
            ContainsAny(answer, "array", "target", "index", "dictionary", "hash", "loop", "time", "space", "complexity", "edge", "test", "query", "database", "design", "redis", "api");

        return !hasRelevantSignal && !hasInterviewStructureSignal && !hasCodingSignal;
    }

    private static HashSet<string> BuildRelevantTokens(InterviewQuestion question)
    {
        var ignoredWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "the", "and", "for", "you", "your", "with", "that", "this", "how", "what", "why", "are", "was", "were",
            "tell", "about", "given", "describe", "explain", "implement", "approach", "role", "company", "time"
        };

        return $"{question.Title} {question.Prompt} {question.Topic}"
            .Split([' ', '\r', '\n', '\t', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '-', '/'], StringSplitOptions.RemoveEmptyEntries)
            .Select(word => word.Trim().ToLowerInvariant())
            .Where(word => word.Length >= 4 && !ignoredWords.Contains(word))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}
