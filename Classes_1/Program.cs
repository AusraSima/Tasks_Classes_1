using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace Classes_1
{
	internal class Program
	{
		static void Main(string[] args)
		{
			/*	1.Aprašykite klasę Person.Pridėkite FirstName, LastName,
				Age ir City sąvybės.Sukurkite List<Person>. Surikiuokite
				sąrašą pagal amžių nuo didžiausios reikšmės ir išveskite
				į ekraną top 5.  			
				 */

			List<Person> list = new List<Person>();

			//bool enterPerson = true;
			//while (enterPerson)
			//{
			//	Person person = new Person();

			//	list.Add(person);
			//	AddPerson(person);
			//	Console.WriteLine("Continue? Type yes/no ");
			//	string response = Console.ReadLine().ToLower();
			//	if (response == "no")
			//		enterPerson = false;
			//}
			//Console.WriteLine("Initial list:");
			//foreach (var l in list)
			//	PrintList(l);

			//list = list.OrderByDescending(person => person.Age).ToList();
			//Console.WriteLine("List sortet descending by age:");
			//foreach (var l in list)
			//	PrintList(l);

			/*	2.Sukurkite failą, kuriame yra sąrasas Person.Pvz.:
				Vardas Pavardenis 25 Vilnius  */

			var filePath = "personList.txt";

			using (var writer = new StreamWriter(filePath, true))
			{
				foreach (var p in list)
					writer.WriteLine($"{p.FirstName} {p.LastName} {p.Age} {p.City}");
			}

			/*	3.Parašykite metodą, kuris nuskaito duomenys iš failo į List<Person> 
			 	sąrašą iš pirmo punkto.  */

			// ReadFromFile(filePath, list);
			// Console.WriteLine("List from read data");
			// foreach (var l in list)
			// 	PrintList(l);

			/*	4.Padarykite galimybė filtruoti elementus pagal miestą.
				Miesto pavadinimas įvedamas vartotojo; */

			//var listByCity = FilterByCity(list);
			//Console.WriteLine("List filtered by city");
			//foreach (var l in listByCity)
			//	PrintList(l);

			/*	5.Padarykite galimybė vartotojui pasirinkti pagal kokią
				savybę (FirstName, LastName, Age arba City) jis nori filtruoti domenys.  */

			//Console.WriteLine("Select the filter");
			//Console.WriteLine("1 - First name, 2 - Last name, 3 - Age, 4 - City");
			//var filter = Console.ReadLine();
			//switch (filter)
			//{
			//	case "1":
			//		var filteredByFirstName = FilterByFirstName(list);
			//		foreach (var l in filteredByFirstName)
			//			PrintList(l);
			//		break;
			//	case "2":
			//		var filteredByLastName = FilterByLastName(list);
			//		foreach (var l in filteredByLastName)
			//			PrintList(l);
			//		break;
			//	case "3":
			//		var filteredByAge = FilterByAge(list);
			//		foreach (var l in filteredByAge)
			//			PrintList(l);
			//		break;
			//	case "4":
			//		var filteredbyCity = FilterByCity(list);
			//		foreach (var l in filteredbyCity)
			//			PrintList(l);
			//		break;
			//}

			/*	6.Padarykite galimybė vartotojui pasirinkti pagal kokią
				savybę (FirstName, LastName, Age arba City) jis nori rikiuoti duomenis. */

			//Console.WriteLine("Select by what to order");
			//Console.WriteLine("1 - First name, 2 - Last name, 3 - Age, 4 - City");
			//var orderBy = Console.ReadLine();
			//switch (orderBy)
			//{
			//	case "1":
			//		var orderedByFirstName = OrderByFirstName(list);
			//		foreach (var l in orderedByFirstName)
			//			PrintList(l);
			//		break;
			//	case "2":
			//		var orderedByLastName = OrderByLastName(list);
			//		foreach (var l in orderedByLastName)
			//			PrintList(l);
			//		break;
			//	case "3":
			//		var orderedByAge = OrderByAge(list);
			//		foreach (var l in orderedByAge)
			//			PrintList(l);
			//		break;
			//	case "4":
			//		var orderedByCity = OrderByCity(list);
			//		foreach (var l in orderedByCity)
			//			PrintList(l);
			//		break;
			//}


			//	7.Iškelkite filtravimo logiką į FilterPerson klase.

			FilterPerson.FilterPersonBySelection(list);

			//	8.Iškelkite rikiavimo logiką į OrderPerson klase.

			OrderPerson.OrderPersonBySelection(list);

		}

		public static List<Person> OrderByFirstName(List<Person> person)
		{
			List<Person> newPerson = new List<Person>();
			newPerson = person.OrderBy(p => p.FirstName).ToList();
			return newPerson;
		}

		public static List<Person> OrderByLastName(List<Person> person)
		{
			List<Person> newPerson = new List<Person>();
			newPerson = person.OrderBy(p => p.LastName).ToList();
			return newPerson;
		}

		public static List<Person> OrderByAge(List<Person> person)
		{
			List<Person> newPerson = new List<Person>();
			newPerson = person.OrderBy(p => p.Age).ToList();
			return newPerson;
		}

		public static List<Person> OrderByCity(List<Person> person)
		{
			List<Person> newPerson = new List<Person>();
			newPerson = person.OrderBy(p => p.City).ToList();
			return newPerson;
		}

		public static List<Person> FilterByFirstName(List<Person> person)
		{
			Console.WriteLine("Enter first name");
			string firstNamename = Console.ReadLine();

			List<Person> newPerson = new List<Person>();
			foreach (var l in person)
			{
				if (l.FirstName == firstNamename)
					newPerson.Add(l);
			}
			return newPerson;
		}

		public static List<Person> FilterByLastName(List<Person> person)
		{
			Console.WriteLine("Enter last name");
			string lastName = Console.ReadLine();

			List<Person> newPerson = new List<Person>();
			foreach (var l in person)
			{
				if (l.LastName == lastName)
					newPerson.Add(l);
			}
			return newPerson;
		}

		public static List<Person> FilterByAge(List<Person> person)
		{
			Console.WriteLine("Enter an age");
			int age = ReadNumber();

			List<Person> newPerson = new List<Person>();
			foreach (var l in person)
			{
				if (l.Age == age)
					newPerson.Add(l);
			}
			return newPerson;
		}

		public static List<Person> FilterByCity(List<Person> person)
		{
			Console.WriteLine("Enter a city");
			string city = Console.ReadLine();

			List<Person> newPerson = new List<Person>();
			foreach (var l in person)
			{
				if (l.City == city)
					newPerson.Add(l);
			}
			return newPerson;
		}

		public static List<Person> ReadFromFile(string filePath, List<Person> list)
		{
			using (var reader = new StreamReader(filePath))
			{
				while (!reader.EndOfStream)
				{
					Person person = new Person();
					var line = reader.ReadLine();
					string[] text = line.Split(' ');
					person.FirstName = text[0];
					person.LastName = text[1];
					person.Age = int.Parse(text[2]);
					person.City = text[3];
					list.Add(person);
				}
				return list;
			}
		}

		public static void AddPerson(Person person)
		{
			Console.WriteLine("Enter first name");
			person.FirstName = Console.ReadLine();
			Console.WriteLine("Enter last name");
			person.LastName = Console.ReadLine();
			Console.WriteLine("Enter age");
			person.Age = int.Parse(Console.ReadLine());
			Console.WriteLine("Enter city");
			person.City = Console.ReadLine();

		}

		public static void PrintList(Person person)
		{
			Console.WriteLine($"{person.FirstName} {person.LastName} {person.Age} {person.City}");
		}
		public static int ReadNumber()
		{
			Console.WriteLine("Enter an integer");
			var value = Console.ReadLine();

			if (!int.TryParse(value, out int number))
				Console.WriteLine("Invalid value, must be an integer");
			return number;
		}
	}
}
