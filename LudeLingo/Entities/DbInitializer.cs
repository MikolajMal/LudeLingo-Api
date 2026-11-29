using LudeLingo.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace LudeLingo.Entities
{
	public class DbInitializer
	{
		public static void Initialize(DictionaryDbContext context)
		{
			if (context.DictionaryEntries.Any())
				return;

			context.AddRange(
				new DictionaryEntry("Demanding", "Wymagający"),
				new DictionaryEntry("Appreciate", "Doceniać"),
				new DictionaryEntry("Influence", "Wpływ"),
				new DictionaryEntry("Remind", "Przypomnieć (komuś)"),
				new DictionaryEntry("Advantage", "Zaleta"),
				new DictionaryEntry("Patient", "Cierpliwy"),
				new DictionaryEntry("Avoid", "Unikać"),
				new DictionaryEntry("Appear", "Pojawiać się"),
				new DictionaryEntry("Responsible", "Odpowiedzialny"),
				new DictionaryEntry("Achieve", "Osiągnąć"),
				new DictionaryEntry("Behavior", "Zachowanie"),
				new DictionaryEntry("Compare", "Porównywać"),
				new DictionaryEntry("Confident", "Pewny siebie"),
				new DictionaryEntry("Support", "Wspierać"),
				new DictionaryEntry("Seem", "Wydawać się"),
				new DictionaryEntry("Particularly", "Szczególnie"),
				new DictionaryEntry("Disappointed", "Rozczarowany"),
				new DictionaryEntry("Encourage", "Zachęcać"),
				new DictionaryEntry("Immediately", "Natychmiast"),
				new DictionaryEntry("Aware", "Świadomy")
			);

			context.SaveChanges();
		}
	}
}
