<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Unique_DR_Dump.aspx.cs" Inherits="MasterFiles_Unique_DR_Unique_DR_Dump" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="Select/select2.css" rel="stylesheet" />
    <script src="Select/select2.js"></script>
     <style>
        body {
            margin: 0;
        }

        ul {
            list-style-type: none;
            margin: 0;
            padding: 0;
            background-color: #f1f1f1;
            position: fixed;
            height: 100%;
            overflow: auto;
        }

        li a {
            display: block;
            color: #000;
            padding: 8px 16px;
            text-decoration: none;
        }

            li a.active {
                background-color: #04AA6D;
                color: white;
            }

            li a:hover:not(.active) {
                background-color: #555;
                color: white;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
      <div>

            <ul>
                <li id="user" runat="server"><a href="User_Creation.aspx">User Creation</a></li>
                <li><a href="Unique_DR_Updation.aspx">Dr Updation</a></li>
                <li><a class="active" href="Unique_DR_Dump.aspx">Dr list Download</a></li>
                <li><a href="../../../Index.aspx">Logout</a></li>
            </ul>
    
    </div>
        <div style="margin-left: 15%">
                <center>
           
   <h1 id="d" runat="server" style="color:red">Doctor Download</h1>
             </center>

            <br />

             <center>
               
                                                        <asp:Label ID="Label3" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">State</asp:Label>
                                                  &nbsp;&nbsp;
                                                     <asp:DropDownList runat="server" ID="ddlst" onblur="Blur(this.id,'State')" onfocus="Focus(this.id,'State')"
                                           Style="width: 230px;">
                                        </asp:DropDownList>
                                               <br />
                  <br />
                <asp:LinkButton ID="btnSubmit" runat="server" Font-Size="Medium" Font-Bold="true"
                    Text="Download Excel" OnClick="btnSubmit_Click" />
            </center>
              <script>
                $(document).ready(function () {
              
                    $("#ddlst").select2();
                 
                });
            </script>
             </div>
    </form>
</body>
</html>
