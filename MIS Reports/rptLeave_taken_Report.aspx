<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptLeave_taken_Report.aspx.cs" Inherits="MIS_Reports_rptLeave_taken_Report" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../css/Report.css" />
    <script src="../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <%--<script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                return false
            })
        })
    </script>--%>
    <script type="text/javascript">
    $(function () {
        $('#btnExcel').click(function () {
            var content = $('#pnlContents').html();
            var blob = new Blob([content], {
                type: "application/vnd.ms-excel"
            });

            var link = document.createElement("a");
            link.href = URL.createObjectURL(blob);
            link.download = "Report.xls"; // You can name your file here
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            return false;
        });
    });
</script>

    <style type="text/css">
        .box
        {
            background: #FFFFFF;
            border: 2px solid #FC8EAC;
            border-radius: 8px;
        }
        
        .box2
        {
            background: #FFFFFF;
            border: 2px solid #7E8D29;
            border-radius: 8px;
        }
        
    
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <br />
        <center>
        <asp:Panel ID="pnlbutton" runat="server">
        
            <table width="100%">
                <tr>
                    <td width="40%">
                    </td>
                 
                   <%-- <td width="40%" align="left">
                        <asp:Label ID="lblHead" runat="server" Text="Leave Taken" Font-Size="14px" Font-Underline="true"
                            Font-Bold="true" ForeColor="Magenta"></asp:Label>
                    </td>--%>
                   
                    <td align="right" >
                        <table >
                            <tr>
                                <td >
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPrint_Click" />
                                </td>
                                <td >
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px" />
                                </td>
                                <td >
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent();" OnClick="btnClose_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        </center>
        <asp:Panel ID="pnlContents" runat="server">

            <center>
                <div align="center">
                
                        <asp:Label ID="lblHead" runat="server" Text="Leave Taken" Font-Size="14px" Font-Underline="true"
                            Font-Bold="true" ForeColor="Magenta"></asp:Label>
         </div>

            </center>

         <div align="center">
                <table width="100%" align="center">
                    <tr>
                    <td width="10%"></td>
                        <td align="left">
                            <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblRegionName" runat="server" Font-Names="Verdana" Font-Size="12px" ForeColor="Red" Font-Bold="true" ></asp:Label>
                        </td>
                       
                      
                    </tr>
                </table>
           </div>
        <center>
            
                <table width="100%">
                    <tr>
                        
                  
                        <td align="center" style="display: inline">
                            <div align="center" >
                                
                            </div>
                            <asp:GridView ID="grdleave" runat="server" Width="80%" HorizontalAlign="Center" 
                                RowStyle-Wrap="false" EmptyDataText="No Records Found" AutoGenerateColumns="false" Font-Names="calibri"
                                GridLines="None" CssClass="mGrid" OnRowDataBound="grdleave_RowDataBound" AlternatingRowStyle-CssClass="alt">
                                <HeaderStyle Font-Bold="False" />
                                
                               <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>

                                 <asp:TemplateField HeaderText="S.No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                   <asp:TemplateField HeaderText="sf_code" HeaderStyle-HorizontalAlign="Center" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsf_code" runat="server" Text='<%#  Eval("sf_Code") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                       <asp:TemplateField HeaderText="BU" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiv_name" runat="server" ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fieldforce Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsf_name" runat="server" Text='<%#  Eval("sf_name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="HQ" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblhq" runat="server" Text='<%#  Eval("sf_hq") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Designation" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldesig" runat="server" Text='<%#  Eval("sf_designation_short_name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Employee Code" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblemp_id" runat="server" Text='<%#  Eval("sf_emp_id") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Position No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblposition_No" runat="server" Text='<%#  Eval("SF_Per_City_Pincode") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SL" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSL" runat="server" Text='<%#  Eval("SL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CL" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCL" runat="server" Text='<%#  Eval("CL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PL" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPL" runat="server" Text='<%#  Eval("PL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="ML" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblML" runat="server" Text='<%#  Eval("ML") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="LWP" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLWP" runat="server" Text='<%#  Eval("LWP") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Leave Taken Dates" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblleave_taken_dates" runat="server" Text='<%#  Eval("leave_taken_dates") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Color" HeaderStyle-HorizontalAlign="Center" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblcolor" runat="server" Text='<%#  Eval("Desig_Color") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" BorderStyle="Solid"
                                    BorderWidth="2" Font-Bold="True" ForeColor="Black" Height="5px" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </center>
    </div>
    </form>
</body>
</html>

