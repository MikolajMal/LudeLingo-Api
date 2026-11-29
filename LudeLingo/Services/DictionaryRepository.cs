using LudeLingo.DbContexts;
using LudeLingo.Entities;
using LudeLingo.Enums;
using Microsoft.EntityFrameworkCore;

namespace LudeLingo.Services
{
	public class DictionaryRepository : IDictionaryRepository
	{
		DictionaryDbContext dbContext;

		public DictionaryRepository(DictionaryDbContext context)
		{
			dbContext = context;
		}

		public async Task<IEnumerable<DictionaryEntry>> GetRandomDictionaryEntries(LanguageCode languageCode, int amountOfEntries)
		{
			var allIds = await dbContext.DictionaryEntries.Select(x => x.Id).ToListAsync();

			int[] idsArray = allIds.ToArray();

			Random.Shared.Shuffle(idsArray);

			var randomIds = idsArray.Take(amountOfEntries);

			var randomWords = await dbContext.DictionaryEntries
				.Where(x => randomIds.Contains(x.Id))
				.ToListAsync();

			return randomWords.OrderBy(_ => Guid.NewGuid()).ToList();
		}
	}
}
