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
    public partial class Customer_details : System.Web.UI.Page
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
                SqlCommand cmd = new SqlCommand("sp_view_regtbl", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                reg_grid.DataSource = ds.Tables[0];
                reg_grid.DataBind();
                Con.Close();

            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }

        
    }
}