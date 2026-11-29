using LudeLingo.Enums;
using LudeLingo.Models;

namespace LudeLingo.Services
{
	public interface IQuizService
	{
		Task<QuizDto?> GenerateQuiz(LanguageCode languageCode, int amountOfQuestions, int amountOfAnswersPerQuestion);
	}
}
