using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo20003556
{
	public static class Constants
	{
		public const string DatabaseFilename = "TodoSQLite20003556.db3";
		public const SQLite.SQLiteOpenFlags Flags =
			SQLite.SQLiteOpenFlags.ReadWrite |
			SQLite.SQLiteOpenFlags.Create |
			SQLite.SQLiteOpenFlags.SharedCache;
		public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
	}

}
