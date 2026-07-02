using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using CommonDB;

namespace ProjectDL
{
   public class RecipientDL
    {
        private static RecipientDL _self = new RecipientDL();
        private RecipientDL()
        {
        }
        public static RecipientDL Ins
        {
            get { return _self; }
        }
        public DataSet SelectRecipientsbyCustId(decimal CustomerId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerId", SqlDbType.Decimal, 20, ParameterDirection.Input, CustomerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectRecipients");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
     
        
    }
}
