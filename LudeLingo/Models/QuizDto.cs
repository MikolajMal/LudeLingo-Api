using LudeLingo.Enums;

namespace LudeLingo.Models
{
	public class QuizDto
	{
		public LanguageCode QuizLanguageCode { get; set; }
		public List<QuizItemDto> QuizItems { get; set; }

		public QuizDto(LanguageCode quizLanguageCode, List<QuizItemDto> quizItems)
		{
			QuizLanguageCode = quizLanguageCode;
			QuizItems = quizItems;
		}
	}
}
