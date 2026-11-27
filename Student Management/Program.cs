using System;
using System.Collections.Generic;
using System.Linq;
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int CourseId { get; set; }
}

class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
}

class CourseManager
{
     List<Course> courses = new List<Course>();

     public void AddCourse(Course course)
     {
         courses.Add(course);
         Console.WriteLine("Course added Successfully");
     }

     public void ListCourses()
     {
         Console.WriteLine("\n--- Course List ---");
         
         foreach (var course in courses)
         {
             Console.WriteLine($" ID: {course.CourseId}-, Name: {course.CourseName}");
         }
     }
}

class StudentManager
{
    private List<Student> students = new List<Student>();

    public void AddStudent(Student student)
    {
        students.Add(student);
        Console.WriteLine("Student added successfully");
    }

    public void ListStudents()
    {
        Console.WriteLine("\n--- Student List----");
        foreach (var student in students)
        {
            Console.WriteLine($"ID: {student.Id},Name: {student.Name}, Age: {student.Age}, Course: {student.CourseId}");
        }
    }

    public void UpdateStudent(int id, string name, int age, int courseId)
    {
        var student = students.FirstOrDefault(s => s.Id == id);

        if (student != null)
        {
            student.Name = name;
            student.Age = age;
            student.CourseId = courseId;
            
            Console.WriteLine("Student Updated Successfully");
        }
        else
        {
            Console.WriteLine("Student Not Found");
        }
    }

    public void DeleteStudent(int id)
    {
        var student = students.FirstOrDefault(s => s.Id == id);

        if (student != null)
        {
            students.Remove(student);
            Console.WriteLine("Student Deleted Successfully");
        }
        else
        {
            Console.WriteLine("Student Not Found");
        }
    }

    public void FilterByAge(int age)
    {
        var result = students.Where(s => s.Age > age).ToList();
        Console.WriteLine($"\n---Students Above {age}---");

        foreach (var student in result)
        {
            Console.WriteLine($"{student.Name}-{student.Age}");
        }
    }

    public void ByCourse(int courseId)
    {
        var result = students.Where(s => s.CourseId == courseId).ToList();
        Console.WriteLine($"\n---Student in CourseId {courseId}---");

        foreach (var student in result)
        {
            Console.WriteLine($"{student.Name}-{student.CourseId}");
        }
        
    }
}

class Program
{
    static void Main()
    {
        StudentManager studentManager = new StudentManager();
        CourseManager courseManager = new CourseManager();
        
        
        courseManager.AddCourse(new Course {CourseId = 1,CourseName = "C#"});
        courseManager.AddCourse(new Course {CourseId = 2,CourseName = "React"});
        courseManager.AddCourse(new Course {CourseId = 3,CourseName = ".NET"});
        
        
        studentManager.AddStudent(new Student{Id=1,Name="Vishnu",Age = 24,CourseId = 1});
        studentManager.AddStudent(new Student{Id=2,Name="Anas",Age = 22,CourseId = 2});
        studentManager.AddStudent(new Student{Id=3,Name="Jacob",Age = 20,CourseId = 3});
        studentManager.AddStudent(new Student{Id=4,Name="Razik",Age = 22,CourseId = 1});
        
        courseManager.ListCourses();
        
        studentManager.ListStudents();
        
        Console.WriteLine("\n---Update Student---");
        studentManager.UpdateStudent(2,"Arun Kumar",23,3);
        
        studentManager.ListStudents();
        
        Console.WriteLine("\n--- Delete Student---");
        studentManager.DeleteStudent(4);
        
        studentManager.ListStudents();
        
        studentManager.FilterByAge(22);
        studentManager.ByCourse(1);
    }
}