using OpenAI;
using OpenAI.Chat;
using RecallApi.Models;
using System.Text.Json;

namespace RecallApi.Services
{
    public class QuestionnaireGenerator
    {
        private readonly ChatClient _chatClient;

        public QuestionnaireGenerator()
        {
            _chatClient = new(model: "gpt-5-mini-2025-08-07", apiKey: Environment.GetEnvironmentVariable("OPENAI_API_KEY"));
        }
        public async Task<Questionnaire> GenerateQuestionnaire(string material, string title)
        {

            List<ChatMessage> messages =
[
                new UserChatMessage($@"
                    You are generating a multiple-choice questionnaire.

                    Requirements:
                    - The questionnaire must have exactly 10 questions.
                    - Each question must have exactly 4 answers.
                    - At least one answer must have ""isCorrect"": true.
                    - Other answers must have ""isCorrect"": false.
                    - The correct asnwers must be in a random spot for each question.
                    - Base the questions and answers on the following material:

                    {material}"
                ),
            ];

            string schemaJson = @"
            {
              ""type"": ""object"",
              ""properties"": {
                ""Title"": { ""type"": ""string"" },
                ""Questions"": {
                  ""type"": ""array"",
                  ""items"": {
                    ""type"": ""object"",
                    ""properties"": {
                      ""Text"": { ""type"": ""string"" },
                      ""Answers"": {
                        ""type"": ""array"",
                        ""items"": {
                          ""type"": ""object"",
                          ""properties"": {
                            ""Text"": { ""type"": ""string"" },
                            ""isCorrect"": { ""type"": ""boolean"" }
                          },
                          ""required"": [""Text"", ""isCorrect""],
                          ""additionalProperties"": false
                        },
                        ""minItems"": 4,
                        ""maxItems"": 4
                      }
                    },
                    ""required"": [""Text"", ""Answers""],
                    ""additionalProperties"": false
                  },
                  ""minItems"": 10,
                  ""maxItems"": 10
                }
              },
              ""required"": [""Title"",""Questions""],
              ""additionalProperties"": false
            }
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

            Questionnaire questionnaire = JsonSerializer.Deserialize<Questionnaire>((completion.Content[0].Text), jsonOptions);

            return questionnaire;
        }
    }
}