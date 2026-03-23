namespace Classes_1
{
	public static class OrderPerson
	{
		public static void OrderPersonBySelection(List<Person> list)
		{
			Console.WriteLine("Select by what to order");
			Console.WriteLine("1 - First name, 2 - Last name, 3 - Age, 4 - City");
			var orderBy = Console.ReadLine();
			switch (orderBy)
			{
				case "1":
					var orderedByFirstName = Program.OrderByFirstName(list);
					foreach (var l in orderedByFirstName)
						Program.PrintList(l);
					break;
				case "2":
					var orderedByLastName = Program.OrderByLastName(list);
					foreach (var l in orderedByLastName)
						Program.PrintList(l);
					break;
				case "3":
					var orderedByAge = Program.OrderByAge(list);
					foreach (var l in orderedByAge)
						Program.PrintList(l);
					break;
				case "4":
					var orderedByCity = Program.OrderByCity(list);
					foreach (var l in orderedByCity)
						Program.PrintList(l);
					break;
			}
		}
	}
}
