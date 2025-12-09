<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Common_Doctor_Updation_FDC.aspx.cs"
    Inherits="MasterFiles_Common_Doctor_Updation_FDC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Common Doctor Updation</title>
    <style type="text/css">
        .aclass {
            border: 1px solid lighgray;
        }

        .aclass {
            width: 50%;
        }

            .aclass tr td {
                background: White;
                font-weight: bold;
                color: Black;
                border: 1px solid black;
                border-collapse: collapse;
            }

            .aclass th {
                border: 1px solid black;
                border-collapse: collapse;
                background: LightBlue;
            }

        .lbl {
            color: Red;
        }


        .space {
            padding: 10px 10px;
        }

        .sp {
            padding-left: 11px;
        }

        .style6 {
            padding: 3px 3px;
            height: 28px;
        }

        .marRight {
            margin-right: 35px;
        }

        .boxshadow {
            -moz-box-shadow: 3px 3px 5px #535353;
            -webkit-box-shadow: 3px 3px 5px #535353;
            box-shadow: 3px 3px 5px #535353;
        }

        .roundbox {
            -moz-border-radius: 6px 6px 6px 6px;
            -webkit-border-radius: 6px;
            border-radius: 6px 6px 6px 6px;
        }

        .grd {
            border: 1;
            border-color: Black;
        }

        .roundbox-top {
            -moz-border-radius: 6px 6px 0 0;
            -webkit-border-radius: 6px 6px 0 0;
            border-radius: 6px 6px 0 0;
        }

        .roundbox-bottom {
            -moz-border-radius: 0 0 6px 6px;
            -webkit-border-radius: 0 0 6px 6px;
            border-radius: 0 0 6px 6px;
        }

        .gridheader, .gridheaderbig, .gridheaderleft, .gridheaderright {
            padding: 6px 6px 6px 6px;
            background: #003399 url(images/vertgradient.png) repeat-x;
            text-align: center;
            font-weight: bold;
            font-size: 20px;
            text-decoration: none;
            color: khaki;
        }

        .gridheaderleft {
            text-align: left;
        }

        .gridheaderright {
            text-align: right;
        }

        .gridheaderbig {
            font-size: 135%;
        }
         td.stylespc {
            padding-bottom: 10px;
            padding-right: 10px;
        }
           .gridview1 a
        {
            margin: auto 1%;
            border-style: none;
            border-radius: 50%;
            background-color: #444;
            padding: 5px 7px 5px 7px;
            color: #fff;
            text-decoration: none;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
        }
        .gridview1 a:hover
        {
            background-color: #1e8d12;
            color: #fff;
        }
        .gridview1 td
        {
            border-style: none;
        }
        .gridview1 span
        {
            background-color: #ae2676;
            color: #fff;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
            border-radius: 50%;
            padding: 5px 7px 5px 7px;
        }
        .mGridImg1
        {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }
        .mGridImg1 td
        {
            padding: 2px;
            border-color: Black;
            background: F2F1ED;
            font-size: small;
            font-family: Calibri;
            
            border-left: solid 1px Black;
            border-right: solid 1px Black;
            border-top: solid 1px Black;
            border-bottom: solid 1px Black;
        }
        
        .mGridImg1 th
        {
            padding: 4px 2px;
            color: white;
            background: #336699;
            border-color: Black;
            border-left: solid 1px Black;
            border-right: solid 1px Black;
            border-top: solid 1px Black;
            border-bottom: solid 1px Black;
            font-weight: normal;
            font-size: small;
            font-family: Calibri;
        }
        .mGridImg1 .pgr
        {
            background: #336699;
        }
        .mGridImg1 .pgr table
        {
            margin: 5px 0;
        }
        .mGridImg1 .pgr td
        {
            border-width: 0;
            text-align: left;
            padding: 0 6px;
            border-left: solid 1px #666;
            font-weight: bold;
            color: Red;
            line-height: 12px;
        }
        .mGridImg1 .pgr a
        {
            color: White;
            text-decoration: none;
        }
        .mGridImg1 .pgr a:hover
        {
            color: #000;
            text-decoration: none;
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
     <link type="text/css" rel="stylesheet" href="../../css/font-awesome.css" />
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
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
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        function validate() {
            var txtreject = document.getElementById('<%=txtreject.ClientID %>').value;
             if (txtreject == "") {
                 alert("Please Enter the Reason");
                 document.getElementById('<%=txtreject.ClientID %>').focus();
                 return false;
             }

             if (confirm('Do you want to Reject?')) {
                 return true;
             }
             else {
                 return false;
             }
         }
    </script>
       <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtDr]');
            var $ddl = $('select[id$=ddldoctor]');
            var $items = $('select[id$=ddldoctor] option');

            $txt.keyup(function () {
                searchDdl($txt.val());
            });

            function searchDdl(item) {
                $ddl.empty();
                var exp = new RegExp(item, "i");
                var arr = $.grep($items,
                   function (n) {
                       return exp.test($(n).text());
                   });

                if (arr.length > 0) {
                    countItemsFound(arr.length);
                    $.each(arr, function () {
                        $ddl.append(this);
                        $ddl.get(0).selectedIndex = 0;
                    }
                   );
                }
                else {
                    countItemsFound(arr.length);
                    $ddl.append("<option>No Items Found</option>");
                }
            }

            function countItemsFound(num) {
                $("#para").empty();
                if ($txt.val().length) {
                    $("#para").html(num + " items found");
                }

            }
        });
    </script>
     <script type="text/javascript">
    function validateGridView() {
            var isValid = true;
            
               var div_code;
                 var sf_type = '<%=Session["sf_type"] %>';

                 if (sf_type == 1 || sf_type == 2) {
                     div_code = '<%=Session["div_code"] %>';
                        }
                        else {
                            div_code = '<%=Session["div_code"] %>';
                     if (div_code.includes(",")) {
                         div_code = div_code.substring(0, div_code.length - 1)
                     }
                 }

            if (div_code == "3" || div_code == "4") {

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
         
        }
</script>
    <script type="text/javascript">
        $(document).ready(function () {


            $('#btnsubmit').click(function () {
                var div_code = $("#hdndivCode").val();

                var spec = $('#<%=ddlspec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlspec').focus(); return false; }

                var Qual = $('#<%=ddlQual.ClientID%> :selected').text();
                if (Qual == "---Select---") { alert("Select Qualifiction."); $('#ddlQual').focus(); return false; }

                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }

                var visit = $('#<%=ddlvisit.ClientID%> :selected').text();
                if (visit == "---Select---") { alert("Select Visit."); $('#ddlvisit').focus(); return false; }

                if (visit == 1) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }

                }
                else if (visit == 2) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                    var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                }
                else if (visit == 3) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                     if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                    var day3 = $('#<%=ddlDay3.ClientID%> :selected').text();
                     if (day3 == "---Select---") { alert("Select Day3."); $('#ddlDay3').focus(); return false; }
                 }

                var terr = $('#<%=ddlterr.ClientID%> :selected').text();
                if (terr == "---Select---") { alert("Select Patch."); $('#ddlterr').focus(); return false; }



            });
            
            $('#btnaddDeactSubmit').click(function () {
                var div_code = $("#hdndivCode").val();

                var spec = $('#<%=ddlspec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlspec').focus(); return false; }

                var Qual = $('#<%=ddlQual.ClientID%> :selected').text();
                if (Qual == "---Select---") { alert("Select Qualifiction."); $('#ddlQual').focus(); return false; }

                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }

                var visit = $('#<%=ddlvisit.ClientID%> :selected').text();
                if (visit == "---Select---") { alert("Select Visit."); $('#ddlvisit').focus(); return false; }

                if (visit == 1) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }

                }
                else if (visit == 2) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                    var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                }
                else if (visit == 3) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                     if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                    var day3 = $('#<%=ddlDay3.ClientID%> :selected').text();
                     if (day3 == "---Select---") { alert("Select Day3."); $('#ddlDay3').focus(); return false; }
                 }

                var terr = $('#<%=ddlterr.ClientID%> :selected').text();
                if (terr == "---Select---") { alert("Select Patch."); $('#ddlterr').focus(); return false; }



            });
            $('#btnApprove').click(function () {
                var div_code = $("#hdndivCode").val();

                var spec = $('#<%=ddlspec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlspec').focus(); return false; }

                var Qual = $('#<%=ddlQual.ClientID%> :selected').text();
                if (Qual == "---Select---") { alert("Select Qualifiction."); $('#ddlQual').focus(); return false; }

                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }

                var visit = $('#<%=ddlvisit.ClientID%> :selected').text();
                if (visit == "---Select---") { alert("Select Visit."); $('#ddlvisit').focus(); return false; }

                if (visit == 1) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (visit == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }

                }
                else if (visit == 2) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                    var day2 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                }
                else if (visit == 3) {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                     if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                    var day3 = $('#<%=ddlDay1.ClientID%> :selected').text();
                     if (day3 == "---Select---") { alert("Select Day3."); $('#ddlDay3').focus(); return false; }
                 }

                var terr = $('#<%=ddlterr.ClientID%> :selected').text();
                if (terr == "---Select---") { alert("Select Patch."); $('#ddlterr').focus(); return false; }



            });
            $('#btnGo').click(function () {
                 var doctor = $('#<%=ddldoctor.ClientID%> :selected').text();
                if (doctor == "---Select---") { alert("Select Deactivate Doctor."); $('#ddldoctor').focus(); return false; }
            });
        });
    </script>
