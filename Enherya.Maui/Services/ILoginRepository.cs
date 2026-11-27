using BeautyCoreBase;
using Enherya.Maui.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.Services
{
    interface ILoginRepository
    {
        Task<UserLoginInfo> Login(string AppLoc, string username, string password);
    }
}
