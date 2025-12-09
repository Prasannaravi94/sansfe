<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard_Coaching_Format_View_DTM.aspx.cs" Inherits="MasterFiles_Dashboard_Coaching_Format_View_DTM"
    EnableEventValidation="false" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="content-type" content="text/html; charset=UTF-8" />
    <meta charset="UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=Edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title></title>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css" />
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"
        integrity="sha384-BVYiiSIFeK1dGmJRAkycuHAHRg32OmUcww7on3RYdg4Va+PmSTsz/K68vbdEjh4u"
        crossorigin="anonymous" />
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap-theme.min.css"
        integrity="sha384-rHyoN1iRsVXV4nD0JutlnGaslCJuC7uwjduW9SVrLvRYooPp2bWYgmgJQIXwl/Sp"
        crossorigin="anonymous" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/css/bootstrap-select.min.css" />
    <link href="https://cdn.datatables.net/1.10.16/css/dataTables.bootstrap.min.css"
        rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.datatables.net/responsive/2.2.3/css/responsive.dataTables.min.css" />
    <link href="../css/pace/themes/blue/pace-theme-flash.css" rel="stylesheet" />
     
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
             text-wrap:none;
         }
         .mGrids td {
             padding: 4px 2px;
             border-color: Black;
             /*border-left: solid 1px Black;
             border-right: solid 1px Black;
             border-top: solid 1px Black;*/
         }
    </style>
    <style>
        .blockUI.blockMsg.blockElement {
            border: none !important;
        }

        #loader {
            position: fixed;
            top: 50%;
            right: 50%;
            margin: auto;
        }

            #loader .dot {
                bottom: 0;
                height: 100%;
                left: 0;
                margin: auto;
                position: absolute;
                right: 0;
                top: 0;
                width: 87.5px;
            }

                #loader .dot::before {
                    border-radius: 100%;
                    content: "";
                    height: 87.5px;
                    left: 0;
                    position: absolute;
                    right: 0;
                    top: 0;
                    transform: scale(0);
                    width: 87.5px;
                }

                #loader .dot:nth-child(7n+1) {
                    transform: rotate(45deg);
                }

                    #loader .dot:nth-child(7n+1)::before {
                        animation: 0.8s linear 0.1s normal none infinite running load;
                        background: #00ff80 none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+2) {
                    transform: rotate(90deg);
                }

                    #loader .dot:nth-child(7n+2)::before {
                        animation: 0.8s linear 0.2s normal none infinite running load;
                        background: #00ffea none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+3) {
                    transform: rotate(135deg);
                }

                    #loader .dot:nth-child(7n+3)::before {
                        animation: 0.8s linear 0.3s normal none infinite running load;
                        background: #00aaff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+4) {
                    transform: rotate(180deg);
                }

                    #loader .dot:nth-child(7n+4)::before {
                        animation: 0.8s linear 0.4s normal none infinite running load;
                        background: #0040ff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+5) {
                    transform: rotate(225deg);
                }

                    #loader .dot:nth-child(7n+5)::before {
                        animation: 0.8s linear 0.5s normal none infinite running load;
                        background: #2a00ff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+6) {
                    transform: rotate(270deg);
                }

                    #loader .dot:nth-child(7n+6)::before {
                        animation: 0.8s linear 0.6s normal none infinite running load;
                        background: #9500ff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+7) {
                    transform: rotate(315deg);
                }

                    #loader .dot:nth-child(7n+7)::before {
                        animation: 0.8s linear 0.7s normal none infinite running load;
                        background: magenta none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+8) {
                    transform: rotate(360deg);
                }

                    #loader .dot:nth-child(7n+8)::before {
                        animation: 0.8s linear 0.8s normal none infinite running load;
                        background: #ff0095 none repeat scroll 0 0;
                    }

            #loader .lading {
                background-image: url("../images/loading.gif");
                background-position: 50% 50%;
                background-repeat: no-repeat;
                bottom: -40px;
                height: 20px;
                left: 0;
                position: absolute;
                right: 0;
                width: 180px;
            }

        @keyframes load {
            100% {
                opacity: 0;
                transform: scale(1);
            }
        }

        @keyframes load {
            100% {
                opacity: 0;
                transform: scale(1);
            }
        }

        .div_fixed {
            position: fixed;
            top: 350px;
            right: 10px;
        }
    </style>

            <script type="text/javascript">
            function validateRadioButtons() {

                       
                        if ($("#txtareaImprove").val() == "") {alert("Enter Improvement"); $('#txtareaImprove').focus(); return false; }

            var radios = document.getElementsByName("FF");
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
                    if ($("#txt_date").val() == "") { alert("Enter Date."); $('#txt_date').focus(); return false; }

                    var txt_date = document.getElementById("txt_date").value;
                    //var txt_Todate = document.getElementById("txt_date").value;
                    if (setup == "---Select the FieldForce---" || month == "---Select---" || year == "--Select--" || txt_date == " ") {
                        OnClientClick = "return false;"
                    }
                    else
                        OnClientClick = "return true;"
                };
            </script>
     


