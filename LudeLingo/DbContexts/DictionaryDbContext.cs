using LudeLingo.Entities;
using Microsoft.EntityFrameworkCore;

namespace LudeLingo.DbContexts
{
	public class DictionaryDbContext : DbContext
	{
		public DictionaryDbContext(DbContextOptions<DictionaryDbContext> options) : base(options)
		{
		}

		public DbSet<DictionaryEntry> DictionaryEntries { get; set; }
	}
}