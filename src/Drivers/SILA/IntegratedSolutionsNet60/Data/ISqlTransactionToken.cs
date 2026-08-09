using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    public interface ISqlTransactionToken : IDisposable
    {
 
        SqlConnection Connection { get; }

        SqlTransaction Transaction { get; }


        bool IsConnectionOwner { get; set; }


        SqlCommand MakeStoredProcedure(string procedureName);


        void CommitTransaction();
    }
}
