using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.DataAccess.IServices
{
    public interface ILoginService: IBaseService
    {
        public string Msg { get; set; }
        Task<bool> Login(string un, string pwd);

        Task<string> GetToken(string un, string pwd);

    }
}
