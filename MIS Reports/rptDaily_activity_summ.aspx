<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptDaily_activity_summ.aspx.cs" Inherits="MIS_Reports_rptDaily_activity_summ" %>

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

        <script language="javascript" type="text/javascript">
            function popUp(SF_Code, date, div_code, activity_type, NCA_Remarks, NCA, Halfday_Nca) {
                strOpen = "/MasterFiles/Reports/rptDCRViewApprovedDetails.aspx?sf_code=" + SF_Code + "&date=" + date + "&div_code=" + div_code + "&Type="+activity_type+ "&NCA_Remarks="+NCA_Remarks+ "&NCA="+NCA+ "&Halfday_Nca=" +Halfday_Nca+ "&Dailysumm=Dailysumm",
             window.open(strOpen, 'popWindow', 'toolbar=0,scrollbars=1,location=0,statusbar=1,menubar=0,resizable=1,width=800,height=600,left = 0,top = 0');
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
                 
                    <td width="40%" align="left">
                        <%--<asp:Label ID="lblHead" runat="server" Text="Daily Activity Summary" Font-Size="14px" Font-Underline="true"
                            Font-Bold="true" ForeColor="Magenta"></asp:Label>--%>
                    </td>
                   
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

                          <asp:Label ID="lblHead" runat="server" Text="Daily Activity Summary" Font-Size="14px" Font-Underline="true"
                            Font-Bold="true" ForeColor="Magenta"></asp:Label>
                   </div>

              </center>

         <div align="center">
                
                            <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblRegionName" runat="server" Font-Names="Verdana" Font-Size="12px" ForeColor="Red" Font-Bold="true" ></asp:Label>
                   
           </div>
        <center>
          
                <table width="100%">
                      <tbody>
                    <tr>
                        
                  
                        <td align="center" style="display: inline">
                         
                               <asp:Panel ID="Panel1" runat="server">
                                <table width="95%">
                                    <caption>
                            <asp:GridView ID="grddr" runat="server" Width="75%" HorizontalAlign="Center" HeaderStyle-Wrap="false" RowStyle-HorizontalAlign="Center"
                                RowStyle-Wrap="false" EmptyDataText="No Records Found" AutoGenerateColumns="false" Font-Names="calibri"
                                GridLines="None" CssClass="mGrid" OnRowDataBound="grddr_RowDataBound" BorderWidth="1" AlternatingRowStyle-CssClass="alt">
                                <HeaderStyle Font-Bold="False" />
                                
                              <HeaderStyle Font-Bold="False" />
                                            <PagerStyle CssClass="pgr" />
                                            <SelectedRowStyle BackColor="BurlyWood" />
                                            <AlternatingRowStyle CssClass="alt" />
                                            <RowStyle HorizontalAlign="left" VerticalAlign="Middle" Font-Size="11px" Font-Names="calibri" />
                                <Columns>

                                 <asp:TemplateField HeaderText="S.No">
                                           <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                       <asp:TemplateField HeaderText="BU" HeaderStyle-HorizontalAlign="Center">
                                             <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiv_name" runat="server" ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                  
                                    <asp:TemplateField HeaderText="Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnday" runat="server" Value='<%#  Eval("dayy") %>' />
                                          <%--  <asp:Label ID="lbldate" runat="server" Text='<%#  Eval("date") %>'></asp:Label>--%>

                                              <asp:LinkButton ID="lbldate" runat="server" CausesValidation="False" Text='<%#  Eval("date") %>'
                                            Font-Bold="true" OnClientClick='<%# "return popUp(\"" + Eval("sf_code") + "\",\"" + Eval("date")  + "\",\"" + Eval("div_code")  + "\",\"" + Eval("activity_type")  + "\",\"" + Eval("NCA_Remarks")  + "\",\"" + Eval("NCA")  + "\",\"" + Eval("Halfday_Nca")  + "\");" %>'>
                                        </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Day" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDay" runat="server" Text='<%#  Eval("Day") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Location Planned" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbllocation_planned" runat="server" Text='<%#  Eval("location_planned") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="Worked with Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">--%>
                                      <asp:TemplateField HeaderText="Planned work with Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbllocation_Workedwith" runat="server" Text='<%#  Eval("location_workedwith") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Submit Mode" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                            <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblsubmit_mode" runat="server" Text='<%#  Eval("submit_mode") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   <%-- <asp:TemplateField HeaderText="Location Worked" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">--%>
                                     <asp:TemplateField HeaderText=" Actual Location worked" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblocation_wrkd" runat="server" Text='<%#  Eval("location_wrked") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Submitted Date" HeaderStyle-HorizontalAlign="Center">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubm" runat="server" Text='<%#  Eval("Submitted_date") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Activity Type" HeaderStyle-HorizontalAlign="Center">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblactivity_type" runat="server" Text='<%#  Eval("activity_type") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    

                                     <asp:TemplateField HeaderText="CCP Calls" HeaderStyle-HorizontalAlign="Center">
                                           <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblccp_calls" runat="server" Text='<%#  Eval("ccp_calls_new") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="CCP ( % )" HeaderStyle-HorizontalAlign="Center">
                                            <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblccp_percentage" runat="server" Text='<%#  Eval("ccp_percentage_new") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Listed <br> Dr Calls" HeaderStyle-HorizontalAlign="Center">
                                          <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbldr_met" runat="server" Text='<%#  Eval("dr_met") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="UnListed <br> Dr Calls" HeaderStyle-HorizontalAlign="Center" >
                                            <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUnlistdr_met" runat="server" Text='<%#  Eval("Unlistdr_met") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Dr Total" HeaderStyle-HorizontalAlign="Center" >
                                           <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbltot_dr_met" runat="server" Text='<%#  Eval("tot_dr_met") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <%--  <asp:TemplateField HeaderText="Chemist <br> Calls" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblchem_met" runat="server" Text='<%#  Eval("chem_met") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                       <asp:TemplateField HeaderText="Chem listed" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                             <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblChem_listed" runat="server" Text='<%#  Eval("Chem_listed") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Chem <br>Unlisted" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                              <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblchem_unlisted" runat="server" Text='<%#  Eval("chem_unlisted") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Chem Total" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                              <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblChem_total" runat="server" Text='<%#  Eval("Chem_total") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                         <asp:TemplateField HeaderText="Dr POB" HeaderStyle-HorizontalAlign="Center" >
                                               <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDr_Pob" runat="server" Text='<%#  Eval("Dr_Pob") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                       <asp:TemplateField HeaderText="Chemist <br> POB" HeaderStyle-HorizontalAlign="Center" >
                                             <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblChem_Pob" runat="server" Text='<%#  Eval("Chem_Pob") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Chem <br> POB Count" HeaderStyle-HorizontalAlign="Center" >
                                            <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblChem_pobcnt" runat="server" Text='<%#  Eval("Chem_pobcnt") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <%--  <asp:TemplateField HeaderText="Stockist <br> Count" HeaderStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockist_cnt" runat="server" Text='<%#  Eval("Stockist_cnt") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                      <asp:TemplateField HeaderText="Stockist listed" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockist_listed" runat="server" Text='<%#  Eval("Stockist_listed") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Stockist <br>Unlisted" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                            <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockist_unlisted" runat="server" Text='<%#  Eval("Stockist_unlisted") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Stockist Total" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                            <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockist_total" runat="server" Text='<%#  Eval("Stockist_total") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="NCA" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                           <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNCA" runat="server" Text='<%#  Eval("NCA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--   <asp:TemplateField HeaderText="Joint Work" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >--%>
                                      <asp:TemplateField HeaderText="Actual Joint work" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" >
                                             <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="center">
                                        </ItemStyle>
                                      <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></HeaderStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbljoint_wrk" runat="server" Text='<%#  Eval("joint_wrk_code_new") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                                <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" BorderStyle="Solid"
                                    BorderWidth="2" Font-Bold="True" ForeColor="Black" Height="5px" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                                         </caption>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                           </tbody>
                </table>
              </center>
            </asp:Panel>
      
    </div>
    </form>
</body>
</html>


