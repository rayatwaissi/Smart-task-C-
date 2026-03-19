public class TaskItem
{
    private static int  count =1;//static means it is shared between all TaskItem objects 
  public  int taskId;
 public string Title;

    public string Description;


    public enum Status  {
       
        Completed,
        InProgress
        
    }
    public Status status {get;set;}=Status.InProgress; // properity
/* Using a property insted of constructor becouse 
 every task will automatically have this status 
 when a new object is created .*/
    
        public  TaskItem( string title ,string description )//constructor 
    {
        taskId=count++;
 Title = string.IsNullOrEmpty(title) ? "no title" : title; //defualt value for  task title 
Description = string.IsNullOrEmpty(description) ? "no description" : description;//defualt value for  task description 
 

      
    }
    // Static function: does not depend on object data and is shared by all objects of the class.
    // Structs in C# - Key Properties:
// 1. Value Type: Stored in stack, each copy is independent.
// 2. Can contain fields, properties, methods, indexers, operators, and events.
// 3. Cannot inherit from another struct or class (no inheritance).
// 4. Can implement interfaces.
// 5. Has an implicit default constructor (all fields initialized to default values).
// 6. Typically used for small, lightweight objects.
// 7. Passing struct to a method copies the value (unlike classes which pass reference).

}