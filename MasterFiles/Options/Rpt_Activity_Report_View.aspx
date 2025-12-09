<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Rpt_Activity_Report_View.aspx.cs" Inherits="MasterFiles_Options_Rpt_Activity_Report_View" %>


 
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Activity Report</title>
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <link rel="Stylesheet" type="text/css" href="../../../css/common_form_1.css" />
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
     <style>
         .DcrDispHPad
{
    BORDER-RIGHT: 1px outset;
    BORDER-TOP: 1px outset;
    BORDER-LEFT: 1px outset;
    BORDER-BOTTOM: 1px outset;
    POSITION: absolute;
    BACKGROUND-COLOR: #ededea
}
.DcrDispHPadFixNB
{
    BORDER-RIGHT: 0px outset;
    BORDER-TOP: 0px outset;
    BORDER-LEFT: 0px outset;
    BORDER-BOTTOM: 0px outset;
    BACKGROUND-COLOR: #ededea
}
.DcrDispHPadFix
{
    BORDER-RIGHT: 1px outset;
    BORDER-TOP: 1px outset;
    BORDER-LEFT: 1px outset;
    BORDER-BOTTOM: 1px outset;
    BACKGROUND-COLOR: #ededea
}
    </style>
   <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("pnlContents");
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
    <script language="Javascript"  type="text/javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    
    <script type="text/javascript">
        $(function () {
           <%-- $('#btnExcel').click(function () {

                //var sf = document.getElementById('<%//=ddlFieldForce.ClientIDMode%>')
                //var ddlfield = $("#ddlFieldForce")["text"]();
                var ddlfield_text = $("#ddlFieldForce option:selected").text();
                
                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();

                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Doctor_Additional_Status_Report_' + ddlfield_text+'_'+ time + '.xls';
                downloadElement.download = filnm;
                document.body.appendChild(downloadElement);
                downloadElement.click();
                return false
            })--%>
            $('#btnExcel').click(function () {
                //var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                //location.href = url
                var myBlob = new Blob([pnlContents.innerHTML], { type: 'application/vnd.ms-excel' });
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                var a = document.createElement("a");
                document.body.appendChild(a);
                a.href = url;
                a.download = "ActivityReports.xls";
                a.click();
                setTimeout(function () { window.URL.revokeObjectURL(url); }, 0);
                return false
            })
        })
    </script>
    <style>
        TD {
    FONT-SIZE: 7pt;
    FONT-FAMILY: Verdana;
}
    </style>

<style media="print" type='text/css'>
	.noPrnCtrl{display:none;}
</style>
     <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        
        <div id="Divid" runat="server"></div>
         

        <div id="pnlbutton">
	
            <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td style="padding-right: 30px">
                                    <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClientClick="return PrintPanel();">
                                        <asp:Image ID="Image1" runat="server" ImageUrl="../../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label2" runat="server" Text="Print" CssClass="label" Font-Size="14px"></asp:Label>
                                </td>
                                <td style="padding-right: 15px">
                                    <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                        <asp:Image ID="Image2" runat="server" ImageUrl="../../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label3" runat="server" Text="Excel" CssClass="label" Font-Size="14px"></asp:Label>
                                </td>

                                <td style="padding-right: 40px">
                                    <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent()">
                                        <asp:Image ID="Image4" runat="server" ImageUrl="../../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
    </div>

        <div>
           <%-- <div class="container home-section-main-body position-relative clearfix">
              
                <div class="col-lg-12">--%>
                    <div id="pnlContents" style="width:100%;">
                         <center><span class="Spn3" id="h2_sub" runat="server"><b>Monthly Activity Report for the Period of <%=dtstr %> ' <%=pmonstr%> ' <%=fyr%></b></span></center><br />
                        <center><table><tr><td><font size="3">Fieldforce Name : <span id="spn1" runat="server"></span></font></td></tr></table></center><br />
                        <%=strdcrdetails%>
                       
                         </div>
                    </div>
      <%--      </div>
        </div>--%>
        
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>