using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaSlefAccount.Services
{
    public class Settings
    {
        private static readonly Settings _instance = new Settings();
        private Settings() { }

        public static Settings Instance => _instance;

        public string DbPath { get; set; }
        public bool HasPathAuthority { get; set; } = true;
    }
}
