<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptDCRCount_New.aspx.cs"
    Inherits="Reports_DCRCount_rptDCRCount_New" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>DCR Count</title>
    <link type="text/css" rel="Stylesheet" href="../../../css/rptMissCall.css" />
    <style>
        .tr_det_head
        {
            font-family: Verdana;
            color: White;
            font-size: 9pt;
            height: 22px;
            font-weight: bold;
            font-family: Calibri;
            background: #0097AC;
            border-color: Black;
        }
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script language="Javascript" type="text/javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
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
        <center>
            <br />
            <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPrint_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                         />
                                </td>
                                <td>
                                    <asp:Button ID="btnPDF" runat="server" Text="PDF" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPDF_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent()" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlContents" runat="server">
                <div align="center">
                    <asp:Label ID="lblHead" runat="server" Text="DCR Count -  View for the Period " Font-Underline="True"
                        Font-Bold="True" Font-Size="Small"></asp:Label>
                    <br />
                    <asp:Label ID="LblForceName" runat="server" Font-Underline="True" Font-Bold="True"
                        Font-Size="Small"></asp:Label>                          
                    <br />
                    <asp:Label ID="lblDcrCount" Style="color: red" Font-Underline="True" runat="server"
                        Font-Bold="True" Font-Size="Small"></asp:Label>
                </div>
                <br />
                <asp:Table ID="tbl" runat="server" BorderStyle="Solid" BorderWidth="1" GridLines="Both"
                    Width="95%">
                </asp:Table>
                <asp:GridView ID="GvDcrCount" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                    OnRowDataBound="GvDcrCount_RowDataBound" EmptyDataText="No Records Found">
                    <HeaderStyle BorderWidth="1" Font-Names="Verdana" Font-Size="8pt" />
                    <RowStyle BorderWidth="1" Font-Names="Verdana" Font-Size="8pt" />
                    <Columns>
                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="40"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="90%"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="Month" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="40"
                    HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                    <ControlStyle Width="90%"></ControlStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblMonth" ForeColor="Red" runat="server" Text='<%# Bind("Date1") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
 
                        <asp:TemplateField HeaderText="SF_Code" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="40"
                            Visible="false" HeaderStyle-CssClass="" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="90%"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblSfcode" runat="server" Visible="false" Text='<%# Bind("sf_Code") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Field Force Name" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="40" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="220px"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblSf_Name" runat="server" Text='<%# Bind("sf_Name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="HQ" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="40" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="220px"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblSf_Hq" runat="server" Text='<%# Bind("Sf_HQ") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Designation" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="40" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="90px"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDesg" runat="server" Text='<%# Bind("sf_Designation_Short_Name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                             <asp:TemplateField HeaderText="DOJ" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="40" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="100px"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDOJ" runat="server" Text='<%# Bind("Sf_Joining_Date") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Employee Code" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="20" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="100px"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblSf_Employee" runat="server" Text='<%# Bind("sf_Emp_Id") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Last DCR Date" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="40"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="90%"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblLast_DCR_Date" runat="server" Text='<%# Bind("activity_date") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="DCR Count" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="40"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="90%"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblDCR_Count" runat="server" Text='<%# Bind("Count_value") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Approval Pending Dates" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="550" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White" Visible="false">
                            <ControlStyle Width="90%"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblApproval_Pending_Dates" runat="server" Text='<%# Bind("Pendind_date") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="desig_color" ItemStyle-HorizontalAlign="Left" Visible="false"
                            ItemStyle-Width="40" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="90%"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldesig_color" Visible="false" Text='<%# Bind("desig_color") %>'
                                    runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reporting_To_SF" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-Width="40" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ControlStyle Width="220px"></ControlStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblReporting" Text='<%# Bind("Reporting_To_SF") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                     <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" BorderStyle="Solid"
                                            BorderWidth="2" Font-Bold="True" ForeColor="Black" Height="5px" HorizontalAlign="Center"
                                            VerticalAlign="Middle" />
                </asp:GridView>
            </asp:Panel>
        </center>
    </div>
    </form>
</body>
</html>
