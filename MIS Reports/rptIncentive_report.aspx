<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptIncentive_report.aspx.cs" Inherits="MIS_Reports_rptIncentive_report" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
 <link type="text/css" rel="stylesheet" href="../css/Report.css" />
<script src="../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script src="../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
 
    <script language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
     <script type="text/javascript">
         $(function () {
             $('#btnExcel').click(function () {
                 //var url = 'data:application/vnd.ms-excel.sheet.binary.macroEnabled.12,' + encodeURIComponent($('#pnlContents').html())
                 var url = 'data:application/vnd.ms-excel;charset=utf-8,' + encodeURIComponent($('#pnlContents').html())
                 location.href = url;


              
                 //csv = []
                 //rows = $('#exceltable tr');
                 //for (i = 0; i < rows.length; i++) {
                 //    cells = $(rows[i]).find('td,th');
                 //    csv_row = [];
                 //    for (j = 0; j < cells.length; j++) {
                 //        txt = cells[j].innerText;
                 //        csv_row.push(txt.replace(",", "-"));
                 //    }
                 //    csv.push(csv_row.join(","));
                 //}
                 //output = csv.join("\n")
                 //var textToSave = output;
                 //var textToSaveAsBlob = new Blob([textToSave], { type: "text/plain" });
                 //var textToSaveAsURL = window.URL.createObjectURL(textToSaveAsBlob);
                 //var fileNameToSaveAs = "something.csv";
                 //var downloadLink = document.createElement("a");
                 //downloadLink.download = fileNameToSaveAs;

                 //downloadLink.innerHTML = "Download File";

                 //downloadLink.href = textToSaveAsURL;
                 //downloadLink.onclick = destroyClickedElement;
                 //function destroyClickedElement(event) {
                 //    document.body.removeChild(event.target);
                 //}
                 //downloadLink.style.display = "none";
                 //document.body.appendChild(downloadLink);


                 //downloadLink.click();

                 return false
             })
         })
    </script>
    <style type="text/css">
        .rptCellBorder
        {
            border: 1px solid;
            border-color :#999999;
        }
        
        .remove  
  {
    text-decoration:none;
  }
    </style>

