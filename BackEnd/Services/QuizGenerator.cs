using System.Text.Json;
using OpenAI.Chat;
using RecallApi.Models;
using RecallApi.Utils;

namespace RecallApi.Services
{
    public class QuizGenerator(ChatClient chatClient)
    {
        private readonly ChatClient _chatClient = chatClient;

        private record AiGeneratedData(ICollection<Question> Questions);

        public async Task<Quiz> GenerateQuiz(QuizSourceDocument source, int questionCnt)
        {
            string title = $"{source.Title} -  Küsimustik";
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

            var newQuiz = new Quiz
            {
                Title = title,
                Slug = SlugHelper.GenerateSlug(title),
                Questions = generatedData.Questions,
                QuizSourceId = source.Id,
                QuizSource = source
            };

            return newQuiz;
        }
    }
}