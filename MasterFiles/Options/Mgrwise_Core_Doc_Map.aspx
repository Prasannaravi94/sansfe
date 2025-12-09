<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Mgrwise_Core_Doc_Map.aspx.cs" Inherits="MasterFiles_Options_Mgrwise_Core_Doc_Map" %>
<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Managerwise Core Doctor Mapping</title>
    <link type="text/css" rel="stylesheet" href="../../css/Style.css" />
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
      <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
      <script type="text/javascript">
          $(document).ready(function () {
              function blinker() {
                  $('.blink_me').fadeOut(500);
                  $('.blink_me').fadeIn(500);
              }

              setInterval(blinker, 1000);
          });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
         <div id="Divid" runat="server">
        </div>
        <br /> 
        <asp:Panel ID="pnlCore" runat="server" Visible="false">
        <center>
            <table width="90%" border="1" bgcolor="#A6A6D2" style="border-style: solid; border-width: thin">
                <tr>
                    <td align="left" width="40%">
                    
                        <asp:Button ID="btnSave" runat="server" CssClass="BUTTON" Width="165px" Height="25px" Text="Final Submit [For all MR's]" onclick="btnSave_Click"/>
                    </td>
                   <td align="center">
                        <asp:Label ID="lblHead" runat="server" SkinID="lblMand" Text="Core Doctor Map" ForeColor="White" Font-Bold="True" Font-Names="Verdana" Font-Size="12px"></asp:Label>
      
                    </td>
                    <td align="right" width="15%">
                          <asp:Button ID="btnDraftSave" runat="server" CssClass="BUTTON" Width="135px" 
                            Height="25px" Text="MR Wise Draft Save" onclick="btnDraftSave_Click" BackColor="LightPink"/>
                    </td>
                    <td align=right>
                    <asp:Button ID="btnClear" CssClass="BUTTON" runat="server" Width="60px" 
                            Height="25px" Text = "Clear" onclick="btnClear_Click"  BackColor="LightPink"/></td>
                    <td align="right">
                     <asp:Label ID="lblmgr" runat="server" Text="Manager : " SkinID="lblMand" ForeColor="White"></asp:Label>
                     
                        <asp:DropDownList ID="ddlMGR" runat="server" SkinID="ddlRequired" Width="170px" AutoPostBack="true" onselectedindexchanged="ddlMGR_SelectedIndexChanged"
                            ></asp:DropDownList>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblMR" runat="server" Text="MR : " SkinID="lblMand" ForeColor="White"></asp:Label>
                       
                        <asp:DropDownList ID="ddlMR" runat="server" SkinID="ddlRequired"  Width="170px" 
                            ></asp:DropDownList>
                             &nbsp;
                            <asp:Button ID="btngo" runat="server" Text="Go" BackColor="LightBlue" 
                            Width="30px" Height="25px" onclick="btngo_Click" />
                    </td>
                </tr>
            </table>
            <br />
            <table width="90%">
                <tr>
                    <td>                        
                        <asp:GridView ID="gvDetails" runat="server" Width="100%" HorizontalAlign="Center"  
                        AutoGenerateColumns="false"  EmptyDataText="No Records Found"   OnRowDataBound="gvDetails_RowDataBound"
                        GridLines="None" CssClass="mGridImg" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt">
                        <HeaderStyle Font-Bold="False" />
                        <SelectedRowStyle BackColor="BurlyWood"/>
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Doc Code" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblDocCode" runat="server" Text='<%#Eval("ListedDrCode")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Doctor" ItemStyle-Width="200">
                                <ItemTemplate>
                                    <asp:Label ID="lblDocName" runat="server" Text='<%#Eval("ListedDr_Name")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Specialty" HeaderStyle-Width="100px">
                                <ItemTemplate>
                                    <asp:Label ID="lblSpecName" runat="server" Text='<%#Eval("Doc_Spec_ShortName")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Category" HeaderStyle-Width="100px">
                                <ItemTemplate>
                                    <asp:Label ID="lblCatName" runat="server" Text='<%#Eval("Doc_Cat_ShortName")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                         <asp:TemplateField HeaderText="Territory" HeaderStyle-Width="120px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTerrName" runat="server" Text='<%#Eval("territory_Name")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Level1" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="200">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkLevel1" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Level2" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="200">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkLevel2" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                           <%-- <asp:TemplateField HeaderText="Level3" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="200">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkLevel3" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Level4" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="200">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkLevel4" runat="server" Checked="true"/>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                          <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                        </asp:GridView>                    
                    </td>
                </tr>
            </table>
        </center>
        </asp:Panel>
         <br />
    <center>
        <asp:Label ID="lbllock" runat="server" Visible="false" CssClass="blink_me" Style="font-size:18px; color: red; font-weight: bold;">"Core Doctor Map" as Locked. Get the Approval from Admin</asp:Label>
    </center>
       <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
    </div>
    </form>
</body>
</html>
