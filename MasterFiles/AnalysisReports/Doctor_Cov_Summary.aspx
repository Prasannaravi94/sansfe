<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Doctor_Cov_Summary.aspx.cs"
    Inherits="MasterFiles_AnalysisReports_Doctor_Cov_Summary" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Doctor Coverage Summary</title>
    <style type="text/css">
        .padding
        {
            padding: 3px;
        }
        .chkboxLocation label
        {
            padding-left: 5px;
        }
        td.stylespc
        {
            padding-bottom: 5px;
            padding-right: 5px;
        }
        
        .gridviewPager
        {
            background-color: #fff;
            padding: 2px;
            margin: 2% auto;
        }
        
        .gridviewPager a
        {
            margin: auto 1%;
            border-radius: 50%;
            background-color: #545454;
            padding: 5px 10px 5px 10px;
            color: #fff;
            text-decoration: none;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
        }
        
        .gridviewPager a:hover
        {
            background-color: #337ab7;
            color: #fff;
        }
        
        .gridviewPager span
        {
            background-color: #066091;
            color: #fff;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
            border-radius: 50%;
            padding: 5px 10px 5px 10px;
        }
    </style>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
 
        <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtNew]');
            var $ddl = $('select[id$=ddlFieldForce]');
            var $items = $('select[id$=ddlFieldForce] option');

            $txt.on('keyup', function () {
                searchDdl($txt.val());
            });

            function searchDdl(item) {
                $ddl.empty();
                var exp = new RegExp(item, "i");
                var arr = $.grep($items,
                    function (n) {
                        return exp.test($(n).text());
                    });

                if (arr.length > 0) {
                    countItemsFound(arr.length);
                    $.each(arr, function () {
                        $ddl.append(this);
                        $ddl.get(0).selectedIndex = 0;
                    }
                    );
                }
                else {
                    countItemsFound(arr.length);
                    $ddl.append("<option>No Items Found</option>");
                }
            }

            function countItemsFound(num) {
                $("#para").empty();
                if ($txt.val().length) {
                    $("#para").html(num + " items found");
                }

            }
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="Divid" runat="server">
        </div>
        <br />
        <center>
            <table>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblFilter" runat="server" Text="Filed Force Name" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                            ToolTip="Enter Text Here"></asp:TextBox>
                        <asp:DropDownList ID="ddlFieldForce" runat="server" Width="300px" SkinID="ddlRequired"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlFieldForce_SelectedIndexChanged">
                            <%--     <asp:ListItem Selected="True">---Select---</asp:ListItem>--%>
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lbldes" runat="server" SkinID="lblMand" Text="Designation Group"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlDesig" runat="server" SkinID="ddlRequired" AutoPostBack="true"  OnSelectedIndexChanged="ddlDesig_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
                   <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="Label1" runat="server" SkinID="lblMand" Text="Filter"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlall" runat="server" SkinID="ddlRequired">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblFrmMoth" runat="server" Text="Month" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlFrmMonth" runat="server" Width="90px" SkinID="ddlRequired">
                            <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                            <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                            <asp:ListItem Value="5" Text="May"></asp:ListItem>
                            <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                            <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                            <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                            <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                            <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                            <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                            <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="Label2" runat="server" SkinID="lblMand" Text="Year"></asp:Label>
                        <span style="margin-left: 20px"></span>
                        <asp:DropDownList ID="ddlFrmYear" runat="server"  Width="90px" SkinID="ddlRequired">
                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblSpec" runat="server" SkinID="lblMand" Text="Speciality"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlDocSpec" runat="server" Width="90px" SkinID="ddlRequired">
                        </asp:DropDownList>
                        <asp:Label ID="lblcls" runat="server" SkinID="lblMand" Text="Class"></asp:Label>
                        <span style="margin-left: 14px"></span>
                        <asp:DropDownList ID="ddlDocCat" AutoPostBack="false" Width="90px" runat="server" SkinID="ddlRequired">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <br />
            <center>
                <%--           <asp:Button ID="btnSubmit" runat="server" Width="70px" Height="25px" Text="View"
                    BackColor="LightBlue" onclick="btnSubmit_Click" /></center>--%>
                <asp:Button ID="btnSubmit" runat="server" Width="50px" Height="25px" Text="View" BackColor="LightBlue"
                    OnClick="btnSubmit_Click" /> &nbsp;&nbsp;
                    <asp:LinkButton ID="lnkbtn" runat="server" Font-Size="Medium" Font-Bold="true"
                    Text="Download Excel" OnClick="btnlnk_Click" />
            </center>
            <br />
             <asp:GridView ID="grdDoctor" runat="server"  CssClass="mGridImg" AllowPaging="True" PageSize="10" 
              OnPageIndexChanging="grdDoctor_PageIndexChanging"    GridLines="None"  OnRowDataBound="grdDoctor_RowDataBound"
             >
                <PagerSettings Mode="NumericFirstLast" PageButtonCount="4" FirstPageText="First"
                    LastPageText="Last"/>
                 <PagerStyle CssClass="gridview1"></PagerStyle>
                     <SelectedRowStyle BackColor="BurlyWood"/>
                     <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                <Columns>
                  
                    
                </Columns>
           
              
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                    VerticalAlign="Middle" />
            </asp:GridView>
        </center>
    </div>
    </form>
</body>
</html>
