using RecallApi.Dtos;
using RecallApi.Interfaces;
using RecallApi.Models.Classes;

namespace RecallApi.Services.QuizGeneration;

public class DummyQuestionGenerator : IQuestionGenerator
{
    public Task<(string Title, ICollection<Question> Questions)> GenerateQuestionsAsync(
        QuizSourceDocument source,
        GenerateQuizRequest payload,
        CancellationToken cancellationToken = default)
    {
        string title = $"{source.Title} - Dummy Quiz";

        var questions = new List<Question>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Text = "What is JavaScript?",
                Explanation =
                    "JavaScript is a programming language primarily used for web development to create interactive and dynamic web pages.",
                Answers = new List<Answer>
                {
                    new() { Id = Guid.NewGuid(), Text = "A programming language.", IsCorrect = true },
                    new() { Id = Guid.NewGuid(), Text = "A markup language.",      IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "A database.",             IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "A web framework.",        IsCorrect = false }
                }
            },
            new()
            {
                Id = Guid.NewGuid(),
                Text = "How can functions be defined in JavaScript?",
                Explanation =
                    "JavaScript functions can be defined using the traditional function keyword or using modern arrow function syntax (=>) for more concise code.",
                Answers = new List<Answer>
                {
                    new() { Id = Guid.NewGuid(), Text = "Using the function keyword.",                      IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "Using the function keyword or arrow syntax.",      IsCorrect = true  },
                    new() { Id = Guid.NewGuid(), Text = "By writing HTML.",                                 IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "By styling with CSS.",                             IsCorrect = false }
                }
            },
            new()
            {
                Id = Guid.NewGuid(),
                Text = "What are arrays used for?",
                Explanation =
                    "Arrays are data structures that allow you to store multiple values in a single variable, accessed by their index position.",
                Answers = new List<Answer>
                {
                    new() { Id = Guid.NewGuid(), Text = "To define variables.",      IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "To connect to a database.", IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "To style HTML.",            IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "To store multiple values.", IsCorrect = true  }
                }
            },
            new()
            {
                Id = Guid.NewGuid(),
                Text = "What do objects store?",
                Explanation =
                    "Objects in JavaScript store data as key-value pairs, where each key (property) is associated with a value, allowing for structured and organized data storage.",
                Answers = new List<Answer>
                {
                    new() { Id = Guid.NewGuid(), Text = "HTML markup.",      IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "Only numbers.",     IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "Key-value pairs.",  IsCorrect = true  },
                    new() { Id = Guid.NewGuid(), Text = "Lists.",            IsCorrect = false }
                }
            },
            new()
            {
                Id = Guid.NewGuid(),
                Text = "What does the DOM represent?",
                Explanation =
                    "The DOM (Document Object Model) represents the HTML document structure as a tree of objects that can be manipulated with JavaScript to dynamically update web page content.",
                Answers = new List<Answer>
                {
                    new() { Id = Guid.NewGuid(), Text = "The HTML document structure.", IsCorrect = true  },
                    new() { Id = Guid.NewGuid(), Text = "The CSS stylesheet.",          IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "The server.",                 IsCorrect = false },
                    new() { Id = Guid.NewGuid(), Text = "The database.",               IsCorrect = false }
                }
            }
        };

        return Task.FromResult((title, (ICollection<Question>)questions));
    }
}
