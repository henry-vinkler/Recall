using OpenAI;
using OpenAI.Chat;
using RecallApi.Models;
using System.Text.Json;

namespace RecallApi.Services
{
    public class QuestionnaireGenerator
    {
        private readonly ChatClient _chatClient;

        public QuestionnaireGenerator(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }
        public async Task<Questionnaire> GenerateQuestionnaire(string material, string title, int questionCnt)
        {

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
                    - Base the questions and answers on the following material:

                    {material}"
                ),
            ];

            string schemaJson = $@"
            {{
              ""type"": ""object"",
              ""properties"": {{
                ""Title"": {{ ""type"": ""string"", ""const"": ""{title}"" }},
                ""Questions"": {{
                  ""type"": ""array"",
                  ""items"": {{
                    ""type"": ""object"",
                    ""properties"": {{
                      ""Text"": {{ ""type"": ""string"" }},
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
                    ""required"": [""Text"", ""Answers""],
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