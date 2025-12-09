<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Induction_Format_View_TM.aspx.cs" Inherits="MasterFiles_Options_Induction_Format_View_TM"
    EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Src="~/UserControl/MGR_TP_Menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_TP_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Induction Format</title>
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
                    function validateRadioButtons() {

                       
                        if ($("#txtareaselfImprove").val() == "") { alert("Enter Improvement"); $('#txtareaselfImprove').focus(); return false; }

                        var radios = document.getElementsByName("FFTM");
                        var formValid = false;

                        var i = 0;
                        while (!formValid && i < radios.length) {
                            if (radios[i].checked) formValid = true;
                            i++;
                        }

                        if (!formValid) alert("Must check One Induction Rating");
                        return formValid;

                    }
                
            </script>
            <script type="text/javascript">
                function gobutton() {

                    var setup = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                    if (setup == "---Select the FieldForce---") { alert("Select the FieldForce Name."); $('#ddlFieldForce').focus(); return false; }
                    var month = $('#<%=ddlmonth.ClientID%> :selected').text();
                    if (month == "---Select Month---") { alert("Select the Month."); $('#ddlmonth').focus(); return false; }
                    var year = $('#<%=ddlyear.ClientID%> :selected').text();
                    if (year == "--Select--") { alert("Select the Year."); $('#ddlyear').focus(); return false; }

                    // if ($("#txtTerritory").val() == "----Select----") { alert("Select the AreaWorked."); $('#txtTerritory').focus(); return false; }
                    //if ($("#txt_date").val() == "") { alert("Enter Date."); $('#txt_date').focus(); return false; }

                    //var txt_date = document.getElementById("txt_date").value;
                    //var txt_Todate = document.getElementById("txt_date").value;
                    if (setup == "---Select the FieldForce---" || month == "---Select---" || year == "--Select--") {
                        OnClientClick = "return false;"
                    }
                    else
                        OnClientClick = "return true;"
                };
            </script>
            <div id="Divid" runat="server">
            </div>
           <%-- <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>--%>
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
                            <asp:DropDownList ID="ddlFieldForce" Enabled="false" runat="server" Width="300px" SkinID="ddlRequired">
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
                    <asp:Label ID="yr" runat="server" Text="Year" SkinID="lblMand"></asp:Label>&nbsp;
                     </td>
                     <td align="left" class="stylespc">
                     <asp:DropDownList ID="ddlyear" runat="server" SkinID="ddlRequired" 
                         TabIndex="15" > </asp:DropDownList> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         </td></tr>
                            <tr>
                        <td align="left" class="stylespc">             
                        <asp:Label ID="lbl_to_date" runat="server" Text="Current Date" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;
                        </td>
                        <td>
                      <asp:TextBox ID="txt_date" enabled="false" runat="server"  SkinID="lblMand" Width="105px" Height="30px" MaxLength="10" Font-Bold="true"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                        </td>
                   </tr>  
                         <tr>

                        </tr>
                        <td>

                        </td> 
                       <tr> <td>
                                    
                         <asp:Button ID="btn_go" runat="server" Text="Go" onclick="btn_go_Click" onclientclick="javascript: return gobutton();" CssClass="savebutton" Height="22px" Width="40px" />
                     </td> 
                          
                      </tr>    
                   <%-- <tr>
                        <td align="left" class="stylespc">             
                        <asp:Label ID="lbl_to_date" runat="server" Text="Date" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;
                        </td>
                        <td>
                      <asp:TextBox ID="txt_date" runat="server" SkinID="TxtBxNumOnly" Width="55px" Height="22px" MaxLength="10"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                        </td>
                   </tr>--%>              
                    <%--<td>
                            
                    </td>--%>
                  </tr>
                </table>
                   <center>
                    <table id="tablenorec" runat="server">
                        <tr>
                           <td>
                                <asp:Label ID="lblnorec" runat="server" Visible="false" Text="Improvement Observation Pending From DTM" ForeColor="Red" Font-Bold="true" Font-Size="20px"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblnorecdtm" runat="server" Visible="false" Text="DTM Updated" ForeColor="Red" Font-Bold="true" Font-Size="20px"></asp:Label>
                            </td>
                        </tr>
                        
                    </table>
                </center>
                 <br />
                <center>
                    <table id="tabledate" runat="server">
                        <tr>                        
                          <td align="left" class="stylespc">             
                        <asp:Label ID="lblindstart" runat="server" Visible="false" Text="Induction Starting Date" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;
                        </td>
                        <td>
                      <asp:TextBox ID="txtindstartdate" Visible="false" runat="server" SkinID="lblMand" Width="105px" Height="25px" MaxLength="10" Font-Bold="true"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                            &nbsp;&nbsp;
                        </td>
                           <td align="left" class="stylespc">             
                        <asp:Label ID="lblindend" Visible="false" runat="server"  Text="Induction End Date" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;
                        </td>
                        <td>
                      <asp:TextBox ID="txtindenddate" Visible="false" runat="server" SkinID="lblMand" Width="105px" Height="25px" MaxLength="10" Font-Bold="true"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                        </td>
                      </tr>  
                    </table>
                </center>
                <br />
                      <%--<div class="display-table clearfix">
                                <div class="table-responsive" id="table2"  runat="server" align="center">
                       <table  class="table" style="width:100%;background-color:#808080;>--%>
                <table id="table2" runat="server" class="mGrids" style="width:90%;">
                    <tr style="background-color:#666699;color:White;" >
                        <th style="background-color:#666699"> <asp:Label runat="server" ID="Label35" Text="S.No" Font-Bold="true"></asp:Label></th>
                         <th style="background-color:#666699;text-align:center;"> <asp:Label runat="server" ID="Label36"   Text="Task Description" Font-Bold="true"></asp:Label></th>                         
                        <th style="background-color:#666699"><asp:Label runat="server" ID="Label2" Text="Yes/No"  SkinID="ddlRequired" Font-Bold="true"></asp:Label> </th>
                        
                    </tr>
                    <tr>
                               <td class="stylespc">

                               </td>
                             <td style="text-align:center;font-size:18px;"><asp:Label ID="lbldays1"  runat="server" Text="Day-1" Font-Bold="true"></asp:Label>
                             </td>
                               <td style="background-color:white">

                               </td>
                           </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid1"   Text="1" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" style="display:inline-block;" ID="labeltxt1" Text="Welcome mail to all the team members by the manager welcoming the new TM in the team"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes1" runat="server"  Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF1" />
                                <asp:RadioButton ID="rdoNo1" runat="server"  Enabled="false" Font-Bold="true" Text="No"  GroupName="FF1" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid2"   Text="2" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt2" Text="Briefing about the organization,its Vision, Values, and its journey in the indian pharmaceutical market"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes2" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF2" />
                                <asp:RadioButton ID="rdoNo2" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF2" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid3"   Text="3" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt3" Text="<b>Medley Connect</b> - Manager will connect their parents  them of their son/daughter joining the right organization for their career/professional journey."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes3" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF3" />
                                <asp:RadioButton ID="rdoNo3" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF3" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid4"   Text="4" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt4" Text="Formal introduction with another team member through online tool (Zoom/Microsoft Meeting/WhatsApp etc.) and handing over <b>'Welcome Kit.'<b/>"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes4" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF4" />
                                <asp:RadioButton ID="rdoNo4" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF4" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid5"   Text="5" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt5" Text="Briefing about the role of TM by handing over the dairy to the new joiner such as what is their role in strategy and execution."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes5" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF5" />
                                <asp:RadioButton ID="rdoNo5" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF5" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid6"  Text="6" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt6" Text="Handing over & briefing the 'Doctor List' through hard copy/SANSFE about the prescriber/non prescriber for Power Band, & Focus Brand."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes6" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF6" />
                                <asp:RadioButton ID="rdoNo6" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF6" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid7"  Text="7" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt7" Text="Briefing about the profile of VID+ doctor/A+/A doctors with their patch in the given territory."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes7" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF7" />
                                <asp:RadioButton ID="rdoNo7" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF7" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid8"  Text="8" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt8" Text="Reinforcing <b>'Vgyan'</b> portal as his learning partner and ask him to complete some modules with quiz."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes8" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF8" />
                                <asp:RadioButton ID="rdoNo8" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF8" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid9"  Text="9" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt9" Text="Handing over the briefing the top 40 retailers mapped in different patches with <b>VID+/A+ doctors.</b>"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes9" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF9" />
                                <asp:RadioButton ID="rdoNo9" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF9" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid10"  Text="10" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt10" Text="Discussion and practice over Days Plan, Preparation and Practice activities (<b>Day's Plan & Preparation-</b> Daily Work Plan, Bag Preparation, Input Planning and Detailing Practice)"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes10" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF10" />
                                <asp:RadioButton ID="rdoNo10" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF10" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid11"  Text="11" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt11" Text="Discussion and practice over <b>'Know Your Brand (KYB)'</b> and detailing practice over <b>'Power Brands' along with their top-5 competitors."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes11" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF11" />
                                <asp:RadioButton ID="rdoNo11" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF11" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid12"  Text="12" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt12" Text="Field work in later half of the day, Feedback about the improvement area & Assignment for Day-2"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes12" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF12" />
                                <asp:RadioButton ID="rdoNo12" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF12" />
                        </td>
                        </tr>
                           <tr>
                               <td class="stylespc">

                               </td>
                             <td style="text-align:center;font-size:18px;"><asp:Label ID="lblday2"  runat="server" Text="Day-2" Font-Bold="true"></asp:Label>
                             </td>
                               <td style="background-color:white">

                               </td>
                           </tr>
                           
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid13"  Text="13" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt13" Text="Review on the previous day assignments and sharing the feedback."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes13" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF13" />
                                <asp:RadioButton ID="rdoNo13" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF13" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid14"  Text="14" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt14" Text="Discussion and practice over <b>Pre-Call Planning Activities</b> (RCPA, Call Objective and Detailing Practice of Power Brands/Focused Brands)"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes14" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF14" />
                                <asp:RadioButton ID="rdoNo14" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF14" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid15"  Text="15" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt15" Text="Discussion over <b>'Standard Tour Plan', 'Customer Coverage Plan', 'Invested/Campaign Doctor List & ROI', 'Top Prescriber List'.</b>"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes15" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF15" />
                                <asp:RadioButton ID="rdoNo15" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF15" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid16"  Text="16" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt16" Text="Discussion, reinforcement, and practice over <b>'Know Your Brand (KYB)'</b> and detailing practice over <b>'Focused Brands' along with their top 5 competitors.</b>"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes16" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF16" />
                                <asp:RadioButton ID="rdoNo16" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF16" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid17"  Text="17" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt17" Text="Discussion and demonstration over <b>'Kennect Reports'</b> and it utility followed by self-practice of TM."></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes17" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF17" />
                                <asp:RadioButton ID="rdoNo17" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF17" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid18"  Text="18" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt18" Text="Discussion and demonstration of <b>'SANSFE'</b> reports for previous day work "></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes18" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF18" />
                                <asp:RadioButton ID="rdoNo18" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF18" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid19"  Text="19" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt19" Text="Discussion over the business of HQ, Ex & Out station coupled with manager's expectation."></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes19" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF19" />
                                <asp:RadioButton ID="rdoNo19" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF19" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid20"  Text="20" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt20" Text="Deatiling practice over <b>'Power Brands'<b/> followed by field work."></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes20" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF20" />
                                <asp:RadioButton ID="rdoNo20" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF20" />
                        </td>
                        </tr>
                             <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid21"  Text="21" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt21" Text="Demonstration of <b>'RCPA'</b> during the field work, distributor visit and introduction during the field work followed by the assignments."></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes21" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF21" />
                                <asp:RadioButton ID="rdoNo21" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF21" />
                        </td>
                        </tr>
                          <tr>
                               <td>

                               </td>
                             <td style="background-color:white;text-align:center;font-size:18px;"><asp:Label ID="lblday3"  runat="server" Text="Day-3" Font-Bold="true"></asp:Label>
                             </td>
                               <td style="background-color:white">

                               </td>
                           </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid22"  Text="22" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt22" Text="Review on the previous day assignments and sharing the feedback."></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes22" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF22" />
                                <asp:RadioButton ID="rdoNo22" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF22" />
                        </td>
                        </tr>
                                <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid23"  Text="23" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt23" Text="Discussion and practice over <b>In-clinic Engagement</b> (Call Opeing, Probing Skill, Brand Benefits, Objection Handling, & Call Closing)"></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes23" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF23" />
                                <asp:RadioButton ID="rdoNo23" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF23" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid24"  Text="24" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt24" Text="Discussion over current month campaigns, its progress, and ROI Tracker."></asp:Label>  
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes24" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF24" />
                                <asp:RadioButton ID="rdoNo24" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF24" />
                        </td>
                        </tr>
                        <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid25"  Text="25" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt25" Text="Discussion, reinforcement, and practice over <b>'Know Your Brand (KYB)'</b> and detailing practice over <b>'Power/ Focused Brands' along with their top 5 competitors.</b>"></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes25" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF25" />
                                <asp:RadioButton ID="rdoNo25" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF25" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid26"  Text="26" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt26" Text="Reinforcing <b>'Vgyan'</b> portal as his learing partner and ask him to complete some modules with quiz for Power & Focus Brand."></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes26" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF26" />
                                <asp:RadioButton ID="rdoNo26" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF26" />
                        </td>
                        </tr>
                         <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid27"  Text="27" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt27" Text="Discussion over <b>'Secondary Sales','Primary Sales','Closing Stock',</b> followed by the 'Detailing Practice of Power/Focused Brand.'"></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes27" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF27" />
                                <asp:RadioButton ID="rdoNo27" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF27" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid28"  Text="28" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt28" Text="Joint field work demonstrating <b>RCPA, & In-clinic engagement</b> (Call Opening, Probing Skill, Brand Benefits, Objection handling, & Call Closing) followed by the assignment."></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes28" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF28" />
                                <asp:RadioButton ID="rdoNo28" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF28" />
                        </td>
                        </tr>
                           <tr>
                               <td>

                               </td>
                             <td style="background-color:white;text-align:center;font-size:18px;"><asp:Label ID="lblday4"  runat="server" Text="Day-4" Font-Bold="true"></asp:Label>
                             </td>
                               <td style="background-color:white">

                               </td>
                           </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid29"  Text="29" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt29" Text="Review on the previous day assignments and sharing the feedback."></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes29" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF29" />
                                <asp:RadioButton ID="rdoNo29" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF29" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid30"  Text="30" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt30" Text="Discussion and practice over <b>Post Call Analysis</b> (Objectives of the call met or not, Improvement Area if any, Next Visit Plan)"></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes30" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF30" />
                                <asp:RadioButton ID="rdoNo30" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF30" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid31"  Text="31" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt31" Text="Discussion and Practice over <b>'In-Clinic Effectiveness Process' (Day's Plan and Preparation, Pre-Call Planning and Preparation, In-Clinic Engagement, and Post Call Analysis)'</b>"></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes31" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF31" />
                                <asp:RadioButton ID="rdoNo31" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF31" />
                        </td>
                        </tr>
                             <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid32"  Text="32" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt32" Text="Discussion, reinforcement, and practice over <b>'Know Your Brand (KYB)'</b> and detailing practice over <b>'Power/Focused Brands' along with their top 5 competitors.</b>"></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes32" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF32" />
                                <asp:RadioButton ID="rdoNo32" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF32" />
                        </td>
                        </tr>
                             <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid33"  Text="33" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt33" Text="Handing over & Discussion over <b>'Target Sheet'</b> of the territory."></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes33" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF33" />
                                <asp:RadioButton ID="rdoNo33" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF33" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid34"  Text="34" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt34" Text="Detailing Practice of the Power Brand/Focused Brand/New Brands if any followed by joint field working."></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes34" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF34" />
                                <asp:RadioButton ID="rdoNo34" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF34" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid35"  Text="35" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt35">Discussion and demonstration over filling up <b>"Work Dairy."</b></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes35" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF35" />
                                <asp:RadioButton ID="rdoNo35" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF35" />
                        </td>
                        </tr>
                            <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid36"  Text="36" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt36" Text="Overall feedback for last three days of working and assignment for the month."></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes36" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF36" />
                                <asp:RadioButton ID="rdoNo36" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF36" />
                        </td>
                        </tr>
                           <tr>
                               <td>
                                   <asp:Label runat="server" ID="Labelid37"  Text="37" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" ID="labeltxt37" Text="Filling the checklist in front of TM"></asp:Label> 
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes37" runat="server" Enabled="false" Font-Bold="true" Text="Yes"  GroupName="FF37" />
                                <asp:RadioButton ID="rdoNo37" runat="server" Enabled="false" Font-Bold="true" Text="No"  GroupName="FF37" />
                        </td>
                        </tr>    
                    <tr>

                    </tr>
         </table>     
                    <br />
                <table id="tblrateTm" runat="server">
                    <tr>
                        <td style="text-align:left;font-size:16px;">
                            <asp:Label runat="server" ID="lblRateTM" Font-Bold="true" Text="Induction Rating by the TM : "> </asp:Label> 
                        </td>
                        <td>
                              
                        </td>
                        <td style="text-align:left;" class="stylespc">
                            <asp:RadioButton ID="rdoutstand"   runat="server" Enabled="false" Font-Bold="true" Text="Outstanding"  GroupName="FF" />
                                <asp:RadioButton ID="rdoexct" runat="server" Enabled="false" Font-Bold="true" Text="Excellent"  GroupName="FF" />
                            <asp:RadioButton ID="rdovgd" runat="server" Enabled="false" Font-Bold="true" Text="Very Good"  GroupName="FF" />
                                <asp:RadioButton ID="rdogd" runat="server" Enabled="false" Font-Bold="true" Text="Good"  GroupName="FF" />
                            <asp:RadioButton ID="rdoaverg" runat="server" Enabled="false" Font-Bold="true" Text="Average"  GroupName="FF" />
                        </td>
                    </tr>
                    <tr>

                    </tr>
                    <tr>

                    </tr>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <tr>
                       <td style="text-align:left;font-size:16px;" class="stylespc">
                            <asp:Label runat="server" ID="lblImprove" Font-Bold="true" Visible="false" Text="Need for Improvement observed by the DTM/RBM/ZSM &nbsp;&nbsp;&nbsp;"> </asp:Label> 
                        </td>
                    </tr>
                    <tr>
                        <td class="stylespc">
                             <textarea id="txtareaImprove" class="input" visible="false" disabled="disabled" runat="server" cols="50" rows="5" onkeypress="AlphaNumeric_NoSpecialChars(event);"></textarea>
                        </td>
                    </tr>
                </table>
                <br />
                <table id="tblupdaterateTm" runat="server">
                    <tr>
                        <td style="text-align:left;font-size:16px;">
                            <asp:Label runat="server" ID="lblsatisscoreTM" Font-Bold="true" Text="Satisfaction Score by the TM : "> </asp:Label> 
                        </td>
                        <td>
                              
                        </td>
                        <td style="text-align:left;" class="stylespc">
                            <asp:RadioButton ID="rdoextrem"   runat="server" Font-Bold="true" Text="Extremely Satisfied"  GroupName="FFTM" />
                                <asp:RadioButton ID="rdosomewht" runat="server" Font-Bold="true" Text="SomeWhat Satisfied"  GroupName="FFTM" />
                            <asp:RadioButton ID="rdonotsatis" runat="server" Font-Bold="true" Text="Not Satisfied"  GroupName="FFTM" />
                        </td>
                    </tr>
                    <tr>

                    </tr>
                    <tr>

                    </tr>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <tr>
                       <td style="text-align:left;font-size:16px;" class="stylespc">
                            <asp:Label runat="server" ID="lblselfImprove" Font-Bold="true" Text="Self-Improvement felt by the TM : &nbsp;&nbsp;&nbsp;"> </asp:Label> 
                        </td>
                    </tr>
                    <tr>
                        <td class="stylespc">
                             <textarea id="txtareaselfImprove" class="input" runat="server" cols="50" rows="5" onkeypress="AlphaNumeric_NoSpecialChars(event);"></textarea>
                        </td>
                    </tr>
                </table>
                <br />
                 <asp:Button ID="btnsave" runat="server" Text="Update" OnClick="btnsave_click" OnClientClick="return validateRadioButtons()"  CssClass="savebutton" Height="35px" Width="50px" />
                <br />
                <br />
        </div>
    </form>
</body>
</html>
