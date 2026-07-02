using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
   public class ProductsDL
    {
      
     
        public DataSet GetOcassions()
        {
            try
            {
                SqlCommand SqlCmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetOccasions");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      

        
    }
}
