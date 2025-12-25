using System;
using System.Collections.Generic;
using System.Text;

namespace PROYECTO_INTEGRADOR.JUE
{
    public class User
    {
        private string name;
        private string lastname;
        private string username;
        private string password;

        public string Name { get => name; set => name = value; }
        public string Lastname { get => lastname; set => lastname = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }

        public void Register(String n, string ln, string us, string p)
        {
            Name = n;
            Lastname = ln;
            Username = us;
            Password = p;

        }

        public bool login(string us, string p)
        {
            if (Username == us && Password == p) return true;
            else return false;
        }
    }
}

