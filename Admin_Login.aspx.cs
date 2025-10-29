using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics.Eventing.Reader;
using System.Configuration;

namespace jewellery_project1
{
    public partial class Admin_Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            try
            {

                string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                SqlConnection Con = new SqlConnection(connStr);
                Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_admin_lg", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@Name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = admin_name.Text.Trim();
                    SqlParameter p2 = new SqlParameter("@Password", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = admin_password.Text.Trim();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);

                    int a = Convert.ToInt32(ds.Tables[0].Rows.Count);
                    if (a >= 0)
                    {
                        
                        Response.Redirect("Admin_Page.aspx");
                    }

                    else
                    {
                        Response.Write("Invalid User");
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