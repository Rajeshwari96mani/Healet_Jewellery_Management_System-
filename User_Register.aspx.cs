using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace jewellery_project1
{
    public partial class Regiter : System.Web.UI.Page
    {
        public Regiter()
        {
            
        }
        public bool IsEmailValid(string email)
        {
            String Pattern = "^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$";
            Regex r = new Regex(Pattern);
            return r.IsMatch(email);
        }


        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void submit(object sender, EventArgs e)
        {

            try
            {
                if (Rg_name.Text.Trim() != "" && Rg_password.Text.Trim() != "" && Rg_email.Text.Trim() != "" && Rg_mblnum.Text.Trim() != "" )
                {
                    String emailAddress = Rg_email.Text;
                    bool isValid = IsEmailValid(emailAddress);
                    if (isValid)
                    {
                        if (Rg_password.Text.Trim().Length >= 8)
                        {


                            string connStr = ConfigurationManager.ConnectionStrings["JewelleryConnection"].ConnectionString;
                            SqlConnection Con = new SqlConnection(connStr);
                            Con.Open();

                                SqlCommand cmd = new SqlCommand("sp_reg_table", Con);
                                cmd.CommandType = CommandType.StoredProcedure;

                                SqlParameter p1 = new SqlParameter("@Name", SqlDbType.VarChar);
                                cmd.Parameters.Add(p1).Value = Rg_name.Text.Trim();

                                SqlParameter p2 = new SqlParameter("@Password", SqlDbType.VarChar);
                                cmd.Parameters.Add(p2).Value = Rg_password.Text.Trim();

                                SqlParameter p3 = new SqlParameter("@Email", SqlDbType.VarChar);
                                cmd.Parameters.Add(p3).Value = Rg_email.Text.Trim();

                                SqlParameter p4 = new SqlParameter("@MblNum", SqlDbType.VarChar);
                                cmd.Parameters.Add(p4).Value = Rg_mblnum.Text.Trim();

                              
                                int a = cmd.ExecuteNonQuery();
                                if (a > 0)
                                {
                                    Response.Write("Register Successfully");
                                Response.Redirect("User_Login.aspx");
                                }
                                else
                                {
                                Response.Write("Register Failed");
                                    Con.Close();
                                }
                          
                        }
                        else
                        {
                            Response.Write("Password Must have 8 digits");

                        }

                    }
                    else
                    {
                        Response.Write("enter correct email format");
                    }
                }
                else
                {
                    Response.Write(" enter the all data's");
                }


            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);

            }






        }
    }
}