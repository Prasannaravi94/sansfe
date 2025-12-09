<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Leave_PLCalculation.aspx.cs" Inherits="MasterFiles_ActivityReports_Leave_PLCalculation" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PL Calculation</title>
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <script src="../JsFiles/jquery-1.4.1.min.js" type="text/javascript"></script>
    <script src="../JsFiles/ScrollableGridPlugin.js" type="text/javascript"></script>
    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: gray;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }

        .closeLoginPanel {
            font-family: Verdana, Helvetica, Arial, sans-serif;
            height: 14px;
            font-size: 11px;
            font-weight: bold;
            position: absolute;
            top: -2px;
            right: 1px;
        }

            .closeLoginPanel a {
                background-color: Yellow;
                cursor: pointer;
                color: Black;
                text-align: center;
                text-decoration: none;
                padding: 3px;
            }
    </style>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>

    
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                return false
            })
        })
    </script>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <ucl:Menu ID="menu1" runat="server" />
            <center>
                <br />
                <br />
                <table>
                    <tbody>
                        <tr>
                            <td align="left" class="stylespc">
                                <asp:Label ID="lblFilter" runat="server" SkinID="lblMand" Text="FieldForce Name"></asp:Label>
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddlFilter" runat="server" SkinID="ddlRequired">
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired">
                                </asp:DropDownList>
                            </td>

                        </tr>
                        <tr>
                            <td align="left" class="stylespc">
                                <asp:Label ID="lblYear" runat="server" SkinID="lblMand" Text="Year"></asp:Label>
                            </td>

                            <td align="left">
                                <asp:DropDownList ID="ddlYear" runat="server" Width="80px" SkinID="ddlRequired">
                                    <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <asp:Button ID="btnGo" runat="server" Width="50px" Height="25px" Text="Go" CssClass="BUTTON" OnClick="btnGo_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td  colspan="2" align="center" style="padding-top:15px">
                                   <asp:Label ID="lblMsg" runat="server"  Text="Processed" ForeColor="Red" Font-Size="20px" Visible="false"></asp:Label>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </center>
          
           
            <table width="100%" id="pnlbutton" runat="server" visible="false">
                <tr>
                    <td width="80%"></td>
                    <td align="right">
                        <table>
                            <tr>

                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnExcel_Click" />
                                </td>

                            </tr>
                        </table>
                        </td>
                </tr>
            </table>
            <br />
            <br />
            <center>
                  <asp:Panel ID="pnlContents" runat="server" Width="100%">
                <table runat="server" id="tblLeaveCalculation" visible="false" width="85%">
                    <tr>
                        <td>
                            <asp:GridView ID="grdLeaveCalculation" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                                GridLines="None" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                                EmptyDataText="No Records Found" OnRowDataBound="grdLeaveCalculation_RowDataBound" OnDataBound="grdLeaveCalculation_DataBound">
                                <HeaderStyle Font-Bold="False" />
                                <PagerStyle CssClass="pgr"></PagerStyle>
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="10px"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SF_Code" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSFCode" runat="server" Text='<%#Eval("Sf_Code")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="FieldForce Name" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSf_Name" runat="server" SkinID="TxtBxAllowSymb" widht="220px" MaxLength="150"
                                                Text='<%# Bind("Sf_Name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="250px"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="HQ" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSf_HQ" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("sf_hq") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="160px"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Designation" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesignation" runat="server" SkinID="TxtBxAllowSymb" Text='<%# Bind("sf_Designation_Short_Name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="160px"></ItemStyle>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Employee ID" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsf_emp_id" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("sf_emp_id") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="10px"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("Fieldforce_Type") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="10px"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Joining Date">
                                        <ItemStyle HorizontalAlign="Left" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSf_Joining_Date" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("sf_joining_date") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Confirmation Date">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSF_DOW" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("SF_DOW") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CL Count">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCL_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("CL_Count") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SL Count">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSL_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("SL_Count") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="LWP Count" Visible="false">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLWP_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("LWP_Count") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ML Count" Visible="false">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblML_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("ML_Count") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PL Balance">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblExPL_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("PL_Balance") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="FieldWork Days">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFW_Days" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("FW_Days") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PL Calcualated Days">
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPL_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text='<%# Bind("PL_Count") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PL Carry Forward" >
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalPL_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text=''></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Actual PL Carry Forward" >
                                        <ItemStyle HorizontalAlign="Center" Width="120px"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblActualPL_Count" runat="server" SkinID="TxtBxAllowSymb" MaxLength="150" Text=''></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                </Columns>
                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnUpdate" CssClass="BUTTON" runat="server" Width="70px" Height="25px" OnClick="btnUpdate_Click"
                                Text="Update" />
                        </td>
                    </tr>
                </table>
                      </asp:Panel>
            </center>
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../Images/loader.gif" alt="" />
            </div>
        </div>
    </form>
</body>
</html>
