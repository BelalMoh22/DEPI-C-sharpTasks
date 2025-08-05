using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5FormApp
{
    public class Person
    {
        private string username;
        private string birthday;
        private string gender;
        private string status;
        private string hobbies;
        private string english;
        private string arabic;

        public Person(){}
        public string Username { get => username; set => username = value; }
        public string Birthday { get => birthday; set => birthday = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Status { get => status; set => status = value; }
        public string Hobbies { get => hobbies; set => hobbies = value; }
        public string English { get => english; set => english = value; }
        public string Arabic { get => arabic; set => arabic = value; }
    }
}
