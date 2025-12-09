<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Unique_Dr_View_admin.aspx.cs"
    Inherits="MasterFiles_Common_Doctors_Unique_Dr_View_admin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
            padding: 10px 10px;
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

            var Multi = label * label1; // Multiply rate and quantity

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
    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
     <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
        <link href="../../css/chosen.css" rel="stylesheet" type="text/css" />
    <script src="../../JsFiles/jquery.min.js" type="text/javascript"></script>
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
     <script src="../../JsFiles/jquery-1.4.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://code.jquery.com/jquery-1.10.2.js"></script>
    <script src="../../JsFiles/jquery.tooltip.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $(".gridImages").tooltip({
                track: true,
                delay: 0,
                showURL: false,
                fade: 100,
                bodyHandler: function () {
                    return $($(this).next().html());
                },
                showURL: false
            });
        })
    </script>
    
    <script type="text/javascript">
        $(document).ready(function () {

           
          
            $('#btnApprove').click(function () {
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
                var Hq = $('#<%=ddlterr.ClientID%> :selected').text();
                if (Hq == "---Select---") { alert("Select Area Cluster Name."); $('#ddlterr').focus(); return false; }


                if ($("#txtHospital").val() == "") { alert("Enter Clinic Name."); $('#txtHospital').focus(); return false; }
               // if ($("#txtHosAddress").val() == "") { alert("Enter Clinic Address."); $('#txtHosAddress').focus(); return false; }
             
              //  if ($("#lblCity").val() == "") { alert("Enter City."); $('#lblCity').focus(); return false; }
              //  if ($("#txtPincode").val() == "") { alert("Enter Pincode."); $('#txtPincode').focus(); return false; }
               

               // if ($('#FilUpImage').val() == "") { alert("Please Select Visiting Card."); $('#FilUpImage').focus(); return false; }

            });

        }); 
    </script>
    
    
