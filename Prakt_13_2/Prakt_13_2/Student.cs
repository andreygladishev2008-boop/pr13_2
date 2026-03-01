using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract13_2
{
    class Student
    {
        private string name;
        private string surname;
        private string recordBookNumber;
        private string _group;
        private int _course;
        public Student(string name, string surname, string recordBookNumber, string group, int course)
        {
            this.name = name;
            this.surname = surname;
            this.recordBookNumber = recordBookNumber;
            this._group = group;
            this._course = course;
        }
        public string Group
        {
            get { return _group; }
            set { _group = value; }
        }
        public int Course
        {
            get { return _course; }
            set { _course = value; }
        }
        public string getName()
        {
            return this.name;
        }
        public string getSurname()
        {
            return this.surname;
        }
        public string getRecordBookNumber()
        {
            return this.recordBookNumber;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setSurname(string surname)
        {
            this.surname = surname;
        }
        public void setRecordBookNumber(string recordBookNumber)
        {
            this.recordBookNumber = recordBookNumber;
        }
    }
}