</head>
<body style="background-color: White" onunload="window.opener.location=window.opener.location;">
    <form id="form1" runat="server">
        <asp:HiddenField ID="hfConfirmation" runat="server" Value="false" />
        <div>
            <asp:HiddenField runat="server" ID="hdndivCode" />
            <br />
            <center>
                <div align="center">
                    <asp:Label ID="lblHead" runat="server" Text="Listed Dr - Addition" Font-Underline="True"
                        Font-Bold="True" Font-Names="Verdana" Font-Size="18px"></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="LblForceName" runat="server" Font-Bold="True" ForeColor="BlueViolet"
                        Font-Names="Verdana" Font-Size="17px"></asp:Label>
                </div>
                <br />
            </center>
            <center>
                <div class="roundbox boxshadow" style="width: 1000px; border: solid 2px steelblue;">
                    <div class="gridheaderleft">
                        Doctor Details
                    </div>
                    <div class="boxcontenttext" style="background: White;">
                        <div id="pnlPreviewSurveyData">
                            <br />
                            <table>
                                <tr>
                                    <td valign="top">
                                        <table>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblName" Font-Names="Verdana" Font-Bold="true" Font-Size="14px" Width="180px" runat="server">Listed Doctor Name </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lbldr" runat="server" Width="200px" Font-Bold="true" Font-Names="Verdana"
                                                        Font-Size="12px" ForeColor="Red"> </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblAddress" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Address </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblRAddr" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label5" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Name of Clinic / Hospital</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblHosp" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red">
                                                    </asp:Label>
                                                </td>
                                            </tr>







                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label2" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Street Name </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="txtstreet" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label3" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">City </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="txtcity" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label6" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Pin Code </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="txtPin" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblDOB" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"
                                                        Text="DOB "></asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlDobDate" runat="server" SkinID="ddlRequired" Width="50">
                                                        <asp:ListItem Value="01" Text="DD"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="01"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="02"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="03"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="04"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="05"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="06"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="07"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="08"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="09"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                        <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                        <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                        <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                        <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                        <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                        <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                        <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                        <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                        <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                        <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                        <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                        <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                        <asp:ListItem Value="25" Text="25"></asp:ListItem>
                                                        <asp:ListItem Value="26" Text="26"></asp:ListItem>
                                                        <asp:ListItem Value="27" Text="27"></asp:ListItem>
                                                        <asp:ListItem Value="28" Text="28"></asp:ListItem>
                                                        <asp:ListItem Value="29" Text="29"></asp:ListItem>
                                                        <asp:ListItem Value="30" Text="30"></asp:ListItem>
                                                        <asp:ListItem Value="31" Text="31"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlDobMonth" runat="server" SkinID="ddlRequired" Width="50">
                                                        <asp:ListItem Value="01" Text="MM"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlDobYear" runat="server" SkinID="ddlRequired" Width="60">
                                                        <asp:ListItem Selected="True" Value="1900" Text="YYYY"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblDOW" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"
                                                        Text="DOA "></asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlDowDate" runat="server" SkinID="ddlRequired" Width="50">
                                                        <asp:ListItem Value="01" Text="DD"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="01"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="02"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="03"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="04"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="05"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="06"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="07"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="08"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="09"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                        <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                        <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                        <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                        <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                        <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                        <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                        <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                        <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                        <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                        <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                        <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                        <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                        <asp:ListItem Value="25" Text="25"></asp:ListItem>
                                                        <asp:ListItem Value="26" Text="26"></asp:ListItem>
                                                        <asp:ListItem Value="27" Text="27"></asp:ListItem>
                                                        <asp:ListItem Value="28" Text="28"></asp:ListItem>
                                                        <asp:ListItem Value="29" Text="29"></asp:ListItem>
                                                        <asp:ListItem Value="30" Text="30"></asp:ListItem>
                                                        <asp:ListItem Value="31" Text="31"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlDowMonth" runat="server" SkinID="ddlRequired" Width="50">
                                                        <asp:ListItem Value="01" Text="MM"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlDowYear" runat="server" SkinID="ddlRequired" Width="60">
                                                        <asp:ListItem Selected="True" Value="1900" Text="YYYY"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table>


                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblS" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Speciality (Based on UM)</asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblcol" runat="server"> :</asp:Label>
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblSpe" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px" ForeColor="Red">
                                                    </asp:Label>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label1" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Speciality</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlspec" runat="server" SkinID="ddlRequired">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblqum" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Qualification (Based on UM) </asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblcolQ" runat="server">:</asp:Label>
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblQua" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px" ForeColor="Red">
                                                    </asp:Label>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label4" runat="server" Width="180px" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Qualification</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlQual" runat="server" SkinID="ddlRequired">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblMobile" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px" Text="Mobile No "></asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblMob" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label9" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Category </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlCatg" runat="server" SkinID="ddlRequired" AutoPostBack="true" OnSelectedIndexChanged="ddlCatg_SelectedIndexChanged">
                                                    </asp:DropDownList>


                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label8" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px" Enabled="false"><span style="Color:Red">*</span>No of Visit</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlvisit" runat="server" SkinID="ddlRequired" Enabled="false">
                                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="1">1</asp:ListItem>
                                                        <asp:ListItem Value="2">2</asp:ListItem>
                                                        <asp:ListItem Value="3">3</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label10" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>DAY1/DAY2/DAY3</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:DropDownList ID="ddlDay1" runat="server" Width="60px" SkinID="ddlRequired" Enabled="false">
                                                        <asp:ListItem Value="-1" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="9"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                        <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                        <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                        <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                        <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                        <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                        <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                        <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                        <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                        <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                        <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                        <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                        <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlDay2" runat="server" Width="60px" SkinID="ddlRequired" Enabled="false">
                                                        <asp:ListItem Value="-1" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="9"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                        <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                        <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                        <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                        <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                        <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                        <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                        <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                        <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                        <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                        <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                        <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                        <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlDay3" runat="server" Width="60px" SkinID="ddlRequired" Enabled="false">
                                                        <asp:ListItem Value="-1" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                                                        <asp:ListItem Value="9" Text="9"></asp:ListItem>
                                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                        <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                        <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                        <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                        <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                        <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                        <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                        <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                        <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                        <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                        <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                        <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                        <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                        <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                    </asp:DropDownList>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label14" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Patch </asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <%--   <asp:Label ID="lblSpe" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px" ForeColor="Red">
                                                    </asp:Label>--%>
                                                    <asp:DropDownList ID="ddlterr" runat="server" SkinID="ddlRequired">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="Label7" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Mail ID</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblMail" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="space" align="left">
                                                    <asp:Label ID="lblReg" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Registration No</asp:Label>
                                                </td>
                                                <td>:
                                                </td>
                                                <td class="space" align="left">
                                                    <asp:Label ID="LblRegNo" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                        ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                </tr>
                            </table>
                              <asp:GridView ID="gvProductList" Visible="false" runat="server" OnRowDataBound="gvProductList_RowDataBound"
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
                        </div>
                    </div>
                </div>
            </center>
            <br />
            <asp:Panel ID="pnl" runat="server" align="Center" Visible="false">
            </asp:Panel>
            <br />
            <center>
                <asp:Button ID="btnsubmit" runat="server" BackColor="LightBlue" Text="Existing Doctor Add" 
                    Width="130px" OnClick="btnsubmit_Click"  OnClientClick="return validateGridView();" />
                 &nbsp;
                  <asp:Button ID="btnadddeact" BackColor="LightBlue" runat="server" CssClass="BUTTON" Text="Existing Doctor Add against Deactivate Doctor" Width="280px" OnClick="btnadddeact_Click" />
               
                <asp:Panel ID="pnldoc" runat="server" Visible="false">
                    <table id="tbl">
                        <tr>

                            <td align="left" class="stylespc">
                                <asp:Label ID="Label11" runat="server" Text="Select Deactivate Doctor Name" SkinID="lblMand"></asp:Label>
                            </td>
                            <td align="left" class="stylespc">
                                <asp:TextBox ID="txtDr" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                                    ToolTip="Enter Text Here"></asp:TextBox>
                                <asp:DropDownList ID="ddldoctor" runat="server" SkinID="ddlRequired">
                                    <asp:ListItem Text="---Select---" Value="-1"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:Button ID="btnGo" runat="server" Width="40px" Height="25px" Text="Go"
                    BackColor="LightBlue" OnClick="btnGo_Click" />
                                
                            </td>
                        </tr>
                    </table>
                    <br />
                     <asp:GridView ID="grdOrgDR" runat="server" Visible="false"
                                HorizontalAlign="Center" Width="90%"
                                AutoGenerateColumns="false" GridLines="None" CssClass="mGridImg1"
                                AlternatingRowStyle-CssClass="alt" BorderStyle="None">
                                <HeaderStyle Font-Bold="False" />
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:BoundField DataField="ListedDR_Name" HeaderText="Listed Doctor Name" ItemStyle-Width="180px" />
                                    <asp:BoundField DataField="ListedDr_Address1" HeaderText="Address" ItemStyle-Width="180px" />
                                    <asp:BoundField DataField="Doc_Cat_Name" HeaderText="Class" ItemStyle-Width="40px" />
                                    <asp:BoundField DataField="Doc_Special_Name" HeaderText="Speciality" ItemStyle-Width="90px" />
                                    <asp:BoundField DataField="Doc_QuaName" HeaderText="Qualification" ItemStyle-Width="90px" />
                                    <asp:BoundField DataField="Doc_ClsName" HeaderText="Category" ItemStyle-Width="90px" Visible="false" />
                                    <asp:BoundField DataField="territory_Name" HeaderText="Patches" ItemStyle-Width="90px" />

                                    <asp:BoundField DataField="No_of_Visit" HeaderText="Freq." ItemStyle-Width="40px" />
                                    <asp:BoundField DataField="ListedDR_Mobile" HeaderText="Mobile No" ItemStyle-Width="90px" />
                                    <asp:BoundField DataField="ListedDR_EMail" HeaderText="EMail ID" ItemStyle-Width="90px" />
                                    <asp:BoundField DataField="Town_Name" HeaderText="Town Name" ItemStyle-Width="90px" />
                                    <asp:TemplateField HeaderText="DAY1/DAY2/DAY3" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="txtDay1" Width="50px" runat="server" Text='<%# Bind("Day_1") %>'></asp:Label>
                                            <asp:Label ID="txtDay2" Width="50px" runat="server" Text='<%# Bind("Day_2") %>'></asp:Label>
                                            <asp:Label ID="txtDay3" Width="50px" runat="server" Text='<%# Bind("Day_3") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DR_Session" HeaderText="Morning /Evening Call" ItemStyle-Width="90px" />
                                </Columns>
                            </asp:GridView>
                    <br />
                    <asp:Button ID="btnaddDeactSubmit" runat="server" BackColor="LightBlue" Text="Send to Approve" Visible="false"
                    Width="130px" OnClick="btnaddDeactSubmit_Click"  OnClientClick="return validateGridView();" />
                </asp:Panel>
            </center>
            <br />
            <center>
                <asp:Button ID="btnApprove" runat="server" BackColor="LightBlue" CssClass="BUTTON" Text="Approve - Add Lst Drs" Width="170px" OnClick="btnApprove_Click" />&nbsp;
       <asp:Button ID="btnReject" BackColor="LightBlue" runat="server" CssClass="BUTTON" Text="Reject" Width="70px" OnClick="btnReject_Click" />
                <asp:Label ID="lblRejectReason" Text="Reject Reason : " Visible="false" SkinID="lblMand" runat="server"></asp:Label>
                &nbsp;
        <asp:TextBox ID="txtreject" runat="server" TextMode="MultiLine" BorderStyle="Solid" BorderColor="Gray" Visible="false" Height="70px" Width="350px"></asp:TextBox>
                &nbsp
          <asp:Button ID="btnConfirmRej" BackColor="LightBlue" CssClass="BUTTON" Width="140px" runat="server" Visible="false" OnClientClick="return validate();"
              Text="Confirm Reject" OnClick="btnConfirmRej_Click" />
               
            </center>
        </div>
    </form>
</body>
</html>
