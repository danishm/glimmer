using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glimmer.Models
{
    public class LLULoginResponse
    {
        public long Status { get; set; }
        public LLULoginResponseData Data { get; set; }
        public LLULoginError? Error { get; set; }
    }

    public class LLULoginResponseData
    {
        public LLUUserInfo User { get; set; }
        public LLLULoginResponseAuthTicket AuthTicket { get; set; }
    }

    public class LLULoginError
    {
        public string Message { get; set; }
    }

    public class LLUUserInfo
    {
        public string ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
