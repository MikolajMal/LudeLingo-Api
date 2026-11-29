using LudeLingo.Enums;
using LudeLingo.Services;
using Microsoft.AspNetCore.Mvc;

namespace LudeLingo.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class QuizController : ControllerBase
	{
		IQuizService quizService;

		public QuizController(IQuizService quizService)
		{
			this.quizService = quizService;
		}

		// TO DO: Validation input
		[HttpGet]
		public async Task<IActionResult> GetQuiz(int amountOfQuestions, int amountOfAnswersPerQuestion)
		{
			var quiz = await quizService.GenerateQuiz(LanguageCode.EN, amountOfQuestions, amountOfAnswersPerQuestion);

			if (quiz == null || quiz.QuizItems.Sum(qi => qi.AllAnswers.Count) < (amountOfQuestions * amountOfAnswersPerQuestion))
				return BadRequest("Not enough records in dictionary");

			return Ok(quiz);
		}
	}
}
