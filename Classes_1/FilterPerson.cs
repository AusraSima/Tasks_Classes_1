using System.Collections.Generic;

namespace Classes_1
{
	public static class FilterPerson
	{
		public static void FilterPersonBySelection(List<Person> list)
		{
			Console.WriteLine("Select the filter");
			Console.WriteLine("1 - First name, 2 - Last name, 3 - Age, 4 - City");
			var filter2 = Console.ReadLine();
			switch (filter2)
			{
				case "1":
					var filteredByFirstName = Program.FilterByFirstName(list).ToList();
					foreach (var l in filteredByFirstName)
						Program.PrintList(l);
					break;
				case "2":
					var filteredByLastName = Program.FilterByLastName(list).ToList();
					foreach (var l in filteredByLastName)
						Program.PrintList(l);
					break;
				case "3":
					var filteredByAge = Program.FilterByAge(list).ToList();
					foreach (var l in filteredByAge)
						Program.PrintList(l);
					break;
				case "4":
					var filteredbyCity = Program.FilterByCity(list).ToList();
					foreach (var l in filteredbyCity)
						Program.PrintList(l);
					break;
			}
		}
	}
}
