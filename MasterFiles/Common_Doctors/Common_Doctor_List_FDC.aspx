<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Common_Doctor_List_FDC.aspx.cs"
    Inherits="MasterFiles_Common_Doctor_List_FDC" %>

<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>ADDITION LISTED DOCTOR LIST</title>
    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
<%--    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />--%>
    <link href="../../css/chosen.css" rel="stylesheet" type="text/css" />
    <script src="../../JsFiles/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(function () {
            $("#FilUpImage").change(function () {
                $("#dvPreview").html("");
                var maxFileSize = 1048576
                var fileUpload = $('#FilUpImage');
                if (fileUpload[0].files[0].size < maxFileSize) {

                    var regex = /^([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.gif|.png|.bmp)$/;
                    if (regex.test($(this).val().toLowerCase())) {
                        if ($.browser.msie && parseFloat(jQuery.browser.version) <= 9.0) {
                            $("#dvPreview").show();
                            $("#dvPreview")[0].filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = $(this).val();
                        }
                        else {
                            if (typeof (FileReader) != "undefined") {
                                $("#dvPreview").show();
                                $("#dvPreview").append("<img />");
                                var reader = new FileReader();
                                reader.onload = function (e) {
                                    $("#dvPreview img").attr("src", e.target.result);
                                }
                                reader.readAsDataURL($(this)[0].files[0]);
                            } else {
                                alert("This browser does not support FileReader.");
                            }
                        }
                    } else {
                        alert("Please upload a valid image file.");
                    }
                } else {
                    alert('File size should be less than 1 MB')
                    fileUpload.val('');
                    return false;
                }
            });
        });
    </script>
    <script type="text/javascript">
        function ValidatePaste(event) {
        // Prevent pasting if non-numeric characters are included
        var clipboardData = (event.clipboardData || window.clipboardData);
        var pastedData = clipboardData.getData('Text');
        
        if (!/^\d*$/.test(pastedData)) {
            event.preventDefault();
        }
    }
    </script>
    <style type="text/css">
        .aclass
        {
            border: 1px solid lighgray;
        }
        .aclass
        {
            width: 50%;
        }
        .aclass tr td
        {
            background: White;
            font-weight: bold;
            color: Black;
            border: 1px solid black;
            border-collapse: collapse;
        }
        .aclass th
        {
            border: 1px solid black;
            border-collapse: collapse;
            background: LightBlue;
        }
        .lbl
        {
            color: Red;
        }
        
        
        .space
        {
            padding: 8px 8px;
        }
        .sp
        {
            padding-left: 11px;
        }
        
        .style6
        {
            padding: 3px 3px;
            height: 28px;
        }
        .marRight
        {
            margin-right: 35px;
        }
        
        .boxshadow
        {
            -moz-box-shadow: 3px 3px 5px #535353;
            -webkit-box-shadow: 3px 3px 5px #535353;
            box-shadow: 3px 3px 5px #535353;
        }
        .roundbox
        {
            -moz-border-radius: 6px 6px 6px 6px;
            -webkit-border-radius: 6px;
            border-radius: 6px 6px 6px 6px;
        }
        .grd
        {
            border: 1;
            border-color: Black;
        }
        .roundbox-top
        {
            -moz-border-radius: 6px 6px 0 0;
            -webkit-border-radius: 6px 6px 0 0;
            border-radius: 6px 6px 0 0;
        }
        .roundbox-bottom
        {
            -moz-border-radius: 0 0 6px 6px;
            -webkit-border-radius: 0 0 6px 6px;
            border-radius: 0 0 6px 6px;
        }
        .gridheader, .gridheaderbig, .gridheaderleft, .gridheaderright
        {
            padding: 6px 6px 6px 6px;
            background: #003399 url(images/vertgradient.png) repeat-x;
            text-align: center;
            font-weight: bold;
            text-decoration: none;
            color: khaki;
        }
        
        .gridheaderleft
        {
            text-align: left;
        }
        .gridheaderright
        {
            text-align: right;
        }
        .gridheaderbig
        {
            font-size: 135%;
        }
        .gridview1
        {
            background-color: #336699;
            border-style: none;
            padding: 2px;
            margin: 2% auto;
        }
          .blink_me {
            -webkit-animation-name: blinker;
            -webkit-animation-duration: 1s;
            -webkit-animation-timing-function: linear;
            -webkit-animation-iteration-count: infinite;
            -moz-animation-name: blinker;
            -moz-animation-duration: 1s;
            -moz-animation-timing-function: linear;
            -moz-animation-iteration-count: infinite;
            animation-name: blinker;
            animation-duration: 1s;
            animation-timing-function: linear;
            animation-iteration-count: infinite;
        }
          @-moz-keyframes blinker {
            0% {
                opacity: 1.0;
            }

            50% {
                opacity: 0.0;
            }

            100% {
                opacity: 1.0;
            }
        }

        @-webkit-keyframes blinker {
            0% {
                opacity: 1.0;
            }

            50% {
                opacity: 0.0;
            }

            100% {
                opacity: 1.0;
            }
        }

        @keyframes blinker {
            0% {
                opacity: 1.0;
            }

            50% {
                opacity: 0.0;
            }

            100% {
                opacity: 1.0;
            }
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
    <style type="text/css">
        .WaterMarkedTextBox
        {
            height: 16px;
            line-height: 25px;
            width: 268px;
            padding: 2px 2 2 2px;
            border: 1px solid #BEBEBE;
            background-color: #F0F8FF;
            color: gray;
            font-size: 8pt;
            text-align: center;
        }
        .WaterMarkedTextBox1
        {
            height: 16px;
            width: 268px;
            padding: 2px 2 2 2px;
            border: 1px solid #BEBEBE;
            background-color: #F0F8FF;
            color: Red;
            font-size: 8pt;
            text-align: center;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function Focus(objname, waterMarkText) {
            obj = document.getElementById(objname);
            obj.value = "";
            obj.style.background = "#F0F8FF";
            obj.style.fontWeight = "normal";
            if (obj.value == waterMarkText) {
                obj.value = "";
                obj.className = "WaterMarkedTextBox";
                if (obj.value == "User Name" || obj.value == "" || obj.value == null) {
                    obj.style.color = "gray";
                }
            }
        }
        function Blur(objname, waterMarkText) {
            obj = document.getElementById(objname);
            if (obj.value == "") {
                obj.value = waterMarkText;
                obj.className = "WaterMarkedTextBox";
                obj.style.color = "gray";
                obj.style.size = "12px";
            }

        }
        //        function Minimum(obj, min) {
        //            if (obj.value.length < min) {
        //                alert('Please Enter Minimum 6 Characters');
        //                obj.value = "";
        //                obj.className = "WaterMarkedTextBox1";
        //            }
        //        }
    </script>
    <script type="text/javascript">
        function openWindow(C_Doctor_Code, type) {
            var mrcode = $("#hdnSfCode").val();
            var mode = $("#hdnMode").val();
            //   window.open('Common_Doctor_Updation_FDC.aspx?Code=' + code, 'open_window', ' width=640, height=480, left=0, top=0');
            var popUpObj;
            //  var randomnumber = Math.floor((Math.random() * 100) + 1);

            //popUpObj = window.open("VisitDetailsReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("Common_Doctor_Updation_FDC.aspx?C_Doctor_Code=" + C_Doctor_Code + "&type=" + 1 + "&Mrcode=" + mrcode + "&Mode=" + mode,
            //"ModalPopUp" + randomnumber,
      "ModalPopUp",
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=900," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
            popUpObj.focus();
            //
            $(popUpObj.document.body).ready(function () {
                var ImgSrc = "https://s3.postimg.org/d8ztbxaub/loading14.gif"
                // var ImgSrc = "https://s3.postimg.org/x2mwp52dv/loading1.gif"
                $(popUpObj.document.body).append('<div><p style="color:orange;">Loading Please Wait.....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:350px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });
        }
       


    </script>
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
    <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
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

            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);

                    if ($('input:text')[curIndex].attributes['onfocus'].value != "this.style.backgroundColor='LavenderBlush'" && ($('input:text')[curIndex].value == '')) {
                        $('input:text')[curIndex].focus();
                    }
                    else {
                        var nextIndex = $('input:text').index(this) + 1;

                        if (nextIndex < n) {
                            e.preventDefault();
                            $('input:text')[nextIndex].focus();
                        }
                        else {
                            $('input:text')[nextIndex - 1].blur();
                            $('#btnAdd').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnAdd').click(function () {
                var div_code = $("#hdndivCode").val();
                if ($("#txtName").val() == "") { alert("Enter Doctor Name."); $('#txtName').focus(); return false; }

                  var qua = $('#<%=ddlQua.ClientID%> :selected').text();
                if (qua == "---Select---") { alert("Select Qualification (Based on Common)."); $('#ddlQua').focus(); return false; }

                var qual = $('#<%=ddlQual.ClientID%> :selected').text();
                if (qual == "---Select---") { alert("Select Qualification."); $('#ddlQual').focus(); return false; }


                var spe = $('#<%=ddlspeciality.ClientID%> :selected').text();

                if (spe == "---Select---") { alert("Select Speciality (Based on Common)."); $('#ddlspeciality').focus(); return false; }
                var spec = $('#<%=ddlSpec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlSpec').focus(); return false; }
                                 var state = $('#<%=ddlst.ClientID%> :selected').text();
                if (state == "--Select--") { alert("Select State."); $('#ddlst').focus(); return false; }
                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }
                
                  var visit = $('#<%=ddlvisit.ClientID%> :selected').text();
                if (visit == "---Select---") { alert("Select Visit."); $('#ddlvisit').focus(); return false; }

                if (visit == 1)
                {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }

                }
                else if (visit == 2)
                {
                     var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                }
                 else if (visit == 3)
                {
                     var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                     if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                        var day3 = $('#<%=ddlDay3.ClientID%> :selected').text();
                    if (day3 == "---Select---") { alert("Select Day3."); $('#ddlDay3').focus(); return false; }
                }
                //var fin = 0;
                //var j = 1;
                //            var Day1 = document.getElementById('ddlDay1');
                //            var Day2 = document.getElementById('ddlDay2');
                //            var Day3 = document.getElementById('ddlDay3');
                //            if (Day1.value != undefined || Day2.value != undefined || Day3.value != undefined) {
                //                if (j == Day1.value) {
                //                    fin += 1;
                //                }
                //                else if (j == Day2.value) {
                //                    fin += 1;
                //                }
                //                else if (j == Day3.value) {
                //                    fin += 1;
                //                }

                //            }
                //            if (fin < 5) {
                //                alert("Day " + j + " Should be a minimum of 5 (Dr's calls) in a day");
                //                $(this).focus();
                //                return false;
                //            }
                //            else if (fin > 17) {
                //                alert("Day " + j + " Should not Exceed of 17 (Dr's calls) in a day");
                //                $(this).focus();
                //                return false;
                //            }
                if ($("#txtAddress1").val() == "") {
                    alert("Please Enter Address"); $('#txtAddress1').focus(); return false;
                }
                if ($("#txtMobile").val() == "") { alert("Enter Mobile No."); $('#txtMobile').focus(); return false; }
                if ($("#txtstreet").val() == "") {
                    alert("Please Enter Street"); $('#txtstreet').focus(); return false;
                }
                if ($("#txtcity").val() == "") {
                    alert("Please Enter City"); $('#txtcity').focus(); return false;
                }
                if ($("#txtPin").val() == "") { 
                    alert("Please Enter Pinode"); $('#txtPin').focus(); return false;  
                }
                if ($("#txtRegNo").val() == "") { 
                    alert("Please Enter Registration Number"); $('#txtRegNo').focus(); return false;  
                }
                var Hq = $('#<%=ddlterr.ClientID%> :selected').text();
                if (Hq == "---Select---") { alert("Select Area Cluster Name."); $('#ddlterr').focus(); return false; }
                

                if ($("#txtHospital").val() == "") { alert("Enter Clinic Name."); $('#txtHospital').focus(); return false; }
                 if ($("#FilUpImage").val() == "") { alert("Please Upload Visiting Card"); $('#FilUpImage').focus(); return false; }

                $('#btnadddeact').click(function () {
                if (div_code == "62" || div_code == "63") {
                    if ($("#FilUpImage").val() == "") { alert("Please Upload Visiting Card"); $('#FilUpImage').focus(); return false; }
                    }
                     if ($("#txtRegNo").val() == "") { 
                    alert("Please Enter Registration Number"); $('#txtRegNo').focus(); return false;  
                }
            });
              
               <%-- var area = $('#<%=ddlarea.ClientID%> :selected').text();
                if (area == "---Select---") { alert("Select Area Name."); $('#ddlarea').focus(); return false; }--%>

                
            });
             $('#btnaddDeactSubmit').click(function () {
                var div_code = $("#hdndivCode").val();
                if ($("#txtName").val() == "") { alert("Enter Doctor Name."); $('#txtName').focus(); return false; }

                  var qua = $('#<%=ddlQua.ClientID%> :selected').text();
                if (qua == "---Select---") { alert("Select Qualification (Based on Common)."); $('#ddlQua').focus(); return false; }

                var qual = $('#<%=ddlQual.ClientID%> :selected').text();
                if (qual == "---Select---") { alert("Select Qualification."); $('#ddlQual').focus(); return false; }


                var spe = $('#<%=ddlspeciality.ClientID%> :selected').text();

                if (spe == "---Select---") { alert("Select Speciality (Based on Common)."); $('#ddlspeciality').focus(); return false; }
                var spec = $('#<%=ddlSpec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlSpec').focus(); return false; }
                                 var state = $('#<%=ddlst.ClientID%> :selected').text();
                if (state == "---Select---") { alert("Select State."); $('#ddlst').focus(); return false; }
                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }
                
                  var visit = $('#<%=ddlvisit.ClientID%> :selected').text();
                if (visit == "---Select---") { alert("Select Visit."); $('#ddlvisit').focus(); return false; }

                if (visit == 1)
                {
                    var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }

                }
                else if (visit == 2)
                {
                     var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                    if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                }
                 else if (visit == 3)
                {
                     var day1 = $('#<%=ddlDay1.ClientID%> :selected').text();
                    if (day1 == "---Select---") { alert("Select Day1."); $('#ddlDay1').focus(); return false; }
                     var day2 = $('#<%=ddlDay2.ClientID%> :selected').text();
                     if (day2 == "---Select---") { alert("Select Day2."); $('#ddlDay2').focus(); return false; }
                        var day3 = $('#<%=ddlDay3.ClientID%> :selected').text();
                    if (day3 == "---Select---") { alert("Select Day3."); $('#ddlDay3').focus(); return false; }
                 }

                if ($("#txtAddress1").val() == "") {
                    alert("Please Enter Address"); $('#txtAddress1').focus(); return false;
                }
                if ($("#txtMobile").val() == "") { alert("Enter Mobile No."); $('#txtMobile').focus(); return false; }
                if ($("#txtstreet").val() == "") {
                    alert("Please Enter Street"); $('#txtstreet').focus(); return false;
                }
                if ($("#txtcity").val() == "") {
                    alert("Please Enter City"); $('#txtcity').focus(); return false;
                 }
                  if ($("#txtRegNo").val() == "") { 
                    alert("Please Enter Registration Number"); $('#txtRegNo').focus(); return false;  
                }
                if ($("#txtPin").val() == "") {
                    alert("Please Enter Pinode"); $('#txtPin').focus(); return false;
                }

                var Hq = $('#<%=ddlterr.ClientID%> :selected').text();
                if (Hq == "---Select---") { alert("Select Area Cluster Name."); $('#ddlterr').focus(); return false; }
                

                if ($("#txtHospital").val() == "") { alert("Enter Clinic Name."); $('#txtHospital').focus(); return false; }
              if ($("#FilUpImage").val() == "") { alert("Please Upload Visiting Card"); $('#FilUpImage').focus(); return false; }
              
               <%-- var area = $('#<%=ddlarea.ClientID%> :selected').text();
                if (area == "---Select---") { alert("Select Area Name."); $('#ddlarea').focus(); return false; }--%>

                
            });
            $('#btnGo').click(function () {
                 var doctor = $('#<%=ddldoctor.ClientID%> :selected').text();
                if (doctor == "---Select---") { alert("Select Deactivate Doctor."); $('#ddldoctor').focus(); return false; }
            });
        }); 
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#btnSearch').click(function () {
                if ($("#txtDoctor").val() == "Doctor Name" && $("#txtunique").val() == "Unique No" && $("#txtMob").val() == "Mobile" && $("#ddlspec").val() == "Speciality" && $("#cboCountry").val() == "Patch" && $("#ddlstate").val() == "State" && $("#ddldiv").val() == "Division" && $("#ddlHQ").val() == "HQ") {
                    alert("Select any One"); $('#txtDoctor').focus(); return false;
                }


                //if ($("#txtDoctor").val() != "DoctorName") {
                //    if ($("#txtDoctor").val().length < 3) {

                //        alert("Please Enter Minimum 4 Characters"); $('#txtDoctor').focus(); return false;
                //    }
                //    else if ($("#cboCountry").val() == "AreaName" || $("#cboCountry").val() == null) {
                //        alert("Please Select Area Name"); $('#cboCountry').focus(); return false;
                //    }
                //}

            });
            //$('#btnRef').click(function () {
            //    if ($("#txtRef").val() == "") {
            //        alert("Please Enter Ref No"); $('#txtRef').focus(); return false;
            //    }
            //});
        }); 

    </script>
    <script type="text/javascript">
        function nospaces(t) {
            if (t.value.match(/\s/g)) {
                t.value = t.value.replace(/\s/g, '');
            }
        }
    </script>
    <%--<script type="text/javascript">
        $(document).ready(function () {
            $("#btnRef").attr('disabled', 'disabled');
            $("#txtRef").keypress(function () {
                if ($("#txtRef").val().length > 0) {
                    $("#btnRef").removeAttr('disabled');

                }
            });

            
        });
