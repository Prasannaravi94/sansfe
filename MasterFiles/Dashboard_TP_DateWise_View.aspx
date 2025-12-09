<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard_TP_DateWise_View.aspx.cs" Inherits="MasterFiles_Dashboard_TP_DateWise_View"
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
    <link href="../css/pace/themes/blue/pace-theme-flash.css" rel="stylesheet" />
    <style>
        #ifmReviewRep
        {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
        }
    </style>
    <style>
        .blockUI.blockMsg.blockElement
        {
            border: none !important;
        }

        #loader
        {
            position: fixed;
            top: 50%;
            right: 50%;
            margin: auto;
        }

            #loader .dot
            {
                bottom: 0;
                height: 100%;
                left: 0;
                margin: auto;
                position: absolute;
                right: 0;
                top: 0;
                width: 87.5px;
            }

                #loader .dot::before
                {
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

                #loader .dot:nth-child(7n+1)
                {
                    transform: rotate(45deg);
                }

                    #loader .dot:nth-child(7n+1)::before
                    {
                        animation: 0.8s linear 0.1s normal none infinite running load;
                        background: #00ff80 none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+2)
                {
                    transform: rotate(90deg);
                }

                    #loader .dot:nth-child(7n+2)::before
                    {
                        animation: 0.8s linear 0.2s normal none infinite running load;
                        background: #00ffea none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+3)
                {
                    transform: rotate(135deg);
                }

                    #loader .dot:nth-child(7n+3)::before
                    {
                        animation: 0.8s linear 0.3s normal none infinite running load;
                        background: #00aaff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+4)
                {
                    transform: rotate(180deg);
                }

                    #loader .dot:nth-child(7n+4)::before
                    {
                        animation: 0.8s linear 0.4s normal none infinite running load;
                        background: #0040ff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+5)
                {
                    transform: rotate(225deg);
                }

                    #loader .dot:nth-child(7n+5)::before
                    {
                        animation: 0.8s linear 0.5s normal none infinite running load;
                        background: #2a00ff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+6)
                {
                    transform: rotate(270deg);
                }

                    #loader .dot:nth-child(7n+6)::before
                    {
                        animation: 0.8s linear 0.6s normal none infinite running load;
                        background: #9500ff none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+7)
                {
                    transform: rotate(315deg);
                }

                    #loader .dot:nth-child(7n+7)::before
                    {
                        animation: 0.8s linear 0.7s normal none infinite running load;
                        background: magenta none repeat scroll 0 0;
                    }

                #loader .dot:nth-child(7n+8)
                {
                    transform: rotate(360deg);
                }

                    #loader .dot:nth-child(7n+8)::before
                    {
                        animation: 0.8s linear 0.8s normal none infinite running load;
                        background: #ff0095 none repeat scroll 0 0;
                    }

            #loader .lading
            {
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

        @keyframes load
        {
            100%
            {
                opacity: 0;
                transform: scale(1);
            }
        }

        @keyframes load
        {
            100%
            {
                opacity: 0;
                transform: scale(1);
            }
        }
        .red-text {
    color: red;
}
         .ui-datepicker select.ui-datepicker-month, .ui-datepicker select.ui-datepicker-year {
    width: 49%;
        color: black;
}
         
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="upAdmDashboard" runat="server">
            <ContentTemplate>
                <nav class="navbar navbar-default">
                    <center>
                    <h3><asp:Label ID="Label1" runat="server" Text="TP View - Date Wise" Font-Size="25px" ForeColor="Black" CssClass="label" data-live-search="true">
                                    </asp:Label></h3>
                        </center>
                    <div class="container" style="margin-top: 12px;">
                        <div class="row">
                            <%--<div class="col-md-4 col-sm-4">
                                <div class="form-group form-group-sm">
                                    <asp:Label ID="lblDate" runat="server" Text="Date" Font-Size="12px" ForeColor="Black" CssClass="label" data-live-search="true">
                                    </asp:Label>
                                   
                                </div>
                            </div>--%>
                            <div class="col-md-4 col-sm-4">
                               <%-- <div class="form-group form-group-sm">--%>
                                    <asp:Label ID="lblDate" runat="server" Text="Date :"  Font-Size="15px" ForeColor="Black" CssClass="label" data-live-search="true">
                                        </asp:Label>
                                <%--</div>--%>
                            <%--</div>
                            <div class="col-md-4 col-sm-4">--%>
                              <%--  <div class="form-group form-group-sm">
                                   <div id="dvDay" class="col-md-3 col-sm-3">--%>
                                      <asp:TextBox ID="txt_date" runat="server" SkinID="TxtBxNumOnly"  Width="150px" Height="80px" MaxLength="10"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                                         <%--       </div>
                                </div>--%>
                            <%--</div>
                            <div class="col-md-4 col-sm-4">--%>
<%--                                <div class="form-group form-group-sm">--%>
                                    <asp:Button ID="btnGo" runat="server" OnClick="btnGo_Click" Height="30px"  CssClass="btn btn-sm btn-primary" Text="Go"
                                                OnClientClick="showLoader('Search1')" />
                                            <asp:Button ID="btnback" runat="server" OnClick="btnback_Click" Style="margin-left:10px;" CssClass="btn btn-sm btn-primary" Text="Back"
                                                OnClientClick="showLoader('Search1')" />
                               <%-- </div>--%>
                            </div>
                        </div>
                    </div>
                </nav>
                                     
                                    <div class="home-section-main-body position-relative clearfix">
                                  <div class="row justify-content-center ">
                                        <div class="display-table clearfix">
                                            <div class="table-responsive">                                             
                                                <asp:Repeater ID="Repeater1" runat="server">  
                                                      <ItemTemplate> 
                                                          <%--<table cellspacing="1" cellpadding="1">
                                                              <tr>
                                                                  <td  style="border: 1px solid black;">--%>                                                               
                                                           <table style="margin-left:70px;">
                                                          <tr>
                                                              <td> 
                                                                   <asp:Label ID="lblSfname"   Font-Size="11px" CssClass="label" ForeColor="Green" Font-Bold="true" runat="server" Text='<%# Eval("sf_name") %>'></asp:Label>
                                                              </td> 
                                                              </tr>
                                                              <tr>
                                                              <td > 
                                                                   <asp:Label ID="lblTourdate" Font-Size="9px" CssClass="label" ForeColor="Green" runat="server" Text='<%# Eval("Tour_Date") %>'></asp:Label>
                                                              </td>
                                                                  </tr>
                                                              <tr>
                                                              <td> 
                                                                   <asp:Label ID="lblsched" Font-Size="10px" ForeColor="black" CssClass="label"  Font-Bold="true" runat="server" Text='<%# Eval("worktype_name_b") %>'></asp:Label>
                                                              </td>
                                                              </tr>
                                                               <tr>
                                                              <td> 
                                                                   <asp:Label ID="lblsched1" Font-Size="10px" ForeColor="black" CssClass="label"  Font-Bold="true" runat="server" Text='<%# Eval("Tour_Schedule1") %>'></asp:Label>
                                                              </td>
                                                              </tr>
                                                              <br />
                                                              <!-- Add more cells as needed -->
                                                          
                                                      </ItemTemplate>
                                                      <FooterTemplate>
                                                          <%--</table>
                                                           </td>
                                                              </tr>--%>
                                                          </table>
                                                      </FooterTemplate>
                                             </asp:Repeater>
                                               
                                            </div>
                                        </div>
                                    </div>
                                       
                                        </div>
                <center>
                <table id="tblnorecord">
                    <tr>
                        <td>
                 <asp:Label ID="lblnorecord" Font-Size="13px" Visible="false" ForeColor="red" CssClass="label"  Font-Bold="true" runat="server" Text="No Records Found"></asp:Label>
                        </td>
                    </tr>
                </table>
                    </center>            
                              
            </ContentTemplate>
            <Triggers>
                <%--<asp:PostBackTrigger ControlID="ddlFieldForce" />--%>
                <%--<asp:PostBackTrigger ControlID="ddlMonth" />
                <asp:PostBackTrigger ControlID="ddlYear" />--%>
                <asp:PostBackTrigger ControlID="txt_date" />
                <asp:PostBackTrigger ControlID="btnback" />
                <asp:PostBackTrigger ControlID="btnGo" />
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
    <script src="https://cdnjs.cloudflare.com/ajax/libs/raphael/2.1.0/raphael-min.js"></script>
    <script type="text/javascript" src="http://malsup.github.io/jquery.blockUI.js"></script>
    <script src="../css/pace/pace.js"></script>
    <%--<script>
        $(document).ready(function () {
            $('.selectpicker').selectpicker();
        });

        // Tooltips Initialization
        $(function () {
            $('[data-toggle="tooltip"]').tooltip()
        })
    </script>--%>
    <script src="../../JsFiles/CommonValidation.js" type="text/javascript"></script>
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
                     yearRange: '2018:' + new Date().getFullYear().toString(),
                     //                yearRange: "2010:2017",
                     dateFormat: 'dd/mm/yy'
                 });
         });

    </script>
    <script>
        function showLoader(loaderType) {
            if (loaderType == "Search1") {
                //$('#loader').show();
                document.getElementById("loader").style.display = '';
                $('html').block({
                    message: $('#loader'),
                    centerX: true,
                    centerY: true
                });
            }
        }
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
