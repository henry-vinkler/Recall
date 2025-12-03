using System.Text.Json;
using OpenAI.Chat;
using RecallApi.Dtos;
using RecallApi.Interfaces;
using RecallApi.Models.Classes;

namespace RecallApi.Services.QuizGeneration;

public class AiQuestionGenerator(ChatClient chatClient) : IQuestionGenerator
{
    private readonly ChatClient _chatClient = chatClient;

    private record AiGeneratedData(string Title, ICollection<Question> Questions);

    public async Task<(string Title, ICollection<Question> Questions)> GenerateQuestionsAsync(
        QuizSourceDocument source,
        GenerateQuizRequest payload,
        CancellationToken cancellationToken = default)
    {
        int questionCnt = payload.QuestionCount;
        string material = source.Content;

        string difficultyLevel = payload.Difficulty switch
        {
            0 => "easy (simple, straightforward questions suitable for beginners)",
            1 => "medium (moderate complexity, requiring some understanding)",
            2 => "hard (challenging, requiring deep understanding and critical thinking)",
            _ => "medium"
        };

        string language = payload.Language switch
        {
            "en" => "English",
            "ru" => "Russian",
            _ => "Estonian"
        };

        string creativityInstruction = payload.Creativity switch
        {
            < 0.33 => "Be precise and stick strictly to the material. Only use information directly stated in the source.",
            >= 0.33 and < 0.67 => "Be balanced - base questions on the material but you may include reasonable inferences.",
            _ => "Be creative and imaginative. You may create interesting scenarios and thought-provoking questions inspired by the material."
        };

        List<ChatMessage> messages =
        [
            new UserChatMessage($@"
                You are generating a multiple-choice questionnaire.

                Requirements:
                - Generate a concise, descriptive title for the quiz based on the material.
                - Generate questions in {language} language.
                - Difficulty level: {difficultyLevel}
                - Creativity approach: {creativityInstruction}
                - Only one correct answer per question.
                - The correct answers must be in a random spot for each question.
                - If the material lacks sufficient information for {questionCnt} unique questions, generate variations of existing concepts within your allowed creativity level. Ensure each question remains distinct and valuable for learning.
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
            ""Title"": {{ ""type"": ""string"" }},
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
        ""required"": [""Title"", ""Questions""],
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

        ChatCompletion completion =
            await _chatClient.CompleteChatAsync(messages, chatOptions, cancellationToken);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var generatedData =
            JsonSerializer.Deserialize<AiGeneratedData>(completion.Content[0].Text, jsonOptions);

        if (generatedData == null)
        {
            throw new InvalidOperationException("Failed to deserialize AI-generated quiz data.");
        }

        return (generatedData.Title, generatedData.Questions);
    }
}