</script>--%>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <ucl:Menu ID="Menu1" runat="server" />
        <br />
        <asp:HiddenField runat="server" ID="hdndivCode" />
        <%--<center>
            <table width="91%">
                <tr>
                    <td style="width: 3.2%" />
                    <td>
                        <asp:Button ID="btnAdd" runat="server" CssClass="BUTTON" Text="Add Common Doctor"
                            BackColor="HotPink" ForeColor="White" Width="150px" OnClick="btnAdd_Click" />
                    </td>
                </tr>
            </table>
        </center>--%>
        <center>
            <asp:Panel runat="server" ID="pnl" Width="200px" BackColor="Yellow">
                <asp:RadioButton ID="rdoNew" runat="server" Text="New" Font-Size="14px" AutoPostBack="true"
                    Enabled="false" ForeColor="Red" Font-Bold="true" GroupName="Multi" OnCheckedChanged="rdoNew_CheckedChanged" />
                <asp:Label ID="lblimg" runat="server" Visible="false">                                        
                                      <img src="../../Images/fileimage.png" alt="" width="60px" height="17px" title="Access Denied,Contact Admin For Entry" />
                </asp:Label>
                &nbsp;&nbsp;
                <asp:RadioButton ID="rdoEx" Font-Size="14px" Checked="true" AutoPostBack="true" ForeColor="Red"
                    runat="server" Text="Existing" Font-Bold="true" GroupName="Multi" OnCheckedChanged="rdoEx_CheckedChanged" />
                <asp:Label ID="lblEximg" runat="server" Visible="false">                                        
                                      <img src="../../Images/Expicture.png" alt="" width="60px" height="17px" title="Access Denied,Contact Admin For Entry" />
                </asp:Label>
            </asp:Panel>
        </center>



       <%-- <center>
            <asp:Panel runat="server" ID="pnl" Width="200px" BackColor="Yellow">
                <asp:RadioButton ID="rdoNew" runat="server" Text="New" Font-Size="14px" AutoPostBack="true"
                    ForeColor="Red" Font-Bold="true" GroupName="Multi" OnCheckedChanged="rdoNew_CheckedChanged" />
                &nbsp;&nbsp;
                <asp:RadioButton ID="rdoEx" Font-Size="14px" Checked="true" AutoPostBack="true" ForeColor="Red"
                    runat="server" Text="Existing" Font-Bold="true" GroupName="Multi" OnCheckedChanged="rdoEx_CheckedChanged" />
            </asp:Panel>
        </center>
        <br />--%>


      <%--  <center>
            <asp:Label ID="lblcount" runat="server" Text="Not Possible to Add more than" ForeColor="#FF0066"
                Font-Bold="true" Font-Size="Large"></asp:Label>
            <span class="blink_me">&nbsp; &nbsp;<asp:Label ID="lblcnt0" runat="server" ForeColor="#0066FF"
                Font-Bold="true" Font-Size="XX-Large"></asp:Label></span> &nbsp;<asp:Label ID="lblcnt1"
                    runat="server" Text="Doctors" ForeColor="#FF0066" Font-Bold="true" Font-Size="Large"></asp:Label>
        </center>--%>
        <asp:Panel ID="pnlexist" runat="server">
            <center>
                <%--<table>
                <tbody>
                    <tr>
                        <td align="left">
                            <asp:Label ID="SearchBy" Font-Bold="true" runat="server" Text="SearchBy" ForeColor="Purple">
                            </asp:Label>
                            &nbsp;
                            <asp:DropDownList ID="ddlFields" SkinID="ddlRequired" runat="server" CssClass="DropDownList">
                                <asp:ListItem Selected="true" Value="">---Select---</asp:ListItem>
                                <asp:ListItem Value="0">ALL</asp:ListItem>
                                <asp:ListItem Value="C_Doctor_Name">Doctor Name</asp:ListItem>
                                <asp:ListItem Value="C_Doctor_HQ">HQ Name</asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtsearch" runat="server" SkinID="MandTxtBox" Width="150px" onfocus="this.style.backgroundColor='#E0EE9D'"
                                CssClass="TEXTAREA"></asp:TextBox>
                            <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" Text="Go" Width="30px"
                                Height="25px" CssClass="BUTTON"></asp:Button>
                        </td>
                    </tr>
                </tbody>
            </table>--%>
                <div class="roundbox boxshadow" style="width: 90%; border: solid 2px steelblue;">
                    <div class="gridheaderleft" style="background: pink; color: Black">
                        Search By <span style="float: right">
                            <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" BackColor="LightBlue"
                                Text="Search" Width="60px" Height="25px"></asp:Button>
                            <asp:Button ID="btnClear" OnClick="btnClear_Click" runat="server" BackColor="LightGreen"
                                Text="Clear" Width="60px" Height="25px"></asp:Button>
                        </span>
                    </div>
                    <div class="boxcontenttext" style="background: White;">
                        <div id="pnlPreviewSurveyData">
                            <br />
                            <table>
                                <tr>
                                    <td align="left" class="stylespc">
                                        <asp:TextBox ID="txtDoctor" runat="server" BorderColor="BlueViolet" onfocus="Focus(this.id,'DoctorName')"
                                            onblur="Blur(this.id,'DoctorName');" Width="240px" Height="30px" Font-Names="verdana"
                                            Font-Size="12px" CssClass="WaterMarkedTextBox" Text="Doctor Name"></asp:TextBox>
                                    </td>
                                     <td align="left" class="stylespc">
                                        <asp:TextBox ID="txtunique" runat="server" BorderColor="BlueViolet" onfocus="Focus(this.id,'Unique No')"
                                            onblur="Blur(this.id,'Unique No')" Width="240px" Height="30px" Font-Names="verdana"
                                            Font-Size="12px" CssClass="WaterMarkedTextBox" Text="Unique No"></asp:TextBox>
                                    </td>
                                    <td align="left" class="stylespc">
                                        <asp:TextBox ID="txtMob" runat="server" BorderColor="BlueViolet" onfocus="Focus(this.id,'Mobile')"
                                            onblur="Blur(this.id,'Mobile')" Width="240px" Height="30px" onkeypress="fnAllowNumeric(event);"
                                            CssClass="WaterMarkedTextBox" Font-Names="verdana" Font-Size="12px" MaxLength="10"
                                            Text="Mobile"></asp:TextBox>
                                    </td>
                                    <td align="left" class="stylespc">
                                        <asp:DropDownList runat="server" ID="ddlHQ" onblur="Blur(this.id,'HQ')" onfocus="Focus(this.id,'HQ')"
                                          class="chzn-select" Style="width: 240px;
                                            height: 60px">
                                        </asp:DropDownList>
                                    </td>
                                    <%--<td align="left" class="stylespc">
                                        <asp:DropDownList ID="ddlGender" runat="server" BorderColor="BlueViolet" Width="240px"
                                            Height="30px" CssClass="WaterMarkedTextBox" Font-Names="verdana" Font-Size="12px">
                                            <asp:ListItem Value="0" Selected="True" Text="Gender"></asp:ListItem>
                                            <asp:ListItem Value="M" Text="M"></asp:ListItem>
                                            <asp:ListItem Value="F" Text="F"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>--%>
                                    
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                       <td align="left" class="stylespc">
                                        <asp:DropDownList runat="server" ID="ddlSpe" onblur="Blur(this.id,'Speciality')" onfocus="Focus(this.id,'Speciality')"
                                           Style="width: 240px; " class="chzn-select" >
                                             <asp:ListItem Value="Speciality">Speciality</asp:ListItem>
                                                            <asp:ListItem Value="GP MBBS">GP MBBS</asp:ListItem>
