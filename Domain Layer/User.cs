using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public abstract class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }  

        // Abstract method → each role displays info differently
        public abstract void DisplayInfo();
    }
}