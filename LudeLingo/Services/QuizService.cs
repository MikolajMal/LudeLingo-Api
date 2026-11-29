using LudeLingo.Enums;
using LudeLingo.Models;

namespace LudeLingo.Services
{
	public class QuizService : IQuizService
	{
		IDictionaryRepository dictionaryRepository;

		public QuizService(IDictionaryRepository dictionaryRepository)
		{
			this.dictionaryRepository = dictionaryRepository;
		}

		public async Task<QuizDto?> GenerateQuiz(LanguageCode languageCode, int amountOfQuestions, int amountOfAnswersPerQuestion)
		{
			int amountOfEntries = amountOfQuestions * amountOfAnswersPerQuestion;

			var dictionaryEntries = await dictionaryRepository.GetRandomDictionaryEntries(languageCode, amountOfEntries);

			if (dictionaryEntries.Count() < amountOfEntries)
				return null;

			List<QuizItemDto> quizItems = new List<QuizItemDto>();

			for (int i = 0; i < amountOfQuestions; i++)
			{
				var quizEntries = dictionaryEntries.Skip(i * amountOfAnswersPerQuestion).Take(amountOfAnswersPerQuestion).ToList();

				QuizItemDto quizItemDto = new QuizItemDto(quizEntries[0].English, quizEntries[0].Polish, quizEntries.Skip(1).Select(e => e.Polish).ToList());

				quizItems.Add(quizItemDto);
			}

			return new QuizDto(languageCode, quizItems);
		}
	}
}