<asp:ListItem Value="GP NON MBBS">GP NON MBBS</asp:ListItem>
<asp:ListItem Value="GASTROENTEROLOGIST">GASTROENTEROLOGIST</asp:ListItem>
<asp:ListItem Value="CONSULTING  PHYSICIAN">CONSULTING  PHYSICIAN</asp:ListItem>
<asp:ListItem Value="SURGEON">SURGEON</asp:ListItem>
<asp:ListItem Value="GYNECOLOGIST">GYNECOLOGIST</asp:ListItem>
<asp:ListItem Value="PEDIATRICIAN">PEDIATRICIAN</asp:ListItem>
<asp:ListItem Value="ENT">ENT</asp:ListItem>
<asp:ListItem Value="ORTHOPAEDIC">ORTHOPAEDIC</asp:ListItem>
<asp:ListItem Value="RHEUMATOLOGIST">RHEUMATOLOGIST</asp:ListItem>
<asp:ListItem Value="NEUROLOGIST">NEUROLOGIST</asp:ListItem>
<asp:ListItem Value="DENTIST">DENTIST</asp:ListItem>
<%--<asp:ListItem Value="PHYSICIAN">PHYSICIAN</asp:ListItem>--%>
<asp:ListItem Value="DIABETOLOGIST">DIABETOLOGIST</asp:ListItem>
<asp:ListItem Value="ENDOCRINOLOGIST">ENDOCRINOLOGIST</asp:ListItem>
<asp:ListItem Value="CARDIOLOGIST">CARDIOLOGIST</asp:ListItem>
<asp:ListItem Value="NEPHROLOGIST">NEPHROLOGIST</asp:ListItem>
<asp:ListItem Value="CHEST PHYSICIAN (PULMONOLOGIST)">CHEST PHYSICIAN (PULMONOLOGIST)</asp:ListItem>
<asp:ListItem Value="DERMATOLOGIST">DERMATOLOGIST</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>

                                    <td align="left" class="stylespc">
                                        <asp:DropDownList runat="server" ID="cboCountry" onblur="Blur(this.id,'AreaName')"
                                            onfocus="Focus(this.id,'AreaName')" class="chzn-select" Style="width: 240px;
                                            height: 60px">
                                        </asp:DropDownList>
                                    </td>
                                    
                                    <td align="left" class="stylespc">
                                       <asp:DropDownList runat="server" ID="ddlstate" onblur="Blur(this.id,'State')" onfocus="Focus(this.id,'State')"
                                         class="chzn-select" Style="width: 240px;
                                            height: 60px">
                                        </asp:DropDownList>
                                        </td>
                                    <td align="left" class="stylespc">
                                       <asp:DropDownList runat="server" ID="ddldiv" onblur="Blur(this.id,'Division')" onfocus="Focus(this.id,'Division')"
                                         class="chzn-select" Style="width: 240px;
                                            height: 60px">
                                        </asp:DropDownList>
                                    </td>
                                   
                                </tr>
                                
                                <%-- <tr>
                            <td colspan="5">
                            <asp:RegularExpressionValidator Display = "Dynamic" ControlToValidate = "txtDoctor" ID="RegularExpressionValidator2" ValidationExpression = "^[\s\S]{8,}$" runat="server" ErrorMessage="Doctor Name Minimum 8 Characters Required."></asp:RegularExpressionValidator>
                            </td>
                            </tr>--%>
                            </table>
                            <br />
                        </div>
                    </div>
                </div>
              <%--  <br />
                <asp:Label ID="lblRef" runat="server" Text="Ref No Search"></asp:Label>
                &nbsp;
                <asp:TextBox ID="txtRef" runat="server" SkinID="MandTxtBox" onkeypress="CheckNumeric(event);"></asp:TextBox>
                &nbsp;
                <asp:Button ID="btnRef" runat="server" Text="Go" Width="30px" Height="25px" BackColor="LightBlue"
                    OnClick="btnRef_Click" />--%>
            </center>
            <br />
            <center>
                <table width="100%" align="center">
                    <tbody>
                        <tr>
                            <td align="center">
                                <asp:HiddenField runat="server" ID="hdnSfCode" />
                                <asp:HiddenField runat="server" ID="hdnMode" />
                                <asp:GridView ID="grdDoctor" runat="server" Width="85%" HorizontalAlign="Center"
                                    EmptyDataText="No Records Found" AutoGenerateColumns="false" GridLines="None"
                                    OnPageIndexChanging="grdDoctor_PageIndexChanging" AllowPaging="true" CssClass="mGridImg"
                                    AlternatingRowStyle-CssClass="alt" AllowSorting="True" PageSize="50">
                                    <PagerStyle CssClass="gridview1"></PagerStyle>
                                    <HeaderStyle Font-Bold="False" />
                                    <SelectedRowStyle BackColor="BurlyWood" />
                                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdDoctor.PageIndex * grdDoctor.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Unique No." ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcom" runat="server" Text='<%#Eval("Unique_No")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Common Doctor Name" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocName" runat="server" Text='<%#Eval("C_Doctor_Name")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Qualification" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQua" runat="server" Text='<%# Bind("C_Doctor_Qual_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Speciality" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSpl" runat="server" Text='<%# Bind("C_Doctor_Spl_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Address" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAddr" runat="server" Text='<%# Bind("C_Doctor_Address") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Mobile" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMob" runat="server" Text='<%# Bind("C_Doctor_Mobile") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Patch" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCity" runat="server" Text='<%# Bind("Drs_City") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="HQ" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHQ" runat="server" Text='<%# Bind("C_Doctor_HQ") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      
                                       
                                      <%--  <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="PinCode" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPin" runat="server" Text='<%# Bind("Pincode") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <%--<asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="HQ" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHq" runat="server" Text='<%# Bind("C_Doctor_HQ") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <%--      <asp:HyperLinkField HeaderText="Click" Text="Click here to Add" DataNavigateUrlFormatString="Common_Doctor_Updation_FDC.aspx?type=1&C_Doctor_Code={0}"
                                        DataNavigateUrlFields="C_Doctor_Code" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White">
                                        <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                                        </ControlStyle>
                                        <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                                    </asp:HyperLinkField>--%>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <%--     <a href="#" onclick='openWindow("<%# Eval("C_Doctor_Code") %>");'>Click here to Add</a>--%>
                                                <asp:LinkButton ID="lnkcount" runat="server" CausesValidation="False" Text='Send to Approval'
                                                    OnClientClick='<%# "return openWindow(\"" + Eval("C_Doctor_Code") + "\",\"" +  Eval("C_Doctor_Code")  + "\");" %>'>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                        BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                        VerticalAlign="Middle" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </center>
        </asp:Panel>
        <center>
            <asp:Panel ID="pnlNew" runat="server" Width="100%">
                <center>
                    <div class="roundbox boxshadow" style="width: 80%; border: solid 2px steelblue;">
                        <div class="gridheaderleft">
                            Doctor Details
                        </div>
                        <div class="boxcontenttext" style="background: White;">
                            <div id="Div1">
                                <br />
                                <table>
                                    <tr>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblName" Font-Names="Verdana" Font-Bold="true" Font-Size="14px" Width="180px"
                                                            runat="server"><span style="Color:Red">*</span>Listed Doctor Name </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtName" runat="server" Width="220px" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                                                            onblur="this.style.backgroundColor='White'"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                  <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label11" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Qualification (Based on Common)</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                  <%--    <asp:TextBox ID="txtqual" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="180px"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlQua" runat="server"  Style="width: 200px;"
                                                           >
                                                              <asp:ListItem Value="---Select---">---Select---</asp:ListItem>
                                                          <asp:ListItem Value="BAMS">BAMS</asp:ListItem>
