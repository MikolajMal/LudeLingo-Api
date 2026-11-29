using LudeLingo.Enums;

namespace LudeLingo.Services
{
	public interface IDictionaryRepository
	{
		Task<IEnumerable<Entities.DictionaryEntry>> GetRandomDictionaryEntries(LanguageCode languageCode, int amountOfEntries);
	}
}