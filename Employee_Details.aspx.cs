using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace jewellery_project1
{
    public partial class Employee_Details : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void emp_gender_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

           
        }

        protected void emp_view_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_view_emp", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                emp_grid.DataSource = ds.Tables[0];
                emp_grid.DataBind();
                Con.Close();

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
                SqlCommand cmd = new SqlCommand("sp_delete_emp1", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@emp_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = emp_id.Text.ToString();
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("Data's Deleted Successfully");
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
                SqlCommand cmd = new SqlCommand("sp_update_emp", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@Emp_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = emp_id.Text.Trim();
                SqlParameter p2 = new SqlParameter("@Emp_Name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = emp_name.Text.Trim();
                SqlParameter p3 = new SqlParameter("@Emp_Gender", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = emp_gender.SelectedItem.ToString();
                SqlParameter p4 = new SqlParameter("@Emp_Age", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = emp_age.Text.ToString(); ;
                SqlParameter p5 = new SqlParameter("@Emp_Address", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = emp_address.Text.ToString();
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
             Response.Write("Data's updated  Successfully");
                }
                else
                {Response.Write("updation Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }

        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_emp_add", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@Emp_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = emp_id.Text.Trim();
                SqlParameter p2 = new SqlParameter("@Emp_Name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = emp_name.Text.Trim();
                SqlParameter p3 = new SqlParameter("@Emp_Gender", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = emp_gender.SelectedItem.ToString();
                SqlParameter p4 = new SqlParameter("@Emp_Age", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = emp_age.Text.ToString();
                SqlParameter p5 = new SqlParameter("@Emp_Address", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = emp_address.Text.ToString();
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    Response.Write("Data's added  Successfully");
                }
                else
                {
                    Response.Write("Data's added  Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }
    }
}