using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class ReferralCandyDL
    {
        private static readonly ReferralCandyDL Self = new ReferralCandyDL();

        private ReferralCandyDL()
        {
        }

        public static ReferralCandyDL Ins
        {
            get { return Self; }
        }
        public void SaveRefferalCandy(string CustomerEmail, string ReferredCustomerEmail, int Amount, string OrderId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerEmail", SqlDbType.VarChar, 100, ParameterDirection.Input, CustomerEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ReferredCustomerEmail", SqlDbType.VarChar, 100, ParameterDirection.Input, ReferredCustomerEmail);
                //Common.Ins.AddParamToSQLCmd(sqlcmd, "@Discount", SqlDbType.Int, 200, ParameterDirection.Input, Discount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Amount", SqlDbType.Int, 10, ParameterDirection.Input, Amount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ReferralCandy");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetRefferalCandy(string CustomerEmail, string ReferredCustomerEmail, string OrderId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerEmail", SqlDbType.VarChar, 100, ParameterDirection.Input, CustomerEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ReferredCustomerEmail", SqlDbType.VarChar, 100, ParameterDirection.Input, ReferredCustomerEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CheckReferralCandy");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
