<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpt_Not_At_All_Prom_Prod_Zoom.aspx.cs" Inherits="MasterFiles_AnalysisReports_rpt_Not_At_All_Prom_Prod_Zoom" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link type="text/css" rel="stylesheet" href="../../css/Report.css" />
        <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlContents.ClientID %>");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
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
    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
      <br />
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
                                       OnClientClick="return PrintPanel();" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                         />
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
            <br />
            <asp:Panel ID="pnlContents" runat="server">
            <div align="center">
                    <asp:Label ID="lblHead" runat="server" Text="Not at all Promoted "
                        Font-Underline="True" Font-Bold="True" ForeColor="Green" Font-Size="12pt"></asp:Label>
                    <br />
                    <asp:Label ID="lblsubhead" runat="server" Font-Underline="True" Visible="false" Font-Bold="True"
                        Font-Size="9pt"></asp:Label>
                </div>
                <br />
                          <asp:GridView ID="grdDoctor" runat="server" AutoGenerateColumns="false" CssClass="mGrid" EmptyDataText="No Records Found" 
                        OnRowDataBound="grdDoctor_RowDataBound" BorderWidth="1" HeaderStyle-BackColor="#0097AC"
                        Font-Size="8pt" HorizontalAlign="Center"
                        Width="85%">
                        <HeaderStyle BackColor="#0097AC" ForeColor="White" BorderWidth="1" />
                        <RowStyle BorderWidth="1" />
                        
                        <Columns>
                        
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-BackColor="#0097AC" ItemStyle-HorizontalAlign="Center">
                                <ControlStyle Width="40%" />                             
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text="<%#  ((GridViewRow)Container).RowIndex + 1 %>"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product Code" HeaderStyle-BackColor="#0097AC"
                                ItemStyle-HorizontalAlign="Left" Visible="false">
                                <ControlStyle Width="90%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblProdCode" HeaderStyle-BackColor="#0097AC" runat="server" Text='<%# Bind("Product_Code_SlNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                               <asp:TemplateField HeaderStyle-BackColor="#0097AC" 
                                HeaderText="FieldForce Name" ItemStyle-HorizontalAlign="Left">
                                <ControlStyle Width="90%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblSfname" runat="server" Text='<%# Bind("sf_name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#0097AC" 
                                HeaderText="HQ" ItemStyle-HorizontalAlign="Left">
                                <ControlStyle Width="90%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblHQ" runat="server" Text='<%# Bind("sf_hq") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             
                            <asp:TemplateField HeaderStyle-BackColor="#0097AC" HeaderText="Desig."
                                ItemStyle-HorizontalAlign="Left">
                                <ControlStyle Width="60%" />
                                <ItemTemplate>
                                    <asp:Label ID="lbldesig" runat="server" Text='<%# Bind("sf_Designation_Short_Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="#0097AC" 
                                HeaderText="Product Name" ItemStyle-HorizontalAlign="Left">
                                <ControlStyle Width="40%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblProd" runat="server" Text='<%# Bind("Product_Detail_Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        
                          
                             <asp:TemplateField HeaderStyle-BackColor="#0097AC" 
                                HeaderText="Last Promoted Dt" ItemStyle-HorizontalAlign="Left">
                                <ControlStyle Width="90%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblVisit" runat="server" ForeColor="Red"  ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                         <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                        BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                        VerticalAlign="Middle" />
                    </asp:GridView>
                    </asp:Panel>
    </center>
    </div>
    </form>
</body>
</html>
