using System.Text.Json;
using OpenAI.Chat;
using RecallApi.Dtos;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Services;

public class QuizGenerator(ChatClient chatClient, IWebHostEnvironment environment)
{
    private readonly ChatClient _chatClient = chatClient;
    private readonly IWebHostEnvironment _environment = environment;

    private record AiGeneratedData(ICollection<Question> Questions);

    public async Task<Quiz> GenerateQuiz(QuizSourceDocument source, GenerateQuizRequest payload)
    {
        int questionCnt = payload.QuestionCount;
        string title = payload.Title ?? $"{source.Title} -  Küsimustik";
        string category = source.Category;
        string slug = payload.Slug ?? SlugHelper.GenerateSlug(title);

        if (_environment.EnvironmentName == "Testing")
        {
            var quizId = payload.QuizId ?? Guid.NewGuid();
            var mockQuestions = new List<Question>
            {
                new Question
                {
                    Id = Guid.NewGuid(),
                    Text = "What is JavaScript?",
                    QuizId = quizId,
                    OrderNo = 1,
                    Explanation = "JavaScript is a programming language primarily used for web development to create interactive and dynamic web pages.",
                    Answers = new List<Answer>
                    {
                        new Answer { Id = Guid.NewGuid(), Text = "A programming language.", IsCorrect = true },
                        new Answer { Id = Guid.NewGuid(), Text = "A markup language.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "A database.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "A web framework.", IsCorrect = false }
                    }
                },
                new Question
                {
                    Id = Guid.NewGuid(),
                    Text = "How can functions be defined in JavaScript?",
                    QuizId = quizId,
                    OrderNo = 2,
                    Explanation = "JavaScript functions can be defined using the traditional function keyword or using modern arrow function syntax (=>) for more concise code.",
                    Answers = new List<Answer>
                    {
                        new Answer { Id = Guid.NewGuid(), Text = "Using the function keyword.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "Using the function keyword or arrow syntax.", IsCorrect = true },
                        new Answer { Id = Guid.NewGuid(), Text = "By writing HTML.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "By styling with CSS.", IsCorrect = false }
                    }
                },
                new Question
                {
                    Id = Guid.NewGuid(),
                    Text = "What are arrays used for?",
                    QuizId = quizId,
                    OrderNo = 3,
                    Explanation = "Arrays are data structures that allow you to store multiple values in a single variable, accessed by their index position.",
                    Answers = new List<Answer>
                    {
                        new Answer { Id = Guid.NewGuid(), Text = "To define variables.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "To connect to a database.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "To style HTML.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "To store multiple values.", IsCorrect = true }
                    }
                },
                new Question
                {
                    Id = Guid.NewGuid(),
                    Text = "What do objects store?",
                    QuizId = quizId,
                    OrderNo = 4,
                    Explanation = "Objects in JavaScript store data as key-value pairs, where each key (property) is associated with a value, allowing for structured and organized data storage.",
                    Answers = new List<Answer>
                    {
                        new Answer { Id = Guid.NewGuid(), Text = "HTML markup.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "Only numbers.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "Key-value pairs.", IsCorrect = true },
                        new Answer { Id = Guid.NewGuid(), Text = "Lists.", IsCorrect = false }
                    }
                },
                new Question
                {
                    Id = Guid.NewGuid(),
                    Text = "What does the DOM represent?",
                    QuizId = quizId,
                    OrderNo = 5,
                    Explanation = "The DOM (Document Object Model) represents the HTML document structure as a tree of objects that can be manipulated with JavaScript to dynamically update web page content.",
                    Answers = new List<Answer>
                    {
                        new Answer { Id = Guid.NewGuid(), Text = "The HTML document structure.", IsCorrect = true },
                        new Answer { Id = Guid.NewGuid(), Text = "The CSS stylesheet.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "The server.", IsCorrect = false },
                        new Answer { Id = Guid.NewGuid(), Text = "The database.", IsCorrect = false }
                    }
                }
            };

            return new Quiz
            {
                Id = quizId,
                Title = title,
                Category = category,
                Slug = slug,
                Questions = mockQuestions,
                QuizSourceId = source.Id,
                QuizSource = source
            };
        }

        string material = source.Content;

        List<ChatMessage> messages =
        [
            new UserChatMessage($@"
                You are generating a multiple-choice questionnaire.

                Requirements:
                - Each question must have exactly 4 answers.
                - At least one answer must have ""isCorrect"": true.
                - Other answers must have ""isCorrect"": false.
                - The correct asnwers must be in a random spot for each question.
                - If the material does not contain enough information to answer a question, make up a plausible question and answer.
                - Create an explanation for each correct answer.
                - The explanation should be clear, concise, educational, and not have any direct references to the source material.
                - Base the questions and answers on the following material:

                {material}"
            ),
        ];

        string schemaJson = $@"
        {{
        ""type"": ""object"",
        ""properties"": {{
            ""Questions"": {{
            ""type"": ""array"",
            ""items"": {{
                ""type"": ""object"",
                ""properties"": {{
                ""Text"": {{ ""type"": ""string"" }},
                ""Explanation"": {{ ""type"": ""string"" }},
                ""Answers"": {{
                    ""type"": ""array"",
                    ""items"": {{
                    ""type"": ""object"",
                    ""properties"": {{
                        ""Text"": {{ ""type"": ""string"" }},
                        ""isCorrect"": {{ ""type"": ""boolean"" }}
                    }},
                    ""required"": [""Text"", ""isCorrect""],
                    ""additionalProperties"": false
                    }},
                    ""minItems"": 4,
                    ""maxItems"": 4
                }}
                }},
                ""required"": [""Text"", ""Answers"", ""Explanation""],
                ""additionalProperties"": false
            }},
            ""minItems"": {questionCnt},
            ""maxItems"": {questionCnt}
            }}
        }},
        ""required"": [""Questions""],
        ""additionalProperties"": false
        }}
        ";

        ChatCompletionOptions chatOptions = new()
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "questionnaire_format",
                jsonSchema: BinaryData.FromBytes(System.Text.Encoding.UTF8.GetBytes(schemaJson)),
                jsonSchemaIsStrict: true
            )
        };

        ChatCompletion completion = await _chatClient.CompleteChatAsync(messages, chatOptions);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var generatedData = JsonSerializer.Deserialize<AiGeneratedData>(completion.Content[0].Text, jsonOptions);

        if (generatedData == null)
        {
            throw new InvalidOperationException("Failed to deserialize AI-generated quiz data.");
        }

        int orderNr = 1;
        foreach (var question in generatedData.Questions)
        {
            question.OrderNo = orderNr++;
        }

        var newQuiz = new Quiz
        {
            Id = payload.QuizId ?? Guid.NewGuid(),
            Title = title,
            Slug = slug,
            Category = category,
            Questions = generatedData.Questions,
            QuizSourceId = source.Id,
            QuizSource = source
        };

        return newQuiz;
    }
}