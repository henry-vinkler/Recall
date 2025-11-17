using System.Text.Json;
using OpenAI.Chat;
using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Services;

public class AiQuestionGenerator : IQuestionGenerator
{
    private readonly ChatClient _chatClient;

    private record AiGeneratedData(ICollection<Question> Questions);

    public AiQuestionGenerator(ChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<ICollection<Question>> GenerateQuestionsAsync(
        QuizSourceDocument source,
        GenerateQuizRequest payload,
        CancellationToken cancellationToken = default)
    {
        int questionCnt = payload.QuestionCount;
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

        return generatedData.Questions;
    }
}
