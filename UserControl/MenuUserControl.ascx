<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuUserControl.ascx.cs"
    Inherits="UserControl_MenuUserControl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<link href="/css/Master.css" rel='stylesheet' type='text/css' />
<!-- IE6-8 support of HTML5 elements -->
<!-- [if lt IE 9]>
	<script src="//html5shim.googlecode.com/svn/trunk/html5.js"></script>
	<![endif] -->
<style type="text/css">
    .style1 {
        width: 46%;
        margin-top: 0px;
    }

    .menu {
        margin-top: 0px;
    }

    .BUTTON : hover {
        background-color: #A6A6D2;
    }

    .style3 {
        width: 99px;
    }

    .style4 {
        width: 47%;
    }

    .style5 {
        width: 45%;
    }

    .under {
        margin-top: 2px;
        text-decoration: underline;
    }

    .modal {
        position: fixed;
        top: 0;
        left: 0;
        background-color: gray;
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

    .size {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 50px;
    }

    body {
        font-family: Arial;
        font-size: 10pt;
    }

    .spc {
        padding-top: 5px;
        padding-bottom: 5px;
        padding-left: 5px;
    }

    .modalBackground {
        background-color: Black;
        filter: alpha(opacity=60);
        opacity: 0.6;
    }

    .modalPopup {
        background-color: #FFFFFF;
        width: 300px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }

        .modalPopup .header {
            background-color: #2FBDF1;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
        }

        .modalPopup .body {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }

        .modalPopup .footer {
            padding: 6px;
        }

        .modalPopup .yes, .modalPopup .no {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }

        .modalPopup .yes {
            background-color: #2FBDF1;
            border: 1px solid #0DA9D0;
        }

        .modalPopup .no {
            background-color: #9F9F9F;
            border: 1px solid #5C5C5C;
        }

    .WebContainer {
        width: 100%;
        height: auto;
    }

    .dropdown-menu {
        float: right;
    }
</style>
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
<%--<script type="text/javascript">
    function initFreshChat() {
        window.fcWidget.init({
            token: "65d3efbd-8e34-4db8-bd0b-dbcd2d844694",
            host: "https://wchat.freshchat.com"
        });
    }
    function initialize(i, t) { var e; i.getElementById(t) ? initFreshChat() : ((e = i.createElement("script")).id = t, e.async = !0, e.src = "https://wchat.freshchat.com/js/widget.js", e.onload = initFreshChat, i.head.appendChild(e)) } function initiateCall() { initialize(document, "freshchat-js-sdk") } window.addEventListener ? window.addEventListener("load", initiateCall, !1) : window.attachEvent("load", initiateCall, !1);

   
</script>--%>
<%--<asp:LinkButton ID="lnkFake" runat="server" />
<asp:ModalPopupExtender ID="mpeTimeout" BehaviorID="mpeTimeout" runat="server" PopupControlID="pnlPopup"
    TargetControlID="lnkFake" OkControlID="btnYes" CancelControlID="btnNo" BackgroundCssClass="modalBackground"
    OnOkScript="ResetSession()" OnCancelScript="ExSession()">
</asp:ModalPopupExtender>
<asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none">
    <div class="header">
        Session Expiring!
    </div>
    <div class="body">
        Your Session will expire in&nbsp;<span id="seconds"></span>&nbsp;seconds.<br />
        Do you want to Continue? <span id="secondsIdle" style="visibility: hidden"></span>
    </div>
    <div class="footer" align="right">
        <asp:Button ID="btnYes" runat="server" Text="Yes" CssClass="yes" />
        <asp:Button ID="btnNo" runat="server" Text="No" CssClass="no" />
    </div>
</asp:Panel>
<script type="text/javascript">
    function SessionExpireAlert(timeout) {
        var seconds = timeout / 1000;
        document.getElementsByName("secondsIdle").innerHTML = seconds;
        document.getElementsByName("seconds").innerHTML = seconds;
        setInterval(function () {
            seconds--;
            document.getElementById("seconds").innerHTML = seconds;
            document.getElementById("secondsIdle").innerHTML = seconds;
        }, 1000);
        setTimeout(function () {
            //Show Popup before 20 seconds of timeout.
            $find("mpeTimeout").show();
        }, timeout - 120 * 1000);
        setTimeout(function () {
            window.location.replace("http://sansfe.in/");
        }, timeout);
    };
    function ResetSession() {
        debugger;
        //Redirect to refresh Session.
        window.location = window.location.href;
    }
    function ExSession() {
        debugger;
        window.location.replace("http://sansfe.in/");
    }
</script>--%>
<div class="Container">
    <div id="wrapper">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" ScriptMode="Release">
        </asp:ToolkitScriptManager>
        <asp:Panel ID="pnldiv" runat="server" CssClass="spc">
            <table width="100%" border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblSessionTime" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 40%; vertical-align: top">
                        <asp:Label ID="LblUser" runat="server" Text="User" Style="text-transform: capitalize; font-size: 14px; text-align: left; margin-top: 0px"
                            ForeColor="#8A2EE6" Font-Bold="True"
                            Font-Names="Verdana">
                        </asp:Label>
                    </td>
                    <%-- <td align="center" style="width: 20%">
                       <asp:Label ID="LblDiv" runat="server" Text="DivName" Style="text-transform: capitalize;
                        font-size: 14px; margin-top: 0px" ForeColor="#8A2EE6" Font-Bold="True" Font-Names="Verdana">
                    </asp:Label>
                    </td>--%>
                    <td align="center" style="width: 40%; vertical-align: top">
                        <asp:Label ID="lbldivision" runat="server" Style="text-transform: capitalize; font-size: 14px; margin-top: 0px"
                            ForeColor="#8A2EE6" Font-Bold="True" Font-Names="Verdana">
                        </asp:Label>
                    </td>
                    <td align="right" style="vertical-align: top">
                        <asp:Label ID="lbllogo" runat="server" Visible="false">
                            <img id="img" runat="server" alt="" /></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <ul id="menu">
            <li><a href="../../../../Default.aspx" class="first" onclick="ShowProgress();">Home</a></li>
            <li><a href="#">Master &raquo;</a>
                <ul id="ulMas" runat="server">
                    <li id="ulliMas" runat="server"><a href="#">SubDivision &raquo;</a>
                        <ul id="ululMas" runat="server">
                            <li id="lim1" runat="server"><a href="../../../../MasterFiles/SubDivisionList.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="lim2" runat="server"><a href="../../../../MasterFiles/Subdiv_Productwise.aspx"
                                onclick="ShowProgress();">View - Productwise</a></li>
                            <li id="lim3" runat="server"><a href="../../../../MasterFiles/Subdiv_Salesforcewise.aspx"
                                onclick="ShowProgress();">View - Field Forcewise</a></li>
                        </ul>
                    </li>
                    <li id="ulliProd" runat="server"><a href="#">Product &raquo;</a>
                        <ul id="ululProd" runat="server">
                            <li id="lim4" runat="server"><a href="../../../../MasterFiles/ProductCategoryList.aspx"
                                onclick="ShowProgress();">Category</a></li>
                            <li id="lim5" runat="server"><a href="../../../../MasterFiles/ProductGroupList.aspx"
                                onclick="ShowProgress();">Group</a></li>
                            <li id="lim6" runat="server"><a href="../../../../MasterFiles/ProductBrandList.aspx"
                                onclick="ShowProgress();">Brand</a></li>
                            <li id="lim7" runat="server"><a href="../../../../MasterFiles/ProductList.aspx" onclick="ShowProgress();">Product Detail</a></li>
                            <li id="lim8" runat="server"><a href="../../../../MasterFiles/ProductRate.aspx" onclick="ShowProgress();">Statewise - Rate Fixation</a></li>
                            <li id="lim9" runat="server"><a href="../../../../MasterFiles/MR/ProductRate.aspx"
                                onclick="ShowProgress();">Statewise - Product Rate - View</a></li>
                            <li id="li30" runat="server"><a href="../../../../MasterFiles/MR/ProductRate_Mnthwise.aspx"
                                onclick="ShowProgress();">Mnth/St/Productwise - Rate View</a></li>
                        </ul>
                    </li>
                    <li id="lim10" runat="server"><a href="../../../../MasterFiles/SalesForceList.aspx"
                        onclick="ShowProgress();">Field Force</a></li>

                    <li id="ulliDoc" runat="server"><a href="#">Doctor &raquo;</a>
                        <ul id="ululDoc" runat="server">
                            <li id="lim11" runat="server"><a href="../../../../MasterFiles/DoctorCategoryList.aspx"
                                onclick="ShowProgress();">Class</a></li>
                            <li id="lim12" runat="server"><a href="../../../../MasterFiles/DoctorSpecialityList.aspx"
                                onclick="ShowProgress();">Speciality</a></li>
                            <li id="lim13" runat="server"><a href="../../../../MasterFiles/DoctorClassList.aspx"
                                onclick="ShowProgress();">Category</a></li>
                            <li id="lim14" runat="server"><a href="../../../../MasterFiles/DoctorCampaignList.aspx"
                                onclick="ShowProgress();">Campaign</a></li>
                            <li id="lim15" runat="server"><a href="../../../../MasterFiles/DoctorQualificationList.aspx"
                                onclick="ShowProgress();">Qualification</a></li>
                            <li id="lim16" runat="server"><a href="../../../../MasterFiles/ChemistCategoryList.aspx"
                                onclick="ShowProgress();">Chemists Category</a></li>
                            <li id="liChClassList" runat="server"><a href="../../../../MasterFiles/ChemistClassList.aspx"
                                onclick="ShowProgress();">Chemists Class</a></li>
                            <li id="liMap29" runat="server"><a href="../../../../MasterFiles/Speciality_Brand_Map.aspx"
                                onclick="ShowProgress();">Dr.Splty wise Brand Map</a></li>
                        </ul>
                    </li>
                    <li id="lim17" runat="server"><a href="../../../../MasterFiles/ProductReminderList.aspx"
                        onclick="ShowProgress();">Input</a></li>
                    <li id="ulliFF" runat="server"><a href="#">Field Force Entries &raquo;</a>
                        <ul id="ululFF" runat="server">
                            <%--  <li><a href="../../../../MasterFiles/MR/Territory/Territory.aspx"
                                onclick="ShowProgress();">Territory</a></li>--%>
                            <li id="lim18" runat="server"><a href="../../../../MasterFiles/MR/Territory/Territory.aspx"
                                onclick="ShowProgress();">
                                <asp:Label ID="lblTerritory" Text="Territory" runat="server"></asp:Label></a></li>
                            <li id="lim19" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/LstDoctorView.aspx"
                                onclick="ShowProgress();">
                                <asp:Label ID="lblTerr" Text="Territory" runat="server"></asp:Label></a></li>
                            <li id="li40" runat="server"><a href="../../../../MasterFiles/MR/Territory/Territory_Bulk_Deactivation.aspx"
                                onclick="ShowProgress();">
                                <asp:Label ID="Label1" Text="Territory Bulk Deactivation" runat="server"></asp:Label>

                            </a></li>
                            <li id="lim20" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/LstDoctorList.aspx"
                                onclick="ShowProgress();">Listed Doctor</a></li>

                            <%-- <li id="li21" runat="server"><a href="../../../../MasterFiles/CommDr_Pend_Mrwise.aspx"
                                onclick="ShowProgress();">Dr Approval - Pending Count</a></li>--%>
                            <li id="lim21" runat="server"><a href="../../../../MasterFiles/MR/Chemist/ChemistList.aspx"
                                onclick="ShowProgress();">Chemist</a></li>
                            <li id="lim22" runat="server"><a href="../../../../MasterFiles/MR/Hospital/HospitalList.aspx"
                                onclick="ShowProgress();">Hospital</a></li>
                            <li id="lim23" runat="server"><a href="../../../../MasterFiles/MR/UnListedDoctor/UnLstDoctorList.aspx"
                                onclick="ShowProgress();">Unlisted Doctor</a></li>
                            <%--   <li id="li15" runat="server"><a href="../../../../MasterFiles/MR/AreaWise_Lat_Long_Updation.aspx" onclick="ShowProgress();">
                               Area Cluster-lat long</a></li>--%>
                        </ul>
                    </li>
                    <li id="Li42" runat="server" ><a href="#">Unique Doctors &raquo;</a>
                        <ul id="ul2" runat="server">
                            <li id="li47" runat="server"><a href="../../../../MasterFiles/Unique_DR/Unique_DR_Dup_Remove.aspx"
                                onclick="ShowProgress();">Repeated Duplicate Drs -
                                <br />
                                Make it as Single Unique Drs</a></li>
                        </ul>
                    </li>
                    <li id="ulliHol" runat="server"><a href="#">Statewise - Holiday Fixation &raquo;</a>
                        <ul id="ululHol" runat="server">
                            <li id="liHolEn" runat="server"><a href="../../../../MasterFiles/HolidayList.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="liHolVw" runat="server"><a href="../../../../MasterFiles/Calendar_Consolidated.aspx"
                                onclick="ShowProgress();">View</a></li>
                        </ul>
                    </li>
                    <li id="ulliStock" runat="server"><a href="#">Stockist Details &raquo;</a>
                        <ul id="ululStock" runat="server">
                            <li id="lim25" runat="server"><a href="../../../../MasterFiles/StockistList.aspx"
                                onclick="ShowProgress();">Add/Edit/DeActivate</a></li>
                            <li id="lim26" runat="server" visible="false"><a href="../../../../MasterFiles/Stockist_Sale.aspx"
                                onclick="ShowProgress();">FieldForce Stockist Entry</a></li>
                            <li id="lim27" runat="server"><a href="../../../../MasterFiles/Stockist_View.aspx"
                                onclick="ShowProgress();">Stockist View</a></li>
                            <li id="lim28" runat="server"><a href="../../../../MasterFiles/Reports/SecSale_Stockist_Entry_Status.aspx"
                                onclick="ShowProgress();">Entry Status</a></li>
                            <%--   <li><a href="../../../../MasterFiles/Stockist_HQ_Map.aspx" onclick="ShowProgress();">
                                HQ Map</a></li>--%>
                            <li id="lim29" runat="server"><a href="../../../../MasterFiles/PoolName_List.aspx"
                                onclick="ShowProgress();">Stockist - HQ Creation</a></li>
                            <li id="lim30" runat="server"><a href="../../../../MasterFiles/Stockist_HQ_Updation_Frm.aspx"
                                onclick="ShowProgress();">Stockist - HQ Updation</a></li>
                            <%--     <li id="lim30" runat="server"><a href="../../../../MasterFiles/Stockist_HQ_Updation_Frm.aspx"
                                onclick="ShowProgress();">Stockist - HQ Updation</a></li>--%>
                            <%--     <li id="lim30" runat="server"><a href="../../../../MasterFiles/Stockist_HQ_Updation_Frm.aspx"
                                onclick="ShowProgress();">Stockist - HQ Updation</a></li>--%>
                            <li id="limStE" runat="server"><a href="../../../../MasterFiles/Statewise_Stockist_Report.aspx"
                                onclick="ShowProgress();">Statewise - Entry Status </a></li>

                            <li id="limHQCont" runat="server"><a href="../../../../MasterFiles/Stockist_View_HQwise.aspx"
                                onclick="ShowProgress();">HQ wise - Contribution</a></li>
                        </ul>
                    </li>
                    <li id="ulliExpense" runat="server"><a href="#">Expense &raquo;</a>
                        <ul id="ululExpense" runat="server">
                            <%--      <li id="lim31" runat="server"><a href="../../../../MasterFiles/Distance_Fixation.aspx"
                                onclick="ShowProgress();">SFC Updation</a></li>--%>
                            <li id="lim31" runat="server"><a href="../../../../MasterFiles/SFC_Distance_New.aspx"
                                onclick="ShowProgress();">SFC Updation</a></li>
                            <li id="lim32" runat="server"><a href="../../../../MasterFiles/Reports/Distance_fixation_view.aspx"
                                onclick="ShowProgress();">SFC View</a></li>
                            <li id="lisfcdown" runat="server"><a href="../../../../MasterFiles/Territory_SFC_Download.aspx"
                                onclick="ShowProgress();">SFC Download(MR)</a></li>
                            <li id="liSFCDOWNMGR" runat="server"><a href="../../../../MasterFiles/Territory_SFC_Download_mgr.aspx"
                                onclick="ShowProgress();">SFC Download(MGR)</a></li>
                            <li id="lim33" runat="server"><a href=".../../../../MasterFiles/AllowanceFixation.aspx"
                                onclick="ShowProgress();">Allowance Fixation</a></li>
                            <li id="lim34" runat="server"><a href="../../../../MasterFiles/WrkTypeWise_Allowance.aspx"
                                onclick="ShowProgress();">Wrk Type Wise - Allowance Fix</a></li>
                            <li id="lim35" runat="server"><a href="../../../../MasterFiles/FVExpense_Parameter.aspx"
                                onclick="ShowProgress();">Fixed/Variable Expense Parameter</a></li>
                            <li id="lim36" runat="server"><a href="../../../../MasterFiles/Options/Expense_Setup.aspx"
                                onclick="ShowProgress();">Expense Setup</a></li>
                        </ul>
                    </li>
                    <li id="ulliMGE" runat="server"><a href="#">Manager Expense &raquo;</a>
                        <ul id="ululMGE" runat="server">
                            <li id="limMGR31" runat="server"><a href="../../../../MasterFiles/Mgr_Auto_Allowance_Fixation.aspx"
                                onclick="ShowProgress();">Allowance Fixation (Automatic)</a></li>
                            <li id="limMGR32" visible="false" runat="server"><a href="../../../../MasterFiles/Mgr_SFC_Updation.aspx"
                                onclick="ShowProgress();">SFC Updation</a></li>
                        </ul>
                    </li>
                    <%-- <li id="ulliCRM" runat="server"><a href="#">Doctor - Service CRM &raquo;</a>
                        <ul id="ululCRM" runat="server">
                            <li id="limCRM101" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Admin_Approve.aspx"
                                onclick="ShowProgress();">Approval</a></li>
                            <li id="limCRM102" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Status.aspx"
                                onclick="ShowProgress();">Status</a></li>
                        </ul>
                    </li>--%>

                    <li id="li15Comp" runat="server"><a href="../../../../MasterFiles/Competitor_Master.aspx"
                        onclick="ShowProgress();">Competitor Info</a></li>
                    <li id="Li48" runat="server"><a href="#">Doctor - Service CRM &raquo;</a>
                        <ul id="ul3" runat="server">

                            <li id="li49" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Admin_Approve.aspx"
                                onclick="ShowProgress();">Approval</a></li>
                            <li id="li54" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Analysis.aspx"
                                onclick="ShowProgress();">CRM Analysis</a></li>
                            <%--  <li id="limCRMEntry" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Staus_MGR.aspx"
                                onclick="ShowProgress();">CRM - Approval - Status</a></li>--%>
                        </ul>
                    </li>
                </ul>
            </li>
            <li id="Act" runat="server"><a href="#">Activities &raquo;</a>
                <ul id="ulAct" runat="server">
                    <%-- <li><a href="#">Std. Daywise Plan &raquo;</a>
                    <ul>
                        <li><a href="../../../../MasterFiles/MR_StdDayPlan.aspx" onclick="ShowProgress();">
                            Entry</a></li>
                        <li><a href="#">View</a></li>
                    </ul>
                </li>--%>
                    <li id="ulliApp" runat="server"><a href="#">Approvals &raquo;</a>
                        <ul id="ululApp" runat="server">
                            <li id="liA1" runat="server"><a href="../../../../MasterFiles/MGR/Listeddr_admin_Approve.aspx"
                                onclick="ShowProgress();">Listed Dr Addition</a></li>
                            <li id="liA2" runat="server"><a href="../../../../MasterFiles/MGR/Listeddr_adm_deAct_Approve.aspx"
                                onclick="ShowProgress();">Listed Dr Deactivation</a></li>

                            <li id="liNewUni" runat="server" visible="false"><a href="../../../../MasterFiles/Common_Doctors/Unique_dr_app_admin.aspx"
                                onclick="ShowProgress();">New Unique Dr Approval</a></li>
                            <li id="liunihsptl" runat="server" visible="false"><a href="../../../MasterFiles/Common_Hospitals/Unique_hsptl_app_admin.aspx"
                                onclick="ShowProgress();">New/Existing Hospital Approval</a></li>
                            <li id="liA3" runat="server"><a href="../../../../MasterFiles/MGR/TP_Calendar_Approve.aspx"
                                onclick="ShowProgress();">TP</a></li>
                            <li id="liA4" runat="server"><a href="../../../../MasterFiles/DCR_Admin_Approval.aspx"
                                onclick="ShowProgress();">DCR</a></li>
                            <li id="liA5" runat="server"><a href="../../../../MasterFiles/Leave_Admin_Approval.aspx"
                                onclick="ShowProgress();">Leave</a></li>
                        </ul>
                    </li>
                    <li id="ulliExApp" runat="server"><a href="#">Expense &raquo;</a>
                        <ul id="ululExApp" runat="server">
                            <li id="L" runat="server"><a href="../../../../MasterFiles/Reports/rptAutoexpense_Approve.aspx"
                                onclick="ShowProgress();">Approval(Active)</a></li>
                            <li id="LResig" runat="server"><a href="../../../../MasterFiles/Reports/rptAutoexpense_Approve_Resigned.aspx"
                                onclick="ShowProgress();">Approval(Vacant/Resigned)</a></li>
                            <li id="Li2" runat="server"><a href="../../../../MasterFiles/Reports/frmExp_Consolidated_View.aspx"
                                onclick="ShowProgress();">Consolidated View</a></li>
                            <li id="Liexanalysis" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/Coverage_Analysis_2.aspx"
                                onclick="ShowProgress();">Analysis</a></li>
                        </ul>
                    </li>
                    <%--<li><a href="#">Expense &raquo;</a>
                        <ul>
                             <li id="liA5"><a href="../../../../MasterFiles/Reports/rptAutoexpense_Approve.aspx" onclick="ShowProgress();">
                                Expense</a></li>
                            <li><a href="../../../../MasterFiles/Reports/rptExp_Consolidated_View.aspx"
                                onclick="ShowProgress();">Consolidated View</a></li>
                           
                        </ul>
                    </li>--%>
                    <li id="LiCPBE13" runat="server"><a href="#">Chemist-Productwise Business&raquo;</a>
                        <ul id="ulCPBE3" runat="server">
                            <li id="liCPBE14" runat="server"><a href="../../../../MasterFiles/ActivityReports/ChemistProductwiseBusinessEntry.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="liCPBE15" runat="server"><a href="../../../../MasterFiles/ActivityReports/ChemistProductwiseBusinessView.aspx"
                                onclick="ShowProgress();">View</a></li>
                        </ul>
                    </li>
                    <li id="ulliDocBus" runat="server"><a href="#">Doctor Business &raquo;</a>
                        <ul id="ululDocBus" runat="server">
                            <%--  <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessEntry.aspx" onclick="ShowProgress();">
                                Entry</a></li>--%>
                            <li id="liA7" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessEntry.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <%--   <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessView.aspx" onclick="ShowProgress();">
                                View</a></li>--%>
                            <li id="liA8" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessView.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <%-- <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessStatus.aspx"
                                onclick="ShowProgress();">Status</a></li>--%>
                        </ul>
                    </li>
                    <li id="LiDocBusVal" runat="server"><a href="#">Doctor Business Valuewise&raquo;</a>
                        <ul id="ulDocBusVal" runat="server">
                            <li id="liDocBusVwEntry" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessValuewise_Entry.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="liDocBusVwView" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessValuewise_View.aspx"
                                onclick="ShowProgress();">View</a></li>
                        </ul>
                    </li>
                    <%-- <li><a href="#">Sample Despatch &raquo;</a>
                        <ul>
                            <li><a href="../../../../MasterFiles/ActivityReports/SampleDespatchHQ.aspx" onclick="ShowProgress();">
                                From HQ</a></li>
                            <li><a href="../../../../MasterFiles/ActivityReports/SampleDespatchHQView.aspx" onclick="ShowProgress();">
                                View</a> </li>
                            <li><a href="../../../../MasterFiles/ActivityReports/SampleDespatchHQStatus.aspx"
                                onclick="ShowProgress();">Status</a> </li>
                        </ul>
                    </li>--%>
                    <li id="ulliSamDes" runat="server"><a href="#">Sample Despatch &raquo;</a>
                        <ul id="ululSamDes" runat="server">
                            <li id="liA9" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/Samm.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="liA10" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/edit.aspx"
                                onclick="ShowProgress();">Edit</a></li>
                            <li id="liA11" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/deletesam.aspx"
                                onclick="ShowProgress();">Delete</a> </li>
                            <li id="liA12" runat="server"><a href="../../../../MIS Reports/sampleproduct.aspx"
                                onclick="ShowProgress();">View</a> </li>
                            <%--    <li id="liA13" runat="server"><a href="../../../../MIS Reports/samplestatus.aspx"
                                onclick="ShowProgress();">Status</a> </li>--%>
                            <li id="liA13" runat="server"><a href="../../../../MIS Reports/samplestatus_New.aspx"
                                onclick="ShowProgress();">Status</a> </li>
                             <li id="liStcksample" runat="server" visible="false"><a href="../../../../MIS Reports/Sample_Stock_Despatch_Adjustment.aspx"
                                onclick="ShowProgress();">Stock Adjustment</a> </li>
                        </ul>
                    </li>
                    <li id="ulliInDes" runat="server"><a href="#">Input Despatch &raquo;</a>
                        <ul id="ululInDes" runat="server">
                            <%--<li><a href="../../../../MasterFiles/ActivityReports/InputDespatchHQ.aspx" onclick="ShowProgress();">
                                From HQ</a></li>
                            <li><a href="../../../../MasterFiles/ActivityReports/InputDespatchHQView.aspx" onclick="ShowProgress();">
                                View</a> </li>
                            <li><a href="../../../../MasterFiles/ActivityReports/InputDespatchHQStatus.aspx"
                                onclick="ShowProgress();">Status</a> </li>--%>
                            <li id="liA14" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/inpu.aspx"
                                onclick="ShowProgress();">Entry </a></li>
                            <li id="liA15" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/inputedit.aspx"
                                onclick="ShowProgress();">Edit </a></li>
                            <li id="liA16" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/inputdelete.aspx"
                                onclick="ShowProgress();">Delete </a></li>
                            <li id="liA17" runat="server"><a href="../../../../MIS Reports/inputproduct.aspx"
                                onclick="ShowProgress();">View</a> </li>
                            <%--  <li id="liA18" runat="server"><a href="../../../../MIS Reports/inputstatus.aspx"
                                onclick="ShowProgress();">Status</a> </li>--%>
                            <li id="liA18" runat="server"><a href="../../../../MIS Reports/Inputstatus_New.aspx"
                                onclick="ShowProgress();">Status</a> </li>
                            <li id="liStckInput" runat="server" visible="false"><a href="../../../../MIS Reports/Input_Stock_Despatch_Adjustment.aspx"
                                onclick="ShowProgress();">Stock Adjustment</a> </li>

                            <li id="liinputata" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/Listeddrperiod_InputDump.aspx"
                                onclick="ShowProgress();">Input At a Glance</a></li>
                        </ul>
                    </li>
                    <li id="ulliTarget" runat="server"><a href="#">Target  &raquo;</a>
                        <ul id="ululTarget" runat="server">
                            <li id="liA19" runat="server"><a href="../../../../MasterFiles/ActivityReports/TargetFixationProduct.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="liA20" runat="server"><a href="../../../../MasterFiles/ActivityReports/TargetFixationView.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <li id="liTFV11" runat="server"><a href="../../../../MasterFiles/ActivityReports/TargetFixationValue.aspx"
                                onclick="ShowProgress();">Valuewise Entry</a></li>
                            <li id="liTFV12" runat="server"><a href="../../../../MasterFiles/ActivityReports/TargetFixationValueView.aspx"
                                onclick="ShowProgress();">Valuewise View</a></li>
                            <li id="TarvsSal" runat="server"><a href="../../../../MasterFiles/ActivityReports/TargetVsSales.aspx"
                                onclick="ShowProgress();">Vs Sales</a></li>
                        </ul>
                    </li>
                    <li id="Li4" runat="server"><a href="#">RCPA &raquo;</a>
                        <ul id="ul1" runat="server">
                            <li id="li6" runat="server"><a href="../../../../MasterFiles/ActivityReports/RCPAList.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <%--  <li id="li7" runat="server"><a href="../../../../MasterFiles/ActivityReports/RCPA_View.aspx"
                                onclick="ShowProgress();">View</a></li>--%>
                            <li id="li199" runat="server"><a href="../../../../MasterFiles/ActivityReports/RCPA_Status.aspx"
                                onclick="ShowProgress();">Analysis</a></li>

                        </ul>
                    </li>
                    <li id="ulliLeave" runat="server"><a href="#">Leave Entitlement &raquo;</a>
                        <ul id="ululLeave" runat="server">
                            <li id="liA21" runat="server"><a href="../../../../MasterFiles/ActivityReports/Leave_Entitlement.aspx"
                                onclick="ShowProgress();">Entry</a></li>
                            <li id="liA22" runat="server"><a href="../../../../MasterFiles/ActivityReports/Leave_Entitleent_view.aspx"
                                onclick="ShowProgress();">View</a></li>
                        </ul>
                    </li>
                    <li id="liA23" runat="server"><a href="../../../../MasterFiles/ActivityReports/Login_Details.aspx"
                        onclick="ShowProgress();">Login Details</a></li>
                    <li id="liA24" runat="server"><a href="../../../../MasterFiles/ActivityReports/LoginFieldforce.aspx"
                        onclick="ShowProgress();">Login Into Fieldforce</a></li>
                    <li id="ulliSFE" runat="server"><a href="#">KPI &raquo;</a>
                        <ul id="ululSFE" runat="server">
                            <li id="lisfe" runat="server"><a href="../../../../MasterFiles/ActivityReports/DashboardSFE.aspx"
                                onclick="ShowProgress();">SFE</a></li>

                        </ul>
                    </li>
                    <li id="li36" runat="server"><a href="../../../../MasterFiles/activityReports/Audit_View.aspx"
                        onclick="ShowProgress();">Audit Report</a></li>
                     <li id="ulliInduction" runat="server"><a href="#">Induction &raquo;</a>
                        <ul id="ululInduction" runat="server">
                           <%-- ---- DTM Login ------%>
                            <li id="liindview" runat="server"><a href="../../../../MasterFiles/MR/Induction_Format_View_Status.aspx" onclick="ShowProgress();">View (TM)</a></li>
                            
                            <%------ RSM Login ------%>
                            <li id="lirsmstatus" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Induction_Format_View_RSM_To_DTM_Status.aspx" onclick="ShowProgress();">View (DTM)</a></li>

                             <%------ ZSM Login ------%>
                            <li id="lizsmstatus" runat="server"><a href="../../../../MasterFiles/ActivityReports/Induction_Format_View_ZSM_To_RSM_Status.aspx" onclick="ShowProgress();">View (RSM)</a></li>

                            <li id="liinduDump"  runat="server"><a href="../../../../MasterFiles/Induction_DUMP.aspx"
                                onclick="ShowProgress();">DUMP</a></li>
                        </ul>
                    </li>
                    <li id="Li600" runat="server"><a href="../../../../MasterFiles/SecondarySale/SecSale_Entry_Admin.aspx"
                        onclick="ShowProgress();">Secondary Sales Entry</a></li>
                    <li id="Li60" runat="server" visible="false"><a href="#">Activity&raquo;</a>
                        <ul id="ul6" runat="server">
                            <li id="li61" runat="server"><a href="../../../../MasterFiles/ActivityReports/Activity_Coaching_Master_Creation.aspx"
                                onclick="ShowProgress();">Coaching</a></li>
                            <li id="licoachstatus" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Coaching_Master_Creation_Status.aspx"
                                onclick="ShowProgress();">Coaching Status</a></li>
                        </ul>
                    </li>

                </ul>
            </li>
            <li id="ActRpt" runat="server"><a href="#">Field Work</a>
                <ul id="ulActR" runat="server">

                    <li id="Li55" runat="server"><a href="#">Fast Report &raquo;</a>
                        <ul id="ul4" runat="server">
                            <li id="li56" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mnthly_MR_Fast.aspx"
                                onclick="ShowProgress();">Rep Monthly Activity Summary</a></li>
                            <li id="li57" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mgr_Mnthly_Fast.aspx"
                                onclick="ShowProgress();">Manager MAS</a></li>
                            <li id="li58" runat="server"><a href="../../../../MIS Reports/Daily_activity_summ_Fast.aspx"
                                onclick="ShowProgress();">Daily Activity Summary</a></li>
                            <li id="li59" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Manager_Activity_Fast.aspx"
                                onclick="ShowProgress();">Activity Report(MGR) </a></li>
                        </ul>
                    </li>

                    <li id="li27" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Doctor_Cov_Summary.aspx"
                        onclick="ShowProgress();">Doctor Coverage Summary </a></li>
                    <li id="lip" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Doctor_Vst_Pattern.aspx"
                        onclick="ShowProgress();">Doctor Visit Pattern </a></li>
                    <li id="li15" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Missed_DR_Calls.aspx"
                        onclick="ShowProgress();">Missed Dr Calls</a></li>
                    <li id="li50" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Manager_DVP.aspx"
                        onclick="ShowProgress();">Manager DVP</a></li>
                    <li id="li44" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mgr_Mnthly.aspx"
                        onclick="ShowProgress();">Manager MAS</a></li>
                    <li id="li43" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mnthly_MR.aspx"
                        onclick="ShowProgress();">Rep Monthly Activity Summary </a></li>
                    <li id="li29" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Manager_Activity.aspx"
                        onclick="ShowProgress();">Activity Report(MGR) </a></li>
                    <li id="li21" runat="server"><a href="../../../../MIS Reports/Leave_taken_Report.aspx"
                        onclick="ShowProgress();">Leave Taken Report</a></li>

                    <li id="li22" runat="server"><a href="../../../../MIS Reports/CCPView_Report.aspx"
                        onclick="ShowProgress();">CCP Report</a></li>

                    <li id="li23" runat="server"><a href="../../../../MIS Reports/Daily_activity_summ.aspx"
                        onclick="ShowProgress();">Daily Activity Summary</a></li>

                    <li id="li24" runat="server"><a href="../../../../MIS Reports/Daily_activity_summ_vacant.aspx"
                        onclick="ShowProgress();">Deleted DAS</a></li>
                    <li id="li26" runat="server"><a href="../../../../MIS Reports/Joint_Work_Desg.aspx"
                        onclick="ShowProgress();">Joint Work</a></li>

                    <li id="lisgpibal" runat="server"><a href="../../../../MIS Reports/SGPI_Bal_Report.aspx"
                        onclick="ShowProgress();">SGPI Balance Report</a></li>

                    <li id="liSGPIDist" runat="server"><a href="../../../../MIS Reports/SGPI_Distribution_Summ.aspx"
                        onclick="ShowProgress();">SGPI Distribution Summary</a></li>

                    <li id="liSGPDSumm" runat="server"><a href="../../../../MIS Reports/SGPI_Utiliz_Summ.aspx"
                        onclick="ShowProgress();">SGPI Utilization Report</a></li>



                    <li id="liincentive" runat="server"><a href="#">Incentive Report &raquo;</a>
                        <ul id="ulliincentive" runat="server">
                            <li id="liincen_base" runat="server"><a href="../../../../MIS Reports/Incentive_report.aspx"
                                onclick="ShowProgress();">Base Level</a></li>
                            <li id="incen_mgr" runat="server"><a href="../../../../MIS Reports/Incentive_report_MGR.aspx"
                                onclick="ShowProgress();">Manager</a></li>
                        </ul>
                    </li>

                    <li id="liDARSUM" runat="server"><a href="../../../../MIS Reports/DAR_Submission_Report.aspx"
                        onclick="ShowProgress();">DAR Submission Report</a></li>
                    <li id="liNCA" runat="server"><a href="../../../../MIS Reports/NCA_Report.aspx"
                        onclick="ShowProgress();">NCA Report</a></li>
                    <li id="liVisitTM" runat="server"><a href="../../../../MIS Reports/Visit_Summary_AM.aspx"
                        onclick="ShowProgress();">Visit Summary For TM</a></li>
                </ul>
            </li>
            <li id="Mis" runat="server"><a href="#">MIS Reports</a>
                <ul id="ulmis" runat="server">
                    <%-- <li><a href="../../../../MasterFiles/User_List.aspx" onclick="ShowProgress();">
                    User List</a></li>--%>
                    <li id="ulliRoute" runat="server"><a href="#">
                        <asp:Label ID="lblRoute" Text="Route Plan" runat="server"></asp:Label>
                        &raquo;</a>
                        <ul id="ululRoute" runat="server">
                            <li id="liAR1" runat="server"><a href="../../../../MasterFiles/Reports/rptRoutePlan.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <li id="liAR2" runat="server"><a href="../../../../MasterFiles/Reports/RoutePlan_Status.aspx"
                                onclick="ShowProgress();">Status</a></li>
                        </ul>
                    </li>
                    <li id="ulliTP" runat="server"><a href="#">TP &raquo;</a>
                        <ul id="ululTP" runat="server">
                            <li id="liAR3" runat="server"><a href="../../../../MasterFiles/Report/TP_Consolidated_View.aspx"
                                onclick="ShowProgress();">Consolidated View</a></li>
                            <li id="liAR4" runat="server"><a href="../../../../MasterFiles/Report/TP_View_Report.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <li id="liAR5" runat="server"><a href="../../../../MasterFiles/Report/TP_Status_Report.aspx"
                                onclick="ShowProgress();">Status</a></li>
                            <li id="li14" runat="server"><a href="../../../../MIS Reports/TourPlan_Datewise.aspx"
                                onclick="ShowProgress();">Datewise</a></li>
                            <li id="liccp" runat="server"><a href="../../../../MIS Reports/TPCCP_View.aspx"
                                onclick="ShowProgress();">CCP View</a></li>

                            <li id="liccpday" runat="server"><a href="../../../../MIS Reports/TPCCP_Daywise.aspx"
                                onclick="ShowProgress();">CCP Daywise</a></li>
                        </ul>
                    </li>
                    <li id="ulliDCR" runat="server"><a href="#">DCR &raquo;</a>
                        <ul id="ululDCR" runat="server">
                            <li id="liAR6" runat="server"><a href="../../../../MasterFiles/Reports/DCR_View.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <li id="liAR7" runat="server"><a href="../../../../MasterFiles/Reports/DCR_Status.aspx"
                                onclick="ShowProgress();">Status</a></li>
                            <li id="liAR8" runat="server"><a href="../../../../MasterFiles/Reports/DCR_NotApprove.aspx"
                                onclick="ShowProgress();">Not Approved</a></li>
                            <li id="liAR9" runat="server"><a href="../../../../MasterFiles/Reports/DCR_NotSubmit.aspx"
                                onclick="ShowProgress();">Not Submitted</a></li>
                            <li id="li3" runat="server"><a href="../../../../MasterFiles/Reports/DCR_Entry_Mode.aspx"
                                onclick="ShowProgress();">Count - ModeWise</a></li>
                            <li id="liARDCR10" runat="server"><a href="../../../../MasterFiles/Reports/DCR_Approve_Reject.aspx"
                                onclick="ShowProgress();">Approve/Reject</a></li>
                            <li id="lisfereport" runat="server"><a href="../../../../MIS Reports/Sample_Camp_Analysis.aspx"
                                onclick="ShowProgress();">SFE Report</a></li>
                            <%--<li><a href="../../../../MIS Reports/Delayed_DCR_Status.aspx" onclick="ShowProgress();">
                                Delayed Status</a></li>--%>
                        </ul>

                    </li>
                    <li id="li16" runat="server" visible="false"><a href="../../../../MasterFiles/DashBoard/TreeView.aspx"
                        onclick="ShowProgress();">Dash Board</a></li>
                    <li id="liAR10" runat="server" visible="false"><a href="../../../../DashBoard/Dash_Board.aspx" onclick="ShowProgress();">Dash Board</a></li>
                    <li id="li38" runat="server" visible="false"><a href="../../../../Sale_Dashboard_admin.aspx"
                        onclick="ShowProgress();">Sale Dashboard</a></li>



                    <li id="ulliMgrAly" runat="server"><a href="#">Manager Analysis &raquo;</a>
                        <ul id="ululMgrAly" runat="server">
                            <li id="liMis1" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Mgr_Coverage.aspx"
                                onclick="ShowProgress();">HQ - Coveragewise</a></li>
                            <li id="liMis2" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Coverage_Analysis.aspx"
                                onclick="ShowProgress();">Coverage Analysis 1</a></li>
                            <li id="liMis3" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Coverage_Analysis_2.aspx"
                                onclick="ShowProgress();">Coverage Analysis 2</a></li>
                            <li id="liMis4" runat="server"><a href="../../../../MasterFiles/AnalysisReports/JointWk_Analysis.aspx"
                                onclick="ShowProgress();">Joint Workwise</a></li>
                            <%--   <li id="liMis5" runat="server"><a href="../../../../MasterFiles/AnalysisReports/FieldWork_Analysis.aspx"
                                onclick="ShowProgress();">FieldWork Manager - Analysis</a></li>--%>
                            <li id="li37" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Joint_Field_Work_Analysis.aspx"
                                onclick="ShowProgress();">JFW Analysis Report</a></li>
                            <li id="li11" runat="server"><a href="../../../../MasterFiles/AnalysisReports/ManagerCovrg_Analysis.aspx"
                                onclick="ShowProgress();">Coverage Analysis(Mgr)</a></li>
                        </ul>
                    </li>
                    <li id="ulliAnaly" runat="server"><a href="#">Analysis &raquo;</a>
                        <ul id="ululAnaly" runat="server">
                            <li id="liMis6" runat="server"><a href="../../../../MIS Reports/DCR_Analysis.aspx"
                                onclick="ShowProgress();">DCR</a> </li>
                            <li id="liMis7" runat="server"><a href="../../../../MIS Reports/Visit_Month_Vertical_Wise.aspx"
                                onclick="ShowProgress();">Visit Analysis</a></li>
                            <%--  <li id="liVstGlnce" runat="server"><a href="../../../../MIS Reports/Visit_Analysis_At_A_Glance.aspx"
                                onclick="ShowProgress();">Visit At A Glance</a></li>--%>
                            <li id="liMis8" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Analysis_Pob_count.aspx"
                                onclick="ShowProgress();">POB Wise</a></li>
                            <li id="liMisCon" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Consolidated_Report.aspx"
                                onclick="ShowProgress();">Work Hygeine Report</a></li>
                            <li id="li18" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Discipline_Coverage_Report.aspx"
                                onclick="ShowProgress();">Discipline Coverage Report</a></li>
                        </ul>
                    </li>
                    <%--  <li id="Li10" runat="server"><a href="#">Single Analysis &raquo;</a>
                        <ul id="ul2" runat="server">
                           <li id="li11" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Single_Dr_Analysis.aspx"
                                onclick="ShowProgress();">Doctor - Analysis</a></li>
                                  <li id="li12" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Rep_Vs_Mgr.aspx"
                                onclick="ShowProgress();">Rep Vs Manager</a></li>
                        </ul>
                        </li>--%>
                    <%--<li id="liMis9" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Missed_Call.aspx"
                        onclick="ShowProgress();">Missed Call Report</a></li>--%>
                    <%-- <li><a href="../../../../MIS Reports/MissedCallReport.aspx" onclick="ShowProgress();">
                        Missed Call</a></li>--%>
                    <%--<ul>
                        <li><a href="#">Listed Doctorwise</a></li>
                    </ul>--%>
                     <li id="ullimissedcal" runat="server"><a href="#">Missed Call Report &raquo;</a>
                           <ul id="ululmissedcal" runat="server">
                                 <li id="li62" runat="server"><a  href="../../../../MasterFiles/AnalysisReports/Missed_Call.aspx"  onclick="ShowProgress();">Baselevel </a></li>
                             <li id="li98" runat="server"><a  href="../../../../MasterFiles/AnalysisReports/Missed_call_Report.aspx" onclick="ShowProgress();">Manager</a></li>
                             <%--<li id="limissedDrChm" runat="server"><a  href="../../../../MasterFiles/AnalysisReports/Missed_DrChem_Dump.aspx"   onclick="ShowProgress();">Missed Dr/Chem Dump</a></li>--%>
                                                   
                                                </ul>
                                            </li>

                    <li id="ulliSingle" runat="server"><a href="#">Single Analysis &raquo;</a>
                        <ul id="ululSAnaly" runat="server">
                            <li id="li8" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Single_Dr_Analysis.aspx"
                                onclick="ShowProgress();">Doctor - Analysis</a></li>
                            <li id="li12" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Rep_Vs_Mgr.aspx"
                                onclick="ShowProgress();">Rep Vs Manager</a></li>
                            <li id="li17" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/Review_Report.aspx"
                                onclick="ShowProgress();">Review Report</a></li>
                            <li id="li19" runat="server"><a href="../../../../MIS Reports/MR_Assessment.aspx"
                                onclick="ShowProgress();">Assessment Report</a></li>
                        </ul>
                    </li>

                    <li id="ulliHeat" runat="server"><a href="#">Heat Analysis &raquo;</a>
                        <ul id="ululHeat" runat="server">
                            <li id="li51" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Not_At_All_Visit_Drs.aspx"
                                onclick="ShowProgress();">Not at all Visited Drs</a></li>
                            <li id="li52" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Not_At_All_Prom_Prod.aspx"
                                onclick="ShowProgress();">Not at all Promoted Products</a></li>
                            <li id="li53" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Not_At_All_Visit_HQs.aspx"
                                onclick="ShowProgress();">Not at all Visited HQs</a></li>

                        </ul>
                    </li>
                    <li id="ulliVisit" runat="server"><a href="#">Visit Details &raquo;</a>
                        <ul id="ululVisit" runat="server">
                            <%--  <li><a href="../../../../MIS Reports/Visit_Details_Report.aspx" onclick="ShowProgress();">
                                Listed Doctorwise</a></li>--%>
                            <li id="liMis10" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Visit_Details_Cat_Cls_Spclty_LstDr_Wise.aspx"
                                onclick="ShowProgress();">Cat/Cls/Splty/LstDr Wise</a></li>
                            <li id="liMis11" runat="server"><a href="../../../../MIS Reports/VisitDetail_Datewise.aspx"
                                onclick="ShowProgress();">Datewise</a></li>
                            <li id="liMis12" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Listeddr_View_Period.aspx"
                                onclick="ShowProgress();">Doctorwise(Periodically)</a></li>
                            <li id="liMis13" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Callfeedback_Pobwise.aspx"
                                onclick="ShowProgress();">Call Feedbackwise</a></li>
                            <li id="liMis14" runat="server"><a href="../../../../MIS Reports/Visit_Details_Fixation.aspx"
                                onclick="ShowProgress();">Fixationwise(By Visit)</a></li>
                            <li id="liMis15" runat="server"><a href="../../../../MIS Reports/Visit_Details_Basedon_ModeWise.aspx"
                                onclick="ShowProgress();">Based on Modewise</a></li>
                            <li id="liMis16" runat="server"><a href="../../../../MIS Reports/Visit_Details_At_a_Glance.aspx"
                                onclick="ShowProgress();">at a Glance</a></li>
                            <li id="lblvacant" runat="server"><a href="../../../../MIS Reports/MangerVisit_VacantMR.aspx"
                                onclick="ShowProgress();">Manager - Visit(Vacant HQ's)</a></li>
                            <li id="liMis_Chm_Ul" runat="server"><a href="../../../../MIS Reports/Visit_Details_Chmst_UnLstDr.aspx"
                                onclick="ShowProgress();">Chemist & UnListed Doctors</a></li>
                            <li id="terrDrvisit" runat="server"><a href="../../../../MIS Reports/TerrTypeWise_DrVisit.aspx"
                                onclick="ShowProgress();">Territorywise - Listed Doctor Visit</a></li>
                            <%--   <li><a href="#">Modewise</a></li>
                        <li><a href="#">Productwise</a></li>--%>
                        </ul>
                    </li>
                    <li id="ulliSales" runat="server"><a href="#">Sales Analysis &raquo;</a>
                        <ul id="ululSales" runat="server">
                            <li id="liMis17" runat="server" visible="false"><a href="../../../../MasterFiles/Reports/SecSalesReport.aspx"
                                onclick="ShowProgress();">Stock & Sales Statement</a></li>
                            <%--    <li id="li9" runat="server"><a href="../../../../MasterFiles/AnalysisReports/SecSalesReport.aspx"
                                onclick="ShowProgress();">Stock & Sales Consolidated</a></li>--%>
                            <li id="li9" runat="server"><a href="../../../../MasterFiles/SecSaleReport/SecSalesReport.aspx"
                                onclick="ShowProgress();">Stock & Sales Consolidated</a></li>
                            <%--    <li id="li5" runat="server"><a href="../../../../MasterFiles/AnalysisReports/SalesAnalysis.aspx"
                                onclick="ShowProgress();">Mode wise</a></li>--%>
                            <li id="li5" runat="server"><a href="../../../../MasterFiles/SecSaleReport/SalesAnalysis.aspx"
                                onclick="ShowProgress();">Mode wise</a></li>
                            <li id="liMis18" runat="server" visible="false"><a href="../../../../MasterFiles/Reports/Sale_Analysis.aspx"
                                onclick="ShowProgress();">Consolidated View</a></li>
                            <%--   <li id="liMis19" runat="server"><a href="../../../../MasterFiles/AnalysisReports/SecSalesReport_All_MR.aspx"
                                onclick="ShowProgress();">Excel Download</a></li>--%>
                            <li id="liMis19" runat="server"><a href="../../../../MasterFiles/SecSaleReport/SecSalesReport_All_MR.aspx"
                                onclick="ShowProgress();">Excel Download</a></li>
                        </ul>
                    </li>
                    <%--<li><a href="#">Product Exposure &raquo;</a>
                    <ul>
                        <li><a href="#">Detailed View</a></li>
                        <li><a href="#">Speciality/Category Wise</a></li>
                    </ul>
                </li>--%>
                    <li id="ulliCamp" runat="server"><a href="#">Campaign &raquo;</a>
                        <ul id="ululCamp" runat="server">
                            <li id="liMis20" runat="server"><a href="../../../../MIS Reports/ListeddrCamp_View.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <li id="liMis21" runat="server"><a href="../../../../MasterFiles/Reports/Campaign_View.aspx"
                                onclick="ShowProgress();">Status</a></li>
                            <li id="li31" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Campaign_Dump.aspx"
                                onclick="ShowProgress();">Report </a></li>
                        </ul>
                    </li>
                    <li id="Li20" runat="server"><a href="#">Core Drs &raquo;</a>
                        <ul id="ul5" runat="server">
                            <li id="li39" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Core_Drs.aspx"
                                onclick="ShowProgress();">Visit View</a></li>
                        </ul>
                    </li>
                    <li id="ulliProductEx" runat="server"><a href="#">Product Exposure &raquo;</a>
                        <ul id="ululProductEx" runat="server">
                            <li id="liMis22" runat="server"><a href="../../../../MIS Reports/Product_Exp_Detail.aspx"
                                onclick="ShowProgress();">Analysis</a></li>
                            <li id="liMis23" runat="server"><a href="../../../../MIS Reports/Product_Exp_specat.aspx"
                                onclick="ShowProgress();">Speciality/Category Wise</a></li>
                            <li id="liMis24" runat="server"><a href="../../../../MIS Reports/Territory_Format.aspx"
                                onclick="ShowProgress();">ListedDr - Productwise Visit</a></li>
                            <li id="prdunlisted" runat="server"><a href="../../../../MIS Reports/Product_Exp_Detail_Unlisted.aspx"
                                onclick="ShowProgress();">Analysis - Unlisted Doctor</a></li>
                            <li id="Li13" runat="server"><a href="../../../../MIS Reports/Product_Priority_Wise.aspx"
                                onclick="ShowProgress();">Priority Wise</a></li>
                            <%--  <li id="LiDetSt" runat="server"><a href="../../../../MIS Reports/frmProduct_Detailing_Status.aspx"
                                onclick="ShowProgress();">Detailing Status</a></li>--%>
                        </ul>
                    </li>
                    <li id="ulliSamIn" runat="server"><a href="#">Sample / Input &raquo;</a>
                        <ul id="ululSamIn" runat="server">
                            <li id="liMis25" runat="server"><a href="../../../../MIS Reports/sampleproduct_details.aspx"
                                onclick="ShowProgress();">Sample Issued - Fieldforce Wise</a></li>
                            <li id="liMis26" runat="server"><a href="../../../../MIS Reports/SampleGift_details.aspx"
                                onclick="ShowProgress();">Input Issued - Fieldforce Wise</a></li>
                            <%--  <li id="li1" runat="server"><a href="../../../../MIS Reports/SamplePrd_Rxqty.aspx"
                                onclick="ShowProgress();">Sample Rx Quantity</a></li>--%>
                            <li id="liMisSaminp" runat="server"><a href="../../../../MIS Reports/sampleInputproduct_details.aspx"
                                onclick="ShowProgress();">Sample/Input Issued - Fieldforce Wise</a></li>
                            <li id="li1" runat="server"><a href="../../../../MIS Reports/sampleproduct_details_exel.aspx"
                                onclick="ShowProgress();">Sample Issued - Excel Download</a></li>
                            <li id="li32" runat="server"><a href="../../../../MIS Reports/SampleGift_details_exel.aspx"
                                onclick="ShowProgress();">Input Issued - Excel Download</a></li>
                        </ul>
                    </li>
                    <%-- <li><a href="#">Input Details &raquo;</a>
                        <ul>
                            <li><a href="../../../../MIS Reports/SampleGift_details.aspx" onclick="ShowProgress();">
                                Fieldforce Wise</a></li>
                        </ul>
                    </li>--%>
                    <%-- <li><a href="#">ListedDr - Productwise Visit&raquo;</a>
                        <ul>
                            <li><a href="../../../../MIS Reports/Territory_Format.aspx" onclick="ShowProgress();">
                                View</a></li>
                        </ul>
                    </li>--%>
                    <li id="ulliStat" runat="server" visible="false"><a href="#">Status &raquo;</a>
                        <ul id="ululStat" runat="server">
                            <li id="liMis27" runat="server"><a href="../../../../MIS Reports/Delayed_DCR_Status.aspx"
                                onclick="ShowProgress();">Delayed</a></li>
                            <li id="limissed" runat="server"><a href="../../../../MIS Reports/Missed_DCR_Status.aspx"
                                onclick="ShowProgress();">Missed</a></li>
                            <%--    <li id="liMis28" runat="server"><a href="../../../../MIS Reports/Leave_DCR_Status.aspx"
                                onclick="ShowProgress();">Leave</a></li>--%>
                            <li id="activefield" runat="server"><a href="../../../../MIS Reports/Leave_DCR_Status_active.aspx"
                                onclick="ShowProgress();">Leave - Active Fieldforce</a></li>
                            <li id="Li10" runat="server"><a href="../../../../MIS Reports/Leave_DCR_Status_Periodically.aspx"
                                onclick="ShowProgress();">Leave - Periodically</a></li>
                            <li id="liMis68" runat="server"><a href="../../../../MIS Reports/Mail_Status.aspx"
                                onclick="ShowProgress();">Mail</a></li>
                        </ul>
                    </li>
                    <li id="ulliliMis29" runat="server"><a href="#">Exception &raquo;</a>
                        <ul id="ululliMis29" runat="server">
                            <li id="tpmr" runat="server"><a href="../../../../MIS Reports/TP_Deviation.aspx"
                                onclick="ShowProgress();">Tour Plan - Baselevel</a> </li>
                            <li id="tpmgr" runat="server"><a href="../../../../MIS Reports/TP_DeviationMGR.aspx"
                                onclick="ShowProgress();">Tour Plan - Managers</a> </li>
                            <li id="tpglance" runat="server"><a href="../../../../MIS Reports/TP_Deviation_At_Glance.aspx"
                                onclick="ShowProgress();">At a Glance</a></li>
                        </ul>
                    </li>
                    <li id="ulliOpt" runat="server"><a href="#">Options &raquo;</a>
                        <ul id="ululOpt" runat="server">
                            <li id="liMis29" runat="server"><a href="../../../../MasterFiles/Resigned_User_Status.aspx"
                                onclick="ShowProgress();">Resigned User Status </a></li>
                            <li><a href="../../../../MIS Reports/frmJoin_LeftDetails.aspx" onclick="ShowProgress();">Join/Left Details </a></li>
                        </ul>
                    </li>
                    <li id="ulliDump" runat="server"><a href="#">Dump &raquo;</a>
                        <ul id="ululDump" runat="server">
                            <li id="li45" runat="server"><a href="../../../../MasterFiles/AnalysisReports/ListeddrPeriod_ALL_Dump.aspx"
                                onclick="ShowProgress();">Visit - Drs</a></li>
                            <li id="li46" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/SS_ALL_Dump.aspx"
                                onclick="ShowProgress();">Secondary Sale</a></li>
                            <li id="lilistdr" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Listeddr_Dump.aspx"
                                onclick="ShowProgress();">Listeddr</a></li>
                            <li id="li28" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Chemists_Dump.aspx"
                                onclick="ShowProgress();">Chemist</a></li>
                            <li id="liLstStk" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Stockist_HQFF_Dump.aspx"
                                onclick="ShowProgress();">Listed Stockiest</a></li>
                        </ul>
                    </li>
                    <%--    <li id="ulliPrimary" runat="server"><a href="#">Primary &raquo;</a>
                        <ul id="ululPrimary" runat="server">
                            <li id="lip1" runat="server"><a href="../../../MasterFiles/AnalysisReports/Primary_Stockist_View.aspx"
                                onclick="ShowProgress();">Stockist View</a></li>
                            <li id="lip2" runat="server"><a href="../../../MasterFiles/AnalysisReports/Primary_Product_View.aspx"
                                onclick="ShowProgress();">Product View</a></li>
                            <li id="lip3" runat="server"><a href="../../../MasterFiles/AnalysisReports/Primary_Prod_Cum_View.aspx"
                                onclick="ShowProgress();">Uploadwise View</a></li>
                        </ul>
                    </li>--%>
                    <li id="ulliBill" runat="server"><a href="#">Primary Bill &raquo;</a>
                        <ul id="ululBil" runat="server">
                            <li id="lib1" runat="server"><a href="../../../MasterFiles/AnalysisReports/Primary_Stk_Bill_View.aspx"
                                onclick="ShowProgress();">Stockist View</a></li>
                            <li id="lib2" runat="server"><a href="../../../MasterFiles/AnalysisReports/Primary_Product_Bill_View.aspx"
                                onclick="ShowProgress();">Product View</a></li>

                        </ul>
                    </li>
                    <li id="liQuizRes" runat="server"><a href="../../../../MIS Reports/Quiz_Status.aspx" onclick="ShowProgress();">Quiz
                        Test Result</a></li>
                    <li id="liDradd_del" runat="server"><a href="../../../MasterFiles/AnalysisReports/Drs_Add_Del_at_a_glance.aspx" onclick="ShowProgress();">Drs Add/Del at a glance</a></li>
                    <li id="liactrptfpt" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/Rpt_Activity_Report.aspx"
                                onclick="ShowProgress();">MR - MGR Assessment</a></li>

                    <li id="limissedreport" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Delayed_Missed_Report.aspx"
                                onclick="ShowProgress();">Unlock Days View</a></li>
                </ul>
            </li>
            <li id="Option" runat="server"><a href="#">Options</a>
                <ul id="ulopt" runat="server">
                                        <li id="liddash" runat="server"><a href="../../../../MasterFiles/DynamicDashboard/Dashboard.aspx"
                    onclick="ShowProgress();">Dashboard    <img id="img1" alt="" src="../Images/New_Menu2.gif" /></a></li>
                    <li id="liOp1" runat="server"><a href="../../../MasterFiles/Options/ChangePassword.aspx"
                        onclick="ShowProgress();">Change Password</a></li>
                    <li id="ulliVacant" runat="server"><a href="#">Vacant MR Login &raquo;</a>
                        <ul id="ululVacant" runat="server">
                            <li id="liOp2" runat="server"><a href="../../../MasterFiles/Options/Vacant_MR_Access.aspx"
                                onclick="ShowProgress();">Access</a></li>
                            <li id="liOp3" runat="server"><a href="../../../../MasterFiles/Options/Permission_MR.aspx"
                                onclick="ShowProgress();">Permission for Managers </a></li>
                        </ul>
                    </li>

                    <li id="ulliLeaveNew" runat="server"><a href="#">Leave &raquo;</a>
                        <ul id="ululLeaveNew" runat="server">
                            <li id="leavecancel" runat="server"><a href="../../../MasterFiles/Options/Leave_Cancel.aspx"
                                onclick="ShowProgress();">Cancellation</a></li>
                            <li id="lvpost" runat="server"><a href="../../../MasterFiles/Options/Leave_AutoPost.aspx"
                                onclick="ShowProgress();">AutoPost</a></li>
                            <li id="Li34" runat="server"><a href="../../../MasterFiles/ActivityReports/Leave_PLCalculation.aspx"
                                onclick="ShowProgress();">Process</a></li>
                            <li id="liOp40" runat="server"><a href="../../../MasterFiles/MR/Leave_Status.aspx"
                                onclick="ShowProgress();">Status</a></li>
                        </ul>
                    </li>

                    <%-- <li><a href="#">Vacant MR Login - Access</a></li>--%>
                    <li id="ulliUpdate" runat="server"><a href="#">Update/Delete &raquo;</a>
                        <ul id="ululUpdate" runat="server">
                            <%--<li id="liOp4" runat="server"><a href="../../../MasterFiles/Options/TPEdit.aspx" onclick="ShowProgress();">TP
                                Edit</a></li>--%>
                            <li id="liOp5" runat="server"><a href="../../../MasterFiles/Options/TPDelete.aspx"
                                onclick="ShowProgress();">TP Delete</a></li>
                            <li id="liOp6" runat="server"><a href="../../../MasterFiles/Options/DCREdit.aspx"
                                onclick="ShowProgress();">DCR Edit</a></li>
                            <li id="liOp7" runat="server"><a href="../../../MasterFiles/Options/SecSales_Edit.aspx"
                                onclick="ShowProgress();">SS Edit</a></li>
                            <%-- <li><a href="#">DCR Delete</a></li>--%>
                            <li id="liOp8" runat="server"><a href="../../../MasterFiles/Options/MailView.aspx"
                                onclick="ShowProgress();">Mail Delete</a></li>

                            <li id="Li1app_device" runat="server"><a href="../../../MasterFiles/Options/DeviceIdDeletion.aspx"
                                onclick="ShowProgress();">Mob App - Device Id Deletion</a></li>
                        </ul>
                    </li>
                    <li id="ulliSetup" runat="server"><a href="#">Basic Setup &raquo;</a>
                        <ul id="ululSetup" runat="server">
                            <%-- <li><a href="../../../MasterFiles/AdminSetup.aspx" onclick="ShowProgress();">
                            TP/DCR</a></li>--%>
                            <li id="liOp9" runat="server"><a href="../../../../MasterFiles/Options/SetupScreen.aspx"
                                onclick="ShowProgress();">Screen Access Rights</a></li>
                            <li id="liOp10" runat="server"><a href="../../../../MasterFiles/Options/AdminSetup.aspx"
                                onclick="ShowProgress();">Base Level</a></li>
                            <li id="liOp11" runat="server"><a href="../../../../MasterFiles/Options/AdminSetupMGR.aspx"
                                onclick="ShowProgress();">Managers</a></li>
                            <li id="liOp12" runat="server"><a href="../../../../MasterFiles/Options/HomePageRest.aspx"
                                onclick="ShowProgress();">Approval Mandatory</a></li>
                            <li id="liOp13" runat="server"><a href="../../../../MasterFiles/Options/Mgrwise_Core_Doc_Map.aspx"
                                onclick="ShowProgress();">Managerwise Core Doctor Map</a></li>
                            <li id="liOp14" runat="server"><a href="../../../../MasterFiles/Options/Screenwise_Lock.aspx"
                                onclick="ShowProgress();">Screenwise Access</a></li>
                            <li id="liOp15" runat="server"><a href="../../../../MasterFiles/Mail_Folder_Creation.aspx"
                                onclick="ShowProgress();">Mail Folder Creation</a></li>
                            <li id="liOther" runat="server"><a href="../../../../MasterFiles/Options/Other_Setup.aspx"
                                onclick="ShowProgress();">Other Setup</a></li>
                            <li id="liHmPgDDisplay" runat="server"><a href="../../../../MasterFiles/Options/Homepage_Dashboard_Display.aspx"
                                onclick="ShowProgress();">Homepage Dashboard Display</a></li>
                            <li id="li7" runat="server"><a href="../../../../MasterFiles/Options/Leave_Setup.aspx"
                                onclick="ShowProgress();">Leave Setup </a></li>
                            <li id="li41" runat="server"><a href="../../../../MasterFiles/Options/OptionsNewEx.aspx"
                                onclick="ShowProgress();">Existing/New Dr Addition</a></li>
                            <li id="lidelock" runat="server"><a href="../../../../MasterFiles/Options/Device_Lock.aspx"
                                onclick="ShowProgress();">Device Lock</a></li>
                        </ul>
                    </li>
                    <li id="ulliAppSet" runat="server"><a href="#">App Setup &raquo;</a>
                        <ul id="ululAppSet" runat="server">
                            <li id="liOp16" runat="server"><a href="../../../../MasterFiles/App_CallFeedback.aspx"
                                onclick="ShowProgress();">Call Feedback</a></li>
                            <li id="liOp17" runat="server"><a href="../../../../MasterFiles/App_CallRemarks.aspx"
                                onclick="ShowProgress();">Call Remarks Templates</a></li>
                            <li id="liOp18" runat="server"><a href="../../../../MasterFiles/Notfication_Msg.aspx"
                                onclick="ShowProgress();">Notification Message</a></li>
                            <li id="linoteaccess" runat="server"><a href="../../../../MasterFiles/Options/Notification_access.aspx"
                                onclick="ShowProgress();">Notification Access</a></li>
                             <li id="liMblLink" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Menu_Creation.aspx"
                                                        onclick="ShowProgress();">Dynamic App Link</a></li>
                            <%-- <li><a href="../../../../MasterFiles/Options/Mob_App_Setting.aspx" onclick="ShowProgress();">
                                Mobile Apps Setting</a></li>--%>
                        </ul>
                    </li>
                    <li id="ulliSecSet" runat="server"><a href="#">Seconday Sale Setup &raquo;</a>
                        <ul id="ululSecSet" runat="server">
                            <li id="liOp19" runat="server"><a href="../../../../SecondarySales/SetUp.aspx" onclick="ShowProgress();">SS Entry - Setup 1</a></li>
                            <li id="liOp20" runat="server"><a href="../../../../SecondarySales/SecSalesSetUp.aspx"
                                onclick="ShowProgress();">SS Entry - Setup 2</a></li>
                            <li id="liOp21" runat="server"><a href="../../../../SecondarySales/CustomizedColumn.aspx"
                                onclick="ShowProgress();">SS Entry - Setup 3</a></li>
                        </ul>
                    </li>
                    <li id="liOp22" runat="server"><a href="../../../../MasterFiles/Mails/Mail_Head.aspx"
                        onclick="ShowProgress();">Mail Box</a></li>
                    
                    <li id="ulliInUp" runat="server"><a href="#">Information Upload &raquo;</a>
                        <ul id="ululInUp" runat="server">
                            <li id="liOp23" runat="server"><a href="../../../../MasterFiles/Options/FlashNews.aspx"
                                onclick="ShowProgress();">Flash News</a></li>
                            <li id="liOp24" runat="server"><a href="../../../../MasterFiles/Options/NoticeBoard.aspx"
                                onclick="ShowProgress();">Notice Board</a></li>
                            <li id="liOp25" runat="server"><a href="../../../../MasterFiles/Options/Quote.aspx"
                                onclick="ShowProgress();">Quote for the Week</a></li>
                            <li id="liOp26" runat="server"><a href="../../../../MasterFiles/Options/TalktoUs.aspx"
                                onclick="ShowProgress();">Talk to Us</a></li>
                            <li id="liOp27" runat="server"><a href="../../../../MasterFiles/Options/FileUpload.aspx"
                                onclick="ShowProgress();">File/Circular (Desig.Wise)</a></li>
                            <li id="liOp28" runat="server"><a href="../../../../MasterFiles/Options/Usermanual_Upload.aspx"
                                onclick="ShowProgress();">User Manual Upload</a></li>
                        </ul>
                    </li>
                    <li id="ulliUpld" runat="server"><a href="#">Upload &raquo;</a>
                        <ul id="ululUpld" runat="server">
                            <li id="liOp29" runat="server"><a href="../../../../MasterFiles/Options/ListedDr_Upload.aspx"
                                onclick="ShowProgress();">Listed Doctor</a></li>
                            <li id="liOp30" runat="server"><a href="../../../../MasterFiles/Options/Listeddr_BulkUpload.aspx"
                                onclick="ShowProgress();">Listed Doctor - Bulk</a></li>
                            <li id="liOp31" runat="server"><a href="../../../../MasterFiles/Options/Chemists_Upload.aspx"
                                onclick="ShowProgress();">Chemist</a></li>
                            <li id="liOp32" runat="server"><a href="../../../../MasterFiles/Options/Chemists_BulkUpload.aspx"
                                onclick="ShowProgress();">Chemist - Bulk</a></li>
                            <li id="licdr" runat="server" visible="false"><a href="../../../../MasterFiles/Options/CommonDr_Upload.aspx"
                                onclick="ShowProgress();">Common Doctor</a></li>
                            <li id="lihsptl" runat="server" visible="false"><a href="../../../../MasterFiles/Options/CommonHospital_Upload.aspx"
                                onclick="ShowProgress();">Common Hospital</a></li>
                            <li id="liOp33" runat="server"><a href="../../../../MasterFiles/Options/Salesforce_Upload.aspx"
                                onclick="ShowProgress();">Field Force</a></li>
                            <li id="liOp34" runat="server"><a href="../../../../MasterFiles/Options/Stockiest_Upload.aspx"
                                onclick="ShowProgress();">Stockist</a></li>
                            <li id="liOp35" runat="server"><a href="../../../../MasterFiles/Options/Product_Upload.aspx"
                                onclick="ShowProgress();">Product</a></li>
                            <%--    <li id="liOp36" runat="server"><a href="../../../../MasterFiles/Options/Primary_Upload_Screen.aspx"
                                onclick="ShowProgress();">
                                <asp:Label ID="lblp_upl" runat="server" Text="Primary Upload"></asp:Label></a></li>--%>
                            <li id="liOp37" runat="server"><a href="../../../../MasterFiles/Options/PaySlip_Upload.aspx"
                                onclick="ShowProgress();">
                                <asp:Label ID="lblChange" runat="server" Text="Payslip"></asp:Label></a></li>
                            <li id="li33" runat="server"><a href="../../../../MasterFiles/Options/Payslip_Files_Upload.aspx"
                                onclick="ShowProgress();">Payslip Files Upload</a></li>
                            <li id="li25" runat="server"><a href="../../../../MasterFiles/Options/Product_Rate_Upload.aspx"
                                onclick="ShowProgress();">Product Rate</a></li>
                            <li id="liTerrSFC" visible="false" runat="server"><a href="../../../../MasterFiles/Territory_SFC_Upload.aspx"
                                onclick="ShowProgress();">SFC upload</a></li>
                            <li id="li33Holoday" runat="server"><a href="../../../../MasterFiles/Options/Holiday_Upload.aspx"
                                onclick="ShowProgress();">
                                <asp:Label ID="lblHolidayU" runat="server" Text="Holiday Fixation"></asp:Label></a></li>
                            <li id="li35" runat="server"><a href="../../../../MasterFiles/Options/DD_Slide_Upload.aspx"
                                onclick="ShowProgress();">Slide upload</a></li>
                            <%--   <li><a href="#">Unlisted Doctor</a></li>--%>
                        </ul>
                    </li>
                    <li id="ullicus" runat="server"><a href="#">Customer Upload &raquo;</a>
                        <ul id="ululcus" runat="server">

                           <%-- <li id="lisamupld" runat="server"><a href="../../../../MasterFiles/MR/Sample_Despatch_Upload.aspx"
                                onclick="ShowProgress();">Sample</a></li>
                            <li id="liInupld" runat="server"><a href="../../../../MasterFiles/MR/Input_Despatch_Upload.aspx"
                                onclick="ShowProgress();">Input</a></li>--%>

                              <li id="lisamupld" runat="server"><a href="../../../../MasterFiles/MR/Sample_Despatch_Upload_Acknowledge.aspx"
                                onclick="ShowProgress();">Sample</a></li>
                             <li id="liInupld" runat="server"><a href="../../../../MasterFiles/MR/Input_Despatch_Upload_Acknowledge.aspx"
                                onclick="ShowProgress();">Input</a></li>

                        </ul>
                    </li>
                    <li id="ulliTran" runat="server"><a href="#">Transaction Upload &raquo;</a>
                        <ul id="ululTran" runat="server">
                            <li id="liTr1" runat="server"><a href="../../../../MasterFiles/Options/Primary_Upload_Screen.aspx"
                                onclick="ShowProgress();">Primary</a></li>
                            <li id="libill" runat="server"><a href="../../../../MasterFiles/Options/Primary_Upload_Bill.aspx"
                                onclick="ShowProgress();">Primary Bill</a></li>
                            <li id="liTr2" runat="server" visible="false"><a href="../../../../MasterFiles/Options/Sample_Despatch_Upload.aspx"
                                onclick="ShowProgress();">Sample</a></li>
                            <li id="liTr3" runat="server" visible="false"><a href="../../../../MasterFiles/Options/Input_Upload.aspx"
                                onclick="ShowProgress();">Input</a></li>
                            <li id="liTr4" runat="server"><a href="../../../../MasterFiles/Options/Target_Upload.aspx"
                                onclick="ShowProgress();">Target</a></li>
                        </ul>
                    </li>
                    <li id="ulliImgUpld" runat="server"><a href="#">Image Upload &raquo;</a>
                        <ul id="ululImgUpld" runat="server">
                            <%--     <li><a href="../../../../MasterFiles/Options/Loginpage_ImgUpload.aspx"
                            onclick="ShowProgress();">Login Page</a></li> --%>
                            <li id="liOp38" runat="server"><a href="../../../../MasterFiles/Options/Homepage_ImgUpload.aspx"
                                onclick="ShowProgress();">Home Page(Common For All)</a></li>
                            <li id="liOp39" runat="server"><a href="../../../../MasterFiles/Options/HomePage_FieldForcewise.aspx">Home Page(FieldForcewise)</a></li>
                        </ul>
                    </li>
                    <%--  <li id="li20" runat="server"><a href="../../../../MasterFiles/Leave_Form_Admin_Entry.aspx"
                        onclick="ShowProgress();">Leave Entry</a></li>--%>
                    <%-- <li id="liOp40" runat="server"><a href="../../../../MasterFiles/MR/Leave_Status.aspx"
                        onclick="ShowProgress();">Leave Status</a></li>--%>
                    <%--   <li><a href="../MasterFiles/Quote_Design.aspx">Design</a></li>--%>
                    <li id="ulliTrans" runat="server"><a href="#">Transfers &raquo;</a>
                        <ul id="ululTrans" runat="server">
                            <li id="liOp41" runat="server"><a href="../../../../MasterFiles/Options/MR_MR_Transfer.aspx"
                                onclick="ShowProgress();">Transfer - Master Details</a></li>
                            <%-- <li><a href="../../../MasterFiles/Options/testing.aspx"
                            onclick="ShowProgrss();">Transfer - Master Details</a></li>--%>
                            <%-- <li><a href="#">Stockist With Sale</a></li>--%>
                            <li id="liOp42" runat="server"><a href="../../../../MasterFiles/MGR/Convert_Unlistto_Listeddr.aspx"
                                onclick="ShowProgress();">Convert Unlisted Drs - Listed Drs</a></li>
                            <li id="li1Hq_transfer" runat="server"><a href="../../../../MasterFiles/Options/HQ_Tranfer.aspx"
                                onclick="ShowProgress();">Transfer - HQ( MGR )</a></li>
                        </ul>
                    </li>
                    <li id="liOp43" runat="server"><a href="../../../../MasterFiles/Options/Delayed_Release.aspx"
                        onclick="ShowProgress();">Release - Missing Dates / Delay </a></li>
                    <li id="liOp44" runat="server"><a href="../../../../MasterFiles/Options/Payslip.aspx"
                        onclick="ShowProgress();">
                        <asp:Label ID="lblpay" runat="server" Text="PaySlip View"></asp:Label>
                    </a></li>
                    <li id="liOp45" runat="server"><a href="../../../../MasterFiles/Options/Primary_View.aspx"
                        onclick="ShowProgress();">
                        <asp:Label ID="lblprim" runat="server" Text="Primary View"></asp:Label></a></li>

                    <li id="LocFin" runat="server"><a href="../../../../Location_Finder.aspx" onclick="ShowProgress();">Location Finder</a></li>
                    <li id="liQuiz" runat="server"><a href="../../../../MasterFiles/Options/Quiz_List.aspx" onclick="ShowProgress();">Quiz</a></li>
                    <li id="liQuizCat" runat="server"><a href="../../../../MasterFiles/Options/Quiz_Category_List.aspx" onclick="ShowProgress();">Quiz Category </a></li>
                    <%-- <li><a href="#">Release &raquo;</a>
                    <ul>
                        <li><a href="#">DCR Lock</a></li>
                        <li><a href="#">TP Lock</a></li>
                        <li><a href="#">Std.Daywise Lock</a></li>
                    </ul>
                </li>--%>
                    <%--  <li><a href="#">Setup</a></li>--%>
                </ul>
            </li>
            <li><a href="../../../../Index.aspx" class="first" onclick="ShowProgress();">Logout</a>
            </li>
        </ul>
        <br />
        <asp:Panel ID="pnlHeader" runat="server" Width="100%" align="center">
            <table width="95%" cellpadding="0" cellspacing="0" align="center">
                <tr>
                    <td>
                        <table id="Table1" runat="server" width="100%">
                            <tr>
                                <td style="width: 35%">
                                    <asp:Label ID="lblStatus" runat="server" CssClass="Statuslbl" ForeColor="Black" Style="font-size: 13px; text-align: center;"
                                        Font-Bold="True" Font-Names="Times New Roman"></asp:Label>
                                </td>
                                <td align="center" style="width: 30%">
                                    <asp:Label ID="lblHeading" runat="server" Style="text-transform: capitalize; font-size: 14px; text-align: center;"
                                        ForeColor="#8A2EE6" Font-Bold="True" Font-Names="Verdana"
                                        CssClass="under">
                                    </asp:Label>
                                </td>
                                <td align="right" class="style3" style="width: 35%">
                                    <asp:Button ID="btnBack" runat="server" CssClass="BUTTON" Height="25px" Width="70px"
                                        Text="Back" OnClick="btnBack_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%--<asp:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" BorderColor="DarkSlateGray"
        Color="DarkSlateGray" Radius="2" TargetControlID="pnlHeader">
    </asp:RoundedCornersExtender>--%>
    </div>
    <div class="loading" align="center">
        Loading. Please wait.<br />
        <br />
        <img src="../Images/loader.gif" runat="server" alt="" />
    </div>
</div>
