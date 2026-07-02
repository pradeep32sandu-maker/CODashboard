using System;
using System.Data;
using System.Data.SqlClient;
using CommonDB;

namespace ProjectDL
{
    public class ProductDl
    {
        private static readonly ProductDl Self = new ProductDl();

        private ProductDl()
        {
        }

        public static ProductDl Ins
        {
            get { return Self; }
        }

       
       
        
        public DataSet GetCategoriesandSubCategories()
        {
            try
            {
                SqlCommand SqlCmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetCategoriesandSubCategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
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
       
       

        public DataSet GetSubCategoriesByCategories(int catid)
        {
            try
            {
                SqlCommand SqlCmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@CatId", SqlDbType.Int, 10, ParameterDirection.Input, catid);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_getSubCategoriesByCategories");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


       
       
        //-----------------------------------------------------------DINESH SP's------------------------------------------------
        public DataSet SelectProductsBySubCategoryId(int SubCategoryId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryID", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectProductBySubCategoryID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet SelectAdminProductsBySubCategoryId(int SubCategoryId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryID", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectAdminProductsBySubCategoryID");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      
        public DataSet BindRelationships()
        {
            try
            {
                SqlCommand SqlCmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_Relations");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
     
        
        
        public void UpdateProductStatusByProductId(string productId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductID", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_UpdateProductStatusByProductID");
                Common.Ins.ExecuteScalarCmd(sqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateProductStatusByAddonProductId(string productId, int status)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, status);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_UpdateProductStatusByAddonProductId");
                Common.Ins.ExecuteScalarCmd(sqlCmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      
        public DataSet GetFeaturedProducts()
        {
            try
            {
                SqlCommand SqlCmd = new SqlCommand();
                DataSet ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_GetFeaturedProducts");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      
       
        public DataSet SelectproductimageNameByProductid(string pid)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 800, ParameterDirection.Input, pid);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SearchImageNameWithProductID");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        
        public DataSet SelectMaxProductId(string categoryKeyWord)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@CategoryKeyWord", SqlDbType.VarChar, 10, ParameterDirection.Input,
                                            categoryKeyWord);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectMaxProductID");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       

        public DataSet SelectAllGiftDeliveryInfo()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectAllGiftDeliveryInfo");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

     
        public DataSet SelectProductsByProductId(string productId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 100, ParameterDirection.Input,
                                            productId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectProductsByProductId");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        
        public DataSet SelectAddonProductsByProductId(string AddOnProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            AddOnProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectAddonProductsByProductId");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateBestselByProductId(string productId, int bestSelling)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Bestselling", SqlDbType.Int, 10, ParameterDirection.Input,
                                            bestSelling);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateBestselByProductId");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      
        public void DeleteSubcatagoryByProductid(string productid)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@Productid", SqlDbType.VarChar, 50, ParameterDirection.Input, productid);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_DeleteSubcatagoryByProductid");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }

        public void DeleteAddonproductByProductid(string AddOnProductId)
        {
            var sqlCmd = new SqlCommand();
            Common.Ins.AddParamToSQLCmd(sqlCmd, "@AddOnProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, AddOnProductId);
            Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_DeleteAddonproductByProductid");
            Common.Ins.ExecuteScalarCmd(sqlCmd);
        }


        public DataSet SortingbyStatus(int status, int subcategoryid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@subcategoryid", SqlDbType.Int, 10, ParameterDirection.Input, subcategoryid);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Status", SqlDbType.Int, 10, ParameterDirection.Input, status);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_sortingbyStatus");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet UploadProducts(string recordSet)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@xml", SqlDbType.Xml, 5000000, ParameterDirection.Input, recordSet);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UploadProducts");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


       

        public DataSet SelectRecipientsbyCustId(decimal customerId)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CustomerId", SqlDbType.Decimal, 20, ParameterDirection.Input, customerId);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_SelectRecipients");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
        public DataSet SelectCitybyState(int stateId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@StateId", SqlDbType.Int, 10, ParameterDirection.Input, stateId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectCitybySateid");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      
        public DataSet searchCity(string Name)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@Name", SqlDbType.VarChar, 50, ParameterDirection.Input, Name);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_listsearchofcityname");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataSet BindSubCategories(int SubCategoryId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            SubCategoryId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_SelectProductsBySubCategoryID");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        //---------------------------Manage Products by Haritha----------------------------------------------------------------------------------------------------------------------------

        public DataSet BindOccasionsRecipientsRelationshipSunsigns()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "Sp_BindOccasionsRecipientsRelationshipSunsigns");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindOptionsddl()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_BindOptions");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindAttributesddl()
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_BindAttributes");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindWeightClause()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "sp_BindWeightClause");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindHeightClause()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "sp_BindHeightClause");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindLengthClause()
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure,
                                          "sp_BindLengthClause");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet DeleteOptionsbyOptionId(string ProductId, int GroupId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteOptionsbyGroupId");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet DeleteAttributesbyNameId(string ProductId, int NameId)
        {
            try
            {
                var SqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.AddParamToSQLCmd(SqlCmd, "@NameId", SqlDbType.Int, 10, ParameterDirection.Input, NameId);
                Common.Ins.SetCommandType(SqlCmd, CommandType.StoredProcedure, "sp_DeleteAttributesbyNameId");
                Common.Ins.ExecuteAdapterCmd(SqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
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
        public DataSet SelectAdminProductsByProductId(string productId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "Sp_SearchProductsByProductId");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetProductOptionsByProductId(string ProductId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input, ProductId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SearchProductOptions");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveProductsinadmin(string productId, string VendorCode, int subCategoryId, string productName, string ProductMetaKeywords, string ProductMetaDescription, string description,
                                          decimal price, decimal HalfPrice, decimal BakeryPrice, int BrandID, decimal discount, decimal WeightId, string WeightClause, string CreatedBy, int GroupId, string GroupValueId, string OptinPrice, string OptionImage,
                                          int GroupId1, string GroupValueId1, string OptinPrice1, string OptionImage1, int GroupId2, string GroupValueId2, string OptinPrice2, string OptionImage2, int GroupId3, string GroupValueId3, string OptinPrice3, string OptionImage3,
                                          int GroupId4, string GroupValueId4, string OptinPrice4, string OptionImage4, int AttNameId1, string AttValueId1, int AttNameId2, string AttValueId2, int AttNameId3, string AttValueId3, int AttNameId4, string AttValueId4, int AttNameId5, string AttValueId5, string RelationshipIdList, string OccasionIdList, string alt, string imagename, string imagename1)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            VendorCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            subCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            productName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaKeywords", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaDescription", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.Decimal, 50, ParameterDirection.Input, price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@HalfPrice", SqlDbType.Decimal, 50, ParameterDirection.Input, HalfPrice);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BakeryPrice", SqlDbType.Decimal, 50, ParameterDirection.Input, BakeryPrice);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandID", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@discount", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            discount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightId", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            WeightId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightClause", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                WeightClause);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId1", SqlDbType.Int, 10, ParameterDirection.Input, GroupId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice1", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice1);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage1", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId2", SqlDbType.Int, 10, ParameterDirection.Input, GroupId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice2", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice2);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage2", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId3", SqlDbType.Int, 10, ParameterDirection.Input, GroupId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice3", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice3);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage3", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId4", SqlDbType.Int, 10, ParameterDirection.Input, GroupId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice4", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage4", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId1", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId2", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId3", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId4", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId5);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId5);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RelationshipIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            RelationshipIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                OccasionIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AltImage", SqlDbType.VarChar, 500, ParameterDirection.Input, alt);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ImageName", SqlDbType.VarChar, 800, ParameterDirection.Input, imagename);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SEOProductName", SqlDbType.VarChar, 800, ParameterDirection.Input, imagename1);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertProductTables");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public void UpdateProductsinadmin(string productId, string VendorCode, int subCategoryId, string productName, string ProductMetaKeywords, string ProductMetaDescription, string description,
                                     decimal price, decimal HalfPrice, decimal BakeryPrice, decimal BrandID, decimal discount, decimal WeightId, string WeightClause, string EditedBy, int GroupId, string GroupValueId, string OptinPrice, string OptionImage,
                                     int GroupId1, string GroupValueId1, string OptinPrice1, string OptionImage1, int GroupId2, string GroupValueId2, string OptinPrice2, string OptionImage2, int GroupId3, string GroupValueId3, string OptinPrice3, string OptionImage3,
                                     int GroupId4, string GroupValueId4, string OptinPrice4, string OptionImage4, string ProductImgs, int AttNameId1, string AttValueId1, int AttNameId2, string AttValueId2, int AttNameId3, string AttValueId3, int AttNameId4, string AttValueId4, int AttNameId5, string AttValueId5, string RelationshipIdList, string OccasionIdList, string alt, string imagename)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            VendorCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            subCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            productName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaKeywords", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaDescription", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaDescription);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.Decimal, 50, ParameterDirection.Input, price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@HalfPrice", SqlDbType.Decimal, 50, ParameterDirection.Input, HalfPrice);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BakeryPrice", SqlDbType.Decimal, 50, ParameterDirection.Input, BakeryPrice);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandID", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@discount", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            discount);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightId", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            WeightId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightClause", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                WeightClause);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EditedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId1", SqlDbType.Int, 10, ParameterDirection.Input, GroupId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice1", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice1);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage1", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId2", SqlDbType.Int, 10, ParameterDirection.Input, GroupId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice2", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice2);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage2", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId3", SqlDbType.Int, 10, ParameterDirection.Input, GroupId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice3", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice3);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage3", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId4", SqlDbType.Int, 10, ParameterDirection.Input, GroupId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice4", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice4);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage4", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductImage", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductImgs);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId1", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId2", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId3", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@NameId4", SqlDbType.Int, 10, ParameterDirection.Input, AttNameId5);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ValueID4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            AttValueId5);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RelationshipIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            RelationshipIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                OccasionIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AltImage", SqlDbType.VarChar, 500, ParameterDirection.Input,
                                            alt);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ImageName", SqlDbType.VarChar, 800, ParameterDirection.Input,
                                            imagename);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_UpdateProductTables");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
   



        public void UpdateProductsinadminforVendor(string productId, string VendorCode, int subCategoryId, string productName, string description,
                                decimal price, int BrandID, string DeliveryCode, decimal WeightId, string WeightClause, string EditedBy, int GroupId, string GroupValueId, string OptinPrice, string OptionImage,
                                int GroupId1, string GroupValueId1, string OptinPrice1, string OptionImage1, int GroupId2, string GroupValueId2, string OptinPrice2, string OptionImage2, int GroupId3, string GroupValueId3, string OptinPrice3, string OptionImage3,
                                int GroupId4, string GroupValueId4, string OptinPrice4, string OptionImage4, string ProductImgs, string SunsignIdList, string RelationshipIdList, string RecipientIdList, string OccasionIdList)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            VendorCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            subCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            productName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.Decimal, 50, ParameterDirection.Input, price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandID", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            DeliveryCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightId", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            WeightId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightClause", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                WeightClause);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            EditedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId1", SqlDbType.Int, 10, ParameterDirection.Input, GroupId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice1", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice1);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage1", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId2", SqlDbType.Int, 10, ParameterDirection.Input, GroupId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice2", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice2);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage2", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId3", SqlDbType.Int, 10, ParameterDirection.Input, GroupId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice3", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice3);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage3", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId4", SqlDbType.Int, 10, ParameterDirection.Input, GroupId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice4", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice4);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage4", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductImage", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            ProductImgs);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SunsignIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            SunsignIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RelationshipIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            RelationshipIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                RecipientIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                OccasionIdList);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "Sp_UpdateProductdataforvendors");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveProductsinadminforVendor(string productId, string VendorCode, int subCategoryId, string productName, string ProductMetaKeywords, string description,
                                     decimal price, int BrandID, string DeliveryCode, decimal WeightId, string WeightClause, string CreatedBy, int GroupId, string GroupValueId, string OptinPrice, string OptionImage,
                                     int GroupId1, string GroupValueId1, string OptinPrice1, string OptionImage1, int GroupId2, string GroupValueId2, string OptinPrice2, string OptionImage2, int GroupId3, string GroupValueId3, string OptinPrice3, string OptionImage3,
                                     int GroupId4, string GroupValueId4, string OptinPrice4, string OptionImage4, string SunsignIdList, string RelationshipIdList, string RecipientIdList, string OccasionIdList)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductId", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            productId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@VendorCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            VendorCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 10, ParameterDirection.Input,
                                            subCategoryId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductName", SqlDbType.VarChar, 200, ParameterDirection.Input,
                                            productName);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ProductMetaKeywords", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            ProductMetaKeywords);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Description", SqlDbType.Text, 5000, ParameterDirection.Input,
                                            description);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Price", SqlDbType.Decimal, 50, ParameterDirection.Input, price);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandID", SqlDbType.Int, 10, ParameterDirection.Input, BrandID);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@DeliveryCode", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            DeliveryCode);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightId", SqlDbType.Decimal, 50, ParameterDirection.Input,
                                            WeightId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@WeightClause", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                WeightClause);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CreatedBy", SqlDbType.VarChar, 50, ParameterDirection.Input,
                                            CreatedBy);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId", SqlDbType.Int, 10, ParameterDirection.Input, GroupId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId1", SqlDbType.Int, 10, ParameterDirection.Input, GroupId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId1", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice1", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice1);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage1", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage1);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId2", SqlDbType.Int, 10, ParameterDirection.Input, GroupId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId2", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice2", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice2);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage2", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage2);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId3", SqlDbType.Int, 10, ParameterDirection.Input, GroupId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId3", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice3", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice3);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage3", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage3);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupId4", SqlDbType.Int, 10, ParameterDirection.Input, GroupId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@GroupValueId4", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            GroupValueId4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptinPrice4", SqlDbType.VarChar, 5000, ParameterDirection.Input, OptinPrice4);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OptionImage4", SqlDbType.VarChar, 50, ParameterDirection.Input, OptionImage4);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SunsignIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            SunsignIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RelationshipIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                            RelationshipIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@RecipientIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                RecipientIdList);
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@OccasionIdList", SqlDbType.VarChar, 5000, ParameterDirection.Input,
                                OccasionIdList);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertProductdataforVendor");
                Common.Ins.ExecuteScalarCmd(sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindOptionsValuesChkBox(int GroupId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@GroupId", SqlDbType.VarChar, 10, ParameterDirection.Input,
                                            GroupId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_BindOptionGrpValues");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet BindAttributeValues(int NameId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@NameId", SqlDbType.VarChar, 10, ParameterDirection.Input,
                                            NameId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_BindAttributeTableValues");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


       
        public DataSet SelectInvoiceByOrderId(string OId)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@OId", SqlDbType.VarChar, 50, ParameterDirection.Input, OId);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SelectInvoiceByOrderId");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        
        public DataSet GetProductImagewithName(string imagename)
        {
            try
            {
                var sqlCmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlCmd, "@ImageName", SqlDbType.VarChar, 800, ParameterDirection.Input, imagename);
                Common.Ins.SetCommandType(sqlCmd, CommandType.StoredProcedure, "sp_SearchImageName");
                Common.Ins.ExecuteAdapterCmd(sqlCmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
       
        public DataSet GetCityCodebycityName(string CityName)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@CityName", SqlDbType.VarChar, -1, ParameterDirection.Input, CityName);
                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_GetCityCodebycityName");
                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //-----------------------------------------------------------
        public DataSet ValidateAssociatePercentage(int associateid, string subcategoryid, string fromdate, string todate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateId", SqlDbType.Int, 100, ParameterDirection.Input, associateid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 100, ParameterDirection.Input, subcategoryid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FromDate", SqlDbType.VarChar, 50, ParameterDirection.Input, fromdate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 50, ParameterDirection.Input, todate);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ValidateAssociatePercentage");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet addAssociatePercentage(int associateid, string associatename, string subcategoryid, decimal percentage, string fromdate, string todate, string SubCategoryName)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateId", SqlDbType.Int, 100, ParameterDirection.Input, associateid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 100, ParameterDirection.Input, associatename);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 100, ParameterDirection.Input, subcategoryid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Percentage", SqlDbType.Decimal, 50, ParameterDirection.Input, percentage);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FromDate", SqlDbType.Text, 100, ParameterDirection.Input, fromdate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 500, ParameterDirection.Input, todate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input, SubCategoryName);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertAssociatePercentage");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet UpdateAssociatePercentageDatebySNo(int sno, string todate, string EditedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 100, ParameterDirection.Input, sno);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 500, ParameterDirection.Input, todate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 500, ParameterDirection.Input, EditedBy);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateAssociatePercentageToDate");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet UpdateAssociatePercentagebySubCatID(int associateid, string associatename, int subcategoryid, decimal percentage, string fromdate, string todate, string EditedBy, string SubCategoryName)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateId", SqlDbType.Int, 100, ParameterDirection.Input, associateid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@AssociateName", SqlDbType.VarChar, 100, ParameterDirection.Input, associatename);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryId", SqlDbType.Int, 100, ParameterDirection.Input, subcategoryid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Percentage", SqlDbType.Decimal, 50, ParameterDirection.Input, percentage);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FromDate", SqlDbType.VarChar, 100, ParameterDirection.Input, fromdate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 500, ParameterDirection.Input, todate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 500, ParameterDirection.Input, EditedBy);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SubCategoryName", SqlDbType.VarChar, 50, ParameterDirection.Input, SubCategoryName);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateInsertAssociatePercentage");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ValidateVendorPercentage(int brandid, string fromdate, string todate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandId", SqlDbType.Int, 100, ParameterDirection.Input, brandid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FromDate", SqlDbType.VarChar, 50, ParameterDirection.Input, fromdate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 50, ParameterDirection.Input, todate);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_ValidateVendorPercentage");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet addVendorPercentage(int brandid, string brandname, decimal percentage, string fromdate, string todate)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandId", SqlDbType.Int, 100, ParameterDirection.Input, brandid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandName", SqlDbType.VarChar, 100, ParameterDirection.Input, brandname);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Percentage", SqlDbType.Decimal, 50, ParameterDirection.Input, percentage);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FromDate", SqlDbType.Text, 100, ParameterDirection.Input, fromdate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 500, ParameterDirection.Input, todate);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_InsertVendorPercentage");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet UpdateVendorPercentageDatebySNo(int sno, string todate, string EditedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@SNo", SqlDbType.Int, 100, ParameterDirection.Input, sno);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 500, ParameterDirection.Input, todate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 500, ParameterDirection.Input, EditedBy);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateVendorPercentageToDate");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSet UpdateVendorPercentagebyBrandID(int brandid, string brandname, decimal percentage, string fromdate, string todate, string EditedBy)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();
                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandId", SqlDbType.Int, 100, ParameterDirection.Input, brandid);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@BrandName", SqlDbType.VarChar, 100, ParameterDirection.Input, brandname);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Percentage", SqlDbType.Decimal, 50, ParameterDirection.Input, percentage);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@FromDate", SqlDbType.VarChar, 100, ParameterDirection.Input, fromdate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@ToDate", SqlDbType.VarChar, 500, ParameterDirection.Input, todate);

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@EditedBy", SqlDbType.VarChar, 500, ParameterDirection.Input, EditedBy);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_UpdateInsertVendorPercentage");

                Common.Ins.ExecuteAdapterCmd(sqlcmd, ds);
                return (ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet BindAddonProductbyId(string Productid)
        {
            try
            {
                var sqlcmd = new SqlCommand();
                var ds = new DataSet();

                Common.Ins.AddParamToSQLCmd(sqlcmd, "@Productid", SqlDbType.VarChar, 500, ParameterDirection.Input, Productid);

                Common.Ins.SetCommandType(sqlcmd, CommandType.StoredProcedure, "sp_Selectaddonproductbyproductid");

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