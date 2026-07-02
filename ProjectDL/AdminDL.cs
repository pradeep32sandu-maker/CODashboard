using System;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class AdminDL
    {
        private static readonly AdminDL Self = new AdminDL();

        private AdminDL()
        {
        }

        public static AdminDL Ins
        {
            get { return Self; }
        }

      

        public DataSet SaveNewUsers(string UserName, string Password, string FullName, string EmailAddress, string Role)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            UserName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Password);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@FullName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            FullName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@EmailAddress", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EmailAddress);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Role", SqlDbType.VarChar, 50, ParameterDirection.Input, Role);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SaveNewUsers");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);

                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet CheckAdminUser(string UserName)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            UserName);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AdminForgotPassord");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    
        public DataSet GetAllUsers()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_BindAllUsers");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public object SelectSubCategoriesByAssociateId(int v)
        {
            throw new NotImplementedException();
        }

        public DataSet GetUsersByRoleID(int Role)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@RoleId", SqlDbType.Int, 50, ParameterDirection.Input, Role);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_selectadminusertypeid");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetUsersByUsername(string username)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            username);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_selectadminusername");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UpdateUserDetailsByUserName(string username, string Password, string FullName, string EmailAddress,
                                                string Role)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            username);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Password);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@FullName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            FullName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@EmailAddress", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EmailAddress);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Role", SqlDbType.VarChar, 50, ParameterDirection.Input, Role);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateUserDetailsByUserTypeId");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteAdminUsersByUserName(string UserName)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserName", SqlDbType.VarChar, 50, ParameterDirection.Input, UserName);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteAdminUsersByUserName");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public void UpdateUserStatusByUserTypeId(string username, int Status)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            username);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, Status);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateUserStatusByUserTypeId");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        // Bind Roles in the Grid View UserRole

        public DataSet BindRoles()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_SelectAdminUserType");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //   SaveNewRole() Used to Add Roles to the DB (txtRoles)
        public DataSet SaveNewRole(string NewUserType)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserType", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            NewUserType);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SaveNewUserType");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);

                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetSitemap()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_MVC_SiteMap");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Method TrialAssignRolesToUsers()Used To Retrieve Pages Accessble to Users Into Checkboxlist(chkRoles)

        public DataSet AssignRolesToUsers(string UserTypeId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@usertypeid", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            UserTypeId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_SelectTabLinksByUserTypeId");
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
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_SaveRoleAssign");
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
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateTabLinks");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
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
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectUsersByUserTypeId");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet UpdateUserTypeByUserTypeId(int UserTypeId, string UserType)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeId", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserType", SqlDbType.VarChar, 50, ParameterDirection.Input, UserType);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateUserRolesByUserTypeID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public void DeleteUserTypeByUserTypeId(int UserTypeId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeId", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteUserRolesByUserTypeID");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public int UpdateUserType(int UserTypeId, string UserType)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@ReturnValue", SqlDbType.Int, 10, ParameterDirection.ReturnValue, null);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserTypeid", SqlDbType.Int, 10, ParameterDirection.Input, UserTypeId);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserType", SqlDbType.VarChar, 50, ParameterDirection.Input, UserType);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "Sp_SelectToUpdateUserType");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
            return ((int)SqlCmd.Parameters["@ReturnValue"].Value);
        }


        //-------------------Change Password---------------------------//

        public void UpdateAdminUsers(string Username, string Password)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@UserName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Username);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Password);
                //Common.Ins.AddParamToSQLCmd(sqlcmd, "@UserTypeId", SqlDbType.Int, 30, ParameterDirection.Input, UserTypeId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateAdimUser");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet UserLogin(string UserName, string Password)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@UserName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            UserName);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Password", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Password);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectUser");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //----------------EMAILTEMPLATES------------------------


        public DataSet BindEmailTemplates()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "SP_SelectEmailTemplates");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectEmailTemplateById(int TemplateId)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Id", SqlDbType.Int, 10, ParameterDirection.Input, TemplateId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectEmailTemplateById");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet UpdateEmailTemplates(int Id, string Title, string Subject, string Body, DateTime CreatedDate,
                                            string CreatedBy)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Id", SqlDbType.Int, 10, ParameterDirection.Input, Id);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Title", SqlDbType.VarChar, 100, ParameterDirection.Input, Title);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Subject", SqlDbType.VarChar, 500, ParameterDirection.Input, Subject);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Body", SqlDbType.VarChar, -1, ParameterDirection.Input, Body);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedDate", SqlDbType.DateTime, 50, ParameterDirection.Input,
                                        CreatedDate);
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, CreatedBy);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateEmailTemplates");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }


        public void DeleteEmailTemplateByTemplateID(int TemplateId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@Id", SqlDbType.Int, 10, ParameterDirection.Input, TemplateId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteEmailTemplateByTemplateID");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        public DataSet AddNewEmailTemplate(string Title, string Subject, string Body, DateTime CreatedDate,
                                           string CreatedBy)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Title", SqlDbType.VarChar, 100, ParameterDirection.Input, Title);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Subject", SqlDbType.VarChar, 500, ParameterDirection.Input,
                                            Subject);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Body", SqlDbType.VarChar, -1, ParameterDirection.Input, Body);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedDate", SqlDbType.DateTime, 50, ParameterDirection.Input,
                                            CreatedDate);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AddNewEmailTemplate");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Send REMINDERS
        public DataSet SelectEmail(string date, int promoCode)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@date", SqlDbType.VarChar, 50, ParameterDirection.Input, date);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@promocode", SqlDbType.Bit, 2, ParameterDirection.Input, promoCode);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_emailreminder");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //CustomerCare

        public DataSet selectAllAssociates()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectAllAssociates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectAllCoupons(int status)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@status", SqlDbType.Bit, 2, ParameterDirection.Input, status);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectAllCoupons");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SelectCustomerLogin(string Customeremail)
        {
            try
            {
                var Sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(Sqlcmd, "@Customeremail", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Customeremail);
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
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Customeremail", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Customeremail);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_searchcustomerorderhistory");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

               //----------------------------------For Getting States in Drop Down List--------------------------
        public DataSet SelectAllStates()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectState");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //---------------------------------For Getting Cities in GridView----------------------------

        public DataSet SelectAllCities()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectAllCities");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet SearchCitybyCityName(string CityName, int Stateid)
        {
            var sqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@CityName", SqlDbType.VarChar, 50, ParameterDirection.Input, CityName);
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@Stateid", SqlDbType.Int, 10, ParameterDirection.Input, Stateid);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SearchCitybyCityName");
            Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
            return (ds);
        }

        public DataSet SelectDeliveryCode()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_Selectdeliverycodefromcity");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //---------------------------------To Update Status by CityID------------------------------
        public void UpdateCityStatusbycityid(int cityid, int status)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 10, ParameterDirection.Input, cityid);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, status);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input, subCategoryname);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, EditedBy);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCityStatusbycityid");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateMidnightStatusbycityid(int cityid, int midnight)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 10, ParameterDirection.Input, cityid);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@midnight", SqlDbType.Int, 10, ParameterDirection.Input, midnight);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateMidnightStatusbycityid");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UpdateDeliverytime(int cityid, int Deliverytime)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 10, ParameterDirection.Input, cityid);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Deliverytime", SqlDbType.Int, 10, ParameterDirection.Input, Deliverytime);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateDeliverytime");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void updateCityDetails(int cityid, string CityName, string Associate)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 10, ParameterDirection.Input, cityid);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CityName);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@Rate", SqlDbType.VarChar, 50, ParameterDirection.Input, Rate);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@DeliveryCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                //                            DeliveryCode);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@AssociateId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Associate);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateCityDetails");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void AddNewCityDetails(int StateId, string CityName, string Associate)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@StateId", SqlDbType.Int, 10, ParameterDirection.Input, StateId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityName", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CityName);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@Rate", SqlDbType.VarChar, 50, ParameterDirection.Input, Rate);
                //Common.Ins.AddParamToSQLCmd(SqlCmd, "@DeliveryCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                //                            DeliveryCode);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@AssociateId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            Associate);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_AddNewCityDetails");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //---------------------------------Delete by CityID-------------------------------
        public void DeleteByCityId(int CityId)
        {
            var SqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 10, ParameterDirection.Input, CityId);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteByCityId");
            Common.Ins.ExecuteScalarCmd(SqlCmd);
        }

        //---------------------------------Update Photo Status by CityID-------------------------------

        public void UpdateDigitalPhotoOption(int cityid, int DigitalPhoto)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CityId", SqlDbType.Int, 10, ParameterDirection.Input, cityid);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@DigitalPhoto", SqlDbType.Int, 10, ParameterDirection.Input,
                                            DigitalPhoto);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_UpdateDigitalPhotoOption");
                Common.Ins.ExecuteScalarCmd(SqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //-----------------------------To Show Delivery Details in GridView--------------------------
        public DataSet GetDeliiveryDetailsbyStateID(int Stateid)
        {
            var SqlCmd = new SqlCommand();
            var ds = new DataSet();
            Common.Ins.AddParamToSQLCmd(SqlCmd, "@StateID", SqlDbType.Int, 10, ParameterDirection.Input, Stateid);
            Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetDeliiveryDetailsbyStateID");
            Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
            return (ds);
        }

        public DataSet GetAssociates()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "SP_getassociates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet retriveTemplate(int tempid)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Tempid", SqlDbType.Int, 10, ParameterDirection.Input, tempid);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectEmailTemplate");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet GetOrdersbydateonpageload(string startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Ordersbydateonpageload");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrdersByDateForProcurement(string startdate, string enddate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_OrdersByDateForProcurement");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet getOrdersbydate(string startdate, string enddate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_OrdersByDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getOrdersbydateProcurement(string startdate, string enddate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_OrdersByDateProcurement");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //---------------------------------VENDOR--------------------------------------------//

        public DataSet GetOrderbyBrands(string StartDate, string EndDate, string Vendor)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@vendor", SqlDbType.VarChar, 50, ParameterDirection.Input, Vendor);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersByBrands");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetCourierOrderHistorybyOrderid(string OrderId, string username)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            username);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShowCourierByOrderID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetOrderbyBrandsDeliveryDate(string StartDate, string EndDate, string Vendor)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@vendor", SqlDbType.VarChar, 50, ParameterDirection.Input, Vendor);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetOrdersByBrandsDeliveryDate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getFutureordersforAssociate(string Associatename)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Associates", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetFutureOrdersforAssociates");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet CustomerOrderCount(decimal CustomerId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Customerid", SqlDbType.Decimal, 20, ParameterDirection.Input,
                                            CustomerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CustomerOrderCount");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ShowOrderProducts(string OrderID)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderID);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectOrderProductsByOrderId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //------------------------VendorOrderView----------------------------------------------------//

        public DataSet GetCustomerOrderHistorybyOrderid(string OrderId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderId", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ShoworderbyOrderID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ShowOrderProductsByBrands(string OrderID, string username)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderID", SqlDbType.VarChar, 50, ParameterDirection.Input, OrderID);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@username", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            username);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectOrderProductsByBrandOrderId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //--------------------------Vendor_ManageProducts----------------------------------------------------//

     
        public DataSet BindDropdownSubSubCategories()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_BindDropdownSubSubCategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //******************************************<<Start>>Cake Sheet*****************************************
        //--------------------------------------Bind Cake Sheet Details----------------------------------
        public DataSet BindCakeSheet(string StartDate, int AssociateId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateId", SqlDbType.Int, 100, ParameterDirection.Input, AssociateId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "SP_CakeSheet");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //******************************************<<End>>Cake Sheet*****************************************
        public DataSet BindFlowerDataSheet(string StartDate, int AssociateId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateId", SqlDbType.Int, 100, ParameterDirection.Input, AssociateId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "SP_FlowerSheet");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       
        //*****************************************<<Start>>Finance Main**************************************
        public DataSet getrecOrdersbyassociate(string startdate, string enddate, string Associatename)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "SP_ordersbyassociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getproductsbyprderid(string orderid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@orderid", SqlDbType.VarChar, 50, ParameterDirection.Input, orderid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "productsbyorderid");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet getOrdersbyassociate(string startdate, string enddate, string associate, int stat)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            associate);
                //CommonDB.Ins.AddParamToSQLCmd(sqlcmd, "@hidSortKey", SqlDbType.VarChar, 50, ParameterDirection.Input, hidSortKey);
                //CommonDB.Ins.AddParamToSQLCmd(sqlcmd, "@hidOrderKey", SqlDbType.VarChar, 50, ParameterDirection.Input, hidOrderKey);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@stat", SqlDbType.Int, 1000, ParameterDirection.Input, stat);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_OrdersforassociatebyFinance");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet getdelOrdersbyassociate(string startdate, string enddate, string Associatename)
        {
            try
            {
                SqlCommand sqlcmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input, Associatename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DeliveredordersbyassociateforFinance");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet MaxcityId()
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_maxcityid");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
              //*****************************************<<End>>Finance Main**************************************

        public DataSet SelectAllBrands()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectBrand");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

              //----------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataSet GetInvoicebyAssociate(string startdate, string enddate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_OrdersInvoicebyAssociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetInvoicebyVendor(string startdate, string enddate, int brandid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input, startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandId", SqlDbType.Int, 10, ParameterDirection.Input, brandid);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_OrdersInvoicebyBrandId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet GetDlvryTimeInvoicebyAssociate(string startdate, string enddate, string associate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@startdate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            startdate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@enddate", SqlDbType.VarChar, 50, ParameterDirection.Input, enddate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@associate", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            associate);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_DlvryTimeInvoicebyAssociate");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet CouponOrdersAndTotalAmountCount(string StartDate, string EndDate,string CouponName)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@StartDate", SqlDbType.VarChar, 50, ParameterDirection.Input, StartDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EndDate", SqlDbType.VarChar, 50, ParameterDirection.Input, EndDate);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CouponName", SqlDbType.VarChar, 50, ParameterDirection.Input, CouponName);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_CouponOrdersAndTotalAmountCount");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetCustomerdetailsbyOrderId(int OrderId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OrderId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            OrderId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetCustomerdetailsbyOrderId");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet ApplyPromocode(int CustomerId, string Promocode)
        {
            try
            {
                SqlCommand SqlCmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CustomerId", SqlDbType.Int, 10, ParameterDirection.Input, CustomerId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@Promocode", SqlDbType.VarChar, 50, ParameterDirection.Input, Promocode);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_MVC_ApplyPromocode1");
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
