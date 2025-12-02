
using Employee.Entities;
using Microsoft.VisualBasic.CompilerServices;

var employees = new List<Employee.Entities.Employee>
{
    new Employee.Entities.Employee("Ali", "Haidari", 21, 20000, 7),
    new Employee.Entities.Employee ("Ahmad", "Sobiri", 19, 5001, 2),
    new Employee.Entities.Employee ("Ashraf", "Hakimi", 40, 50000, 21),
    new Employee.Entities.Employee ("MuhammadSaid", "Satori", 25, 25000, 7)
};

// foreach (var employee in employees)
// {
//     Console.WriteLine(employee.FirstName + " " + employee.LastName);
// }


// var employeeSalary = employees.Select(employee => employee.Salary);
//
// foreach (var employee in employeeSalary)
// {
//     Console.WriteLine(employee);
// }


// var employeeFirstnameMoreThanSixCharacter = employees.Where(employee => employee.FirstName.Length > 6);
//
// foreach (var employee in employeeFirstnameMoreThanSixCharacter)
// {
//     Console.WriteLine(employee.FirstName + " " + employee.LastName);
// }



// var employeesOlderThanTheFirstEmployee = employees.Where(employee => employee.Age > employees[0].Age);
//
// foreach (var employee in employeesOlderThanTheFirstEmployee)
// {
//     Console.WriteLine($"{employee.FirstName} {employee.LastName}");
// }




// var employeeWhoseExperienceMoreThanHalfAge = employees.Where(employee => employee.Experience > (employee.Age / 2));
//
// foreach (var employee in employeeWhoseExperienceMoreThanHalfAge)
// {
//     Console.WriteLine($"{employee.FirstName} {employee.LastName}");
// }

//
//
// var topEmployees = employees.Where(e => e.Salary > 5000).OrderByDescending(e => e.Experience).Take(3);
//
// foreach (var emp in topEmployees)
// {
//     Console.WriteLine(emp.FirstName + " " + emp.LastName);
// }






var cities = new List<City>()
{
    new City(1, "Dushanbe"),
    new City(2, "Kulob"),
    new City(3, "Adsada"),
    new City(4, "Bokhtar"),
    new City(5, "Khujand"),
};



var people = new List<Person>()
{
    new Person("Ali", 5, 3),
    new Person("Ahmad", 17, 2),
    new Person("Ashraf", 23, 4),
    new Person("Muhammad", 17, 5),
    new Person("Muhammad", 16, 4),
    new Person("Ashraf", 18, 4),
    new Person("Muso", 16, 1),
    new Person("Iso", 17, 4),
    new Person("AliAhmad", 25, 4)
};



// ---------------------------------- Task - 1

// var peopleOlderThan25 = people.Select(p => new { PersonName = p.Name, PersonAge = p.Age }).Where(p => p.PersonAge > 20);
//
// foreach (var per in peopleOlderThan25)
// {
//     Console.WriteLine($"{per.PersonName} {per.PersonAge}");
// }



// ---------------------------------- Task - 2
// var peopleSortedByAgeThenByName = people.OrderBy(x => x.Age).ThenBy(x => x.Name);
// foreach (var person in peopleSortedByAgeThenByName)
// {
//     Console.WriteLine(person.Name + " " + person.Age);
// }






// ---------------------------------- Task - 4




//
// var allChildrenLivingWithAgeBetween2And7 = people.Where(p => p.Age >= 2 && p.Age <= 7)
//     .Join(cities,
//         p => p.CityId,
//         c => c.Id,
//         (p, c) => new
//         {
//             personName = p.Name,
//             age = p.Age,
//             cityName = c.Name
//         })
//     .Where(c => c.cityName.StartsWith('A'));
//
// foreach (var c in allChildrenLivingWithAgeBetween2And7)
// {
//     Console.WriteLine($"{c.cityName} {c.personName} {c.age}");
// }














// var peopleGroupedByCIty = people.GroupBy(x => x.CityId);
//
// foreach (var group in peopleGroupedByCIty)
// {
//     Console.WriteLine(group.Key);
//     var groupedPeople = group.OrderBy(x => x.Age);
//
//     Console.WriteLine($"The youngest person is {groupedPeople.First().Name} with age {groupedPeople.First().Age}");
//     foreach (var person in groupedPeople)
//     {
//         Console.WriteLine(person.Name +  " " + person.Age);
//     }
// }




// var peopleWithAverageAge = cities.Select(x =>
//     new
//     {
//         CityName = x.Name,
//         Residents = people.Where(p => p.CityId == x.Id)
//     }
// );
//
// foreach (var city in peopleWithAverageAge)
// {
//     Console.WriteLine(city.CityName);
//     foreach (var resident in city.Residents)
//     {
//         Console.WriteLine(resident.Name + " " + resident.Age);
//     }
// }




// ---------------------------------- Task - 3
// var peopleGroupedByFirstLetter = people.GroupBy(x => x.Name[0]);
// foreach (var g in peopleGroupedByFirstLetter)
// {
//     Console.WriteLine(g.Key);
//     foreach (var p in g)
//     {
//         Console.WriteLine(p.Name);
//     }
// }



// 7

// var cityWithMaxPeople =
//     people
//         .GroupBy(p => p.CityId)
//         .Select(g => new
//         {
//             CityId = g.Key,
//             AmountOfPeople = g.Count()
//         }).OrderByDescending(g => g.AmountOfPeople).First();
//
// var cityWithMax = cities.FirstOrDefault(c => c.Id == cityWithMaxPeople.CityId);
//
// Console.WriteLine(cityWithMax.Name);


// 6

// var groupedPeopleByNameAndCountEachGroup =
//     people
//         .GroupBy(p => p.Name[0])
//         .Select(p => new
//         {
//             Name = p.Key,
//             People = p,
//             Count = p.Count()
//         });
//
// foreach (var group in groupedPeopleByNameAndCountEachGroup)
// {
//     Console.WriteLine($"{group.Name} - {group.Count}");
// }


// 5

var countAgeOfPeopleWhoseNameStartsWithVowel =
    people.Where(p => p.Name.StartsWith('A') ||  p.Name.StartsWith('E') || p.Name.StartsWith('I') || p.Name.StartsWith('O') || p.Name.StartsWith('U') || p.Name.StartsWith('Y')).Sum(p => p.Age);

Console.WriteLine(countAgeOfPeopleWhoseNameStartsWithVowel);





