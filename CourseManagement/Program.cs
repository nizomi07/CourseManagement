using ConsoleApp1.Entity;

var students = new List<Student>
{
    new() { Id = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
    new() { Id = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
    new() { Id = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


var courses = new List<Course>
{
    new() { Id = 101, Title = "Mathematics", Credits = 4 },
    new() { Id = 102, Title = "Computer Science", Credits = 3 },
    new() { Id = 103, Title = "Physics", Credits = 4 }
};


var enrollments = new List<Enrollment>
{
    new() { Id = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
    new() { Id = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
    new() { Id = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
    new() { Id = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
    new() { Id = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
    new() { Id = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};



// Task - 1

// var mathStudents =
//     from e in enrollments
//     join c in courses on e.CourseId equals c.Id
//     join s in students on e.StudentId equals s.Id
//     where c.Title == "Mathematics"
//     select s;
//
// foreach (var student in mathStudents)
// {
//     Console.WriteLine(student.Name);
// }




// Task - 2

// var charliesCourse =
//     from s in students
//     join e in enrollments on s.Id equals e.StudentId
//     join c in courses on e.CourseId equals c.Id
//     where s.Name == "Charlie"
//     select c;
//
// foreach (var course in charliesCourse)
// {
//     Console.WriteLine(course.Title + " " + course.Credits);
// }




// Task - 3


// Task - 4

// var result = enrollments
//     .Join(students, e => e.StudentId, s => s.Id, (e, s) => new { e, s })
//     .Join(courses, es => es.e.CourseId, c => c.Id, (es, c) =>
//     {
//         int age = DateTime.Now.Year - es.s.DateOfBirth.Year;
//
//         string ageRange =
//             age >= 18 && age <= 20 ? "18-20" :
//             age >= 21 && age <= 23 ? "21-23" :
//             "24+";
//
//         return new { Age = age, Course = c.Title, AgeRange = ageRange };
//     })
//     .GroupBy(x => new { x.AgeRange, x.Course })
//     .Select(g => new
//     {
//         g.Key.AgeRange,
//         g.Key.Course,
//         AverageAge = g.Average(x => x.Age),
//         StudentCount = g.Count()
//     })
//     .ToList();
//
// foreach (var item in result)
// {
//     Console.WriteLine(item.AgeRange + " " + item.Course + "  " + item.AverageAge + " " +  item.StudentCount);
// }




// Task - 5

// var filterAll =
//     from s in students
//     join e in enrollments on s.Id equals e.StudentId
//     join c in courses on e.CourseId equals c.Id
//     where c.Credits > 3 && e.EnrollmentDate > new DateTime(2023, 1, 15)
//     select new {s.Name, s.DateOfBirth, c.Title, c.Credits, e.EnrollmentDate};
//
// foreach (var item in filterAll)
// {
//     Console.WriteLine(item.Name + " " + item.DateOfBirth + " " + item.Title + " " + item.Credits + " " + item.EnrollmentDate);
// }




// Task - 6

// var notBobsCourses =
//     from s in students
//     join e in enrollments on s.Id !equals e.StudentId
//     join c in courses on e.CourseId equals c.Id
//     where s.Name == "Charlie"
//     select c;
//
// foreach (var course in notBobsCourses)
// {
//     Console.WriteLine(course.Title + " " + course.Credits);
// }


// Task - 7

// var result = enrollments
//     .Join(courses, e => e.CourseId, c => c.Id, (e, c) => new { e, c })
//     .GroupBy(x => x.c.Title)
//     .Select(g => new
//     {
//         Course = g.Key,
//         StudentCount = g.Count()
//     })
//     .ToList();


// foreach (var item in result)
// {
//     Console.WriteLine($"Course: {item.Course}, Students: {item.StudentCount}");
// }


// Task - 8

// var bobId = students.First(s => s.Name == "Bob").Id;
//
// var coursesBobEnrolled = enrollments
//     .Where(e => e.StudentId == bobId)
//     .Select(e => e.CourseId)
//     .ToList();
//
// var result = courses
//     .Where(c => !coursesBobEnrolled.Contains(c.Id))
//     .ToList();
//
// foreach (var course in result)
// {
//     Console.WriteLine(course.Title);
// }

