<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Induction_Format_View_RSM_To_DTM_Status.aspx.cs" Inherits="MasterFiles_AnalysisReports_Induction_Format_View_RSM_To_DTM_Status"
    EnableEventValidation="false" EnableViewState="true" %>

 
<%@ Register Src="~/UserControl/MenuUserControl_TP.ascx" TagName="menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_TP_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Induction Status</title>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <meta name="description" content="" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
        rel="stylesheet" />
 
   
     <link rel="stylesheet" href="~/assets/css/font-awesome.min.css" />
    <%--<link rel="stylesheet" href="~/assets/css/bootstrap.min.css" />--%>
    <link rel="stylesheet" href="~/assets/css/style.css" />
    <link rel="stylesheet" href="~/assets/css/responsive.css" />
    <script src="../../assets/js/jQuery.min.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/js/main.js"></script>
    <script src="../../JsFiles/CommonValidation.js" type="text/javascript"></script>
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
      <link href="../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>

    <script src="https://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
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

    
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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



    </script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
       <link type="text/css" rel="stylesheet" href="../../css/style.css" />
   <%-- <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />--%>
    <link href="../../css/stylesheet.css" rel="stylesheet" type="text/css" />

     <style type="text/css">
        .modal
        {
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
        .loading
        {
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
          td.stylespc
        {
            padding-bottom:5px;
            padding-right :5px;
        }
          .mGrids th {
          padding: 6px 2px;
          /* background: url(menubg.gif) center center repeat-x; */
          background: #D1CFC9;
          border: solid 1px Black;
          border-color: Black;
          border-left: solid 1px Black;
          border-right: solid 1px Black;
          border-top: solid 1px Black;
          border-bottom: solid 1px Black;
          font-weight: normal;
          font-size: 11px;
          font-family: Verdana;
         }
         .mGrids tr {
             padding: 4px 2px;
             border-color: Black;
             border-left: solid 1px Black;
             border-right: solid 1px Black;
             border-top: solid 1px Black;
             background-color: white;
         }
         .mGrids td {
             padding: 4px 2px;
             border-color: Black;
             /*border-left: solid 1px Black;
             border-right: solid 1px Black;
             border-top: solid 1px Black;*/
         }
    </style>
</head>
<body>
    <form id="form2" runat="server">
        <div>
            <script type="text/javascript">
                var popUpObj;
                function showModalPopUp(Sf_Code, Sf_name, month1, year, div_code ) {
                    //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
                    popUpObj = window.open("rpt_Induction_Format_View_RSM_To_DTM_Status.aspx?sf_code=" + Sf_Code + "&sf_name=" + Sf_name + "&month1=" + month1 +  "&year=" + year+ "&div_code=" + div_code,
                        "_blank",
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
                }
                 var popUpObj1;
                function showModalPopUprsm(Sf_Code, Sf_name, month1, year, div_code ) {
                    //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
                    popUpObj1 = window.open("../ActivityReports/rpt_Induction_Format_View_ZSM_To_RSM_Status.aspx?sf_code=" + Sf_Code + "&sf_name=" + Sf_name + "&month1=" + month1 +  "&year=" + year+ "&div_code=" + div_code,
                        "_blank",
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
                    popUpObj1.focus();
                    // LoadModalDiv();
                }
                   var popUpObj2;
                function showModalPopUpTM(Sf_Code, Sf_name, month1, year, div_code ) {
                    //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
                    popUpObj2 = window.open("rpt_Induction_Format_View_Status.aspx?sf_code=" + Sf_Code + "&sf_name=" + Sf_name + "&month1=" + month1 +  "&year=" + year+ "&div_code=" + div_code,
                        "_blank",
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
                    popUpObj2.focus();
                    // LoadModalDiv();
                }
</script>
             <script type="text/javascript">
                 $(document).ready(function () {
                
                     $('#btn_go').click(function () {

                         var Sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                         var Sf_name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                         if (Sf_name == "---Select the FieldForce---" || Sf_name == "") { alert("Select the FieldForce Name."); $('#ddlFieldForce').focus(); return false; }
                         var month = $('#<%=ddlmonth.ClientID%> :selected').text();
                         var month1 = document.getElementById('<%=ddlmonth.ClientID%>').value;
                         if (month == "--Select--") { alert("Select the Month."); $('#ddlmonth').focus(); return false; }
                         var year = $('#<%=ddlyear.ClientID%> :selected').text();
                         if (year == "--Select--") { alert("Select the Year."); $('#ddlyear').focus(); return false; }
                         
                          var div_code = "";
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
                         if (Sf_name.includes("Self")) {
                         
                             showModalPopUprsm(Sf_Code, Sf_name, month, year ,div_code);
                         }
                         else if (chkVacant.Checked)
                         {
                             showModalPopUpTM(Sf_Code, Sf_name, month, year ,div_code);
                         }
                         else {
                         
                             showModalPopUp(Sf_Code, Sf_name, month, year,div_code);
                          }

                     });
                       $('#btnclick').click(function () {

                             var Sf_Code = document.getElementById('<%=ddlFF.ClientID%>').value;
                         var Sf_name = $('#<%=ddlFF.ClientID%> :selected').text();
                             if (Sf_name == "---Select the FieldForce---") { alert("Select the FieldForce Name."); $('#ddlFF').focus(); return false; }
                         var month = $('#<%=ddlmonth.ClientID%> :selected').text();
                         var month1 = document.getElementById('<%=ddlmonth.ClientID%>').value;
                         if (month == "--Select--") { alert("Select the Month."); $('#ddlmonth').focus(); return false; }
                         var year = $('#<%=ddlyear.ClientID%> :selected').text();
                         if (year == "--Select--") { alert("Select the Year."); $('#ddlyear').focus(); return false; }

                         var div_code = "";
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

                          showModalPopUp(Sf_Code, Sf_name, month1, year, div_code);
                        

                     });
        });
    </script>
            <div id="Divid" runat="server">
            </div>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>
            <br />
            <center>
                <table>
                    <tr class="iFrameCtrl"> 
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblDivision" runat="server" Visible="false" Text="Division Name " SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:DropDownList ID="ddlDivision" runat="server" SkinID="ddlRequired" Visible="false" AutoPostBack="true">  <%--OnSelectedIndexChanged="ddldivision_OnSelectedIndexChanged"--%>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblFieldForceName" runat="server" Text="FieldForce Name " SkinID="lblMand"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlFieldForce" runat="server" Width="300px" SkinID="ddlRequired">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </td>
                    </tr>
                     <tr>
                         <td align="left" class="stylespc">
                             <asp:Label ID="lblmonth" runat="server" Text="Month" SkinID="lblMand"></asp:Label>
                         </td>
                         <td align="left" class="stylespc">                       
                                 <asp:DropDownList ID="ddlmonth" runat="server" SkinId="ddlRequired">
                                 <asp:ListItem Value='' Text="---Select Month---"></asp:ListItem>
                                 <asp:ListItem Value="1" Text="January"></asp:ListItem>
                                 <asp:ListItem Value="2" Text="February"></asp:ListItem>
                                 <asp:ListItem Value="3" Text="March"></asp:ListItem>
                                 <asp:ListItem Value="4" Text="April"></asp:ListItem>
                                 <asp:ListItem Value="5" Text="may"></asp:ListItem>
                                 <asp:ListItem Value="6" Text="June"></asp:ListItem>
                                 <asp:ListItem Value="7" Text="July"></asp:ListItem>
                                 <asp:ListItem Value="8" Text="August"></asp:ListItem>
                                 <asp:ListItem Value="9" Text="September"></asp:ListItem>
                                 <asp:ListItem Value="10" Text="October"></asp:ListItem>
                                 <asp:ListItem Value="11" Text="November"></asp:ListItem>
                                 <asp:ListItem Value="12" Text="December"></asp:ListItem>
                            </asp:DropDownList>
                             </td>
                         </tr>
                      <tr>                        
                        <td align="left" class="stylespc">
                    <asp:Label ID="yr" runat="server" Text="Year"></asp:Label>&nbsp;
                     </td>
                     <td align="left" class="stylespc">
                     <asp:DropDownList ID="ddlyear" runat="server" SkinID="ddlRequired" 
                         TabIndex="15" > 
                                    </asp:DropDownList></td>    
                           <tr>                          
                         <td align="left" class="stylespc">
                        <asp:Label ID="Label1" runat="server" SkinID="lblMand" Text="Vacant DTM"></asp:Label>
                    </td>
                            <td>
                                 <asp:CheckBox ID="chkVacant" runat="server" OnCheckedChanged="ddlFF_OnCheckedChanged" AutoPostBack="true" />
                            </td>
                        </tr>
                      </tr>    
                                
                    <td>
                            <asp:Button ID="btn_go" runat="server" Text="Go" CssClass="savebutton" Height="22px" Width="40px" />
                     <asp:Button ID="btngo" runat="server" Text="Go" Visible="false" OnClick="btngo_click" CssClass="savebutton" Height="22px" Width="40px" />
                        <asp:Button ID="btnclear" runat="server" Visible="false" Text="Clear" OnClick="btnclear_click" CssClass="savebutton" Height="22px" Width="40px" />
                    </td>
                                </tr>  
                        <br />
                        <tr>
                            <td align="left" class="stylespc">
                            <asp:Label ID="lblffname" runat="server" Visible="false" Text="FieldForce Name " SkinID="lblMand"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlFF" runat="server" Visible="false" Width="300px" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </td>
                            <td>
                                 <asp:Button ID="btnclick" runat="server" Text="Go" Visible="false"  CssClass="savebutton" Height="22px" Width="40px" />
                                </td>
                            </tr>
                  </tr>
                </table>
                  
                  
                <br />
                <br />
        </div>
    </form>
</body>
</html>