</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="upAdmDashboard" runat="server">
            <ContentTemplate>
                <nav class="navbar navbar-default">
                    <div class="container" style="margin-top: 12px;">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="row">
                                    <div class="col-md-4 col-sm-4">
                                        <div class="form-group form-group-sm">
                                            <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="selectpicker" data-live-search="true">
                                            </asp:DropDownList>
                                        </div>
                                    </div>                                

                                    <div class="col-md-4 col-sm-4">
                                        <div class="form-group form-group-sm">
                                            <div class="row">
                                                <div class="col-md-4 col-sm-4">
                                                    <asp:Label ID="lblFrom" runat="server" Text="Month/Year:"></asp:Label>
                                                </div>
                                                <div id="Div2" class="col-md-3 col-sm-3">
                                                    <asp:DropDownList ID="ddlmonth" runat="server" CssClass="form-control col-md-2 col-sm-2">
                                                        <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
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
                                                </div>
                                                <div id="Div3" class="col-md-3 col-sm-3">
                                                    <asp:DropDownList ID="ddlyear" runat="server" CssClass="form-control col-md-2 col-sm-2" TabIndex="15" > 
                                            </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-4 col-sm-4">
                                        <div class="form-group form-group-sm">
                                            <div class="row">
                                                <div class="col-md-4 col-sm-4">
                                                    <asp:Label ID="lblDate" runat="server" Text="Select Date:"></asp:Label>
                                                </div>
                                                <div id="dvDay" class="col-md-3 col-sm-3">
                                                    <asp:TextBox ID="txt_date" runat="server" SkinID="TxtBxNumOnly" Width="85px" Height="30px" MaxLength="10"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <div class="row">
                                    <div class="form-group form-group-sm">
                                        <asp:Button ID="btnGo" runat="server" OnClick="btnGo_Click" CssClass="btn btn-primary" Text="Go"
                                            OnClientClick="javascript: return gobutton();" />
                                        <asp:Button ID="btnback" runat="server" OnClick="btnback_Click" CssClass="btn btn-primary" Text="Back"
                                            OnClientClick="showLoader('Search1')" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </nav>
                 <div class="container" style="margin-top: 12px;">
                <div class="row">
                                        <div class="col-sm-12">
                                            <div class="panel panel-primary">
                                                <div class="panel-body">
                                                    <div class="row">
                                                        <div class="container-fluid">
                                                            <div class="table-responsive">
                  <center>
                     <table id="tablenorec" runat="server">
                        <tr>
                            <td>
                                <asp:Label ID="lblnorec" runat="server" Visible="false" Text="TM Updation is Pending" ForeColor="Red" Font-Bold="true" Font-Size="20px"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblmrupdate" runat="server" Visible="false" Text="TM Updated" ForeColor="Red" Font-Bold="true" Font-Size="20px"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblupdt" runat="server" Visible="false" Text="Already Updated" ForeColor="Red" Font-Bold="true" Font-Size="20px"></asp:Label>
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
                               <td>
                                   <asp:Label runat="server" ID="Labelid1"   Text="1" Font-Bold="true"></asp:Label>
                               </td>                            
                               <td>
                              <asp:Label runat="server" style="display:inline-block;" ID="labeltxt1" Text="Welcome mail to all the team members by the manager welcoming the new TM in the team"></asp:Label>
                          </td>    
                        <td>
                        <asp:RadioButton ID="rdoYes1" runat="server" class="yesno" Font-Bold="true" Text="Yes"  GroupName="FF1" />
                                <asp:RadioButton ID="rdoNo1" runat="server" class="yesno" Font-Bold="true" Text="No"   GroupName="FF1" />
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
                        <asp:RadioButton ID="rdoYes2" runat="server"  Font-Bold="true" Text="Yes"  GroupName="FF2" />
                                <asp:RadioButton ID="rdoNo2" runat="server" Font-Bold="true" Text="No"  GroupName="FF2" />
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
                        <asp:RadioButton ID="rdoYes3" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF3" />
                                <asp:RadioButton ID="rdoNo3" runat="server" Font-Bold="true" Text="No"   GroupName="FF3" />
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
                        <asp:RadioButton ID="rdoYes4" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF4" />
                                <asp:RadioButton ID="rdoNo4" runat="server" Font-Bold="true" Text="No"   GroupName="FF4" />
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
                        <asp:RadioButton ID="rdoYes5" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF5" />
                                <asp:RadioButton ID="rdoNo5" runat="server" Font-Bold="true" Text="No"   GroupName="FF5" />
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
                        <asp:RadioButton ID="rdoYes6" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF6" />
                                <asp:RadioButton ID="rdoNo6" runat="server" Font-Bold="true" Text="No"   GroupName="FF6" />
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
                        <asp:RadioButton ID="rdoYes7" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF7" />
                                <asp:RadioButton ID="rdoNo7" runat="server" Font-Bold="true" Text="No"   GroupName="FF7" />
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
                        <asp:RadioButton ID="rdoYes8" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF8" />
                                <asp:RadioButton ID="rdoNo8" runat="server" Font-Bold="true" Text="No"   GroupName="FF8" />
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
                        <asp:RadioButton ID="rdoYes9" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF9" />
                                <asp:RadioButton ID="rdoNo9" runat="server" Font-Bold="true" Text="No"   GroupName="FF9" />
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
                        <asp:RadioButton ID="rdoYes10" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF10" />
                                <asp:RadioButton ID="rdoNo10" runat="server" Font-Bold="true" Text="No"   GroupName="FF10" />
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
                        <asp:RadioButton ID="rdoYes11" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF11" />
                                <asp:RadioButton ID="rdoNo11" runat="server" Font-Bold="true" Text="No"   GroupName="FF11" />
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
                        <asp:RadioButton ID="rdoYes12" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF12" />
                                <asp:RadioButton ID="rdoNo12" runat="server" Font-Bold="true" Text="No"   GroupName="FF12" />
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
                        <asp:RadioButton ID="rdoYes13" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF13" />
                                <asp:RadioButton ID="rdoNo13" runat="server" Font-Bold="true" Text="No"   GroupName="FF13" />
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
                        <asp:RadioButton ID="rdoYes14" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF14" />
                                <asp:RadioButton ID="rdoNo14" runat="server" Font-Bold="true" Text="No"   GroupName="FF14" />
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
                        <asp:RadioButton ID="rdoYes15" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF15" />
                                <asp:RadioButton ID="rdoNo15" runat="server" Font-Bold="true" Text="No"   GroupName="FF15" />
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
                        <asp:RadioButton ID="rdoYes16" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF16" />
                                <asp:RadioButton ID="rdoNo16" runat="server" Font-Bold="true" Text="No"   GroupName="FF16" />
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
                        <asp:RadioButton ID="rdoYes17" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF17" />
                                <asp:RadioButton ID="rdoNo17" runat="server" Font-Bold="true" Text="No"   GroupName="FF17" />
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
                        <asp:RadioButton ID="rdoYes18" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF18" />
                                <asp:RadioButton ID="rdoNo18" runat="server" Font-Bold="true" Text="No"   GroupName="FF18" />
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
                        <asp:RadioButton ID="rdoYes19" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF19" />
                                <asp:RadioButton ID="rdoNo19" runat="server" Font-Bold="true" Text="No"   GroupName="FF19" />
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
                        <asp:RadioButton ID="rdoYes20" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF20" />
                                <asp:RadioButton ID="rdoNo20" runat="server" Font-Bold="true" Text="No"   GroupName="FF20" />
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
                        <asp:RadioButton ID="rdoYes21" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF21" />
                                <asp:RadioButton ID="rdoNo21" runat="server" Font-Bold="true" Text="No"   GroupName="FF21" />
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
                        <asp:RadioButton ID="rdoYes22" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF22" />
                                <asp:RadioButton ID="rdoNo22" runat="server" Font-Bold="true" Text="No"   GroupName="FF22" />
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
                        <asp:RadioButton ID="rdoYes23" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF23" />
                                <asp:RadioButton ID="rdoNo23" runat="server" Font-Bold="true" Text="No"   GroupName="FF23" />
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
                        <asp:RadioButton ID="rdoYes24" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF24" />
                                <asp:RadioButton ID="rdoNo24" runat="server" Font-Bold="true" Text="No"   GroupName="FF24" />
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
                        <asp:RadioButton ID="rdoYes25" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF25" />
                                <asp:RadioButton ID="rdoNo25" runat="server" Font-Bold="true" Text="No"   GroupName="FF25" />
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
                        <asp:RadioButton ID="rdoYes26" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF26" />
                                <asp:RadioButton ID="rdoNo26" runat="server" Font-Bold="true" Text="No"   GroupName="FF26" />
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
                        <asp:RadioButton ID="rdoYes27" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF27" />
                                <asp:RadioButton ID="rdoNo27" runat="server" Font-Bold="true" Text="No"   GroupName="FF27" />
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
                        <asp:RadioButton ID="rdoYes28" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF28" />
                                <asp:RadioButton ID="rdoNo28" runat="server" Font-Bold="true" Text="No"   GroupName="FF28" />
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
                        <asp:RadioButton ID="rdoYes29" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF29" />
                                <asp:RadioButton ID="rdoNo29" runat="server" Font-Bold="true" Text="No"   GroupName="FF29" />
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
                        <asp:RadioButton ID="rdoYes30" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF30" />
                                <asp:RadioButton ID="rdoNo30" runat="server" Font-Bold="true" Text="No"   GroupName="FF30" />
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
                        <asp:RadioButton ID="rdoYes31" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF31" />
                                <asp:RadioButton ID="rdoNo31" runat="server" Font-Bold="true" Text="No"   GroupName="FF31" />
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
                        <asp:RadioButton ID="rdoYes32" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF32" />
                                <asp:RadioButton ID="rdoNo32" runat="server" Font-Bold="true" Text="No"   GroupName="FF32" />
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
                        <asp:RadioButton ID="rdoYes33" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF33" />
                                <asp:RadioButton ID="rdoNo33" runat="server" Font-Bold="true" Text="No"   GroupName="FF33" />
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
                        <asp:RadioButton ID="rdoYes34" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF34" />
                                <asp:RadioButton ID="rdoNo34" runat="server" Font-Bold="true" Text="No"   GroupName="FF34" />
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
                        <asp:RadioButton ID="rdoYes35" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF35" />
                                <asp:RadioButton ID="rdoNo35" runat="server" Font-Bold="true" Text="No"   GroupName="FF35" />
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
                        <asp:RadioButton ID="rdoYes36" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF36" />
                                <asp:RadioButton ID="rdoNo36" runat="server" Font-Bold="true" Text="No"   GroupName="FF36" />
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
                        <asp:RadioButton ID="rdoYes37" runat="server" Font-Bold="true" Text="Yes"  GroupName="FF37" />
                                <asp:RadioButton ID="rdoNo37" runat="server" Font-Bold="true" Text="No"   GroupName="FF37" />
                        </td>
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
                            <asp:RadioButton ID="rdoutstand"   runat="server" Font-Bold="true" Text="Outstanding"  GroupName="FF" />
                                <asp:RadioButton ID="rdoexct" runat="server" Font-Bold="true" Text="Excellent"  GroupName="FF" />
                            <asp:RadioButton ID="rdovgd" runat="server" Font-Bold="true" Text="Very Good"  GroupName="FF" />
                                <asp:RadioButton ID="rdogd" runat="server" Font-Bold="true" Text="Good"  GroupName="FF" />
                            <asp:RadioButton ID="rdoaverg" runat="server" Font-Bold="true" Text="Average"  GroupName="FF" />
                        </td>
                    </tr>                    
                </table>
                <br />
                <center>
                    <asp:Label ID="lblTMupdate" runat="server" Visible="false" Text="TM Updates View" ForeColor="Red" Font-Bold="true" Font-Size="20px"></asp:Label>
                </center>               
                  <br />
                <table id="tblupdaterateTm" visible="false" runat="server">
                    <tr>
                        <td style="text-align:left;font-size:16px;">
                            <asp:Label runat="server" ID="lblsatisscoreTM" Font-Bold="true" Text="Satisfaction Score by the TM  : "> </asp:Label> 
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
                 <table id="tbldtmimprove" visible="false" runat="server">
                
                    <tr>
                       <td style="text-align:left;font-size:16px;" class="stylespc">
                            <asp:Label runat="server" ID="lblImprove" Visible="false" Font-Bold="true" Text="Need for Improvement observed by the DTM/RBM/ZSM &nbsp;&nbsp;&nbsp;"> </asp:Label> 
                        </td>
                    <td>

                    </td>
                        <td class="stylespc">
                             <textarea id="txtareaImprove" class="input" visible="false"  runat="server" cols="50" rows="5" onkeypress="AlphaNumeric_NoSpecialChars(event);"></textarea>
                        </td>
                    </tr>
                   </table>
                <br />
                                                                <center>
                 <asp:Button ID="btnsave" runat="server" Text="Save"  OnClick="btnsave_click" OnClientClick="return validateRadioButtons()"  CssClass="btn btn-primary" Height="35px" Width="50px" />
                                                                     <asp:Button ID="btnupdate" runat="server" Visible="false" Text="Update" OnClick="btnupdate_click" OnClientClick="return validateRadioButtonsupdate()"  CssClass="savebutton" Height="35px" Width="50px" />
                                                                    </center>
                                                                </div>
        </div>
    </div>
