<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpDoctorProductBusinessView1.aspx.cs"
    EnableEventValidation="false" Inherits="MIS_Reports_rpDoctorProductBusinessView1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Doctor_Business_Valuewise_Entry_View</title>
    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
    <link rel="stylesheet" type="text/css" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/css/bootstrap.min.css">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.16/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.5.1/css/buttons.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css" />
    <script language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap4.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/dataTables.buttons.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/responsive/2.2.1/js/dataTables.responsive.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.flash.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/pdfmake.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/vfs_fonts.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.html5.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.print.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#tbSSBFS').DataTable({
                dom: 'Bfrtip',
                paging: false,
                searching: false,
                ordering: false,
                processing: true,
                info: false,
                buttons: []
            });
        });
    </script>
    <script type="text/javascript" src="http://malsup.github.io/jquery.blockUI.js"></script>
    <script type="text/javascript">
        function blockUI() {
            $('#docBusPrd').block({
                message: '<h1>Please Wait...</h1>',
                css: {
                    border: '3px solid #a00',
                    padding: '10px',
                    fontWeight: 'bold'
                }
            });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="scrptMGR" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="upnl" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="True">
        <ContentTemplate>
            <asp:Panel ID="pnlbutton" runat="server">
                <table width="100%">
                    <tr>
                        <td width="20%">
                        </td>
                        <td>
                        </td>
                        <td width="80%" align="center">
                            <asp:Label ID="lblProd" runat="server" Text="Listed Doctor Business Entry View" Font-Bold="True"
                                Font-Underline="True" ForeColor="#CC33FF" SkinID="lblMand"></asp:Label>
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
                                            OnClick="btnExcel_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                            BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                            OnClientClick="RefreshParent();" OnClick="btnClose_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <div>
                <center>
                    <br />
                    <br />
                </center>
                <center>
                    <asp:Panel ID="pnlContents" runat="server" Width="100%">
                        <div>
                            <div align="center">
                            </div>
                            <div>
                                <table width="80%">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="lblfieldname" runat="server" Font-Size="14px" Text="Fieldforce Name:"
                                                    Font-Bold="true"></asp:Label>
                                                <asp:Label ID="lblname" runat="server" SkinID="lblMand"></asp:Label>
                                                <br />
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="lblReport" runat="server" Font-Size="14px" Text="Report Based On:"
                                                    Font-Bold="true"></asp:Label>
                                                <asp:RadioButtonList ID="rbtnBased" RepeatDirection="Horizontal" runat="server" AutoPostBack="true"
                                                    OnSelectedIndexChanged="rbtnBased_SelectedIndexChanged" Onclick="blockUI();">
                                                    <asp:ListItem Value="1" Selected="True" Text=" LISTED DOCTOR BUISNESS VALUE&nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text=" BRANDWISE LISTED DOCTORS&nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                                    <asp:ListItem Value="3" Text=" LISTED DOCTORWISE BRAND"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <br />
                            <table id="docBusPrd" width="90%" align="center">
                                <tbody>
                                    <tr>
                                        <td align="center">
                                            <%--<asp:Table ID="tbl" runat="server" Style="border-collapse: collapse; border: solid 1px Black; font-family: Calibri"
                                                    Font-Size="8pt" GridLines="Both" Width="70%">
                                                </asp:Table>--%>
                                            <%--<asp:Repeater runat="server" ID="rowRepeaterLstDrTotBus" OnItemDataBound="rowRepeaterLstDrTotBus_ItemDataBound" Visible="false">
                                                    <HeaderTemplate>
                                                        <table id="tbSSBFS" class="table table-bordered tbSSBFS" style="width: 100%">
                                                            <thead>
                                                                <tr>
                                                                    <th rowspan="2">
                                                                        <asp:Label runat="server" ID="lblHSl_No" />
                                                                    </th>
                                                                    <th rowspan="2">
                                                                        <asp:Label runat="server" ID="lblListedDoctorName" Text="Listed Doctor Name" />
                                                                    </th>
                                                                    <th rowspan="2">
                                                                        <asp:Label runat="server" ID="lblCategory" Text="Category" />
                                                                    </th>
                                                                    <th rowspan="2">
                                                                        <asp:Label runat="server" ID="lblSpeciality" Text="Speciality" />
                                                                    </th>
                                                                    <th rowspan="2">
                                                                        <asp:Label runat="server" ID="lblSubarea" Text="Subarea" />
                                                                    </th>
                                                                    <asp:Repeater runat="server" ID="headerRepeater1">
                                                                        <ItemTemplate>
                                                                            <th colspan="1" style="text-align: center">
                                                                                <asp:Label runat="server" ID="lblMonthH" Text='<%# Eval("Period") %>' />
                                                                            </th>
                                                                        </ItemTemplate>
                                                                    </asp:Repeater>
                                                                    <th colspan="2">
                                                                        <asp:Label runat="server" ID="lblTotalSales" Text="Total" />
                                                                    </th>
                                                                </tr>
                                                                <tr>
                                                                    <asp:Repeater runat="server" ID="headerRepeater3">
                                                                        <ItemTemplate>
                                                                            <th>
                                                                                <asp:Label runat="server" ID="lblVal" Text="Val" />
                                                                            </th>
                                                                        </ItemTemplate>
                                                                    </asp:Repeater>
                                                                    <th>
                                                                        <asp:Label runat="server" ID="TotalVal" Text="Val" />
                                                                    </th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td>
                                                                <asp:Label runat="server" ID="lblSl_No" Text='<%# Container.ItemIndex + 1 %>' />
                                                            </td>
                                                            <td>
                                                                <asp:Label runat="server" ID="lblListedDrCode" Text='<%# Eval("ListedDrCode") %>' Visible="false" />
                                                                <asp:Label runat="server" ID="lblListedDr_Name" Text='<%# Eval("ListedDr_Name") %>' />
                                                            </td>
                                                            <td>
                                                                <asp:Label runat="server" ID="lblDoc_Cat_ShortName" Text='<%# Eval("Doc_Cat_ShortName") %>' />
                                                            </td>
                                                            <td>
                                                                <asp:Label runat="server" ID="lblDoc_Spec_ShortName" Text='<%# Eval("Doc_Spec_ShortName") %>' />
                                                            </td>
                                                            <td>
                                                                <asp:Label runat="server" ID="lblTerritory_Name" Text='<%# Eval("Territory_Name") %>' />
                                                            </td>
                                                            <asp:Repeater runat="server" ID="columnRepeater">
                                                                <ItemTemplate>
                                                                    <td>
                                                                        <asp:Label runat="server" ID="lblVal" Text='<%# Eval("Val") %>' />
                                                                    </td>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
                                                            <td>
                                                                <asp:Label runat="server" ID="lblTot_Value_Val" />
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                            <td>&nbsp;</td>
                                                            <td>&nbsp;</td>
                                                            <td>&nbsp;</td>
                                                            <td style="font-weight: bold;">Grand Total: </td>
                                                            <asp:Repeater runat="server" ID="columnRepeater1">
                                                                <ItemTemplate>
                                                                    <td>
                                                                        <asp:Label runat="server" ID="lblVal" Text='<%# Eval("Val") %>' />
                                                                    </td>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
                                                            <td>
                                                                <asp:Label runat="server" ID="lbltTot_Value_Val" />
                                                            </td>
                                                        </tr>
                                                        </table>
                                                    </FooterTemplate>
                                                </asp:Repeater>--%>
                                            <asp:GridView ID="gvLstDrTotBus" runat="server" CssClass="table table-bordered table-hover tbSSBFS"
                                                CellSpacing="0" AutoGenerateColumns="false" 
                                                EmptyDataText="No Records Found" Visible="false" ShowFooter="true" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sl No" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSlNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="Employee ID" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                           <asp:Label runat="server" ID="lblDoc_Cat_ShortName" Text='<%# Eval("Employee_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="SO Name" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDoc_Cat_ShortName" Text='<%# Eval("Sf_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="HQ" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDoc_Cat_ShortName" Text='<%# Eval("Sf_HQ") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Listed Doctor Name" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblListedDrCode" Text='<%# Eval("ListedDrCode") %>'
                                                                Visible="false" />
                                                            <asp:Label runat="server" ID="lblListedDr_Name" Text='<%# Eval("ListedDr_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDoc_Cat_ShortName" Text='<%# Eval("Doc_Cat_ShortName") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Speciality" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDoc_Spec_ShortName" Text='<%# Eval("Doc_Spec_ShortName") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="Qualification" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDoc_Cat_ShortName" Text='<%# Eval("Doc_Qua_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Subarea" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblTerritory_Name" Text='<%# Eval("Territory_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblJan" Text='<%# Eval("jan") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblFeb" Text='<%# Eval("feb") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblMar" Text='<%# Eval("mar") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblApr" Text='<%# Eval("apr") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblMay" Text='<%# Eval("may") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblJun" Text='<%# Eval("jun") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblJul" Text='<%# Eval("jul") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblAug" Text='<%# Eval("aug") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSep" Text='<%# Eval("sep") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblOct" Text='<%# Eval("oct") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblNov" Text='<%# Eval("nov") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDec" Text='<%# Eval("dec") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" HeaderText="Total">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblTotal" Text='<%# Eval("Total") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                                    VerticalAlign="Middle" />
                                            </asp:GridView>



                                            <asp:Repeater runat="server" ID="rowRepeaterP" OnItemDataBound="rowRepeaterP_ItemBound"
                                                Visible="false">
                                                <HeaderTemplate>
                                                    <table id="tbSSBFS" class="table table-bordered tbSSBFS" style="width: 100%">
                                                        <thead>
                                                            <tr>
                                                                <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblHSl_No" Text="Sl No" />
                                                                </th>
                                                                <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblHProduct_Detail_Name" Text="Brand Name" />
                                                                </th>
                                                               <%-- <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblHProduct_Sale_Unit" Text="Pack" />
                                                                </th>
                                                                 <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblErp_Code" Text="ERP Code" />
                                                                </th>--%>
                                                                <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblDoctor" Text="Doctor Name" />
                                                                </th>
                                                                <asp:Repeater runat="server" ID="headerRepeater1">
                                                                    <ItemTemplate>
                                                                        <th colspan="2" style="text-align: center">
                                                                            <asp:Label runat="server" ID="lblMonthH" Text='<%# Eval("Period") %>' />
                                                                        </th>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                                <th colspan="2">
                                                                    <asp:Label runat="server" ID="lblTotalSales" Text="Total" />
                                                                </th>
                                                            </tr>
                                                            <tr>
                                                                <asp:Repeater runat="server" ID="headerRepeater3">
                                                                    <ItemTemplate>
                                                                        <th>
                                                                            <asp:Label runat="server" ID="lblQty" Text="Qty" />
                                                                        </th>
                                                                        <th>
                                                                            <asp:Label runat="server" ID="lblVal" Text="Val" />
                                                                        </th>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                                <th>
                                                                    <asp:Label runat="server" ID="TotalQty" Text="Qty" />
                                                                </th>
                                                                <th>
                                                                    <asp:Label runat="server" ID="TotalVal" Text="Val" />
                                                                </th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblSl_No" />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblProduct_Detail_Code" Text='<%# Eval("Product_Brd_Code") %>'
                                                                Visible="false" />
                                                            <asp:Label runat="server" ID="lblProduct_Detail_Name" Text='<%# Eval("Product_Brd_Name") %>' />
                                                        </td>
                                                      <%--  <td>
                                                            <asp:Label runat="server" ID="lblProduct_Sale_Unit" Text='<%# Eval("Product_Sale_Unit") %>' />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblErp_Code" Text='<%# Eval("Sale_Erp_Code") %>' />
                                                        </td>--%>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblDrCode" Text='<%# Eval("ListedDrCode") %>' Visible="false" />
                                                            <asp:Label runat="server" ID="lblDrName" Text='<%# Eval("ListedDr_Name") %>' />
                                                        </td>
                                                        <asp:Repeater runat="server" ID="columnRepeater">
                                                            <ItemTemplate>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblQty" Text='<%# Eval("Qty") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblVal" Text='<%# Eval("Val") %>' />
                                                                </td>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblTot_Value_Qty" />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblTot_Value_Val" />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <tr>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                       <%-- <td>
                                                            &nbsp;
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>--%>
                                                          <td>
                                                            &nbsp;
                                                        </td>
                                                        <td style="font-weight: bold;">
                                                            Grand Total:
                                                        </td>
                                                        <asp:Repeater runat="server" ID="columnRepeater1">
                                                            <ItemTemplate>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblQty" Text='<%# Eval("Qty") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblVal" Text='<%# Eval("Val") %>' />
                                                                </td>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                        <td>
                                                            <asp:Label runat="server" ID="lbltTot_Value_Qty" Text="" />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lbltTot_Value_Val" Text="" />
                                                        </td>
                                                    </tr>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>



                                            <asp:Repeater runat="server" ID="rowRepeaterDr" OnItemDataBound="rowRepeaterDr_ItemDataBound"
                                                Visible="false">
                                                <HeaderTemplate>
                                                    <table id="tbSSBFS" class="table table-bordered tbSSBFS" style="width: 100%">
                                                        <thead>
                                                            <tr>
                                                                <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblHSl_No" Text="Sl No" />
                                                                </th>
                                                                <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblDoctor" Text="Doctor Name" />
                                                                </th>
                                                                <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblHProduct_Detail_Name" Text="Brand Name" />
                                                                </th>
                                                               <%-- <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblHProduct_Sale_Unit" Text="Pack" />
                                                                </th>
                                                                 <th rowspan="2">
                                                                    <asp:Label runat="server" ID="lblErp_Code" Text="ERP Code" />
                                                                </th>--%>
                                                                <asp:Repeater runat="server" ID="headerRepeater1">
                                                                    <ItemTemplate>
                                                                        <th colspan="2" style="text-align: center">
                                                                            <asp:Label runat="server" ID="lblMonthH" Text='<%# Eval("Period") %>' />
                                                                        </th>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                                <th colspan="2">
                                                                    <asp:Label runat="server" ID="lblTotalSales" Text="Total" />
                                                                </th>
                                                            </tr>
                                                            <tr>
                                                                <asp:Repeater runat="server" ID="headerRepeater3">
                                                                    <ItemTemplate>
                                                                        <th>
                                                                            <asp:Label runat="server" ID="lblQty" Text="Qty" />
                                                                        </th>
                                                                        <th>
                                                                            <asp:Label runat="server" ID="lblVal" Text="Val" />
                                                                        </th>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                                <th>
                                                                    <asp:Label runat="server" ID="TotalQty" Text="Qty" />
                                                                </th>
                                                                <th>
                                                                    <asp:Label runat="server" ID="TotalVal" Text="Val" />
                                                                </th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblSl_No" />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblDrCode" Text='<%# Eval("ListedDrCode") %>' Visible="false" />
                                                            <asp:Label runat="server" ID="lblDrName" Text='<%# Eval("ListedDr_Name") %>' />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblProduct_Detail_Code" Text='<%# Eval("Product_Code") %>'
                                                                Visible="false" />
                                                            <asp:Label runat="server" ID="lblProduct_Detail_Name" Text='<%# Eval("Product_Brd_Name") %>' />
                                                        </td>
                                                       <%-- <td>
                                                            <asp:Label runat="server" ID="lblProduct_Sale_Unit" Text='<%# Eval("Product_Sale_Unit") %>' />
                                                        </td>
                                                          <td>
                                                            <asp:Label runat="server" ID="lblErp_Code" Text='<%# Eval("Sale_Erp_Code") %>' />
                                                        </td>--%>
                                                        <asp:Repeater runat="server" ID="columnRepeater">
                                                            <ItemTemplate>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblQty" Text='<%# Eval("Qty") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblVal" Text='<%# Eval("Val") %>' />
                                                                </td>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblTot_Value_Qty" />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblTot_Value_Val" />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <tr>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                       <%-- <td>
                                                            &nbsp;
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>--%>
                                                          <td>
                                                            &nbsp;
                                                        </td>
                                                        <td style="font-weight: bold;">
                                                            Grand Total:
                                                        </td>
                                                        <asp:Repeater runat="server" ID="columnRepeater1">
                                                            <ItemTemplate>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblQty" Text='<%# Eval("Qty") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:Label runat="server" ID="lblVal" Text='<%# Eval("Val") %>' />
                                                                </td>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                        <td>
                                                            <asp:Label runat="server" ID="lbltTot_Value_Qty" Text="" />
                                                        </td>
                                                        <td>
                                                            <asp:Label runat="server" ID="lbltTot_Value_Val" Text="" />
                                                        </td>
                                                    </tr>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </asp:Panel>
                </center>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnPrint" />
            <asp:PostBackTrigger ControlID="btnExcel" />
            <asp:PostBackTrigger ControlID="btnClose" />
        </Triggers>
    </asp:UpdatePanel>
    </form>
</body>
</html>
