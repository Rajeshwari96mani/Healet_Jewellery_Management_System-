using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace jewellery_project1
{
    public partial class Stock_Details : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_add_stock", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@stock_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = stock_id.Text.Trim();
                SqlParameter p2 = new SqlParameter("@item_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = stock_item_name.Text.Trim();
                SqlParameter p3 = new SqlParameter("@quantity", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = quantity.Text.Trim();
                SqlParameter p4 = new SqlParameter("@price", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = stock_price.Text.ToString(); ;

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("stock added  Successfully");
                }
                else
                {
                    Response.Write("stock added  Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {

                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_delete_stock", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@stock_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = stock_id.Text.Trim();
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("stock Deleted Successfully");
                }
                Con.Close();



            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_update_stock", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@stock_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = stock_id.Text.Trim();
                SqlParameter p2 = new SqlParameter("@item_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = stock_item_name.Text.Trim();
                SqlParameter p3 = new SqlParameter("@quantity", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = quantity.Text.ToString();
                SqlParameter p4 = new SqlParameter("price", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = stock_price.Text.ToString(); ;
               
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("Data's updated  Successfully");
                }
                else
                {
                    Response.Write("updation Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_view_stock", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                stock_grid.DataSource = ds.Tables[0];
                stock_grid.DataBind();
                Con.Close();

            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }

        }
    }
}