</div>
                                                 </div>
        </div>
    </div>
</div>
                <br />
                <br />
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="ddlFieldForce" />
                <asp:PostBackTrigger ControlID="ddlMonth" />
                <asp:PostBackTrigger ControlID="ddlYear" />
                <asp:PostBackTrigger ControlID="txt_date" />

                <asp:PostBackTrigger ControlID="btnGo" />
                <asp:PostBackTrigger ControlID="btnback" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
    <script src="https://code.jquery.com/jquery-3.3.1.min.js" integrity="sha256-FgpCb/KJQlLNfOu91ta32o/NMZxltwRo8QtmkMRdAu8="
        crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.11.0/umd/popper.min.js"
        integrity="sha384-b/U6ypiBEHpOf/4+1nzFpr53nxSS+GLCkfwBdFNTxtclqqenISfwAzpKaMNFNmj4"
        crossorigin="anonymous"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"
        integrity="sha384-Tc5IQib027qvyjSMfHjOMaLkfuWVxZxUPnCJA7l2mCWNIpG9mGCD8wGNIcPD7Txa"
        crossorigin="anonymous"></script>
    <script src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/js/bootstrap-select.min.js"></script>
    <script src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/js/i18n/defaults-*.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/responsive/2.2.3/js/dataTables.responsive.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/raphael/2.1.0/raphael-min.js"></script>
    <script type="text/javascript" src="http://malsup.github.io/jquery.blockUI.js"></script>
    <script src="../css/pace/pace.js"></script>
      <script src="https://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script>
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

</body>
<div class="container">
    <div class="row">
        <div id="loader" style="display: none;">
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="dot">
            </div>
            <div class="lading">
            </div>
        </div>
    </div>
</div>
</html>
