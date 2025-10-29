<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="feedback.aspx.cs" Inherits="jewellery_project1.feedback" %>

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
    <div style="text-align:center">
    <form id="form1" runat="server">
         <h2 style="background-color:brown"> Customer Feedback</h2>
 <br />
       <div style="background-color:cornsilk">
          
           <asp:Label ID="Label1" runat="server" Text="Customer_Name"></asp:Label>
           <br />
           <asp:TextBox ID="cust_name" runat="server"></asp:TextBox>
           <br />
           <br />
           <asp:Label ID="Label2" runat="server" Text="Email"></asp:Label>
           <br />
           <asp:TextBox ID="cust_email" runat="server"></asp:TextBox>
           <br />
           <br />
           <asp:Label ID="Label3" runat="server" Text="Address"></asp:Label>
           <br />
           <asp:TextBox ID="cust_address" runat="server"></asp:TextBox>
           <br />
           <br />
             <asp:Label ID="Label4" runat="server" Text="Feedback"></asp:Label>
           <br />
              <asp:TextBox ID="cust_feedback" runat="server" Height="133px" Width="403px"></asp:TextBox>
               <br />
                <br />
          
          <asp:Button ID="Button1" runat="server" Text="Add" Width="126px" OnClick="Button1_Click" /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="Button2" runat="server" Text="Delete" Width="126px" OnClick="Button2_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="Button3" runat="server" Text="Update" Width="126px" OnClick="Button3_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           <asp:Button ID="Button4" runat="server" Text="View" Width="126px" OnClick="Button4_Click" />
           <br /><br /><br /><br /><br />
           <div style="padding-left:200px">
             <asp:GridView ID="feed_grid" runat="server" Width="822px" ForeColor="#000066" Height="301px">
                   <HeaderStyle BackColor="#FF0066" ForeColor="White" />
                   <RowStyle BackColor="#666699" ForeColor="White" />
                  
               </asp:GridView>
              
           </div>
           </div>
           </form>
        </div>
    <br />
    <br />

    <br />

    <br />

    <br />

    <br />

   

       
       
      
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
