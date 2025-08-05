using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    internal class Student
    {
        public string _College = "Faculty of Science";
        private int _id;
        private string _name;
        private string _gender;
        private string _email;
        private string _phone;
        private double _CGPA;

        public Student() { }

        public int Id { get { return _id; } set { _id = value; } }

        public string Name { get { return _name; } set { _name = value; } }

        public string Gender { get { return _gender; } set { _gender = value; } }


        public string Email { get { return _email; } set { _email = value; } }

        public string Phone { get { return _phone; } set { _phone = value; } }

        public string Address { get; set; }

        public Double CGPA { get { return _CGPA; } set { _CGPA = value; } }

        public void getInfo()
        {
            Console.WriteLine($"My Name is {_name}\n College name is {_College}\n Id is {_id} \n CGPA is {_CGPA} \n Gender is {_gender} \n Email is {_email} \n Phone is {_phone} \n Address is {Address}");
        }
    }
}