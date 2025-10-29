<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee_Details.aspx.cs" Inherits="jewellery_project1.Employee_Details" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
 
  <meta charset="utf-8" />
  <meta http-equiv="X-UA-Compatible" content="IE=edge" />
 
  <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
 
  <link rel="icon" href="images/favicon.png" type="image/gif" />
  <meta name="keywords" content="" />
  <meta name="description" content="" />
  <meta name="author" content="" />

  <title>Healet Jewellery Shop</title>

  
  <link rel="stylesheet" type="text/css" href="css/bootstrap.css" />
  
  <link href="css/font-awesome.min.css" rel="stylesheet" />
  
  <link href="css/style.css" rel="stylesheet" />
 
  <link href="css/responsive.css" rel="stylesheet" />

</head>


<body>
    

 
  <header class="header_section innerpage_header">
    <div class="container-fluid">
      <nav class="navbar navbar-expand-lg custom_nav-container">
        <a class="navbar-brand" href="index.aspx">
          <span>
            Healet
          </span>
        </a>
        <div class="" id="">

          <div class="custom_menu-btn">
            <button onclick="openNav()">
              <span class="s-1"> </span>
              <span class="s-2"> </span>
              <span class="s-3"> </span>
            </button>
            <div id="myNav" class="overlay">
              <div class="overlay-content">
                <a href="index.aspx">Home</a>
                <a href="about.aspx">About</a>
                <a href="shop.aspx">Shop</a>
                <a href="blog.aspx">Blog</a>
                   <a href="Admin_Login.aspx">Admin</a>
              </div>
            </div>
          </div>

        </div>
      </nav>
    </div>
  </header>
 
    <br />
   

    <form id="form1" runat="server">
        <div style="background-color:aquamarine">
         <div style="padding-left:50px">
 <div style="text-align:left">
     

        <h3> Employee_Details</h3>
        <br />
     <div>
         <asp:TextBox ID="emp_id" runat="server" placeholder="Emp_Id" Font-Size="medium" ForeColor="Black"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
         <asp:TextBox ID="emp_name" runat="server" placeholder="Emp_Name" Font-Size="medium" ForeColor="Black"></asp:TextBox>
          <br /><br />
          <asp:ListBox ID="emp_gender" runat="server" Height="47px" Width="205px" Font-Size="small" ForeColor="Black">
              <asp:ListItem>Male</asp:ListItem>
              <asp:ListItem>Female</asp:ListItem>
          </asp:ListBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
         
        
          

          <asp:TextBox ID="emp_age" runat="server" placeholder="Emp_Age"  Font-Size="medium" ForeColor="Black"></asp:TextBox>
          <br /><br />
        

            <asp:TextBox ID="emp_address" runat="server" placeholder="Emp_Address"  Font-Size="medium" ForeColor="Black"></asp:TextBox>
          <br /><br />
          

           <asp:Button ID="Button1" runat="server" Text="Add" BackColor="Lime"  Height="32px" Width="99px" OnClick="Button1_Click1" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="Button2" runat="server" Text="Delete" BackColor="#FF3300" BorderColor="White" Height="32px" Width="99px" OnClick="Button2_Click" />
         
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="Button3" runat="server" Text="Update" BackColor="#FF9900" BorderColor="White" Height="32px" Width="99px" Font-Size="Medium" ForeColor="Black" OnClick="Button3_Click" />
         
         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="emp_view" runat="server" Text="View" BackColor="SteelBlue" BorderColor="White" Height="32px" Width="99px"  Font-Size="Medium" ForeColor="Black" OnClick="emp_view_Click" />
       </div>
       </div>
             <br /><br /><br />
     <section>
         <div>
             <asp:GridView ID="emp_grid" runat="server" Width="964px">
                 <HeaderStyle BackColor="#FF8080" ForeColor="White" />
                 <RowStyle BackColor="#8080C0" ForeColor="White" />
                
             </asp:GridView>
         </div>
     </section>
        </div>
             
        <br /><br /><br /><br />
        
       </div>
       
    </form>
       
       
    

       
       
      
  <section class="info_section layout_padding2">
    <div class="container">
      <div class="row info_form_social_row">
        <div class="col-md-8 col-lg-9">
          <div class="info_form">
            <form action="">
              <input type="email" placeholder="Enter your email">
              <button>
                <i class="fa fa-arrow-right" aria-hidden="true"></i>
              </button>
            </form>
          </div>
        </div>
        <div class="col-md-4 col-lg-3">

          <div class="social_box">
            <a href="https://www.facebook.com">
              <i class="fa fa-facebook" aria-hidden="true"></i>
            </a>
            <a href="https://www.twitter.com">
              <i class="fa fa-twitter" aria-hidden="true"></i>
            </a>
            <a href="https://www.linkedin.com">
              <i class="fa fa-linkedin" aria-hidden="true"></i>
            </a>
          </div>
        </div>
      </div>
      <div class="row info_main_row">
        <div class="col-md-6 col-lg-3">
          <div class="info_links">
            <h4>
              Menu
            </h4>
            <div class="info_links_menu">
              <a href="index.aspx">Home</a>
              <a href="about.aspx">About</a>
              <a href="shop.aspx">Shop</a>
              <a href="blog.aspx">Blog</a>
                 <a href="Admin_Login.aspx">Admin</a>
            </div>
          </div>
        </div>
        <div class="col-md-6 col-lg-3">
          <div class="info_insta">
            <h4>
              Instagram
            </h4>
            <div class="insta_box">
              <div class="img-box">
                <img src="images/p1.png" alt="">
              </div>
              <p>
                long established fact that a reader
              </p>
            </div>
            <div class="insta_box">
              <div class="img-box">
                <img src="images/p2.png" alt="">
              </div>
              <p>
                long established fact that a reader
              </p>
            </div>
          </div>
        </div>
        <div class="col-md-6 col-lg-3">
          <div class="info_detail">
            <h4>
              About Us
            </h4>
            <p class="mb-0">
               To understand and delight the world, translating everyone’s dream and personality into fine Indian jewellery, and spread the happiness from it to all.
            </p>
          </div>
        </div>
        <div class="col-md-6 col-lg-3">
          <h4>
            Contact Us
          </h4>
          <div class="info_contact">
            <a href="">
              <i class="fa fa-map-marker" aria-hidden="true"></i>
              <span>
                Location
              </span>
            </a>
            <a href="">
              <i class="fa fa-phone" aria-hidden="true"></i>
              <span>
                Call +01 1234567890
              </span>
            </a>
            <a href="">
              <i class="fa fa-envelope"></i>
              <span>
                demo@gmail.com
              </span>
            </a>
          </div>
        </div>
      </div>
    </div>
  </section>
  <footer class="footer_section">
    <div class="container">
      <p>
        &copy; <span id="displayYear"></span> All Rights Reserved By
      Rajeshwari M
      </p>
    </div>
  </footer>
  
  <script src="js/jquery-3.4.1.min.js"></script>
 
  <script src="js/bootstrap.js"></script>
 
  <script src="js/custom.js"></script>

</body>

</html>