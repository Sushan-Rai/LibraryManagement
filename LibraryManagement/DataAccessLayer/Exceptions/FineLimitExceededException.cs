using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class FineLimitExceededException : Exception
    {
        public override string Message => "Fine Limit is exceeded please pay the fine to continue operations";
    }
}
