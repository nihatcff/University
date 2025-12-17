using Microsoft.EntityFrameworkCore;
using StudentORM.Context;
using StudentORM.Models;

namespace StudentORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();

            Console.WriteLine("Universitete Xosh Gelmisiniz :)\n");
        start:
            Console.WriteLine("1. Group yarat");
            Console.WriteLine("2. Grouplari goster");
            Console.WriteLine("3. Group sil");
            Console.WriteLine("4. Student yarat");
            Console.WriteLine("5. Studentleri goster");
            Console.WriteLine("6. Student sil");
            Console.Write("Choice: ");

            string? choice = Console.ReadLine();
            Console.Clear();

            switch (choice)
            {
                case "1":
                newGroup:
                    Console.Write("Yeni qrupun adini daxil edin: ");
                    string groupName = Console.ReadLine();
                    if (groupName == null || groupName.Length > 10)
                    {
                        Console.WriteLine("Duzgun daxil edin!");
                        goto newGroup;
                    }

                    Group group1 = new()
                    {
                        Name = groupName
                    };

                    context.Groups.Add(group1);
                    var groupResult = context.SaveChanges();
                    if (groupResult > 0)
                    {
                        Console.WriteLine("Yeni qrup ugurla elave olundu!\n");
                    }

                    break;
                case "2":
                    GetGroups(context);
                    break;

                case "3":
                    GetGroups(context);
                groupDelete:
                    Console.Write("Silmek istediyiniz qrupun ID'si ni yazin: ");
                    string groupIdInput = Console.ReadLine();
                    bool isParsedGroupId = int.TryParse(groupIdInput, out int deleteGroupId);

                    if (!isParsedGroupId)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin");
                        goto groupDelete;
                    }
                    Group? deletedGroup = context.Groups.FirstOrDefault(y => y.Id == deleteGroupId);
                    if (deletedGroup is null)
                    {
                        Console.WriteLine("Silmek istediyiniz group movcud deil!");
                        break;
                    }

                    context.Groups.Remove(deletedGroup);
                    context.SaveChanges();
                    Console.WriteLine("Group ugurla silindi!\n");
                    break;

                case "4":
                nameInput:
                    Console.Write("Zehmet olmasa studentin adini daxil edin: ");
                    string name = Console.ReadLine();

                    if (name == null) { Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin!"); goto nameInput; }
                surnameInput:
                    Console.Write("Zehmet olmasa studentin soyadini daxil edin: ");
                    string surname = Console.ReadLine();

                    if (surname == null) { Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin!"); goto surnameInput; }

                ageInput:
                    Console.Write("Yashini daxil edin: ");
                    string ageParse = Console.ReadLine();
                    var ageParsed = int.TryParse(ageParse, out int age);

                    if (!ageParsed || age < 18)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin!(18+)");
                        goto ageInput;
                    }

                gradeInput:
                    Console.Write("Qiymetini daxil edin: ");
                    string gradeParse = Console.ReadLine();
                    var gradeParsed = decimal.TryParse(gradeParse, out decimal grade);

                    if (!gradeParsed || grade < 0 || grade > 100)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin!");
                        goto gradeInput;
                    }
                    GetGroups(context);
                groupInput:
                    Console.Write("Qrupunu sechin: ");
                    string groupId = Console.ReadLine();
                    var groupIdParsed = int.TryParse(groupId, out int group);

                    if (!groupIdParsed)
                    {
                        Console.WriteLine("Duzgun ID sechin.");
                        goto groupInput;
                    }
                    bool isExistGroup = context.Groups.Any(x => x.Id == group);
                    if (!isExistGroup)
                    {
                        Console.WriteLine("Bu id'e sahib qrup yoxdur!");
                        goto groupInput;
                    }

                    Student student = new()
                    {
                        Name = name,
                        Surname = surname,
                        Age = age,
                        Grade = grade,
                        GroupId = group
                    };

                    context.Students.Add(student);
                    var studentResult = context.SaveChanges();
                    if (studentResult > 0)
                    {
                        Console.WriteLine("Student ugurla elave olundu!\n");
                    }

                    break;
                case "5":
                    GetAllStudents(context);
                    break;

                case "6":

                    GetAllStudents(context);
                idInput:
                    Console.Write("Silmek istediyiniz studentin ID'si ni yazin: ");
                    string idInput = Console.ReadLine();
                    bool isParsedId = int.TryParse(idInput, out int id);

                    if (!isParsedId)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin");
                        goto idInput;
                    }

                    Student? deletedStudent = context.Students.FirstOrDefault(x => x.Id == id);

                    if (deletedStudent is null)
                    {
                        Console.WriteLine("Silmek istediyiniz student movcud deil!");
                        break;
                    }

                    context.Students.Remove(deletedStudent);
                    context.SaveChanges();
                    Console.WriteLine("Student ugurla silindi!\n");

                    break;
                default:
                    Console.WriteLine("Bele bir emr movcud deil!\n");
                    break;
            }
            goto start;

        }

        private static void GetAllStudents(AppDbContext context)
        {
            var students = context.Students.Include(x => x.Group).ToList();
            students.ForEach(student => Console.WriteLine(student));
            Console.WriteLine("");
        }

        private static void GetGroups(AppDbContext context)
        {
            var groups = context.Groups.ToList();
            groups.ForEach(group => Console.WriteLine(group));
            Console.WriteLine("");
        }
    }
}
