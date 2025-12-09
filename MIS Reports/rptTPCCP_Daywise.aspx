<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptTPCCP_Daywise.aspx.cs" Inherits="MIS_Reports_rptTPCCP_Daywise" %>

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
     <script type="text/javascript">
         $(function () {
             $('#btnExcel').click(function () {
                 var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                 location.href = url
                 return false
             })
         })
    </script>

       <script type="text/javascript">
           var popUpObj;
           function showModalPopUp(sfcode, sf_name, day, div_code) {
               popUpObj = window.open("rptTPCCP_View2.aspx?sf_code=" + sfcode + "&sf_name=" + sf_name + "&day=" + day + "&div_code=" + div_code,
     "_blank",
    "ModalPopUp," +
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=700," +
    "height=500," +
    "left = 0," +
    "top=0"
    );
               popUpObj.focus();
               //LoadModalDiv();

               $(popUpObj.document.body).ready(function () {

                   //  var ImgSrc = "../E-Report_DotNet/Images/loading/loading47.gif";

                   //  var ImgSrc = "http://i.imgur.com/KUJoe.gif";

                   var ImgSrc = "https://s10.postimg.org/4i4mt6p3t/loading_23_ook.gif"

                   // var ImgSrc = "https://s9.postimg.org/lr9knv0of/loading_Square.gif";


                   $(popUpObj.document.body).append('<div><p style="color:red; width:180px; margin:0 auto;">Loading Please Wait ....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:400px; height: 300px;position: fixed;top: 10%;left: 15%;"  alt="" /></div>');

                   // $(popUpObj.document.body).append('<div><p>Loading Please Wait ....</p></div><div class="preload"> <img src="http://i.imgur.com/KUJoe.gif" style=" width: 100px; height: 100px;position: fixed;top: 50%;left: 50%;"></div>');
               });
           }
        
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
        
        .GridStyle
{
    border: 6px solid rgb(217, 231, 255);
    background-color: White;
    font-family: arial;
    font-size: 11px;
    border-collapse: collapse;
    margin-bottom: 0px;
}
.GridStyle tr
{
    border: 1px solid rgb(217, 231, 255);
    color: Black;
    height: 10px;
}
/* Your grid header column style */
.GridStyle th
{
    background-color: rgb(217, 231, 255);
    border: none;
    text-align: left;
    font-weight: bold;
    font-size: 15px;
    padding: 4px;
    color:Black;
}
/* Your grid header link style */
.GridStyle tr th a,.GridStyle tr th a:visited
{
        color:Black;
}
.GridStyle tr th, .GridStyle tr td table tr td
{
    border: none;
}

.GridStyle td
{
    border-bottom: 1px solid rgb(217, 231, 255);
    padding: 2px;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
     <div>

        <asp:Panel ID="pnlbutton" runat="server">
        <table width="100%">
            <tr>
            <td width="20%"></td><td></td>
                <td width="80%" align="center" >
                <asp:Label ID="lblccp" runat="server" Text="CCP - Daywise" Font-Size="18px" Font-Underline="true" Font-Bold="true" ForeColor="Magenta"></asp:Label>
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
        <br />
    </asp:Panel>

    <center>
    <table >
  <tr align="center">
  
              <td align="center" >
               <asp:Label ID="lblfieldname" runat="server" Font-Size="14px" Text="Fieldforce Name:" ></asp:Label>
               <asp:Label ID="lblname" runat="server" Font-Bold="true" Font-Size="16px" ForeColor="#C36241"></asp:Label>
              </td>
                    </tr>
    </table>
    <br />
    </center>
    <center>
        <asp:Panel ID="pnlContents" runat="server">
            <table align="center" width="90%" >
           
                <tr >
                    <td align="center" style="display:inline;">
                    
                      <%--  <div>
                            <asp:Label ID="lblday"  Font-Bold="true" runat="server" Font-Size="16px" ForeColor="#728C00"></asp:Label>
                        </div>--%>
                        <asp:GridView ID="grddr" runat="server" Width="100%" HorizontalAlign="Center" AutoGenerateColumns="false" RowStyle-Wrap="false"
                            GridLines="None" CssClass="GridStyle" OnRowDataBound="grdTP_RowDataBound" AlternatingRowStyle-CssClass="alt" EmptyDataText="No Doctor for this day">
                            <HeaderStyle Font-Bold="False" />
                            <PagerStyle CssClass="pgr"></PagerStyle>
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>
                               <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="ZSM HQ" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblzsm" runat="server" Text='<%#  Eval("ZSM") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RSM HQ" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblrsm" runat="server" Text='<%#  Eval("RSM") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DTM HQ" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lbldtm" runat="server" Text='<%#  Eval("DTM") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="TM HQ" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lbltm" runat="server" Text='<%#  Eval("TM") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fieldforce Code" HeaderStyle-HorizontalAlign="left" Visible="false">
                                    <ItemTemplate>
                                       <asp:Label ID="lblsfcode" runat="server" Text='<%#  Eval("sf_code") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fieldforce Name" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblff" runat="server" Text='<%#  Eval("sf_name") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CCP" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:LinkButton ID="lbldays_check" runat="server" Text='<%#  Eval("days_check") %>' >
                                       </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                  <asp:TemplateField HeaderText="Patch Name" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblterr_name" runat="server" Text='<%#  Eval("terr_name") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Patch Type" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblterr_cat" runat="server" Text='<%#  Eval("territory_Category") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                     <asp:TemplateField HeaderText="HQ Drs" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblHQ_Dr" runat="server" Text='<%#  Eval("HQ_Dr") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="EX Drs" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                       <asp:Label ID="lblEX_Dr" runat="server" Text='<%#  Eval("EX_Dr") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="OS Drs" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                      <asp:Label ID="lblOS_Dr" runat="server" Text='<%#  Eval("OS_Dr") %>' >
                                       </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                   <asp:TemplateField HeaderText="Total Drs" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                      <asp:Label ID="lbltotdr_cnt" runat="server" Text='<%#  Eval("totdr_cnt") %>' >
                                       </asp:Label>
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

