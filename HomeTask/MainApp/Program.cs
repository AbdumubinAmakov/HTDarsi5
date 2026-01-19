using Domain.Models;
using infrastructure.Services;

// StudentService student = new StudentService();
// Student student1 = new Student()
// {
//     Id = 1,
//     Firstname = "Abdumubin",
//     Lastname = "Amakov",
//     BirthDate = 20,
//     Address = "Politechnikum"
// };

// Student student2 = new Student()
// {
//     Id = 2,
//     Firstname = "Abdu",
//     Lastname = "Amak",
//     BirthDate = 21,
//     Address = "Pisfafa"
// };

// Student student3 = new Student()
// {
//     Id = 3,
//     Firstname = "Salim",
//     Lastname = "Kamon",
//     BirthDate = 2,
//     Address = "Shahr"
// };

// student.CreateStudent(student1);
// student.CreateStudent(student2);
// student.CreateStudent(student3);

// var s =student.GetStudents();
// foreach (var item in s)
// {
//     Console.WriteLine($"{item.Id} {item.Firstname} {item.Lastname} {item.BirthDate} {item.Address}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();
// Student student4=new Student()
// {
//     Id=2,
//     Firstname="Abdulloh",
//     Lastname="Amakov",
//     BirthDate=21,
//     Address="Isfara"
// };
// student.UpdateStudent(student4);
// foreach (var item in s)
// {
//     Console.WriteLine($"{item.Id} {item.Firstname} {item.Lastname} {item.BirthDate} {item.Address}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();

// student.DeleteStudent(3);
// foreach (var item in s)
// {
//     Console.WriteLine($"{item.Id} {item.Firstname} {item.Lastname} {item.BirthDate} {item.Address}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();

// TeacherService teacher=new TeacherService();
// Teacher teacher1=new Teacher()
// {
//     Id=1,
//     Firstname="Alomat",
//     Lastname="Salimov",
//     Position="Fizika",
//     ExperienceAmount=12
// };

// Teacher teacher2=new Teacher()
// {
//     Id=2,
//     Firstname="Saim",
//     Lastname="Salmov",
//     Position="Mamatika",
//     ExperienceAmount=20
// };

// Teacher teacher3=new Teacher()
// {
//     Id=3,
//     Firstname="Hakim",
//     Lastname="Fayzov",
//     Position="khimiya",
//     ExperienceAmount=15
// };
// Teacher teacher4=new Teacher()
// {
//     Id=2,
//     Firstname="Salim",
//     Lastname="Salimov",
//     Position="Matematika",
//     ExperienceAmount=20
// };
// teacher.AddTeacher(teacher1);
// teacher.AddTeacher(teacher2);
// teacher.AddTeacher(teacher3);

// var t = teacher.GetTeacher();
// foreach (var item in t)
// {
//     Console.WriteLine($"{item.Id} {item.Firstname} {item.Lastname} {item.Position} {item.ExperienceAmount}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();



// teacher.UpdateTeacher(teacher4);
// foreach (var item in t)
// {
//     Console.WriteLine($"{item.Id} {item.Firstname} {item.Lastname} {item.Position} {item.ExperienceAmount}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();

// teacher.DeleteTeacher(3);
// foreach (var item in t)
// {
//     Console.WriteLine($"{item.Id} {item.Firstname} {item.Lastname} {item.Position} {item.ExperienceAmount}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();

// CourseService course=new CourseService();
// Course course1=new Course()
// {
//     Id=1,
//     Title="C#",
//     Description="Omuzishi C#",
//     Fee=1500,
//     HasDiscount=false
// };

// Course course2=new Course()
// {
//     Id=2,

//     Title="JS",
//     Description="Java Script",
//     Fee=1500,
//     HasDiscount=true
// };
// Course course3=new Course()
// {
//     Id=3,
//     Title="C++",
//     Description="Fundament",
//     Fee=1500,
//     HasDiscount=false
// };Course course4=new Course()
// {
//     Id=3,

//     Title="C++",
//     Description="Fundament",
//     Fee=1000,
//     HasDiscount=true
// };

// course.AddCourse(course1);
// course.AddCourse(course2);
// course.AddCourse(course3);

// var c=course.GetCourse();
// foreach (var item in c)
// {
//     Console.WriteLine($"{item.Id} {item.Title} {item.Description} {item.Fee} {item.HasDiscount}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();

// course.UpdateCourse(course4);
// foreach (var item in c)
// {
//     Console.WriteLine($"{item.Id} {item.Title} {item.Description} {item.Fee} {item.HasDiscount}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();

// course.DeleteCourse(2);
// foreach (var item in c)
// {
//     Console.WriteLine($"{item.Id} {item.Title} {item.Description} {item.Fee} {item.HasDiscount}");
// }
// for(int i=0; i < 20; i++)
// {
//     Console.Write("-");
// }
// Console.WriteLine();


PostService post = new PostService();
Post post1 = new Post()
{
    Id = 1,
    Title = "C#",
    Description = "Omuzishi C#",

};

Post post2 = new Post()
{
    Id = 2,
    Title = "JS",
    Description = "Java Script",

};
Post post3 = new Post()
{
    Id = 3,
    Title = "C++",
    Description = "Fundament",

};
Post post4=new Post()

{
    Id = 3,

    Title = "C++",
    Description = "Fundament",
   
};

post.AddPost(post1);
post.AddPost(post2);
post.AddPost(post3);

var c = post.GetPost();
foreach (var item in c)
{
    Console.WriteLine($"{item.Id} {item.Title} {item.Description}");
}
for (int i = 0; i < 20; i++)
{
    Console.Write("-");
}
Console.WriteLine();

post.UpdatePost(post4);
foreach (var item in c)
{
    Console.WriteLine($"{item.Id} {item.Title} {item.Description}");
}
for (int i = 0; i < 20; i++)
{
    Console.Write("-");
}
Console.WriteLine();

post.DeletePost(2);
foreach (var item in c)
{
    Console.WriteLine($"{item.Id} {item.Title} {item.Description}");
}
for (int i = 0; i < 20; i++)
{
    Console.Write("-");
}
Console.WriteLine();