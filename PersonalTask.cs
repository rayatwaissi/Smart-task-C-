class PersonalTask: TaskItem ,ITask
{
  public string CourseName ;
public string Location  ;


      public PersonalTask(string title, string description ,string courseName,string location ) 
        : base(title, description)
    {
        CourseName=courseName;
        Location=location;
    }

 public void displaytask()
    {
        Console.Write($"ID : {taskId}| Title : {Title} |Description : {Description} Status : {status}|");
    Console.Write($"location : {Location}|course name : {CourseName}\n");


    }



}