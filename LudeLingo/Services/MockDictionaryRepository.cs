using LudeLingo.Entities;
using LudeLingo.Enums;

namespace LudeLingo.Services
{
	public class MockDictionaryRepository : IDictionaryRepository
	{
		public async Task<IEnumerable<DictionaryEntry>> GetRandomDictionaryEntries(LanguageCode languageCode, int amountOfEntries)
		{
			await Task.Delay(100); // Simulate async operation

			var dictionaryEntries = new List<DictionaryEntry>
			{
				new DictionaryEntry("Demanding", "Wymagający") { Id = 1},
				new DictionaryEntry("Appreciate", "Doceniać") { Id = 2},
				new DictionaryEntry("Influence", "Wpływ") { Id = 3},
				new DictionaryEntry("Remind", "Przypomnieć (komuś)") { Id = 4},
				new DictionaryEntry("Advantage", "Zaleta") { Id = 5},
				new DictionaryEntry("Patient", "Cierpliwy") { Id = 6},
				new DictionaryEntry("Avoid", "Unikać") { Id = 7},
				new DictionaryEntry("Appear", "Pojawiać się") { Id = 8},
				new DictionaryEntry("Responsible", "Odpowiedzialny") { Id = 9},
				new DictionaryEntry("Achieve", "Osiągnąć") { Id = 10},
				new DictionaryEntry("Behavior", "Zachowanie") { Id = 11},
				new DictionaryEntry("Compare", "Porównywać") { Id = 12},
				new DictionaryEntry("Confident", "Pewny siebie") { Id = 13},
				new DictionaryEntry("Support", "Wspierać") { Id = 14},
				new DictionaryEntry("Seem", "Wydawać się") { Id = 15},
				new DictionaryEntry("Particularly", "Szczególnie") { Id = 16},
				new DictionaryEntry("Disappointed", "Rozczarowany") { Id = 17},
				new DictionaryEntry("Encourage", "Zachęcać") { Id = 18},
				new DictionaryEntry("Immediately", "Natychmiast") { Id = 19},
				new DictionaryEntry("Aware", "Świadomy") { Id = 20 }
			};

			dictionaryEntries = dictionaryEntries.OrderBy(x => Guid.NewGuid()).Take(amountOfEntries).ToList();

			return dictionaryEntries;
		}
	}
}
