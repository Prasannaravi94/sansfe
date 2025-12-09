<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Unique_DR_Updation_View.aspx.cs" Inherits="MasterFiles_Unique_DR_Unique_DR_Updation_View" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="Select/select2.css" rel="stylesheet" />
    <script src="Select/select2.js"></script>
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

        .gridview1 {
            background-color: #336699;
            border-style: none;
            padding: 2px;
            margin: 2% auto;
        }

            .gridview1 a {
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

                .gridview1 a:hover {
                    background-color: #1e8d12;
                    color: #fff;
                }

            .gridview1 td {
                border-style: none;
            }

            .gridview1 span {
                background-color: #ae2676;
                color: #fff;
                -o-box-shadow: 1px 1px 1px #111;
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
                border-radius: 50%;
                padding: 5px 7px 5px 7px;
            }

        .mGridImg1 {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }

            .mGridImg1 td {
                padding: 2px;
                border-color: Black;
                background: F2F1ED;
                font-size: small;
                font-family: Calibri;
            }

            .mGridImg1 th {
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

            .mGridImg1 .pgr {
                background: #336699;
            }

                .mGridImg1 .pgr table {
                    margin: 5px 0;
                }

                .mGridImg1 .pgr td {
                    border-width: 0;
                    text-align: left;
                    padding: 0 6px;
                    border-left: solid 1px #666;
                    font-weight: bold;
                    color: Red;
                    line-height: 12px;
                }

                .mGridImg1 .pgr a {
                    color: White;
                    text-decoration: none;
                }

                    .mGridImg1 .pgr a:hover {
                        color: #000;
                        text-decoration: none;
                    }
    </style>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript">


        $(document).ready(function () {
            //   $('input:text:first').focus();
            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);

                    if ($('input:text')[curIndex].value == '') {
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
                var txt = document.getElementById("txtDoctor");
                var mob = document.getElementById("txtMobile");
                if ($("#txtAddress1").val() == "") {
                    alert("Please Enter Clinic / Hospital Address"); $('#txtAddress1').focus(); return false;
                }
                if ($("#txtstreet").val() == "") {
                    alert("Please Enter Street"); $('#txtstreet').focus(); return false;
                }
                if ($("#txtcity").val() == "") {
                    alert("Please Enter City"); $('#txtcity').focus(); return false;
                }
                if ($("#txtPin").val() == "") {
                    alert("Please Enter Pinode"); $('#txtPin').focus(); return false;
                }
                   var spec = $('#<%=ddlSpec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlSpec').focus(); return false; }
                 var qua = $('#<%=ddlQua.ClientID%> :selected').text();
                if (qua == "---Select---") { alert("Select Qualification."); $('#ddlQua').focus(); return false; }
                if ($("#txtMobile").val() == "") {
                    alert("Please Enter Mobile"); $('#txtMobile').focus(); return false;
                }
                if (!$('#txtMobile').val().match('[0-9]{10}')) {
                    alert("Please Enter 10 digit Mobile Number");
                    return false;
                }
                if ($("#txtMail").val() == "") {
                    alert("Please Enter Mail Id"); $('#txtMail').focus(); return false;
                }
            });
        });

    </script>
</head>
<%--<body onunload="window.opener.location=window.opener.location;">--%>
    <body>
    <form id="form1" runat="server">
        <div>
            <asp:Panel ID="pnlNew" runat="server" Width="100%">

                <center>
           
   <h1 id="d" runat="server" style="color:red">  Medley - Doctor Updation</h1>
             
          <br />
                  <br />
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
                                                        <asp:TextBox ID="txtName" runat="server" Width="220px" Enabled="false" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                                                            onblur="this.style.backgroundColor='White'"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label6" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Address</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtaddr" runat="server" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="250px"  ></asp:TextBox>
                                                    </td>
                                                </tr>
                                                  <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblAddress" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Name of Clinic / Hospital</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtAddress1" runat="server" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="250px"  ></asp:TextBox>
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
                                                        <asp:Label ID="Label5" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>City </asp:Label>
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
                                                        <asp:Label ID="Label4" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Pin Code </asp:Label>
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
                                                        <asp:Label ID="Label3" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>State</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                      
                                                    <asp:DropDownList ID="ddlst" runat="server" Width="200px">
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
                                                        <asp:ListItem Value="34">Mumbai</asp:ListItem>
                                                        <asp:ListItem Value="35">Telangana</asp:ListItem>
                                                        <asp:ListItem Value="36">Srinagar</asp:ListItem>
                                                        <asp:ListItem Value="37">Nepal</asp:ListItem>
                                                        <asp:ListItem Value="38">Buton</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                  
                                                </tr>
                                              <%--  <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label5" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Hospital Name</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtHospital" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>--%>
                                                  <%-- <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="Label2" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Clinic / Hospital Address </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txthosadd" runat="server" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="450px" Height="100px" TextMode="MultiLine"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                --%>
                                              
                                              
                                                
                                               <%-- <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblH" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Area Cluster Name</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlterr" class="chzn-select" Style="width: 200px; height: 60px"
                                                            runat="server" SkinID="ddlRequired">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>--%>
                                                                   
                                            </table>
                                           
                                        </td>
                                    <td  valign="top">
                                                <table>
                                                    
                                              
                                                     <tr>
                                                    <td class="space" align="left">
                                                        <asp:Label ID="lblSpec" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Speciality </asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:DropDownList ID="ddlSpec" runat="server"  Style="width: 200px;"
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
                                                        <asp:Label ID="lblQual" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Qualification </asp:Label>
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
                                                        <asp:Label ID="Label7" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px"><span style="Color:Red">*</span>Mail ID</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtMail" runat="server" Width="150px" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'"></asp:TextBox>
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
                                                            Text="DOA "></asp:Label>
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
                                                        <asp:Label ID="Label1" runat="server" Font-Names="Verdana" Font-Bold="true" Font-Size="14px">Registration No</asp:Label>
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td class="space" align="left">
                                                        <asp:TextBox ID="txtReg" runat="server" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='LavenderBlush'"
                                                            onblur="this.style.backgroundColor='White'" Width="200px"></asp:TextBox>
                                                    </td>
                                                </tr>
                            
                                                </table>

                                            </td>
                                    </tr>
                                   
                                    </table>
                             
                                <br />
                                <br />
                               <asp:Button ID="btnAdd" runat="server" Text="Update" BackColor="LightBlue" Width="70px" OnClick="btnAdd_Click"
                                   />
                                <br />
                                <br />
                                  <script>
                                      $(document).ready(function () {

                                          $("#ddlst").select2();
                                          $("#ddlSpec").select2();
                                          $("#ddlQua").select2();
                                      });
            </script>
                            </div>
                        </div>
                    </div>
                </center>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
