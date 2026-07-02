using CommonDB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDL
{
   public class EmailRemainderDL
    {
        private static readonly EmailRemainderDL Self = new EmailRemainderDL();

        private EmailRemainderDL()
        {
        }

        public static EmailRemainderDL Ins
        {
            get { return Self; }
        }
        public DataSet AddNewEmailRemainders( string Subject, string Body, DateTime CreatedDate,
                                          string CreatedBy)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
               // Common.Ins.AddParamToSQLCmd(SqlCmd, "@TestEmails", SqlDbType.VarChar, -1, ParameterDirection.Input, TestEmails);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Subject", SqlDbType.VarChar, 500, ParameterDirection.Input,
                                            Subject);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Body", SqlDbType.VarChar, -1, ParameterDirection.Input, Body);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedDate", SqlDbType.DateTime, 50, ParameterDirection.Input,
                                            CreatedDate);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AddNewEmailRemainder");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindEmailRemainders()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectEmailRemainders");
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
