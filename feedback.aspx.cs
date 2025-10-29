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
    public partial class feedback : System.Web.UI.Page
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
                SqlCommand cmd = new SqlCommand("sp_add_feedback", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@Customer_Name", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = cust_name.Text.Trim();
                SqlParameter p2 = new SqlParameter("@Customer_Email", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = cust_email.Text.Trim();
                SqlParameter p3 = new SqlParameter("@Customer_Address", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = cust_address.Text.Trim();
                SqlParameter p4 = new SqlParameter("@Customer_Feedback", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = cust_feedback.Text.ToString(); ;
               
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("Feedback added  Successfully");
                }
                else
                {
                    Response.Write("Feedback added  Failed");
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
                    SqlCommand cmd = new SqlCommand("sp_feedback_delete", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@Customer_Email", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = cust_email.Text.Trim();
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        Response.Write("Feedback Deleted Successfully");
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
                SqlCommand cmd = new SqlCommand("sp_feedback_update2", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@Customer_Name", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = cust_name.Text.Trim();
                SqlParameter p2 = new SqlParameter("@Customer_Email", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = cust_email.Text.Trim();
                SqlParameter p3 = new SqlParameter("@Customer_Address", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = cust_address.Text.Trim();
                SqlParameter p4 = new SqlParameter("@Customer_Feedback", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = cust_feedback.Text.ToString(); ;
               
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("Feedback updated  Successfully");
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
                SqlCommand cmd = new SqlCommand("sp_feed_view", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                feed_grid.DataSource = ds.Tables[0];
                feed_grid.DataBind();
                Con.Close();

            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }

        }
    }
}