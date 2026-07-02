using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using CommonDB;
using System.Data.SqlClient;

namespace ProjectDL
{
    public class CustomerDL
    {
        private static CustomerDL _self = new CustomerDL();

        private CustomerDL()
        {
        }
        public static CustomerDL Ins
        {
            get { return _self; }
        }
        public DataSet SelectCustomerLogin(string Customeremail)
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@Customeremail", SqlDbType.VarChar, 50, ParameterDirection.Input, Customeremail);
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "sp_searchcustomerbyemail");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet SearchCustomerorderhistory(string Customeremail)
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@Customeremail", SqlDbType.VarChar, 50, ParameterDirection.Input, Customeremail);
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "sp_searchcustomerorderhistory");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      
        public DataSet SelectMaxCustomerid()
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "selectmaxcustomerid");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

     
        public DataSet GetCorporateCustomer(decimal CustomerId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@customerId", SqlDbType.Decimal, 50, ParameterDirection.Input, CustomerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetCorporateCustomer");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UpdateCorporateAccountStatus(decimal Customerid, int Status)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Customerid", SqlDbType.Decimal, 10, ParameterDirection.Input, Customerid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCorporateAccountStatus");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public void UpdateCorporateAccount(decimal Customerid, Decimal balance, string userName)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Customerid", SqlDbType.Decimal, 10, ParameterDirection.Input, Customerid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Balance", SqlDbType.Decimal, 50, ParameterDirection.Input, balance);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@userName", SqlDbType.VarChar, 50, ParameterDirection.Input, userName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCorporateAccount");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }



        public DataSet GetCoWalletCustomer(decimal CustomerId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@customerId", SqlDbType.Decimal, 50, ParameterDirection.Input, CustomerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetCoWalletCustomer");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateCoWalletCustomer(decimal Customerid, Decimal balance, string userName)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Customerid", SqlDbType.Decimal, 10, ParameterDirection.Input, Customerid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Balance", SqlDbType.Decimal, 50, ParameterDirection.Input, balance);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@userName", SqlDbType.VarChar, 50, ParameterDirection.Input, userName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCoWalletAccount");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }



        public void AddCoWalletCustomer(string customeremail, Decimal amount)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@customeremail", SqlDbType.VarChar, 100, ParameterDirection.Input, customeremail);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Amount", SqlDbType.Decimal, 100, ParameterDirection.Input, amount);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AddtoCoWallet");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }


        public void CoWalletTracking(int customerid, string customeremail, string orderid, decimal Amount, string UpdatedBy, string typeofdeposite, string UpdatedDate)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Customerid", SqlDbType.Int, 50, ParameterDirection.Input, customerid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@customeremail", SqlDbType.VarChar, 100, ParameterDirection.Input, customeremail);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OrderID", SqlDbType.VarChar, 100, ParameterDirection.Input, orderid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Amount", SqlDbType.Decimal, 100, ParameterDirection.Input, Amount);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UpdatedBy", SqlDbType.VarChar, 100, ParameterDirection.Input, UpdatedBy);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@typeofdeposite", SqlDbType.VarChar, 100, ParameterDirection.Input, typeofdeposite);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UpdatedDate", SqlDbType.VarChar, 100, ParameterDirection.Input, UpdatedDate);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AddtoCoWalletTracking");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

     

        public void CoRefundWalletTracking(int customerid, string customeremail, string orderid, decimal Amount, string UpdatedBy, string typeofdeposite, string Reason)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Customerid", SqlDbType.Int, 50, ParameterDirection.Input, customerid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@customeremail", SqlDbType.VarChar, 100, ParameterDirection.Input, customeremail);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@OrderID", SqlDbType.VarChar, 100, ParameterDirection.Input, orderid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Amount", SqlDbType.Decimal, 100, ParameterDirection.Input, Amount);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UpdatedBy", SqlDbType.VarChar, 100, ParameterDirection.Input, UpdatedBy);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@typeofdeposite", SqlDbType.VarChar, 100, ParameterDirection.Input, typeofdeposite);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Reason", SqlDbType.VarChar, -1, ParameterDirection.Input, Reason);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AddRefundtoCoWalletTracking");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        
    }
}
