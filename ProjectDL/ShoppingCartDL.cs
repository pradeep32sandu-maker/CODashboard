using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using CommonDB;

namespace ProjectDL
{
    public class ShoppingCartDL
    {
        private static ShoppingCartDL _self = new ShoppingCartDL();
        private ShoppingCartDL()
        {
        }
        public static ShoppingCartDL Ins
        {
            get { return _self; }
        }
      
       
        public DataSet selectCutomershopping(decimal customerid, string sessionId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerId", SqlDbType.Decimal, 30, ParameterDirection.Input, customerid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@sessionId", SqlDbType.VarChar, 50, ParameterDirection.Input, sessionId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SELECTCustomerShoppingCart");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    
    }
}
