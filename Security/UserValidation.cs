using Employee_Management_API.Models;
using System.Diagnostics.Eventing.Reader;

namespace Employee_Management_API.Security
{
    public class UserValidation
    {
        public User? ValidateUser(string username, string password)
        {

            if (username == "testautomation" && password == "testautomationPassword")
            {
                return new User
                {
                    Username = "testautomation",
                    Role = "Admin"
                };
            }
            else if (username == "mportal" && password == "mportalPassword")
            {
                return new User
                {
                    Username = "mportal",
                    Role = "User"
                };
            }
            else if (username == "irsvcdev" && password == "irsvcdevPassword")
            {
                return new User
                {
                    Username = "irsvcdev",
                    Role = "Manager"
                };
            }
            else
            {
                return null;
            }
        }
    }
    

}
