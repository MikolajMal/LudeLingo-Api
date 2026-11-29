namespace LudeLingo.Entities
{
	public class DictionaryEntry
	{
		public int Id { get; set; }
		public string English { get; set; }
		public string Polish { get; set; }

		public DictionaryEntry(string english, string polish)
		{
			English = english;
			Polish = polish;
		}
	}
}
