<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListedDr_Top_Product_Edit.aspx.cs" Inherits="MasterFiles_MR_ListedDoctor_ListedDr_Top_Product_Edit" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl_TP.ascx" TagName="Menu" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_TP_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Bulk Edit - Top 3 Products</title>
    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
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

        .marRight {
            margin-right: 35px;
        }

        .normal {
            background-color: white;
        }

        .highlight_clr {
            background-color: lightblue;
        }

        .border {
            text-decoration: line-through Red;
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
            .displaynone
{
/*display:grid;*/
margin:0px;
}
    </style>
        <style type="text/css">
        .mGrid1
        {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
            margin-right: 18px;
        }

            .mGrid1 td
            {
                padding: 2px;
                border: solid 1px Black;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid1 th
            {
                padding: 4px 2px;
                color: white;
                background: #666699;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                border-bottom: solid 1px Black;
                font-weight: normal;
                font-size: small;
                font-family: Calibri;
            }


        .mGrid
        {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }

            .mGrid td
            {
                padding: 2px;
                border: solid 1px Black;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid th
            {
                padding: 4px 2px;
                color: white;
                background: #A6A6D2;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                border-bottom: solid 1px Black;
                font-weight: normal;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid .pgr
            {
                background: #A6A6D2;
            }

                .mGrid .pgr table
                {
                    margin: 5px 0;
                }

                .mGrid .pgr td
                {
                    border-width: 0;
                    padding: 0 6px;
                    text-align: left;
                    border-left: solid 1px #666;
                    font-weight: bold;
                    color: White;
                    line-height: 12px;
                }

                .mGrid .pgr th
                {
                    background: #A6A6D2;
                }

                .mGrid .pgr a
                {
                    color: #666;
                    text-decoration: none;
                }

                    .mGrid .pgr a:hover
                    {
                        color: #000;
                        text-decoration: none;
                    }

        td.stylespc
        {
            padding-bottom: 5px;
            padding-right: 5px;
        }


        .footer td
        {
            border: none;
        }

        .footer th
        {
            border: none;
        }

        .tbRCPA
        {
            width: 100%;
            background-color: white;
        }

            .tbRCPA th span
            {
                color: white !important;
            }
    </style>
    <script type="text/javascript">
         var popUpObj;
         function showModalPopUp(sfcode, sf_name, div_code) {
             //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
             popUpObj = window.open("../../../MIS Reports/rptTPCCP_Daywise.aspx?sfcode=" + sfcode + "&sf_name=" + sf_name + "&div_code=" + div_code,
    "ModalPopUp",
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=800," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
             popUpObj.focus();
             // LoadModalDiv();
             $(popUpObj.document.body).ready(function () {

                 //  var ImgSrc = "../E-Report_DotNet/Images/loading/loading47.gif";

                 //  var ImgSrc = "http://i.imgur.com/KUJoe.gif";

                 var ImgSrc = "https://s9.postimg.org/95yy2iikf/triangle_square_animation_ook.gif"

                 // var ImgSrc = "https://s9.postimg.org/lr9knv0of/loading_Square.gif";


                 $(popUpObj.document.body).append('<div><p style="color:red; width:180px; margin:0 auto;">Loading Please Wait ....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:600px; height: 400px;position: fixed;top: 10%;left: 15%;"  alt="" /></div>');

                 // $(popUpObj.document.body).append('<div><p>Loading Please Wait ....</p></div><div class="preload"> <img src="http://i.imgur.com/KUJoe.gif" style=" width: 100px; height: 100px;position: fixed;top: 50%;left: 50%;"></div>');
             });
         }
    </script>
      <link href="//netdna.bootstrapcdn.com/bootstrap/3.2.0/css/bootstrap.min.css" rel="stylesheet">
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.11.2/jquery.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/js/bootstrap-select.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="http://malsup.github.io/jquery.blockUI.js"></script>
    <script type="text/javascript">


        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        specialKeys.push(9); //Backspace
        function IsNumeric(e) {
            var keyCode = e.which ? e.which : e.keyCode
            var ret = ((keyCode >= 48 && keyCode <= 57) || specialKeys.indexOf(keyCode) != -1 || (keyCode == 46) && ($(this).indexOf('.') != -1));
            return ret;
        }

        function min(value, min) {
            if (parseInt(value) < min || isNaN(parseInt(value)))
                return 1;
            else return value;
        }

        var sum1 = 0; var sum = 0;
        function FetchData1(button) {
            var cell = button.parentNode;
            var row1 = button.parentNode.parentNode;

            // Get values from the controls in the row
            var label = GetChildControl1(row1, "txtPrdRate").value;
            var label1 = GetChildControl1(row1, "txtQty").value;
            var label2 = GetChildControl1(row1, "txtValue").value;

            // If txtCPQty is empty, clear txtCPValue
            if (label1 === "") {
                GetChildControl1(row1, "txtValue").value = "";  // Clear txtCPValue if qty is empty
                return;  // Exit the function early to avoid further processing
            }

            // Ensure labels are valid numbers before calculating
            label = parseFloat(label) || 0;  // Defaults to 0 if not a valid number
            label1 = parseFloat(label1) || 0;
            label2 = parseFloat(label2) || 0;

            //var Multi = label * label1; // Multiply rate and quantity
             var Multi = parseFloat((label * label1).toFixed(2));
            if (label2 === "") {
                // If there's no previous value in txtCPValue, just update with the new calculated value
                GetChildControl1(row1, "txtValue").value = Multi;

                if (!isNaN(Multi) && Multi !== 0) {
                    sum += Multi;  // Add to total sum
                }
            } else {
                // If there's an existing value in txtCPValue, subtract it from the sum before updating
                if (!isNaN(label2) && label2 !== 0) {
                    sum -= label2;  // Subtract the previous value
                }

                GetChildControl1(row1, "txtValue").value = Multi;

                if (!isNaN(Multi) && Multi !== 0) {
                    sum += Multi;  // Add the new value to sum
                }
            }

            // You can update the sum display here if needed (optional):
            //console.log('Current Total Sum: ' + sum);

            return false;  // Prevent default behavior of the event
        }



        function GetChildControl1(element, id) {
            var child_elements = element.getElementsByTagName("*");
            for (var i = 0; i < child_elements.length; i++) {
                if (child_elements[i].id.indexOf(id) != -1) {
                    return child_elements[i];
                }
            }
        };
    </script>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="../../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
    <script type="text/javascript">
         
            function validateGridView() {
                var isValid = true;
                var gridView = document.getElementById('<%= gvProductList.ClientID %>');

                 if (!gridView) return false; // If grid not found, stop execution

                 var rows = gridView.getElementsByTagName("tr");

                 for (var i = 1; i < rows.length; i++) { // Skipping header row
                     var ddlProduct = rows[i].querySelector("[id*='ddlProductList']");
                     var txtQty = rows[i].querySelector("[id*='txtQty']");
                     var txtPrdRate = rows[i].querySelector("[id*='txtPrdRate']");
                     var txtValue = rows[i].querySelector("[id*='txtValue']");

                     if (ddlProduct && ddlProduct.value === "") {
                         alert("Please select a product in row " + i);
                         ddlProduct.focus();
                         isValid = false;
                         break;
                     }

                     if (txtQty && (txtQty.value.trim() === "" || isNaN(txtQty.value) || parseFloat(txtQty.value) <= 0)) {
                         alert("Please enter a valid quantity in row " + i);
                         txtQty.focus();
                         isValid = false;
                         break;
                     }

                     if (txtPrdRate && (txtPrdRate.value.trim() === "" || isNaN(txtPrdRate.value) || parseFloat(txtPrdRate.value) <= 0)) {
                         alert("Product Rate cannot be empty or Zero in row " + i);
                         txtPrdRate.focus();
                         isValid = false;
                         break;
                     }

                     if (txtValue && (txtValue.value.trim() === "" || isNaN(txtValue.value) || parseFloat(txtValue.value) <= 0)) {
                         alert("Total Value cannot be empty or Zero in row " + i);
                         txtValue.focus();
                         isValid = false;
                         break;
                     }
                 }

                 return isValid;
             }
       

    </script>

    <script type="text/javascript">
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
        $('form').live("submit", function () {
            ShowProgress();
        });

        function asdasdLoad() {
            alert(122);
             var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
        }

        function asdasdExit() {
             var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
        }

    </script>
    <script src="//ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script type="text/javascript">

        var j = jQuery.noConflict();
        j(document).ready(function () {
            j('.DOBDate').datepicker
            ({
                changeMonth: true,
                changeYear: true,
                yearRange: '1930:' + new Date().getFullYear().toString(),
                //                yearRange: "2010:2017",
                dateFormat: 'dd/mm/yy'
            });
        });
            
    </script>
    <script type="text/javascript">
        function showPopup() {
            // Example to show a popup containing the GridView for editing
            var popup = document.getElementById("pnlPopup"); // Replace with your popup ID
            popup.style.display = "block"; // Make the popup visible
            return false; // Prevent postback
        }
    </script>
</head>
<body>
    <form id="form1" runat="server" name="frmquickproduct_entry" method="post">
        <div>
            <div id="Divid" runat="server">
            </div>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
            <%--<ucl:Menu ID="menu1" runat="server" />--%>
            <asp:Panel ID="pnlsf" runat="server" HorizontalAlign="Right" CssClass="marRight">
                <asp:Label ID="lblTerrritory" runat="server" Visible="true" Font-Names="Tahoma"></asp:Label>
            </asp:Panel>
           <%-- <table id="tblbck" runat="server" visible="false" width="70%"> 
                <tr>
                    <td align="center">
                        <asp:Button ID="btnBack" CssClass="BUTTON" Text="Back" runat="server" OnClick="btnBack_Click" />
                    </td>
                </tr>
            </table>--%>
            <center>
                
                <br />
                <table id="tblfilter" runat="server">
                    <tr>
                        <td style="width: 15%" />
                        <td width="40%">
                            <asp:Label ID="lblType" runat="server" SkinID="lblMand" Text="Search By"></asp:Label>
                            <asp:DropDownList ID="ddlSrch" runat="server" SkinID="ddlRequired" AutoPostBack="true"
                                TabIndex="1" OnSelectedIndexChanged="ddlSrch_SelectedIndexChanged">
                                <asp:ListItem Text="ALL" Value="1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Doctor Speciality" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Doctor Category" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Doctor Qualification" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Doctor Class" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Doctor Name" Value="7"></asp:ListItem> 
                            </asp:DropDownList>
                            <asp:TextBox ID="txtsearch" runat="server" CssClass="TEXTAREA" Visible="false"></asp:TextBox>
                            <asp:DropDownList ID="ddlSrc2" runat="server" AutoPostBack="false" Visible="false"
                                OnSelectedIndexChanged="ddlSrc2_SelectedIndexChanged" SkinID="ddlRequired" TabIndex="4">
                            </asp:DropDownList>
                        </td>
                        <td align="left" width="40%" style="vertical-align: bottom">
                            <asp:Button ID="btnOk" runat="server" CssClass="BUTTON" Width="35px" Height="25px"
                                Text="Go" OnClick="btnOk_Click" />
                            &nbsp;
                        <asp:Button ID="btnClr" CssClass="BUTTON" runat="server" Width="60px" Height="25px"
                            Text="Clear" OnClick="btnClr_Click" />
                        </td>
                    </tr>
                </table>
                <br />
                <center>
                    <table runat="server" id="tblDoctor"  width="90%">
                        <tr>
                            <td> 
                                <asp:GridView ID="grdDoctor" runat="server" Width="85%" HorizontalAlign="Center"
                            EmptyDataText="No Records Found" AutoGenerateColumns="false" OnRowCommand="grdDoctor_RowCommand" 
                            PageSize="10"    GridLines="None" CssClass="mGridImg"
                            PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" AllowSorting="True"                          >
                            <HeaderStyle Font-Bold="False" />
                            <PagerStyle CssClass="gridview1"></PagerStyle>
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdDoctor.PageIndex * grdDoctor.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Listed Doctor Code" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocCode" runat="server" Text='<%#Eval("ListedDrCode")%>'></asp:Label>
                                         <asp:Label ID="lblcommoncode" runat="server" Text='<%#Eval("C_Doctor_Code")%>'></asp:Label>
                                  
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField  HeaderText="Listed Doctor Name"
                                    ItemStyle-HorizontalAlign="Left" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocName" runat="server" Text='<%#Eval("ListedDr_Name")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-HorizontalAlign="Left"
                                    HeaderText="Category" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcat" runat="server" Text='<%# Bind("Doc_Cat_ShortName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-HorizontalAlign="Left"
                                    HeaderText="Speciality" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSpl" runat="server" Text='<%# Bind("Doc_Spec_ShortName") %>'></asp:Label>
                                    </ItemTemplate>                                  
                                </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-HorizontalAlign="Left"
                                    HeaderText="Qualification" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQl" runat="server" Text='<%# Bind("Doc_Qua_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField   ItemStyle-HorizontalAlign="Left"
                                    HeaderText="Class" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCls" runat="server" Text='<%# Bind("Doc_Class_ShortName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-HorizontalAlign="Left" 
                                    HeaderText="Territory" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblterr" runat="server" Text='<%# Bind("territory_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField> 
                                 <asp:TemplateField  ItemStyle-HorizontalAlign="Left" 
                                    HeaderText="Total Value" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblttl" runat="server" Text='<%# Bind("Total") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField> 
                                 <asp:TemplateField  ItemStyle-HorizontalAlign="Left" 
                                    HeaderText="Status" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField> 
                               <asp:TemplateField HeaderText="Edit">
                                 <ItemTemplate>
                                     <asp:LinkButton ID="lnkEdit" runat="server" CssClass="btn btn-primary btn-sm"
                                         CommandName="EditDoctor" CommandArgument='<%# Container.DataItemIndex %>'
                                          >Click Here to Map</asp:LinkButton>
                                 </ItemTemplate>
                               </asp:TemplateField>
                                
                            </Columns>
                            <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                        </asp:GridView>
                            </td>
                        </tr>
                    </table> 
                    <table id="tblPrdGrid" runat="server" visible="false">
                        <tr>
                            <td align="right">
                             <asp:Button ID="btnprdback" CssClass="BUTTON" Width="50px" Height="25px" Text="Back" runat="server" OnClick="btnBack_Click" />
                                </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lbldoctorname" runat="server" Font-Bold="true" Text="Listeddr Name :"></asp:Label> 
                                <asp:Label ID="lbldrname" runat="server" Font-Bold="true"></asp:Label> 
                                      <asp:HiddenField ID="hdnDrcode" runat="server" />
                                        <asp:HiddenField ID="hdnCommonCode" runat="server" />
                                </td>
                            </tr>
                        <tr>
                            <td>
                    <asp:GridView ID="gvProductList" runat="server"   OnRowDataBound="gvProductList_RowDataBound"
                                AutoGenerateColumns="false" GridLines="None" HorizontalAlign="Center" Width="70%"
                                CssClass="mGrid1" AlternatingRowStyle-CssClass="alt" RowStyle-HorizontalAlign="left"
                                ShowFooter="true" FooterStyle-HorizontalAlign="left">
                                <HeaderStyle Font-Bold="False" />
                                <FooterStyle CssClass="footer" BorderStyle="None" BackColor="#666699" />
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="Product List"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlProductList" runat="server" BackColor="#E3FDF8"
                                                AutoPostBack="true" OnSelectedIndexChanged="ddlProductlist_SelectedIndexChanged" CssClass="selectpicker" data-live-search="true" />
                                          <%--  <asp:HiddenField ID="hdnPrdCode" runat="server" Value='<%# Eval("Product_Detail_Code") %>' />--%>
                                        </ItemTemplate>
                                    </asp:TemplateField> 
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQty" runat="server" Width="45px" MaxLength="5" onpaste="return false"
                                                CssClass="dd" onkeyup="FetchData1(this)" rel="<%# Container.DataItemIndex  %>"
                                                BackColor="#E3FDF8" onkeypress="return IsNumeric(event);" ondrop="return false;"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Product Rate">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPrdRate" runat="server" Enabled="false"  onpaste="return false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total Value">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtValue" runat="server" onpaste="return false"  
                                                CssClass="dd"  onkeyup="FetchData1(this)" rel="<%# Container.DataItemIndex  %>"
                                                BackColor="#E3FDF8" onkeypress="return IsNumeric(event);" ondrop="return false;"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>  
                                </td>
                            </tr>
                        </table>
                </center>
                <br />
                <table align="center">
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnUpdate" CssClass="BUTTON" runat="server" Width="70px" Height="25px"
                                Text="Update" Visible="false" OnClick="btnUpdate_Click" Style="margin-right: 10px;"  OnClientClick="return validateGridView();" />
                        </td> 
                         <td align="center">
                            <asp:Button ID="btnCancel" CssClass="BUTTON" runat="server" Width="70px" Height="25px"
                                Text="Clear" Visible="false" OnClick="btnClear_Click" />
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </center>
        </div>
        <%--<div class="div_fixed">
            <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="BUTTON" Width="70px"
                Height="25px" OnClick="btnSave_Click" OnClientClick="return Validate_1();" Visible="false" />
        </div>--%>
        <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../../Images/loader.gif" alt="" />
        </div>
    </form>
</body>
</html>
