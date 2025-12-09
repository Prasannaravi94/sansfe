<%@ Page Language="C#" AutoEventWireup="true" CodeFile="User_Creation.aspx.cs" Inherits="MasterFiles_Unique_DR_User_Creation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
                 .gridview1 a
        {
            margin: auto 1%;
            border-style: none;
            border-radius: 50%;
            background-color: #444;
            padding: 5px 7px 5px 7px;
            color: #fff;
            text-decoration: none;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
        }
        .gridview1 a:hover
        {
            background-color: #1e8d12;
            color: #fff;
        }
        .gridview1 td
        {
            border-style: none;
        }
        .gridview1 span
        {
            background-color: #ae2676;
            color: #fff;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
            border-radius: 50%;
            padding: 5px 7px 5px 7px;
        }
        .mGridImg1
        {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }
        .mGridImg1 td
        {
            padding: 2px;
            border-color: Black;
            background: F2F1ED;
            font-size: small;
            font-family: Calibri;
            
            border-left: solid 1px Black;
            border-right: solid 1px Black;
            border-top: solid 1px Black;
            border-bottom: solid 1px Black;
        }
        
        .mGridImg1 th
        {
            padding: 4px 2px;
            color: white;
            background: #336699;
            border-color: Black;
            border-left: solid 1px Black;
            border-right: solid 1px Black;
            border-top: solid 1px Black;
            border-bottom: solid 1px Black;
            font-weight: normal;
            font-size: small;
            font-family: Calibri;
        }
        .mGridImg1 .pgr
        {
            background: #336699;
        }
        .mGridImg1 .pgr table
        {
            margin: 5px 0;
        }
        .mGridImg1 .pgr td
        {
            border-width: 0;
            text-align: left;
            padding: 0 6px;
            border-left: solid 1px #666;
            font-weight: bold;
            color: Red;
            line-height: 12px;
        }
        .mGridImg1 .pgr a
        {
            color: White;
            text-decoration: none;
        }
        .mGridImg1 .pgr a:hover
        {
            color: #000;
            text-decoration: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
      <div>

            <ul>
                <li id="user" runat="server"><a  class="active" href="User_Creation.aspx">User Creation</a></li>
                <li><a href="Unique_DR_Updation.aspx">Dr Updation</a></li>
                <li><a href="Unique_DR_Dump.aspx">Dr list Download</a></li>
                <li><a href="../../../Index.aspx">Logout</a></li>
            </ul>
    
    </div>
         <div style="margin-left: 15%">
                <center>
           
   <h1 id="d" runat="server" style="color:red"> User Creation</h1>
                    <br />

                    <br />
                     <table border="0" cellpadding="3" cellspacing="3" id="tblDivisionDtls" align="center">
         
                <tr>
                    <td align="left">
                        <asp:Label ID="lblUserName" runat="server" SkinID="lblMand" Height="19px"
                            Width="120px"><span style="color:Red">*</span>User Name</asp:Label>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtUser" SkinID="MandTxtBox" MaxLength="12" AutoPostBack="true" OnTextChanged="TextBox1_TextChanged"  runat="server"  Width="200px">
                        </asp:TextBox>
                        <asp:Label ID="lbluser" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <asp:Label ID="lblpass" runat="server" SkinID="lblMand" 
                            Height="18px" Width="120px"><span style="color:Red">*</span>Password</asp:Label>
                    </td>
                    <td align="left">
                          <asp:TextBox ID="txtpass" MaxLength="12" SkinID="MandTxtBox"  runat="server"  Width="200px">
                        </asp:TextBox>
                    </td>
                </tr>
                         <tr>
                    <td align="left">
                        <asp:Label ID="Label1" runat="server" SkinID="lblMand" 
                            Height="18px" Width="120px"><span style="color:Red">*</span>Confirm Password</asp:Label>
                    </td>
                    <td align="left">
                          <asp:TextBox ID="txtconfirm" MaxLength="12" SkinID="MandTxtBox"  runat="server"  Width="200px">
                        </asp:TextBox>
                    </td>
                </tr>
            </table>
                    <br />
                    <br />
                       <asp:Button ID="btnAdd" runat="server" Text="Submit" BackColor="LightBlue" Width="70px" OnClick="btnAdd_Click" 
                                   />
             </center>

             <br />
             <br />
              <asp:HiddenField ID="hidID" runat="server" />
              <asp:GridView ID="grdUser" runat="server" Width="70%" HorizontalAlign="Center" GridLines="None" 
             AutoGenerateColumns="false" CssClass="mGridImg1" AlternatingRowStyle-CssClass="alt" EmptyDataText="No Records Found" 
            OnRowCommand="grdUser_RowCommand"  OnRowDataBound ="grdUser_RowDataBound"
              onrowupdating="grdUser_RowUpdating" onrowediting="grdUser_RowEditing" onrowcancelingedit="grdUser_RowCancelingEdit"
            >
                      <PagerStyle CssClass="mGridImg1"></PagerStyle>
            <HeaderStyle Font-Bold="False" />
            <SelectedRowStyle BackColor="BurlyWood" />
            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
            <Columns>
               
                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="20">
                    <ItemTemplate>
                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="sl No" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lbls" runat="server" Text='<%#Eval("Sl_No")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:TemplateField HeaderText="User Name" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="60">
                    <ItemTemplate>
                        <asp:Label ID="lbluser" runat="server" Text='<%# Bind("User_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Password" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100">
                    <ItemTemplate>
                        <asp:Label ID="lblpass" runat="server" Text='<%# Bind("Password") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                 
                 <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%# Eval("Sl_No") %>'
                            CommandName="Edit">Edit
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                
                  <asp:TemplateField HeaderText="Deactivate" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15" HeaderStyle-HorizontalAlign="Center">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDeactivate" runat="server" CommandArgument='<%# Eval("Sl_No") %>'  
                            CommandName="Deactivate">Deactivate
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>
             </div>
    </form>
</body>
</html>
