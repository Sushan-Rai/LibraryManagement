using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using DataAccessLayer.Exceptions;
using Models;

namespace BusinessLayer
{
    public class MemberService
    {
        protected readonly MemberRepository _memberRepository;
        protected readonly FineRepository _fineRepository;
        public MemberService(MemberRepository memberRepository, FineRepository fineRepository)
        {
            _memberRepository = memberRepository;
            _fineRepository = fineRepository;
        }

        public Members ValidateMemberCredentials()
        {
            Console.WriteLine("Please Enter your name");
            string name = ReadInput();
            Console.WriteLine("Please Enter your password");
            string password = ReadInput();
            Members? member = _memberRepository.ValidateMember(name, password);
            //&& _fineRepository.GetMemberFine(member.Id) < 500
            if (member != null)
            {
                return member;
            }
            else
            {
                throw new InvalidMemberException();
            }
        }

        public void CreateMember()
        {
            Members? member = new Members();
            member = TakeMemberDetails(member);
            if (member == null)
            {
                Console.WriteLine("Member Creation failed please try again");
            }
        }

        public void GetAllMembers()
        {
            List<Members> members = _memberRepository.GetValues();
            if(members == null || members.Count == 0)
            {
                Console.WriteLine("No records found");
                return;
            }
            Console.WriteLine($"{members.Count} members records found");
            foreach(var member in members){
                Console.WriteLine("----------------");
                Console.WriteLine($"{member}");
                Console.WriteLine("----------------");
            }
        }

        public void GetMemberByPhoneOrEmail(int choice)
        {
            if(choice == 1)
            {
                Console.WriteLine("Please enter the Phone number");
                string phone = ReadInput();
                Members? member = _memberRepository.GetMemberByPhone(phone);
                if (member != null)
                {
                    Console.WriteLine(member);
                }
                else
                {
                    Console.WriteLine("No record found for this number");
                }
            }
            else
            {
                Console.WriteLine("Please enter the Email Id");
                string email = ReadInput();
                Members? member = _memberRepository.GetMemberByEmail(email);
                if (member != null)
                {
                    Console.WriteLine(member);
                }
                else
                {
                    Console.WriteLine("No record found for this email");
                }
            }
        }

        private Members? TakeMemberDetails(Members member)
        {
            try
            {
                Console.WriteLine("Please enter the Username");
                member.Name = ReadInput();
                Console.WriteLine("Please enter the Phone no");
                member.Phone = ReadInput();
                if(member.Phone.Length != 10)
                {
                    throw new InvalidPhoneNumberException();
                }
                Console.WriteLine("Please enter the Email");
                member.Email = ReadInput();
                if (!member.Email.Contains('@'))
                {
                    throw new InvalidEmailException();
                }
                Console.WriteLine("Please enter the password");
                member.Password = ReadInput();
                Console.WriteLine("Please enter 1 for Basic Memberhip " +
                    "\n(Max Borrowings: 2, Due Date after 7 days of borrowing)");
                Console.WriteLine("Please enter 2 for Student Membership " +
                    "\n(Max Borrowings: 3, Due date after 10 days of borrowing");
                Console.WriteLine("Please enter 3 for Premium Membership " +
                    "\n(Max Borrowings: 5, Due date after 15 days of borrowing");
                int choice = ReadChoice();
                member.MembershipTypeId = choice;
                member.IsActive = true;
                member = _memberRepository.Create(member);
                Console.WriteLine($"Member created successfully with Member id {member.Id}");
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
            return member;
        }

        public void UpdateMembershipStatus(int key)
        {
            Members? member = _memberRepository.Get(key);
            if (member == null)
            {
                Console.WriteLine($"Member with Id {key} not found");
                return;
            }
            Console.WriteLine($"Current Status: {(member.IsActive ? "Active" : "Inactive")}");
            Console.WriteLine("Enter 1 to set Active, 2 to set Inactive:");
            int choice = ReadChoice();
            member.IsActive = (choice == 1);
            member = _memberRepository.Update(key,member);
            Console.WriteLine($"Member {member.Id} status updated to {(member.IsActive ? "Active" : "Inactive")}");
        }

        public void DeleteMember(int key)
        {
            Members? member = _memberRepository.Delete(key);
            if (member == null)
            {
                Console.WriteLine("Record not found");
                return;
            }
            Console.WriteLine($"Member with {member.Id} Id deleted");
        }

        int ReadChoice()
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input) || input <= 0 || input >= 4)
            {
                Console.WriteLine("Please enter a number between 1 and 3");
            }
            return input;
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