</head>
<body>
    <form id="form1" runat="server">
    <div>
    
     <asp:Panel ID="pnlbutton" runat="server">
            <table width="100%">
                <tr>
                <td width="20%"></td>
                    <td width="80%" align="center" >
                    <asp:Label ID="lblHead" Text="Incentive Report" ForeColor="#794044" Font-Names="Verdana" Font-Size="14px" Font-Underline="true" Font-Bold="true"  
                runat="server"></asp:Label>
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
    </div>
    <asp:Panel ID="pnlContents" runat="server" Width="100%">
    <div>
        <div align="center">
            <%--<asp:Label ID="lblHead" Text="Product Exposure Analysis" SkinID="lblMand" Font-Underline="true"
                runat="server"></asp:Label>--%>
        </div>
        <div>
                <table width="100%" align="center">
                    <tr>
                    <td width="3.5%"></td>
                        <td align="left">
                            <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblRegionName" runat="server" Font-Names="Verdana" Font-Size="12px" ForeColor="Red" Font-Bold="true" ></asp:Label>
                        </td>
                       
                        <%--<td align="left">
                            <asp:Label ID="lblIDMonth" Text="Month :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblMonth" runat="server" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblIDYear" Text="Year :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblYear" runat="server" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left">
                        <asp:Label ID="lblprd_name" Text="Territory Name :" runat="server" SkinID="lblMand" Visible="false"></asp:Label>
                            <asp:Label ID="lblname" runat="server" SkinID="lblMand" Font-Bold="true" Visible="false"></asp:Label>
                        </td>--%>
                    </tr>
                </table>
           </div>
            <br />
            <table width="100%" align="center" id="exceltable">
                <tbody>
                    <tr>
                        <td align="center">

                          <asp:Panel ID="Panel1" runat="server">
                                <table width="95%">
                                    <caption>
                                        <asp:GridView ID="grdDr" runat="server" Width="70%" HorizontalAlign="Center" EmptyDataText="No Records Found"
                                AutoGenerateColumns="false" GridLines="None" CssClass="mGrid" AlternatingRowStyle-CssClass="alt" OnRowDataBound="grdDr_RowDataBoud"
                               AllowSorting="True" RowStyle-Wrap="false" >
                                <HeaderStyle Font-Bold="False" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="sf_code" ItemStyle-HorizontalAlign="Left" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsfCode" runat="server" Text='<%#Eval("sf_code")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Level 3" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lbllevel3" runat="server" Text='<%#Eval("Reporting_To_leve3")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Level 2" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lbllevel2" runat="server" Text='<%#Eval("Reporting_To_leve2")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Level 1" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lbllevel1" runat="server" Text='<%#Eval("Reporting_To_leve1")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                       <asp:TemplateField HeaderText="Location" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsf_hq" runat="server"  Text='<%#Eval("sf_hq")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Employee Code" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsf_emp_id" runat="server" Text='<%#Eval("sf_emp_id")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fieldforce Name" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblforce" runat="server"  Text='<%#Eval("sf_name")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Designation" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldesg" runat="server" Text='<%#Eval("sf_Designation_Short_Name")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Month Name" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMonth_name" runat="server"  Text='<%#Eval("Month_name")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Working Days" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblworking_days" runat="server"  Text='<%#Eval("working_days")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="LEAVE DAYS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLeave_days" runat="server"  Text='<%#Eval("Leave_days")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                       <asp:TemplateField HeaderText="NFD DAYS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNFD_DAYS" runat="server"  Text='<%#Eval("NFD_DAYS")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="FWD DAYS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFWD_DAYS" runat="server"  Text='<%#Eval("FWD_DAYS")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="FDW DAYS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFDW_DAYS" runat="server"  Text='<%#Eval("FDW_DAYS")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="LISTED DOCTOR ALLS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLISTED_DOCTOR_CALLS" runat="server"  Text='<%#Eval("LISTED_DOCTOR_CALLS")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="CCP CALLS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCCP_Calls" runat="server"  Text='<%#Eval("CCP_Calls")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="CCP COVERAGE <br> ( % )" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCCP_COVERAGE" runat="server"  Text='<%#Eval("CCP_COVERAGE")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="UNLISTED DOC VISIT" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUNLISTED_DOC_VISIT" runat="server"  Text='<%#Eval("UNLISTED_DOC_VISIT")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="LDOC_CA" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblListedDOC_CallAveg" runat="server"  Text='<%#Eval("ListedDOC_CallAveg")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                      <asp:TemplateField HeaderText="TOTDOC CA" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTOTDOCTOR_CalAveg" runat="server"  Text='<%#Eval("TOTDOCTOR_CalAveg")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="DOC COVERAGE <br> ( % )" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDOC_COVERAGE" runat="server"  Text='<%#Eval("DOC_COVERAGE")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                         <asp:TemplateField HeaderText="DOC VF COVERAGE <br> ( % )" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDOC_VF_COVERAGE" runat="server"  Text='<%#Eval("DOC_VF_COVERAGE")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MISSED DOCS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMISSED_DOCS" runat="server"  Text='<%#Eval("MISSED_DOCS")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="CHEMIST VISIT" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCHEMIST_VISIT" runat="server"  Text='<%#Eval("CHEMIST_VISIT")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="UNLISTED CHEMIST VISIT" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUnlis_CHEMIST_VISIT" runat="server"  Text='<%#Eval("Unlis_CHEMIST_VISIT")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                     <asp:TemplateField HeaderText="LCHEM CA" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblListedCHEM_CalAveg" runat="server"  Text='<%#Eval("ListedCHEM_CalAveg")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   

                                     <asp:TemplateField HeaderText="TOTCHEM CA" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTOTCHEM_CalAveg" runat="server"  Text='<%#Eval("TOTCHEM_CalAveg")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="POB" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChem_Pob" runat="server"  Text='<%#Eval("Chem_Pob")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   
                                   
                                     <asp:TemplateField HeaderText="POB Count" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChem_pobcnt" runat="server"  Text='<%#Eval("Chem_pobcnt")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   
                                    <asp:TemplateField HeaderText="STK VISIT" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSTK_VISIT" runat="server"  Text='<%#Eval("STK_VISIT")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   


                                    <asp:TemplateField HeaderText="LSTK CalAveg" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblListedSTK_CalAveg" runat="server"  Text='<%#Eval("ListedSTK_CalAveg")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    
                                    <asp:TemplateField HeaderText="DOCTORS ADDED" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDOCTORS_ADDED" runat="server"  Text='<%#Eval("DOCTORS_ADDED")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                          <asp:TemplateField HeaderText="DOCTORS DELETED" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDOCTORS_DELETED" runat="server"  Text='<%#Eval("DOCTORS_DELETED")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Last Date Reported" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLast_Date_report" runat="server"  Text='<%#Eval("Last_Date_report")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                       <asp:TemplateField HeaderText="STATUS" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server"  Text='<%#Eval("Status")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="INCENTIVE" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncentive" runat="server"  Text='<%#Eval("Incentive")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="TOT VISIT DOC" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTOT_VISIT_DOC" runat="server"  Text='<%#Eval("TOT_VISIT_DOC")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TOT DOC" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTOTAL_DR_LIST" runat="server"  Text='<%#Eval("TOTAL_DR_LIST")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                                    </caption>
                                </table>
                            </asp:Panel>
                           <%-- <asp:Table ID="tbl"  runat="server" Style="border-collapse: collapse;  border: solid 1px Black;
                                 font-family: Calibri" Font-Size="8pt" GridLines="Both" Width="95%">
                            </asp:Table>--%>
                        </td>
                    </tr>
                </tbody>
            </table>  
            </div>      
    </asp:Panel>
    </form>
</body>
</html>