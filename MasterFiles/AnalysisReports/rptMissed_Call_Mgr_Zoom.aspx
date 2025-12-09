<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptMissed_Call_Mgr_Zoom.aspx.cs" Inherits="AnalysisReports_rptMissed_Call_Mgr_Zoom" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>rptRemarks</title>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>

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
        <asp:Panel ID="pnlbutton" runat="server">
            <table width="60%">
                <tr>
                    <td width="80%"></td>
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
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px" />
                                </td>

                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent();" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
          <center>
        <asp:Panel ID="pnlContents" runat="server" Width="70%">
          
                <asp:Label ID="lblHead" SkinID="lblMand" Font-Underline="true" runat="server"></asp:Label>
            <br /> 
                <br />
                <asp:GridView ID="grdRemarks" runat="server" Width="80%" HorizontalAlign="Center"
                    BorderStyle="Solid" BorderWidth="1" AutoGenerateColumns="false" Font-Size="9pt"
                    EmptyDataText="No Data found for View" CssClass="mGridImg" AlternatingRowStyle-CssClass="alt">
                    <HeaderStyle Font-Bold="False" />
                    <PagerStyle CssClass="pgr"></PagerStyle>
                    <SelectedRowStyle BackColor="BurlyWood" />
                    <HeaderStyle BorderStyle="Solid" />
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="S.No"
                            ItemStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblSNo" runat="server" Text='<%# ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ListeddrCode" Visible="false" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC"
                            HeaderStyle-BorderColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstcode" runat="server" Text='<%# Eval("ListedDrCode") %>'
                                    HeaderStyle-BackColor="#0097AC" HeaderStyle-ForeColor="White"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Uni Number" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstuni" runat="server" Text='<%# Eval("Uni_Number") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Doctor Name" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstname" runat="server" Text='<%# Eval("listeddr_name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstcat" runat="server" Text='<%# Eval("Category") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Speciality" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstspec" runat="server" Text='<%# Eval("Speciality") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Qualification" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstqua" runat="server" Text='<%# Eval("Qualification") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Class" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstClass" runat="server" Text='<%# Eval("Class") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Territory Name" HeaderStyle-HorizontalAlign="Center"
                            HeaderStyle-BackColor="#0097AC" HeaderStyle-BorderColor="Black"
                            HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbllstter" runat="server" Text='<%# Eval("Territory_name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                        BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                        Width="80%" VerticalAlign="Middle" />
                </asp:GridView>
             
        </asp:Panel>
        </center>
    </form>
</body>
</html>
