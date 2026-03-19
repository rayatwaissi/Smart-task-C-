class BusinessTask : TaskItem, ITask
{

 public string Company ;
public DateTime DeadLine ;


   public BusinessTask(string title, string description ,string company,DateTime deadLine) 
        : base(title, description)//run the constructor of the parent 
    {
Company=company;
DeadLine=deadLine;
    }
 public void displaytask()
    {
        Console.Write($"ID : {taskId}| Title : {Title} |Description : {Description} Status : {status}|");

         Console.Write($"company : {Company}|deadline : {DeadLine}\n");

    }
   
}