<asp:ListItem Value="BDS">BDS</asp:ListItem>
<asp:ListItem Value="BHMS">BHMS</asp:ListItem>
<asp:ListItem Value="DA">DA</asp:ListItem>
<asp:ListItem Value="D CARD">D CARD</asp:ListItem>
<asp:ListItem Value="DCH">DCH</asp:ListItem>
<asp:ListItem Value="D DIAB">D DIAB</asp:ListItem>
<asp:ListItem Value="DGO">DGO</asp:ListItem>
<asp:ListItem Value="DHMS">DHMS</asp:ListItem>
<asp:ListItem Value="DLO">DLO</asp:ListItem>
<asp:ListItem Value="DM">DM</asp:ListItem>
<asp:ListItem Value="DNB">DNB</asp:ListItem>
<asp:ListItem Value="D ORTHO">D ORTHO</asp:ListItem>
<asp:ListItem Value="DPM">DPM</asp:ListItem>
<asp:ListItem Value="DTCD">DTCD</asp:ListItem>
<asp:ListItem Value="DVD">DVD</asp:ListItem>
<asp:ListItem Value="FRCOG">FRCOG</asp:ListItem>
<asp:ListItem Value="FRCP">FRCP</asp:ListItem>
<asp:ListItem Value="FRCS">FRCS</asp:ListItem>
<asp:ListItem Value="MBBS">MBBS</asp:ListItem>
<asp:ListItem Value="MCH">MCH</asp:ListItem>
<asp:ListItem Value="MD ">MD </asp:ListItem>
<asp:ListItem Value="MDS">MDS</asp:ListItem>
<asp:ListItem Value="MRCOG">MRCOG</asp:ListItem>
<asp:ListItem Value="MRCP">MRCP</asp:ListItem>
<asp:ListItem Value="MS">MS</asp:ListItem>
<asp:ListItem Value="NON MBBS">NON MBBS</asp:ListItem>
<asp:ListItem Value="OTHERS">OTHERS</asp:ListItem>

                                                            </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblQual" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Qualification </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlQual" class="chzn-select" Style="width: 160px; height: 60px"
                                                            runat="server" SkinID="ddlRequired">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label9" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Category </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlCatg" class="chzn-select" Style="width: 160px; height: 60px"
                                                            runat="server" SkinID="ddlRequired" AutoPostBack="true" OnSelectedIndexChanged="ddlCatg_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                 <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label12" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px" Enabled="false" ><span style="Color:Red">*</span>No of Visit</asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                              <td class="space" align="left">
                                              <asp:DropDownList ID="ddlvisit"  runat="server" SkinID="ddlRequired" Enabled="false"
                                                        >
                                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="1">1</asp:ListItem>
                                                        <asp:ListItem Value="2">2</asp:ListItem>
                                                        <asp:ListItem Value="3">3</asp:ListItem>
                                                    </asp:DropDownList>
                                                  </td>
                                            </tr>
                                        <tr>
                                                <td class="space" align="left">
                                                <asp:Label ID="Label13" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px" ><span style="Color:Red">*</span>DAY1/DAY2/DAY3</asp:Label>
                                            </td>
                                            <td>
                                                :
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
                                                        <asp:Label ID="lblAddress" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Address </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtAddress1" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="300px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblMobile" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Mobile No</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtMobile" onkeypress="CheckNumeric(event);" runat="server" SkinID="MandTxtBox"
                                                            onfocus="this.style.backgroundColor='LavenderBlush'" onkeyup="nospaces(this)"  onpaste="return ValidatePaste(event);" 
                                                            onblur="this.style.backgroundColor='White'" Width="140px" MaxLength="10"></asp:TextBox>
                                                    </td>
                                                </tr>
                                               
                                                 <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label2" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Street Name </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                      <asp:TextBox ID="txtstreet" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="250px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label3" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>City </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                      <asp:TextBox ID="txtcity" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="250px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                              <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label6" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Pin Code </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                      <asp:TextBox ID="txtPin" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="250px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                     <td class="space" align="left">
                                                        <asp:Label ID="lblVis" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Visiting Card </asp:Label>
                                                    </td>
                                                     <td class="space" align="left">
                                                              <asp:FileUpload ID="FilUpImage" runat="server" />
                                                         </td>
                                                    
                                                </tr>
                                                 
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label4" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Gender</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlGen" runat="server" SkinID="ddlRequired">
                                                            <asp:ListItem Value="" Selected="True" Text="--Select--"></asp:ListItem>
                                                            <asp:ListItem Value="M" Text="M"></asp:ListItem>
                                                            <asp:ListItem Value="F" Text="F"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                               
                                                 <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label10" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Speciality (Based on Common)</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlspeciality" runat="server"  Style="width: 200px;"
                                                           >
                                                              <asp:ListItem Value="---Select---">---Select---</asp:ListItem>
                                                            <asp:ListItem Value="GP MBBS">GP MBBS</asp:ListItem>
