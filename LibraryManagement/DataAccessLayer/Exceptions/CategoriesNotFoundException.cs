using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class CategoriesNotFoundException : Exception
    {
        public override string Message => "No categories found, Please add categories";
    }
}
