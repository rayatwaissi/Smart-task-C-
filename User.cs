using System;
using System.Text.RegularExpressions;
class User
{
    public string Name ;
    public string password;
  private  readonly Regex pattern = new Regex(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"// pattern for the password
    );
    public string Password {
      get{
return password;
      
    }
    
    
    
    set
    {
      if (pattern.IsMatch(value))
      {password=value;
      }
      
    }
  }//encapsulation for the password




  }