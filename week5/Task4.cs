using System;

public class Teacher
{

    public required string Name { get; set; }

  
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

  
    public void SalaryInfo()
    {
        Console.WriteLine("Teacher salary is provided monthly.");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Nepali Teacher teaches in Nepali.");
    }
}


public class EnglishTeacher : Teacher
{
   
}

class Task4
{
    static void Main(string[] args)
    {
       
        NepaliTeacher nepaliTeacher = new NepaliTeacher
        {
            Name = "Mr. Sharma"
        };

        Console.WriteLine("Teacher: " + nepaliTeacher.Name);
        nepaliTeacher.Teaching();     
        nepaliTeacher.SalaryInfo();   
        Console.WriteLine();

        
        EnglishTeacher englishTeacher = new EnglishTeacher
        {
            Name = "Mrs. Brown"
        };

        Console.WriteLine("Teacher: " + englishTeacher.Name);
        englishTeacher.Teaching();    
        englishTeacher.SalaryInfo();  
        Console.ReadLine();
    }
}
