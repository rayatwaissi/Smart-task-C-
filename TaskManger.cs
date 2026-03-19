

public class TaskManger 
{
              List<TaskItem> tasks =new List<TaskItem>();



    public void addNewTask ()
    {
DateTime DeadLine;
string taskCompany;
 string CourseLocation;
   string taskTCourse;


        Console.WriteLine("Select the type of the task \n1-Business taks \n2-Personal task");
if (int.TryParse(Console.ReadLine(), out int taskType))
{
}
else
{
    Console.WriteLine("Invalid input");
    return ;
}//insted of convert becouse it  won't throw an Exception 


switch(taskType)
        {
           case 1:
           
        Console.WriteLine("please write the title of the task");
       string TitleBusiness=Console.ReadLine();
    
               Console.WriteLine("please write the description of the task");

   string desBusiness=Console.ReadLine();
        Console.WriteLine("write the company");
              taskCompany=Console.ReadLine();
        Console.WriteLine("the Deadline");
 DeadLine = DateTime.Parse(Console.ReadLine());
               BusinessTask newbusiness =new BusinessTask(TitleBusiness ,desBusiness,taskCompany,DeadLine);
               tasks.Add(newbusiness); 
                

        break;
           case 2:
           
        Console.WriteLine("please write the title of the task");
       string taskTitle=Console.ReadLine();
    
               Console.WriteLine("please write the description of the task");

   string taskdes=Console.ReadLine();
        Console.WriteLine("write the name course");
                taskTCourse=Console.ReadLine();
        Console.WriteLine("where you will take the course");
                        CourseLocation=Console.ReadLine();

                 PersonalTask newPersonal =new PersonalTask(taskTitle ,taskdes,taskTCourse,CourseLocation);
               tasks.Add(newPersonal); 

        break;
        default:
                Console.WriteLine("invalid");
                return;
                 break;

        }
Console.WriteLine("New task is added successfully");
    }
    public string  ViewTask()
    {
        foreach (ITask Task in tasks)//ITask is the interface to show the task 
        {
Task.displaytask();
        }
 

       if (tasks.Count==0)
       return "No task";
       return ""; 
    }


   
     public void completedTask ()
    {     string noTask= ViewTask();
      if (noTask=="No task")
        {
            Console.WriteLine(noTask);
            return ;
        }
    Console.WriteLine("Please select the id of the task that you want to change the status of it");
    if (int.TryParse(Console.ReadLine(), out int idCompletedTask))
        {
            
        }
        else
        {
            Console.WriteLine("Invalid input");
            return;
        }
    TaskItem changeStatus = tasks.FirstOrDefault(t=>t.taskId==idCompletedTask);
    if (changeStatus!=null)
        {
                        changeStatus.status=TaskItem.Status.Completed;
Console.WriteLine($"{changeStatus.Title} is completed");
                        
        }

        else 
        Console.WriteLine("ID not found"); 
    

        
    }

      public void deleteTask ()
    {
       string result = ViewTask();

if(result == "No task")
{
    Console.WriteLine(result);
    return;
}

        Console.WriteLine("please enter the ID task ");
if (int.TryParse(Console.ReadLine(), out int idRemove))
{
}
else
{
    Console.WriteLine("Invalid input");
    return ;
}


     TaskItem deleteTask = tasks.FirstOrDefault(t=>t.taskId==idRemove);//LINQ (بتلف على كل التاسكات الموجودة بالليست واول تاسك بحقق الشرط بترجعه )
     //t= التاسكات الي بتلف علييها 
     
     if (deleteTask!=null)
        {
            tasks.Remove(deleteTask);
            Console.WriteLine("Task removed");
        }
         else 
         Console.WriteLine(" ID not found");


    }
     public void exit ()
    {
                Console.WriteLine("exit");

    }
    
}