</head>
<body onunload="window.opener.location=window.opener.location;">
    <form id="form1" runat="server">
    <br />
    <div>
        <center>
            <h2 style="color: Blue; font-weight: bold; text-decoration: underline">
                New Unique Dr Approval - View</h2>
            <br />
            <asp:Panel ID="pnlNew" runat="server" Width="100%">
                <center>
                    <div class="roundbox boxshadow" style="width: 85%; border: solid 2px steelblue;">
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
                                                            runat="server" SkinID="ddlRequired"  AutoPostBack="true" OnSelectedIndexChanged="ddlCatg_SelectedIndexChanged">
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
                                                            onblur="this.style.backgroundColor='White'" Width="211px"></asp:TextBox>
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
                                                        <asp:Label ID="lblMobile" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Mobile No</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtMobile" onkeypress="CheckNumeric(event);" runat="server" SkinID="MandTxtBox"
                                                            onfocus="this.style.backgroundColor='LavenderBlush'" onkeyup="nospaces(this)"
                                                            onblur="this.style.backgroundColor='White'" Width="140px" MaxLength="10"></asp:TextBox>
                                                    </td>
                                                </tr>
                                             <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblRegNo" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Registration No</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtRegNo" onkeypress="CheckNumeric(event);" runat="server" SkinID="MandTxtBox"
                                                            onfocus="this.style.backgroundColor='LavenderBlush'" onkeyup="nospaces(this)"
                                                            onblur="this.style.backgroundColor='White'" Width="140px" MaxLength="10"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                             <asp:GridView ID="gvProductList" runat="server" OnRowDataBound="gvProductList_RowDataBound"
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
                                                        <asp:ListItem Value="28">Andaman and Nicobar</asp:ListItem>
                                                        <asp:ListItem Value="29">Chandigarh</asp:ListItem>
                                                        <asp:ListItem Value="30">Dadra and Nagar Haveli</asp:ListItem>
                                                        <asp:ListItem Value="31">Daman and Diu</asp:ListItem>
                                                        <asp:ListItem Value="32">Delhi</asp:ListItem>
                                                        <asp:ListItem Value="33">Pondicherry</asp:ListItem>
                                                      <%--  <asp:ListItem Value="34">Mumbai</asp:ListItem>--%>
                                                        <asp:ListItem Value="35">Telangana</asp:ListItem>
                                                       <%-- <asp:ListItem Value="36">Srinagar</asp:ListItem>--%>
                                                        <asp:ListItem Value="37">Nepal</asp:ListItem>
                                                      <%--  <asp:ListItem Value="38">Buton</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </td>
                                                  
                                                </tr>
                                                <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblH" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Patch</asp:Label>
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
                                                        <asp:Label ID="lblCa" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Area Name</asp:Label>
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
                                                                <td>
                                                                      <asp:Label ID="lblVis" runat="server" CssClass="label"></asp:Label>
                                                                </td>
                                                            </tr>
                                                <asp:DataList ID="dtvis" runat="server" HorizontalAlign="Center">
                                           <ItemTemplate>
                                               <div>
                                            <asp:Image ID="imgHome" ImageUrl='<%# Eval("Visiting_Card") %>' Width="200px" ImageAlign="Top"
                                                   runat="server" />
                                                </div>
                                 </ItemTemplate>
                            </asp:DataList>
                                            </table>
                                        </td>
                                    </tr>
                                    </table>
                             
                                <br />
                                <br />
                                <%--   <asp:Button ID="btnAdd" runat="server" Text="Submit" BackColor="LightBlue" Width="70px"
                                    OnClick="btnAdd_Click" />--%>
                                <br />
                                <br />
                            </div>
                        </div>
                    </div>
                </center>
            </asp:Panel>
        </center>
        <br />
        <center>
            <asp:Button ID="btnApprove" runat="server" CssClass="BUTTON" Text="Approve - New UniqueDR"
                Width="170px" BackColor="LightBlue" OnClick="btnApprove_Click" />&nbsp;
            <asp:Button ID="btnReject" runat="server" CssClass="BUTTON" Text="Reject" Width="70px"
                BackColor="LightBlue" OnClick="btnReject_Click" />
            <asp:Label ID="lblRejectReason" Text="Reject Reason : " Visible="false" SkinID="lblMand"
                runat="server"></asp:Label>
            &nbsp;
            <asp:TextBox ID="txtreject" runat="server" TextMode="MultiLine" BorderStyle="Solid"
                BorderColor="Gray" Visible="false" Height="70px" Width="350px"></asp:TextBox>
            &nbsp
            <asp:Button ID="btnSubmit" CssClass="BUTTON" Width="140px" BackColor="LightBlue"
                runat="server" Visible="false" OnClientClick="return validate();" Text="Confirm Reject"
                OnClick="btnSubmit_Click" />
        </center>
    </div>
    <br />
    <asp:Panel ID="Panel1" runat="server" Width="100%">
        <center>
            <div class="roundbox boxshadow" style="width: 80%; border: solid 2px steelblue;">
                <div class="gridheaderleft">
                    Search Result (Same Name with Mobile Number)
                </div>
                <div class="boxcontenttext" style="background: White;">
                    <div id="Div2">
                        <center>
                            <table width="100%" align="center">
                                <tbody>
                                    <tr>
                                        <td align="center">
                                            <asp:GridView ID="grdDoctor" runat="server" Width="85%" HorizontalAlign="Center"
                                                EmptyDataText="No Records Found" AutoGenerateColumns="false" GridLines="None"
                                                CssClass="mGridImg" AlternatingRowStyle-CssClass="alt">
                                                <PagerStyle CssClass="gridview1"></PagerStyle>
                                                <HeaderStyle Font-Bold="False" />
                                                <SelectedRowStyle BackColor="BurlyWood" />
                                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdDoctor.PageIndex * grdDoctor.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Ref No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblcom" runat="server" Text='<%#Eval("C_Doctor_Code")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Common Doctor Name" ItemStyle-HorizontalAlign="Left"
                                                        HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDocName" runat="server" Text='<%#Eval("C_Doctor_Name")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Qualification" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblQua" runat="server" Text='<%# Bind("C_Doctor_Qual_Name") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Speciality" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSpl" runat="server" Text='<%# Bind("C_Doctor_Spl_Name") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Clinic Name" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblClinic" runat="server" Text='<%# Bind("C_Doc_Hospital") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Clinic Address" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAddr" runat="server" Text='<%# Bind("C_Doctor_Hos_Addr") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Mobile" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMob" runat="server" Text='<%# Bind("C_Doctor_Mobile") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Area Name" HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCity" runat="server" Text='<%# Bind("Drs_City") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                  
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="HQ" Visible="false"
                                                        HeaderStyle-ForeColor="Black">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblHq" runat="server" Text='<%# Bind("C_Doctor_HQ") %>'></asp:Label>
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
                    </div>
                </div>
                
            </div>
        <br />
       
            </center>
    </asp:Panel>
     <script src="../../JsFiles/chosen.jquery.js" type="text/javascript"></script>
        <script type="text/javascript">            $(".chzn-select").chosen(); $(".chzn-select-deselect").chosen({ allow_single_deselect: true }); </script>
    </form>
</body>
</html>