<asp:ListItem Value="GP NON MBBS">GP NON MBBS</asp:ListItem>
<asp:ListItem Value="GASTROENTEROLOGIST">GASTROENTEROLOGIST</asp:ListItem>
<asp:ListItem Value="CONSULTING  PHYSICIAN">CONSULTING  PHYSICIAN</asp:ListItem>
<asp:ListItem Value="SURGEON">SURGEON</asp:ListItem>
<asp:ListItem Value="GYNECOLOGIST">GYNECOLOGIST</asp:ListItem>
<asp:ListItem Value="PEDIATRICIAN">PEDIATRICIAN</asp:ListItem>
<asp:ListItem Value="ENT">ENT</asp:ListItem>
<asp:ListItem Value="ORTHOPAEDIC">ORTHOPAEDIC</asp:ListItem>
<asp:ListItem Value="RHEUMATOLOGIST">RHEUMATOLOGIST</asp:ListItem>
<asp:ListItem Value="NEUROLOGIST">NEUROLOGIST</asp:ListItem>
<asp:ListItem Value="DENTIST">DENTIST</asp:ListItem>
<%--<asp:ListItem Value="PHYSICIAN">PHYSICIAN</asp:ListItem>--%>
<asp:ListItem Value="DIABETOLOGIST">DIABETOLOGIST</asp:ListItem>
<asp:ListItem Value="ENDOCRINOLOGIST">ENDOCRINOLOGIST</asp:ListItem>
<asp:ListItem Value="CARDIOLOGIST">CARDIOLOGIST</asp:ListItem>
<asp:ListItem Value="NEPHROLOGIST">NEPHROLOGIST</asp:ListItem>
<asp:ListItem Value="CHEST PHYSICIAN (PULMONOLOGIST)">CHEST PHYSICIAN (PULMONOLOGIST)</asp:ListItem>
<asp:ListItem Value="DERMATOLOGIST">DERMATOLOGIST</asp:ListItem>

                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblSpec" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Speciality </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlSpec" runat="server" class="chzn-select" Style="width: 200px;
                                                            height: 60px" SkinID="ddlRequired">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label8" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>State</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                      
                                                    <asp:DropDownList ID="ddlst" runat="server"  class="chzn-select" Style="width: 200px;
                                                            height: 60px" SkinID="ddlRequired">
                                                        <asp:ListItem Value="-1">---Select---</asp:ListItem>
                                                        <asp:ListItem Value="0">ArunachalaPradesh</asp:ListItem>
                                                        <asp:ListItem Value="1">AndraPradesh</asp:ListItem>
                                                        <asp:ListItem Value="2">Assam</asp:ListItem>
                                                        <asp:ListItem Value="3">Bihar</asp:ListItem>
                                                        <asp:ListItem Value="4">Chattisgarh</asp:ListItem>
                                                        <asp:ListItem Value="5">Goa</asp:ListItem>
                                                        <asp:ListItem Value="6">Gujarat</asp:ListItem>
                                                        <asp:ListItem Value="7">Haryana</asp:ListItem>
                                                        <asp:ListItem Value="8">Himachal Pradesh</asp:ListItem>
                                                        <asp:ListItem Value="9">Jammu and Kashmir</asp:ListItem>
                                                        <asp:ListItem Value="10">Jharkhand</asp:ListItem>
                                                        <asp:ListItem Value="11">Karnataka</asp:ListItem>
                                                        <asp:ListItem Value="12">Kerala</asp:ListItem>
                                                        <asp:ListItem Value="13">Madhya Pradesh</asp:ListItem>
                                                        <asp:ListItem Value="14">Maharashtra</asp:ListItem>
                                                        <asp:ListItem Value="15">Manipur</asp:ListItem>
                                                        <asp:ListItem Value="16">Meghalaya</asp:ListItem>
                                                        <asp:ListItem Value="17">Mizoram</asp:ListItem>
                                                        <asp:ListItem Value="18">NagaLand</asp:ListItem>
                                                        <asp:ListItem Value="19">Odisha</asp:ListItem>
                                                        <asp:ListItem Value="20">Punjab</asp:ListItem>
                                                        <asp:ListItem Value="21">Rajasthan</asp:ListItem>
                                                        <asp:ListItem Value="22">Sikkim</asp:ListItem>
                                                        <asp:ListItem Value="23">Tamil Nadu</asp:ListItem>
                                                        <asp:ListItem Value="24">Tripura</asp:ListItem>
                                                        <asp:ListItem Value="25">Uttaranchal</asp:ListItem>
                                                        <asp:ListItem Value="26">Uttar Pradesh</asp:ListItem>
                                                        <asp:ListItem Value="27">West Bengal</asp:ListItem>
                                                        <asp:ListItem Value="28">Andaman and Niccobar Islands</asp:ListItem>
                                                        <asp:ListItem Value="29">Chandigarh</asp:ListItem>
                                                        <asp:ListItem Value="30">Dadra and Nagar Haveli</asp:ListItem>
                                                        <asp:ListItem Value="31">Daman and Diu</asp:ListItem>
                                                        <asp:ListItem Value="32">Delhi</asp:ListItem>
                                                        <asp:ListItem Value="33">Pondicherry</asp:ListItem>
                                                       <%-- <asp:ListItem Value="34">Mumbai</asp:ListItem>--%>
                                                        <asp:ListItem Value="35">Telangana</asp:ListItem>
                                                      <%--  <asp:ListItem Value="36">Srinagar</asp:ListItem>--%>
                                                        <asp:ListItem Value="37">Nepal</asp:ListItem>
                                                     <%--   <asp:ListItem Value="38">Buton</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </td>
                                                  
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblH" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Patch </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlterr" class="chzn-select" Style="width: 200px; height: 60px"
                                                            runat="server" SkinID="ddlRequired">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblDOB" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"
                                                            Text="DOB "></asp:Label>
                                                    </td>
                                                    <td>
                                                        :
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
                                                            Text="DOW "></asp:Label>
                                                    </td>
                                                    <td>
                                                        :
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
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label5" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Clinic Name</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtHospital" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label1" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Clinic Address</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtHosAddress" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="200px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblCa" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Area Name</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList runat="server" ID="ddlarea" class="chzn-select" Style="width: 200px;
                                                            height: 60px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label7" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Mail ID</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtMail" runat="server" Width="120px" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblregno" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Registration Number</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtRegNo" runat="server" Width="120px" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <div class="row justify-content-center">
                    <asp:Label ID="lblSelect" Text=" Expected Business" runat="server" Visible="false" Font-Bold="true" Font-Size="14px" ></asp:Label>
                </div>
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
                                            <asp:HiddenField ID="hdnPrdCode" runat="server" Value='<%# Eval("Product_Detail_Code") %>' />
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
                                <br />
                                <asp:Button ID="btnAdd" runat="server" Text="New Doctor Add" BackColor="LightBlue" Width="130px"
                                    OnClick="btnAdd_Click" OnClientClick="return validateGridView();" /> &nbsp;&nbsp;
                                 <asp:Button ID="btnadddeact" BackColor="LightBlue" runat="server" CssClass="BUTTON" Text="New Doctor Add against Deactivate Doctor" Width="270px" OnClick="btnadddeact_Click" />
                                <br />
                                <br />
                                      <asp:Panel ID="pnldoc" runat="server" Visible="false">
                    <table id="tbl">
                        <tr>

                            <td align="left" class="stylespc">
                                <asp:Label ID="Label14" runat="server" Text="Select Deactivate Doctor Name" SkinID="lblMand"></asp:Label>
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
                                AutoGenerateColumns="false" GridLines="None" CssClass="mGridImg"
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
                                          <br />
                    <asp:Button ID="btnaddDeactSubmit" runat="server" BackColor="LightBlue" Text="Submit" Visible="false"
                    Width="70px" OnClick="btnaddDeactSubmit_Click" OnClientClick="return validateGridView();"  />
                                            <br />
                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </center>
            </asp:Panel>
         
        </center>
        <script src="../../JsFiles/chosen.jquery.js" type="text/javascript"></script>
        <script type="text/javascript">            $(".chzn-select").chosen(); $(".chzn-select-deselect").chosen({ allow_single_deselect: true }); </script>
    </div>
    </form>
</body>
</html>
