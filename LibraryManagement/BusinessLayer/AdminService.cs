using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class AdminService
    {
        private readonly AdminRepository _adminRepository;
        public AdminService(AdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public bool ValidateAdmin()
        {
            Console.WriteLine("Please Enter the Username");
            string Username = ReadInput();
            Console.WriteLine("Please Enter the Password");
            string password = ReadInput();
            return _adminRepository.Get(Username, password);
        }

        private string ReadInput()
        {

            string input;
            while (true)
            {
                input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    break;
                }
            }
            return input;
        }
    }
}
