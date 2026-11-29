using System.Text.Json.Serialization;

namespace LudeLingo.Models
{
	public class QuizItemDto
	{
		public string Word { get; }
		public string Answer { get; }
		public IReadOnlyCollection<string> AllAnswers { get; }

		public QuizItemDto(string word, string answer, IReadOnlyCollection<string> wrongAnswers)
		{
			Word = word;
			Answer = answer;

			AllAnswers = wrongAnswers
				.Concat(new[] { answer })
				.OrderBy(_ => Guid.NewGuid())
				.ToList()
				.AsReadOnly();
		}
	}
}
