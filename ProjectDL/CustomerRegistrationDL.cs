using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
   public class CustomerRegistrationDL
    {
        private static CustomerRegistrationDL _self = new CustomerRegistrationDL();

        private CustomerRegistrationDL()
        {
        }
        public static CustomerRegistrationDL Ins
        {
            get { return _self; }
        }

        public DataSet SearchUserEmail(string CustomerEmail)
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@UserEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerEmail);
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "sp_SearchUserEmail");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SearchEmailTemplate(int Tempid)
        {
            try
            {
                SqlCommand Sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@Tempid", SqlDbType.Int, 50, ParameterDirection.Input, Tempid);
                Common.Ins.SetCommandType(Sqlcmd, CommandType.StoredProcedure, "sp_SelectEmailTemplate");
                Common.Ins.ExecuteAdapterCmd(Sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       
        public void SaveCustomerRegistration(int AffliationId, string CustomerName,string primaryEmail,string Password)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AffliationId", SqlDbType.Int, 50, ParameterDirection.Input, AffliationId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PrimaryEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, primaryEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Password ", SqlDbType.VarChar, 50, ParameterDirection.Input, Password);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertCustomerRegistration");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public DataSet SelectCustomersbyCustID(decimal CustmerId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerID", SqlDbType.Decimal, 20, ParameterDirection.Input, CustmerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectCustomersByCustID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UpdateCustomerprofile(decimal CustomerId, string UpFirstName, string UpLastName, string PhoneNo, string Address1, string City, string State, string Country, string zip, string MobileNumber)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerId", SqlDbType.Decimal, 20, ParameterDirection.Input, CustomerId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerFirstName", SqlDbType.VarChar, 50, ParameterDirection.Input, UpFirstName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerLastName", SqlDbType.VarChar, 50, ParameterDirection.Input, UpLastName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Phoneno", SqlDbType.VarChar, 50, ParameterDirection.Input, PhoneNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Address1", SqlDbType.VarChar, 50, ParameterDirection.Input, Address1);
                //Common.Ins.AddParamToSQLCmd(sqlcmd, "@Address2", SqlDbType.VarChar, 50, ParameterDirection.Input, Address2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@City", SqlDbType.VarChar, 50, ParameterDirection.Input, City);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@State", SqlDbType.VarChar, 50, ParameterDirection.Input, State);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Country", SqlDbType.VarChar, 50, ParameterDirection.Input, Country);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@zip", SqlDbType.VarChar, 50, ParameterDirection.Input, zip);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MobileNumber", SqlDbType.VarChar, 50, ParameterDirection.Input, MobileNumber);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateCustomerProfile");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public void SaveNewCustomerprofile(string CustFirstName,string CustLastName, string email, string pwd, string Mobile, string Phone, string Add1, string Add2, string City, int State, int Country, string ZipCode)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerFirstName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustFirstName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerLastName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustLastName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PrimaryEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, email);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input, pwd);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Phoneno", SqlDbType.VarChar, 50, ParameterDirection.Input, Phone);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Address1", SqlDbType.VarChar, 50, ParameterDirection.Input, Add1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Address2", SqlDbType.VarChar, 50, ParameterDirection.Input, Add2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@City", SqlDbType.VarChar, 50, ParameterDirection.Input, City);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@State", SqlDbType.Int, 50, ParameterDirection.Input, State);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Country", SqlDbType.Int, 50, ParameterDirection.Input, Country);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@zip", SqlDbType.VarChar, 50, ParameterDirection.Input, ZipCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MobileNumber", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertnewCustomerRegistration");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveCustomerRegistration(int AffliationId, string CustomerFirstName, string CustomerLastName, string primaryEmail, string Password, string Country, string State, string Mobile, decimal newCustomerAmount)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AffliationId", SqlDbType.Int, 4, ParameterDirection.Input, AffliationId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerFirstName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerFirstName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerLastName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerLastName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PrimaryEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, primaryEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input, Password);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Country", SqlDbType.VarChar, 50, ParameterDirection.Input, Country);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@State", SqlDbType.VarChar, 50, ParameterDirection.Input, State);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Mobile", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@newCustomerAmount", SqlDbType.Decimal, 20, ParameterDirection.Input, newCustomerAmount);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertCustomerRegistration");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataSet SelectCustomersbyCustIDwithoutCountry(int CustmerId)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerID", SqlDbType.Int, 4, ParameterDirection.Input, CustmerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectCustomersByCustIDwithoutCountryId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UpdateCustomerprofile(decimal CustomerId, string UpFirstName, string UpLastName, string PhoneNo, string Address1, string Address2, string City, string State, string Country, string zip, string MobileNumber)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerId", SqlDbType.Decimal, 20, ParameterDirection.Input, CustomerId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerFirstName", SqlDbType.VarChar, 50, ParameterDirection.Input, UpFirstName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerLastName", SqlDbType.VarChar, 50, ParameterDirection.Input, UpLastName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Phoneno", SqlDbType.VarChar, 50, ParameterDirection.Input, PhoneNo);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Address1", SqlDbType.VarChar, 50, ParameterDirection.Input, Address1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Address2", SqlDbType.VarChar, 50, ParameterDirection.Input, Address2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@City", SqlDbType.VarChar, 50, ParameterDirection.Input, City);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@State", SqlDbType.VarChar, 50, ParameterDirection.Input, State);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Country", SqlDbType.VarChar, 50, ParameterDirection.Input, Country);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@zip", SqlDbType.VarChar, 50, ParameterDirection.Input, zip);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@MobileNumber", SqlDbType.VarChar, 50, ParameterDirection.Input, MobileNumber);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateCustomerProfile");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public void SaveBakeryCustomerRegistration(int AffliationId, string CustomerFirstName, string CustomerLastName, string primaryEmail, string Password, int Country, int State, string Mobile, decimal newCustomerAmount, string WalletDepositedBY, string typeofdeposite)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AffliationId", SqlDbType.Int, 4, ParameterDirection.Input, AffliationId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerFirstName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerFirstName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerLastName", SqlDbType.VarChar, 50, ParameterDirection.Input, CustomerLastName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PrimaryEmail", SqlDbType.VarChar, 50, ParameterDirection.Input, primaryEmail);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input, Password);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Country", SqlDbType.Int, 50, ParameterDirection.Input, Country);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@State", SqlDbType.Int, 50, ParameterDirection.Input, State);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Mobile", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@newCustomerAmount", SqlDbType.Decimal, 20, ParameterDirection.Input, newCustomerAmount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BakeryCustomer", SqlDbType.VarChar, 50, ParameterDirection.Input, WalletDepositedBY);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@typeofdeposite", SqlDbType.VarChar, 100, ParameterDirection.Input, typeofdeposite);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertBakeryCustomerRegistration");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


       
    }
}
