using System.ComponentModel.DataAnnotations;

namespace RecallApi.Dtos
{
    public class GenerateRequestModel
    {
        [Required]
        public string Material { get; set; }

        public string Title { get; set; } = "Custom Questionnaire";

        public int QuestionCnt { get; set; } = 3;
    }
}
