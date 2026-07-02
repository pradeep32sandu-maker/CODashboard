using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ProjectDL
{
  
   public class BakeryDL
    {
       SqlConnection con = new SqlConnection("data source=180.179.52.160;uid=gayathri; password=snit@009;database=CO;max pool size=3000");
      // SqlConnection con = new SqlConnection("data source=.;Initial Catalog=Focus50Q0;Integrated Security=True;");
        
       private static BakeryDL _self = new BakeryDL();
     
       private BakeryDL()
       {
           
        }
       public static BakeryDL Ins
        {
           
            get { return _self; }
        }
       public DataSet SelectMaxProductId(string categoryKeyWord)
       {
           con.Open();
           
           try
           {
               
               SqlCommand cmd = new SqlCommand("co_sp_SelectMaxProductID", con);
               var ds = new DataSet();
               cmd.CommandType = CommandType.StoredProcedure; 
               cmd.Parameters.AddWithValue( "@CategoryKeyWord",categoryKeyWord);
               SqlDataAdapter da = new SqlDataAdapter(cmd);
               da.Fill(ds);
               con.Close();
               
             
               return (ds);
              
           }
               
           catch (Exception ex)
           {
               throw ex;
           }
       }
       public DataSet BindDropdownSubCategories()
       {
           con.Open();
           try
           {
               SqlCommand cmd = new SqlCommand("co_sp_BindDropdownSubCategories", con);
               var ds = new DataSet();
               cmd.CommandType = CommandType.StoredProcedure;
               SqlDataAdapter da = new SqlDataAdapter(cmd);
               da.Fill(ds);
               con.Close();
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet SaveProductsinadmin(string productId,int subCategoryId, string productName, string description, decimal price, int LeadTime, decimal Weight)
       {
           con.Open();
           try
           {
               
               SqlCommand cmd1 = new SqlCommand("co_sp_InsertIntoProducts", con);
                var ds = new DataSet();
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@ProductId", productId);
                cmd1.Parameters.AddWithValue("@subCategoryId", subCategoryId);
                cmd1.Parameters.AddWithValue("@ProductName", productName);
                cmd1.Parameters.AddWithValue("@Description", description);
                cmd1.Parameters.AddWithValue("@Price", price);
                cmd1.Parameters.AddWithValue("@LeadTime", LeadTime);
                cmd1.Parameters.AddWithValue("@Weight", Weight);
                cmd1.ExecuteNonQuery();
                con.Close();
              return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }


       public DataSet UpdateProductsinadmin(string productId, int subCategoryId, string productName, string description, decimal price, decimal Weight)
       {
           con.Open();
           try
           {

               SqlCommand cmd1 = new SqlCommand("co_sp_updateProductDetails", con);
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@ProductId", productId);
               cmd1.Parameters.AddWithValue("@subCategoryId", subCategoryId);
               cmd1.Parameters.AddWithValue("@ProductName", productName);
               cmd1.Parameters.AddWithValue("@Description", description);
               cmd1.Parameters.AddWithValue("@Price", price);
               cmd1.Parameters.AddWithValue("@Weight", Weight);
               cmd1.ExecuteNonQuery();
               con.Close();
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }



       public DataSet SelectAdminProductsByProductId(string productId)
       {
           con.Open();
           try
           {
               SqlCommand cmd = new SqlCommand("co_Sp_SearchProductsByProductId", con);
          
               var ds = new DataSet();
               cmd.CommandType = CommandType.StoredProcedure;
               cmd.Parameters.AddWithValue("@ProductId", productId);
               SqlDataAdapter da = new SqlDataAdapter(cmd);
               da.Fill(ds);
               con.Close();
              
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

   
       public DataSet SelectSubCategoriesByCategoryID(int CategoryId)
       {
           con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_SelectSubCategoriesByCategoryID", con);
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@CategoryId", CategoryId);
               SqlDataAdapter da = new SqlDataAdapter(cmd1);
               da.Fill(ds);

               con.Close();
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet SelectAllSubCategories()
       {
           con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_SelectAllSubCategories", con);
               SqlDataAdapter da = new SqlDataAdapter(cmd1);
               var ds = new DataSet();
               da.Fill(ds);

               con.Close();
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }


       public DataSet DeleteSubCategoriesBySubCategoryId(int SubCategoryId)
       {
           con.Open();
           try
           {

               SqlCommand cmd1 = new SqlCommand("co_sp_DeletesubCategoriesBySubCatId", con);
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@SubCategoryId", SubCategoryId);
               var ds = new DataSet();
               
               cmd1.ExecuteNonQuery();
               con.Close();
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet UpdateSubCategoryStatusBySubCatID(int SubCategoryId, int Status)
       {
           con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_UpdateSubCategoryStatusBySubCategoryid", con);
               var SqlCmd = new SqlCommand();
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@SubCategoryId", SubCategoryId);
               cmd1.Parameters.AddWithValue("@Status", Status);


               cmd1.ExecuteNonQuery();
               con.Close();
               return (ds);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

    
       public DataSet UpdateProductStatusByProductId(string productId)
       {
           con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_UpdateProductStatusByProductID", con);
               var sqlCmd = new SqlCommand();
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@ProductID", productId);
               
             
               cmd1.ExecuteScalar();
               con.Close();
               return ds;
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet DeleteSubcatagoryByProductid(string productid)
       {
            con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_DeleteSubcatagoryByProductid", con);
           var sqlCmd = new SqlCommand();
           var ds = new DataSet();
           cmd1.CommandType = CommandType.StoredProcedure;
           cmd1.Parameters.AddWithValue("@ProductID", productid);
           cmd1.ExecuteScalar();
           con.Close();
           return ds;
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet SelectProductsByProductId(string productId)
       {
           con.Open();
           try
           {

               SqlCommand cmd1 = new SqlCommand("co_sp_SelectProductsByProductId", con);
               var sqlCmd = new SqlCommand();
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@ProductID", productId);


               SqlDataAdapter da = new SqlDataAdapter(cmd1);
               da.Fill(ds);

               con.Close();

               return ds;
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet SortingbyStatus(int status, int subcategoryid)
       {
           con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_sortingbyStatus", con);
               var sqlcmd = new SqlCommand();
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@subcategoryid", subcategoryid);
               cmd1.Parameters.AddWithValue("@Status", status);
               SqlDataAdapter da = new SqlDataAdapter(cmd1);
               da.Fill(ds);
               con.Close();
               return ds;
              
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

       public DataSet UpdateSubCategoryBySubCatID(int SubCategoryId, int CategoryId, string SubCategoryName)
       {
           con.Open();
           try
           {
               SqlCommand cmd1 = new SqlCommand("co_sp_UpdateSubCategoryBySubCategoryID", con);
               var sqlcmd = new SqlCommand();
               var ds = new DataSet();
               cmd1.CommandType = CommandType.StoredProcedure;
               cmd1.Parameters.AddWithValue("@SubCategoryId", SubCategoryId);
               cmd1.Parameters.AddWithValue("@CategoryId", CategoryId);
               cmd1.Parameters.AddWithValue("@SubCategoryName", SubCategoryName);
              

               SqlDataAdapter da = new SqlDataAdapter(cmd1);
               da.Fill(ds);
               con.Close();
               return ds;

              
              
              
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }

     
    }
}
