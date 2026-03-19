using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TaskApp
{

    class Program
    {
     static void Main()
        {
        List<User> users = new List<User>();

  Regex pattern = new Regex(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"
        );
           Console.WriteLine("Wellcom to Smart Task Mangement System ");
           Console.WriteLine("Select 1 if you have account and 2 if you want to sign up");
           while(true)
{
           Console.WriteLine("1-Sign in \n2-Sign up");
if (int.TryParse(Console.ReadLine(), out int sign))//convert sign to int and check if it is int 
{if (sign>2||sign<1)
   { Console.WriteLine("Invalid input");
   
   continue;
   }
}
else
{   {Console.WriteLine("Invalid input");


continue;}

   
}


            Console.WriteLine("Please input your username ");
             string NewUserName= Console.ReadLine();
                                                 
             Console.WriteLine("Please input your Password ");
             string NewPassword = Console.ReadLine();


bool found = false;//this is means that the user is not in the list 


            if (sign ==2 )//sign up
            {

               if (!pattern.IsMatch(NewPassword))
                {
                Console.WriteLine("Password must be at least 8 characters, " +
                    "include uppercase, l1owercase, a digit, and a special character (@$!%*?&).");
                    continue;
                }

users.Add(new User {Name=NewUserName , Password =NewPassword});//add new user to the list 


 Console.WriteLine($"Hello {NewUserName} Wellcom to your Smart Task Mangement System \nPlease Select sign in ");







            }
            else//sign in
            {




                foreach (User user in users)// i use foreach instead of for becouse i want to read the list not to edit the element of it 
                {
if (user.Name == NewUserName && user.Password == NewPassword)                    {
                        Console.WriteLine($"Hello {NewUserName} Wellcom to your Smart Task Mangement System  ");
                            found = true;
        break;

                    }

                 
                }
               
                if  (!found){
                    Console.WriteLine("Username or password incorrect");
                    continue;


}
break;
             
}

 }
            
TaskManger obj =new TaskManger();
while (true)
            { 
                
                Console.WriteLine("Please, select an option: \n1. Add New Task\n2. View All Tasks\n3.change the status of selected task \n4. Delete a Task\n5. Exit");

                
if (int.TryParse(Console.ReadLine(), out int input))
{if (input>5||input<1)
                    {
                        
    Console.WriteLine("Invalid input");
    continue ;
                    }
}
else
{
    Console.WriteLine("Invalid input");
    continue ;
}                

                
if (input==1)
                {
obj.addNewTask();
                }
                if(input==2)
                {
                 Console.WriteLine (obj.ViewTask());
                   
                }
                if(input==3)
                {obj.completedTask();
                   
                    
                }
                if(input==4)
                {
                    obj.deleteTask();
                  
                }
                  if(input==5)
                {obj.exit();
                    break;
                    
                }
            }
           

        }
    }
}