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
    public class DashboardDL
    {
        private static readonly DashboardDL Self = new DashboardDL();

        private DashboardDL()
        {
        }

        public static DashboardDL Ins
        {
            get { return Self; }
        }

        public DataSet DashboardUserLogin(string userName, string password)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            userName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            password);
                //Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectUser");
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectDBUser");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        public DataSet GetrecOrders(string startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ordersreceived");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrderStatusbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DailyOrderStatusCount");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetDetailsbysearchmenu(int searchvalue, string searchtext)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SearchBy", SqlDbType.Int, 50, ParameterDirection.Input, searchvalue);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SearchKeyword", SqlDbType.VarChar, 100, ParameterDirection.Input, searchtext);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "usp_searchformenuselect");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetCurrentDayOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetCurrentDayOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetReadyForDeliveryOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetReadyForDeliveryOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetDeliveredOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetDeliveredOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetNextDayOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetAdvancedOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetMidnightOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetMidnightDeliveryOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetTimingOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetTimingOrdersbyDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetIssuesAndRefundsOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetIssuesAndRefundsOrdersbyDates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetDispatchedOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetDispatchedOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetAvgOrdersPerMonth(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_AvgOrdersperMonthCount");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet SelectEmployeeID()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_getdeliveryempid");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveEmployeeDetails(string Empid, string Name, string NickName, string Image, string Mobile1, string Mobile2, string Phone, string Address, string Qualification, string DOB, string DOJ, string BikeNo, string CarNo, string Description, string Email)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Empid", SqlDbType.VarChar, 200, ParameterDirection.Input, Empid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Name", SqlDbType.VarChar, 200, ParameterDirection.Input, Name);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@NickName", SqlDbType.VarChar, 200, ParameterDirection.Input, NickName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Image", SqlDbType.VarChar, 200, ParameterDirection.Input, Image);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Mobile1", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile1);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Mobile2", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile2);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Phone", SqlDbType.VarChar, 50, ParameterDirection.Input, Phone);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Address", SqlDbType.VarChar, -1, ParameterDirection.Input, Address);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Qualification", SqlDbType.VarChar, -1, ParameterDirection.Input, Qualification);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@DOB", SqlDbType.VarChar, 200, ParameterDirection.Input, DOB);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@DOJ", SqlDbType.VarChar, 200, ParameterDirection.Input, DOJ);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BikeNo", SqlDbType.VarChar, 200, ParameterDirection.Input, BikeNo);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CarNo", SqlDbType.VarChar, 200, ParameterDirection.Input, CarNo);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Description", SqlDbType.VarChar, -1, ParameterDirection.Input, Description);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Email", SqlDbType.VarChar, 200, ParameterDirection.Input, Email);

            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_insertEmployeeDetails");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public void UpdateEmployeeDetails(string Empid, string Name, string NickName, string Image, string Mobile1, string Mobile2, string Phone, string Address, string Qualification, string DOB, string DOJ, string BikeNo, string CarNo, string Description, string Email)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Empid", SqlDbType.VarChar, 200, ParameterDirection.Input, Empid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Name", SqlDbType.VarChar, 200, ParameterDirection.Input, Name);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@NickName", SqlDbType.VarChar, 200, ParameterDirection.Input, NickName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Image", SqlDbType.VarChar, 200, ParameterDirection.Input, Image);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Mobile1", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile1);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Mobile2", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile2);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Phone", SqlDbType.VarChar, 50, ParameterDirection.Input, Phone);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Address", SqlDbType.VarChar, -1, ParameterDirection.Input, Address);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Qualification", SqlDbType.VarChar, -1, ParameterDirection.Input, Qualification);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@DOB", SqlDbType.VarChar, 200, ParameterDirection.Input, DOB);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@DOJ", SqlDbType.VarChar, 200, ParameterDirection.Input, DOJ);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BikeNo", SqlDbType.VarChar, 200, ParameterDirection.Input, BikeNo);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CarNo", SqlDbType.VarChar, 200, ParameterDirection.Input, CarNo);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Description", SqlDbType.VarChar, -1, ParameterDirection.Input, Description);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Email", SqlDbType.VarChar, 200, ParameterDirection.Input, Email);

            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_updateEmployeeDetails");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public void UpdateEmployeeDetailsWithoutImage(string Empid, string Name, string NickName, string Mobile1, string Mobile2, string Phone, string Address, string Qualification, string DOB, string DOJ, string BikeNo, string CarNo, string Description, string Email)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Empid", SqlDbType.VarChar, 200, ParameterDirection.Input, Empid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Name", SqlDbType.VarChar, 200, ParameterDirection.Input, Name);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@NickName", SqlDbType.VarChar, 200, ParameterDirection.Input, NickName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Mobile1", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile1);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Mobile2", SqlDbType.VarChar, 50, ParameterDirection.Input, Mobile2);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Phone", SqlDbType.VarChar, 50, ParameterDirection.Input, Phone);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Address", SqlDbType.VarChar, -1, ParameterDirection.Input, Address);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Qualification", SqlDbType.VarChar, -1, ParameterDirection.Input, Qualification);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@DOB", SqlDbType.VarChar, 200, ParameterDirection.Input, DOB);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@DOJ", SqlDbType.VarChar, 200, ParameterDirection.Input, DOJ);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@BikeNo", SqlDbType.VarChar, 200, ParameterDirection.Input, BikeNo);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CarNo", SqlDbType.VarChar, 200, ParameterDirection.Input, CarNo);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Description", SqlDbType.VarChar, -1, ParameterDirection.Input, Description);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Email", SqlDbType.VarChar, 200, ParameterDirection.Input, Email);

            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_updateEmployeeDetailsWithoutImage");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }
        public void UpdateOrderStatusbyOid(string OrderId, string OrderStatus, string DeliveryPerson)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderStatus", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderStatus);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryPerson", SqlDbType.VarChar, 200, ParameterDirection.Input, DeliveryPerson);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateOrderstatusfordeliverypersonbyOrderid");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getemployeedetails(string empid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@empid", SqlDbType.VarChar, 200, ParameterDirection.Input, empid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_getemployeedetails");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //----------- New User Creation ----------------

        public DataSet BindRoles()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectDashboardUserType");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //--------------- User Role --------------

        public DataSet SaveNewRole(string NewUserType)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserType", SqlDbType.VarChar, 50, ParameterDirection.Input, NewUserType);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SaveNewDBUserType");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);

                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectUsersByUserTypeId(int UserTypeId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeId", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectUsersByDBUserTypeId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void DeleteUserTypeByUserTypeId(int UserTypeId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeId", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteUserRolesByDBUserTypeID");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public int UpdateUserType(int UserTypeId, string UserType)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ReturnValue", SqlDbType.Int, 10, ParameterDirection.ReturnValue, null);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeid", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserType", SqlDbType.VarChar, 50, ParameterDirection.Input, UserType);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "Sp_SelectToUpdateDBUserType");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
            return ((int)SqlCmd.Parameters["@ReturnValue"].Value);
        }

        public DataSet UpdateUserTypeByUserTypeId(int UserTypeId, string UserType)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeId", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserType", SqlDbType.VarChar, 50, ParameterDirection.Input, UserType);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateUserRolesByDBUserTypeID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        //-------------------- Maintain Users ----------------------

        public DataSet GetAllUsers()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_BindAllDBUsers");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetUsersByRoleID(int Role,int Status)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@RoleId", SqlDbType.Int, 50, ParameterDirection.Input, Role);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Int, 50, ParameterDirection.Input, Status);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_selectDashboardUserTypeid");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //---------------- Role Define Dashboard ----------------

        public DataSet AssignRolesToUsers(string UserTypeId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@usertypeid", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            UserTypeId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectTabLinksByDBUserTypeId");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveRoleAssign(string usertypeid, string TabName, string TabLink, string PermissionString)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@usertypeid", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                        usertypeid);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@TabName", SqlDbType.VarChar, 5000, ParameterDirection.Input, TabName);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@TabLink", SqlDbType.VarChar, 5000, ParameterDirection.Input, TabLink);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@PermissionString", SqlDbType.VarChar, 100, ParameterDirection.Input,
                                        PermissionString);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SaveDBRoleAssign");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet UpdateRoleLinks(string UserTypeId, string TabName, string TabLink, string PermissionString)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UserTypeId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            UserTypeId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@TabName", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            TabName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@TabLink", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            TabLink);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@PermissionString", SqlDbType.VarChar, 100,
                                            ParameterDirection.Input, PermissionString);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateDBTabLinks");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetadvanceordersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetAdvanceMonthlyOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet GetrecReviews(string startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetReceivedReviews");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateReviewStatus(int ReviewId, int Status)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ReviewId", SqlDbType.Int, 10, ParameterDirection.Input, ReviewId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateReviewStatus");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertCityBasedProductsPrice(string Productid, int CityId, int SubCategoryId, Decimal INR, Decimal USD,int LeadTime,string UpdatedBy)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input, CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Productid", SqlDbType.VarChar, 50, ParameterDirection.Input, Productid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 50, ParameterDirection.Input, SubCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@IndiaPrice", SqlDbType.Decimal, 50, ParameterDirection.Input, INR);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@USAPrice", SqlDbType.Decimal, 50, ParameterDirection.Input, USD);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@LeadTime", SqlDbType.Int, 50, ParameterDirection.Input, LeadTime);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UpdatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, UpdatedBy);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertCityBasedProductsPrice");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet SelectCityBasePriceByProductId(string ProductId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 200, ParameterDirection.Input, ProductId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectCityBasePriceByProductId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void ChangeProductsStatus(string Productid)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Productid", SqlDbType.VarChar, 50, ParameterDirection.Input, Productid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ChangeProductsStatus");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateCityBasedProductStatusByCityBasedid(int CityBaseId, int Status)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityBaseId", SqlDbType.Int, 10, ParameterDirection.Input, CityBaseId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Bit, 10, ParameterDirection.Input, Status);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCityBasedProductStatusByCityBasedid");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }


        public DataSet selectaddonproductsbyaddonproductid(string AddOnProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            AddOnProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_selectaddonproductsbyaddonproductid");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet addonproducts(string ProductId, string ProductName, string SubCategoryName, int CityId, string Description, string Image, decimal Price, string CreatedBy, int Status)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 100, ParameterDirection.Input,
                                            ProductName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 100,
                                            ParameterDirection.Input, SubCategoryName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityId", SqlDbType.Int, 50, ParameterDirection.Input,
                                            CityId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            Description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Image", SqlDbType.VarChar, 500, ParameterDirection.Input, Image);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.VarChar, 50, ParameterDirection.Input, Price);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, Status);
                //Common.Ins.AddParamToSQLCmd(sqlcmd, "@CategoryId", SqlDbType.Int, 10, ParameterDirection.Input, CategoryId);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Insertaddonproducts");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetPhotoCakeOrders(string startdate, string enddate, int associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.Int, 100, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetPhotoCakeOrders");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetIPAddress(string Ipaddress, string startdate, string enddate,string visitorcode)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Ipaddress", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Ipaddress);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@visitorcode", SqlDbType.VarChar, 10, ParameterDirection.Input, visitorcode);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetIpaddressCount");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet GetLastMinOrdersbyDates(string StartDate, string EndDate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetMidnightDeliveryOrders");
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
