<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MGR_Menu.ascx.cs" Inherits="UserControl_MGR_Menu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<link href='<%=ResolveClientUrl("../css/MGR.css")%>' rel="stylesheet" type="text/css" />
<!-- IE6-8 support of HTML5 elements -->
<!--[if lt IE 9]>
	<script src="//html5shim.googlecode.com/svn/trunk/html5.js"></script>
	<![endif]-->
<style type="text/css">
    .style1 {
        width: 46%;
    }

    .menu {
        margin-top: 0px;
    }

    .BUTTON {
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

    .spc {
        padding-top: 5px;
        padding-bottom: 5px;
        padding-left: 5px;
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

    .mar_right {
        margin-right: 10px;
    }

    .modalBackgroundNew {
        background-color: Black;
        filter: alpha(opacity=60);
        opacity: 0.6;
    }

    .modalPopupNew {
        background-color: #FFFFFF;
        width: 350px;
        border: 3px solid #0DA9D0;
        padding: 0;
    }

        .modalPopupNew .header {
            background-color: #2FBDF1;
            height: 20px;
            color: White;
            line-height: 20px;
            text-align: center;
            font-weight: bold;
            font-size: 14px;
            font-family: Verdana;
        }

        .modalPopupNew .body {
            min-height: 120px;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            padding: 5px;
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
</style>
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
            window.location.replace("https://sansfe.in/");
        }, timeout);
    };
    function ResetSession() {
        //Redirect to refresh Session.
        window.location = window.location.href;
    }
    function ExSession() {
        window.location.replace("https://sansfe.in/");
    }
</script>--%>
<div id="wrapper">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    <asp:Panel ID="pnldiv" runat="server" CssClass="spc">
        <table width="100%" border="0">
            <tr>
                <td class="style1">
                    <asp:Label ID="LblUser" runat="server" Text="User" Style="text-transform: capitalize; font-size: 14px; text-align: left;"
                        ForeColor="DarkGreen" Font-Bold="True" Font-Names="Verdana">
                    </asp:Label>
                </td>
                <td style="margin-left: 20%">
                    <asp:Label ID="LblDiv" runat="server" Style="text-transform: capitalize; font-size: 14px; text-align: left; margin-top: 0px"
                        ForeColor="BlueViolet" Font-Bold="True" Font-Names="Verdana"></asp:Label>
                </td>
                <td align="right" style="vertical-align: top">
                    <asp:Label ID="lbllogo" runat="server" Visible="false">
                        <img id="img" runat="server" alt="" /></asp:Label>
                </td>
                <td>
                    <asp:Panel ID="pnlQueries" runat="server" HorizontalAlign="Right" CssClass="mar_right">
                        <asp:LinkButton ID="lnkQueries" runat="server" Text="Queries" ForeColor="Red" Font-Size="Medium"
                            Font-Bold="true"></asp:LinkButton>
                        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel"
                            PopupControlID="Panel2" TargetControlID="lnkQueries" BackgroundCssClass="modalBackgroundNew">
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="Panel2" runat="server" CssClass="modalPopupNew" Style="display: none">
                            <div class="header">
                                Queries
                                <asp:ImageButton ID="imgbtnclosegift" runat="server" ImageUrl="~/Images/Close.gif"
                                    ImageAlign="Right" />
                            </div>
                            <div class="body">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblprob" runat="server" SkinID="lblMand" Text="Queries File"></asp:Label>
                                            <asp:DropDownList ID="ddlProb" runat="server" SkinID="ddlRequired">
                                                <asp:ListItem Text="--Select the Problem--" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="DCR" Value="0">
                                                </asp:ListItem>
                                                <asp:ListItem Text="TP" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Others" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtQuery" runat="server" Width="330px" TextMode="MultiLine"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:Button ID="btnSend" runat="server" BackColor="LightBlue" Text="Send" OnClick="btnSend_Click" />&nbsp;&nbsp;
                                            <asp:Button ID="btnCancel" runat="server" BackColor="LightBlue" Text="Cancel" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <nav id="nav">
        <ul id="menu">
            <li><a href="../../../../MGR_Home.aspx" class="first" onclick="ShowProgress();">Home</a></li>
            <li><a href="#">Information &raquo;</a>
                <ul runat="server" id="ul_MGRInf">
                    <li id="liIn1" runat="server"><a href="../../../../MasterFiles/MR/ProductRate.aspx" onclick="ShowProgress();">Product Information</a></li>
                    <%--                <li><a href="../../../../MasterFiles/MGR/Territory/Territory.aspx">Territory</a></li>
                <li><a href="../../../../MasterFiles/MGR/ListedDoctor/LstDoctorList.aspx">Listed Doctor Details</a></li>
                <li><a href="../../../../MasterFiles/MGR/Chemist/ChemistList.aspx">Chemist Details</a></li>
                <li><a href="../../../../MasterFiles/MGR/Hospital/HospitalList.aspx">Hospital Details</a></li>
                <li><a href="../../../../MasterFiles/MGR/UnListedDoctor/UnLstDoctorList.aspx">Unlisted Doctor</a></li>--%>
                    <li id="liIn2" runat="server"><a href="../../../../MasterFiles/User_List.aspx" onclick="ShowProgress();">Subordinate Detail</a></li>
                    <li id="ulliMas" runat="server"><a href="#">Master View &raquo;</a>
                        <ul id="ululMas" runat="server">
                            <li id="liIn3" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/LstDoctorView.aspx" onclick="ShowProgress();">Listed Doctor</a></li>

                            <li id="li21" runat="server"><a href="../../../../MasterFiles/CommDr_Pend_Mrwise.aspx"
                                onclick="ShowProgress();">Dr Approval - Pending Count</a></li>

                            <li id="liIn4" runat="server"><a href="../../../../MasterFiles/MR/Chemist/Chemist_Terr_View.aspx" onclick="ShowProgress();">Chemist</a></li>
                            <li id="liIn5" runat="server"><a href="../../../../MasterFiles/MR/Hospital/Hospital_Terr_View.aspx" onclick="ShowProgress();">Hospital</a></li>
                            <li id="liIn6" runat="server"><a href="../../../../MasterFiles/MR/UnListedDoctor/Unlisteddr_Terr_View.aspx" onclick="ShowProgress();">Unlisted Doctor</a></li>


                        </ul>
                    </li>
                    <li id="ulliApp" runat="server"><a href="#">Approvals &raquo;</a>
                        <ul id="ululApp" runat="server">
                            <li id="liIn7" runat="server"><a href="../../../../MasterFiles/MGR/ListedDR_Add_Approve.aspx" onclick="ShowProgress();">Listed Dr Addition</a></li>
                            <li id="liIn8" runat="server"><a href="../../../../MasterFiles/MGR/ListedDR_DeActivate_Approve.aspx" onclick="ShowProgress();">Listed Dr DeActivation</a></li>
                            <li id="liIn9" runat="server"><a href="../../../../MasterFiles/MGR/TP_Approve.aspx" onclick="ShowProgress();">TP Approval</a></li>
                            <%--<li id="liIn10" runat="server"><a href="../../../../MasterFiles/MGR/DCR_Approval.aspx" onclick="ShowProgress();">DCR Approval</a></li>--%>
                            <%--<li id="liIn11" runat="server"><a href="../../../../MasterFiles/MGR/Leave_Approval.aspx" onclick="ShowProgress();">Leave Approval</a></li>--%>
                            <li id="liIn12" runat="server"><a href="../../../../MasterFiles/MGR/SecSale_Approval.aspx" onclick="ShowProgress();">Secondary Sales Approval</a></li>
                            <li id="liIn101" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Approve_MGR.aspx" onclick="ShowProgress();">Doctor Service CRM Approval</a></li>
                            <li id="liIn102" runat="server"><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Status.aspx" onclick="ShowProgress();">Doctor Service CRM Status</a></li>


                        </ul>
                    </li>
                    <li id="liIn13" runat="server"><a href="../../../../MasterFiles/MR/Doctor_Spec_List.aspx" onclick="ShowProgress();">Doctor - Speciality List</a></li>
                    <li id="liIn14" runat="server"><a href="../../../../MasterFiles/MGR/HolidayList_MGR.aspx" onclick="ShowProgress();">Holiday List</a></li>
                    <li id="liIn15" runat="server"><a href="../../../../MasterFiles/MGR/Listeddr_App_Status.aspx" onclick="ShowProgress();">Listed Doctor Approval Status</a></li>
                    <li id="liIn16" runat="server"><a href="../../../../MasterFiles/MGR/Convert_Unlistto_Listeddr.aspx" onclick="ShowProgress();">Unlisted Dr Convert to Listed Dr</a></li>
                    <li id="liSFCVw1" runat="server"><a href="../../../../MasterFiles/Reports/Distance_fixation_view.aspx" onclick="ShowProgress();">SFC View</a></li>
                </ul>
            </li>
            <li><a href="#">Activities &raquo;</a>
                <ul runat="server" id="ul_Act">
                    <li id="ulliRo" runat="server"><a href="#">
                        <asp:Label ID="lblRoute" Text="Route Plan" runat="server"></asp:Label>
                        &raquo;</a>
                        <ul id="ululRo" runat="server">

                            <li id="liMgrAct1" runat="server"><a href="../../../../MasterFiles/Reports/rptRoutePlan.aspx" onclick="ShowProgress();">View</a></li>
                            <li id="liMgrAct2" runat="server"><a href="../../../../MasterFiles/Reports/RoutePlan_Status.aspx" onclick="ShowProgress();">Status</a></li>

                        </ul>
                    </li>
                    <li id="ulliTP" runat="server"><a href="#">Tour Plan &raquo;</a>
                        <ul id="ululTP" runat="server">
                            <li id="liMgrAct3" runat="server"><a href="../../../../MasterFiles/Report/TP_Consolidated_View.aspx" onclick="ShowProgress();">Consolidated View</a></li>
                            <li id="liMgrAct4" runat="server"><a href="../../../../MasterFiles/MGR/TourPlan_Calen.aspx" onclick="ShowProgress();">Entry</a></li>
                            <li id="li1" runat="server"><a href="../../../../MasterFiles/MGR/MGR_TP_Entry.aspx" onclick="ShowProgress();">Entry - New</a></li>
                            <%--<li id="liMgrAct5" runat="server"><a href="../../../../MasterFiles/MGR/TP_Calendar_Edit.aspx" onclick="ShowProgress();">Edit</a></li>--%>
                            <li id="liMgrAct6" runat="server"><a href="../../../../MasterFiles/Report/TP_View_Report.aspx" onclick="ShowProgress();">View</a></li>
                            <li id="liMgrAct7" runat="server"><a href="../../../../MasterFiles/Report/TP_Status_Report.aspx" onclick="ShowProgress();">Status</a></li>
                            <li id="liccp" runat="server"><a href="../../../../MIS Reports/TPCCP_View.aspx"
                                onclick="ShowProgress();">CCP View</a></li>
                            <li id="liccpday" runat="server"><a href="../../../../MIS Reports/TPCCP_Daywise.aspx"
                                onclick="ShowProgress();">CCP Daywise</a></li>


                            <%-- <li><a href="../../../../MasterFiles/MGR/TP_Approval.aspx">Calendar View - Approval</a></li>--%>
                        </ul>
                    </li>
                    <li id="ulliDCR" runat="server"><a href="#">DCR &raquo;</a>
                        <ul id="ululDCR" runat="server">
                            <li id="liMgrAct8" runat="server"><a href="../../../../DCR/DCR_Entry.aspx" onclick="ShowProgress();">Entry</a></li>
                            <li id="liMgrAct9" runat="server"><a href="../../../../MasterFiles/Reports/DCR_View.aspx" onclick="ShowProgress();">View</a></li>
                            <li id="liMgrAct10" runat="server"><a href="../../../../MasterFiles/Reports/DCR_Status.aspx" onclick="ShowProgress();">Status</a></li>
                            <li id="li4" runat="server"><a href="../../../../MasterFiles/Reports/DCRCount/frmDcrCount.aspx" onclick="ShowProgress();">Approval Status</a></li>
                        </ul>
                    </li>
                   <%-- <li id="ulliDocBus" runat="server"><a href="#">Doctor Business &raquo;</a>
                        <ul id="ululDocBus" runat="server">--%>
                            <%--  <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessEntry.aspx" onclick="ShowProgress();">
                                Entry</a></li>--%>
                            <%--  <li id="liA7" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessEntry.aspx"
                                onclick="ShowProgress();">Entry</a></li>--%>
                            <%--   <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessView.aspx" onclick="ShowProgress();">
                                View</a></li>--%>
                           <%-- <li id="liA8" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessView.aspx"
                                onclick="ShowProgress();">View</a></li>--%>
                            <%-- <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessStatus.aspx"
                                onclick="ShowProgress();">Status</a></li>--%>
                        <%--</ul>
                    </li>--%>
                    <li id="ulliSamDes" runat="server"><a href="#">Sample Despatch &raquo;</a>
                        <ul id="ululSamDes" runat="server">
                            <li id="liA12" runat="server"><a href="../../../../MIS Reports/sampleproduct.aspx"
                                onclick="ShowProgress();">View</a> </li>
                           <%--  <li id="liA13" runat="server"><a href="../../../../MIS Reports/samplestatus_New.aspx"
                                onclick="ShowProgress();">Status</a> </li>--%>
                        </ul>
                    </li>
                    <li id="ulliInDes" runat="server"><a href="#">Input Despatch &raquo;</a>
                        <ul id="ululInDes" runat="server">
                            <li id="liA17" runat="server"><a href="../../../../MIS Reports/inputproduct.aspx"
                                onclick="ShowProgress();">View</a> </li>
                           <%-- <li id="liA18" runat="server"><a href="../../../../MIS Reports/Inputstatus_New.aspx"
                                onclick="ShowProgress();">Status</a> </li>--%>
                        </ul>
                    </li>
                    <li id="ulliExpMgr" runat="server"><a href="#">Expense &raquo;</a>
                        <ul id="ululExpMgr" runat="server">
                            <li id="liaimil123" runat="server" visible="false"><a href="../../../../MasterFiles/MGR/RptAutoExpense_MGR.aspx" onclick="ShowProgress();">Entry</a></li>
                            <li id="liSemiAuto" runat="server" visible="false"><a href="../../../../MasterFiles/MGR/RptAutoExpense_MGR_RM_Script.aspx" onclick="ShowProgress();">Entry</a></li>
                            <li id="lioths" runat="server" visible="false"><a href="../../../../MasterFiles/MGR/RptAutoExpense_MGR_old.aspx" onclick="ShowProgress();">Entry</a></li>
                            <li id="li2" runat="server"><a href="../../../../MasterFiles/Reports/RptAutoExpense_Approve_View.aspx" onclick="ShowProgress();">Actual Expense View</a></li>
                            <%-- <li id="li3" runat="server"><a href="../../../../MasterFiles/Reports/RptAutoExpense_Approve_Mgr.aspx" onclick="ShowProgress();">
                           Approval</a></li>--%>
                            <%-- <li id="li3" runat="server"><a href="../../../../MasterFiles/Reports/rptAutoexpense_Approve.aspx" onclick="ShowProgress();">
                           Approval</a></li>--%>
                        </ul>
                    </li>
					<li id="li36" runat="server"><a href="../../../../MasterFiles/activityReports/Audit_View.aspx"
                        onclick="ShowProgress();">Audit Report</a></li>
                    <li id="liDrCRMMgr" runat="server" >
                        <a href="#">Doctor Service CRM&raquo;</a>
                        <ul>
                            <li><a href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_New.aspx" onclick="ShowProgress();">Entry</a></li>
                        </ul>
                    </li>
                </ul>
            </li>

            <%-- PS Starts on 08/08/2019 at 1.37 p.m --%>

            <li><a href="#">Field Work &raquo;</a>
                <ul runat="server" id="ul_Mis">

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

                    <li id="DCS" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Doctor_Cov_Summary.aspx"
                        onclick="ShowProgress();">Doctor Coverage Summary </a></li>
                    <li id="lips1" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Doctor_Vst_Pattern.aspx"
                        onclick="ShowProgress();">Doctor Visit Pattern </a></li>
                    <li id="lips2" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Missed_DR_Calls.aspx"
                        onclick="ShowProgress();">Missed Dr Calls</a></li>
                    <li id="lips3" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Manager_DVP.aspx"
                        onclick="ShowProgress();">Manager DVP</a></li>
                    <li id="lips4" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mgr_Mnthly.aspx"
                        onclick="ShowProgress();">Manager MAS</a></li>
                  <%--  <li id="lips5" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mnthly_MR.aspx"
                        onclick="ShowProgress();">Rep Monthly Activity Summary </a></li>--%>
                  <%--  <li id="lips6" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Manager_Activity.aspx"
                        onclick="ShowProgress();">Activity Report(MGR) </a></li>--%>
                    <li id="lips7" runat="server"><a href="../../../../MIS Reports/Leave_taken_Report.aspx"
                        onclick="ShowProgress();">Leave Taken Report</a></li>
                    <li id="lips8" runat="server"><a href="../../../../MIS Reports/CCPView_Report.aspx"
                        onclick="ShowProgress();">CCP Report</a></li>
                   <%-- <li id="lips9" runat="server"><a href="../../../../MIS Reports/Daily_activity_summ.aspx"
                        onclick="ShowProgress();">Daily Activity Summary</a></li>--%>
                    <%-- <li id="lips10" runat="server"><a href="../../../../MIS Reports/Daily_activity_summ_vacant.aspx"
                                onclick="ShowProgress();">Deleted DAS</a></li>--%>
                    <li id="lips11" runat="server"><a href="../../../../MIS Reports/Joint_Work_Desg.aspx"
                        onclick="ShowProgress();">Joint Work</a></li>

                    <li id="lisgpibal" runat="server"><a href="../../../../MIS Reports/SGPI_Bal_Report.aspx"
                        onclick="ShowProgress();">SGPI Balance Report</a></li>

                    <li id="liSGPIDist" runat="server"><a href="../../../../MIS Reports/SGPI_Distribution_Summ.aspx"
                        onclick="ShowProgress();">SGPI Distribution Summary</a></li>

                    <li id="liSGPDSumm" runat="server"><a href="../../../../MIS Reports/SGPI_Utiliz_Summ.aspx"
                        onclick="ShowProgress();">SGPI Utilization Report</a></li>
                    <li id="liNCA" runat="server"><a href="../../../../MIS Reports/NCA_Report.aspx"
                        onclick="ShowProgress();">NCA Report</a></li>
                     <li id="liDARSUM" runat="server"><a href="../../../../MIS Reports/DAR_Submission_Report.aspx"
                        onclick="ShowProgress();">DAR Submission Report</a></li>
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
                    <%--<li id="ulliCa" runat="server"><a href="#">Campaign &raquo;</a>
                        <ul id="ululCa" runat="server">

                            <li id="li31" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Campaign_Dump.aspx"
                                onclick="ShowProgress();">Report </a></li>
                        </ul>
                    </li>--%>
                   <%-- <li id="ulliSamIn" runat="server"><a href="#">Sample / Input &raquo;</a>
                        <ul id="ululSamIn" runat="server">
                            <li id="liMis25" runat="server"><a href="../../../../MIS Reports/sampleproduct_details.aspx"
                                onclick="ShowProgress();">Sample Issued - Fieldforce Wise</a></li>
                            <li id="liMis26" runat="server"><a href="../../../../MIS Reports/SampleGift_details.aspx"
                                onclick="ShowProgress();">Input Issued - Fieldforce Wise</a></li>
                            <li id="li3" runat="server"><a href="../../../../MIS Reports/SamplePrd_Rxqty.aspx"
                                onclick="ShowProgress();">Sample Rx Quantity</a></li>
                        </ul>
                    </li>--%>
                    <li id="ulliDump" runat="server"><a href="#">Dump &raquo;</a>
                        <ul id="ululDump" runat="server">
                            <li id="li45" runat="server"><a href="../../../../MasterFiles/AnalysisReports/ListeddrPeriod_ALL_Dump.aspx"
                                onclick="ShowProgress();">Visit - Drs</a></li>
                            <li id="li46" runat="server"><a href="../../../../MasterFiles/AnalysisReports/SS_ALL_Dump.aspx"
                                onclick="ShowProgress();">Secondary Sale</a></li>
                            <li id="lilistdr" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Listeddr_Dump.aspx"
                                onclick="ShowProgress();">Listeddr</a></li>
                            <li id="li28" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Chemists_Dump.aspx"
                                onclick="ShowProgress();">Chemist</a></li>

                        </ul>
                    </li>
                    <li id="liQuizRes" runat="server"><a href="../../../../MIS Reports/Quiz_Status.aspx" onclick="ShowProgress();">Quiz
                        Test Result</a></li>
                    <li id="Li6" runat="server"><a href="#">Single Analysis &raquo;</a>
                        <ul id="ul1" runat="server">
                            <li id="li7" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Single_Dr_Analysis.aspx"
                                onclick="ShowProgress();">Doctor - Analysis</a></li>
                        </ul>
                    </li>
                   <%-- <li id="ulliVisit" runat="server"><a href="#">Visit Details &raquo;</a>
                        <ul id="ululVisit" runat="server">

                            <li id="liMis12" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Listeddr_View_Period.aspx"
                                onclick="ShowProgress();">Doctorwise(Periodically)</a></li>
                        </ul>
                    </li>--%>
                    <li id="li8" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Missed_Call.aspx" onclick="ShowProgress();">Missed call Report</a></li>
                     
                          
                    
                </ul>
            </li>

              <li id="Rep" runat="server"><a href="#">Reports &raquo;</a>
                <ul id="ulrep" runat="server">

                     <li id="ulliVisit" runat="server"><a href="#">Visit &raquo;</a>
                        <ul id="ululVisit" runat="server">

                            <li id="liMis12" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Listeddr_View_Period.aspx"
                                onclick="ShowProgress();">Doctorwise(Periodically)</a></li>

                              <li id="lips6" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Manager_Activity.aspx"
                        onclick="ShowProgress();">Activity Report(MGR) </a></li>

                              <li id="lips5" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Activity_Mnthly_MR.aspx"
                        onclick="ShowProgress();">Rep Monthly Activity Summary </a></li>

                             <li id="lips9" runat="server"><a href="../../../../MIS Reports/Daily_activity_summ.aspx"
                        onclick="ShowProgress();">Daily Activity Summary</a></li>

                        </ul>
                    </li>

                     <li id="ulliSamIn" runat="server"><a href="#">Sample / Input &raquo;</a>
                        <ul id="ululSamIn" runat="server">
                            <li id="liMis25" runat="server"><a href="../../../../MIS Reports/sampleproduct_details.aspx"
                                onclick="ShowProgress();">Sample Issued - Fieldforce Wise</a></li>
                            <li id="liMis26" runat="server"><a href="../../../../MIS Reports/SampleGift_details.aspx"
                                onclick="ShowProgress();">Input Issued - Fieldforce Wise</a></li>
                            <%--<li id="li3" runat="server"><a href="../../../../MIS Reports/SamplePrd_Rxqty.aspx"
                                onclick="ShowProgress();">Sample Rx Quantity</a></li>--%>
                        </ul>
                    </li>


                    <li id="Li3" runat="server"><a href="#">Doctor Business &raquo;</a>
                        <ul id="ul2" runat="server">
                            <%--  <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessEntry.aspx" onclick="ShowProgress();">
                                Entry</a></li>--%>
                            <%--  <li id="liA7" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessEntry.aspx"
                                onclick="ShowProgress();">Entry</a></li>--%>
                            <%--   <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessView.aspx" onclick="ShowProgress();">
                                View</a></li>--%>
                            <li id="li9" runat="server"><a href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessView.aspx"
                                onclick="ShowProgress();">View</a></li>
                            <%-- <li><a href="../../../../MasterFiles/ActivityReports/DoctorBusinessStatus.aspx"
                                onclick="ShowProgress();">Status</a></li>--%>
                        </ul>
                    </li>

                    <li id="Li10" runat="server"><a href="#">Sample Despatch &raquo;</a>
                        <ul id="ul3" runat="server">
                           <%-- <li id="li11" runat="server"><a href="../../../../MIS Reports/sampleproduct.aspx"
                                onclick="ShowProgress();">View</a> </li>--%>
                             <li id="liA13" runat="server"><a href="../../../../MIS Reports/samplestatus_New.aspx"
                                onclick="ShowProgress();">Status</a> </li>
                        </ul>
                    </li>

                    <li id="Li11" runat="server"><a href="#">Input Despatch &raquo;</a>
                        <ul id="ul6" runat="server">
                           <%-- <li id="li15" runat="server"><a href="../../../../MIS Reports/inputproduct.aspx"
                                onclick="ShowProgress();">View</a> </li>--%>
                            <li id="liA18" runat="server"><a href="../../../../MIS Reports/Inputstatus_New.aspx"
                                onclick="ShowProgress();">Status</a> </li>
                        </ul>
                    </li>

                    <li id="ulliCa" runat="server"><a href="#">Campaign &raquo;</a>
                        <ul id="ululCa" runat="server">

                             <li id="liMis20" runat="server"><a href="../../../../MIS Reports/ListeddrCamp_View.aspx"
                                onclick="ShowProgress();">View</a></li>

                             <li id="liMis21" runat="server"><a href="../../../../MasterFiles/Reports/Campaign_View.aspx"
                                onclick="ShowProgress();">Status</a></li>

                            <li id="li31" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Campaign_Dump.aspx"
                                onclick="ShowProgress();">Report </a></li>
                        </ul>
                    </li>
                    <li id="liDradd_del" runat="server"><a href="../../../MasterFiles/AnalysisReports/Drs_Add_Del_at_a_glance.aspx" onclick="ShowProgress();">Drs Add/Del at a glance</a></li>
            
                    
                 <li id="limissedreport" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Delayed_Missed_Report.aspx"
                                onclick="ShowProgress();">Unlock Days View</a></li>
                
                
                
                
                
                </ul>	
           			
		</li>
           
            <%-- PS Ends on 08/08/2019  at 1.37 p.m --%>

            <%--<li><a href="#">MIS Reports &raquo;</a>
            <ul runat="server" id="ul_Mis">
 
   <li id="ulliDoc" runat="server"><a href="#">Doctor Details &raquo;</a>
                    <ul id="ululDoc" runat="server">
                        <li id="liMgrMis1" runat="server"><a href="../../../../MasterFiles/Reports/DoctorList_Reportaspx.aspx" onclick="ShowProgress();">
                            View</a></li>
                    </ul>
                </li>
                <li id="liMgrMis2" runat="server"><a href="../../../../MasterFiles/Reports/MR_Status_Report.aspx" onclick="ShowProgress();">
                    Fieldforce Status</a></li>
                <li id="liMgrMis3" runat="server"><a href="../../../../MasterFiles/Reports/CallAverage.aspx" onclick="ShowProgress();">
                    Call Average View</a></li>
                <li id="liMgrMis4" runat="server"><a href="../../../../MasterFiles/Reports/frmWorkTypeStatusView.aspx" onclick="ShowProgress();">
                    Work Type View Status </a></li>
              
                   <li id="liMgrMis5" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Missed_Call.aspx" onclick="ShowProgress();">
                        Missed Call Report</a></li>
          
                   <li id="ulliVisit" runat="server"><a href="#">Visit Details &raquo;</a>
                    <ul id="ululVisit" runat="server">
                           
                                  <li id="liMgrMis6" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Visit_Details_Cat_Cls_Spclty_LstDr_Wise.aspx" onclick="ShowProgress();">
                                Cat/Cls/Splty/LstDr Wise</a></li>
                                 <li id="liMgrMis7" runat="server"><a href="../../../../MIS Reports/VisitDetail_Datewise.aspx" onclick="ShowProgress();">
                        Datewise</a></li>
                          <li id="liMgrMis8" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Listeddr_View_Period.aspx" 
                                onclick="ShowProgress();">Doctorwise(Periodically)</a></li>      
                                       
                           <li id="liMgrMis9" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Callfeedback_Pobwise.aspx" onclick="ShowProgress();">
                        Call Feedbackwise</a></li>                      
                            <li id="liMgrMis10" runat="server"><a href="../../../../MIS Reports/Visit_Details_Fixation.aspx" onclick="ShowProgress();">
                                Fixationwise(By Visit)</a></li>
                            <li id="liMgrMis11" runat="server"><a href="../../../../MIS Reports/Visit_Details_Basedon_ModeWise.aspx" onclick="ShowProgress();">
                                Based on Modewise</a></li>
                            <li id="liMgrMis12" runat="server"><a href="../../../../MIS Reports/Visit_Details_At_a_Glance.aspx" onclick="ShowProgress();">
                                at a Glance</a></li>
                            <li id="liMis_Chm_Ul" runat="server"><a href="../../../../MIS Reports/Visit_Details_Chmst_UnLstDr.aspx" onclick="ShowProgress();">
                                Chemist & UnListed Doctors</a></li>                            
                            
                        </ul>
                  </li>

  <li id="ulliMgrSS" runat="server"><a href="#">Secondary Sales &raquo;</a>
                  <ul id="ululSS" runat="server">
                   <li id="liMgrMis13" runat="server" visible="false"><a href="../../../../MasterFiles/Reports/SecSalesReport.aspx" onclick="ShowProgress();">View</a></li>
                     <li id="liMgrMis14" runat="server"><a href="../../../../MasterFiles/Reports/Sec_Sales_Stockiest.aspx" onclick="ShowProgress();">
                                Entry Status</a></li>
                             
                                   <li id="limgrCon" runat="server" ><a href="../../../../MasterFiles/SecSaleReport/SecSalesReport.aspx"
                                onclick="ShowProgress();">Stock & Sales Consolidated</a></li>
                            <li id="limgrSR" runat="server"><a href="../../../../MasterFiles/SecSaleReport/SalesAnalysis.aspx" onclick="ShowProgress();">
                                Mode wise</a></li>
                                    <li id="liMis19" runat="server"><a href="../../../../MasterFiles/SecSaleReport/SecSalesReport_All_MR.aspx" onclick="ShowProgress();">
                               Excel Download</a></li>
                  
                  </ul>                
                </li>
                
    <li id="ulliAnl" runat="server"><a href="#">Analysis &raquo;</a>
                        <ul id="ululAnl" runat="server">
                            <li id="liMgrMis15" runat="server"><a href="../../../../MIS Reports/DCR_Analysis.aspx" onclick="ShowProgress();">DCR</a>
                            </li>
                         <li id="liMgrMis16" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Mgr_Coverage.aspx"
                                onclick="ShowProgress();">Manager - HQ - Coverage</a></li>
                            <li id="liMgrMis17" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Coverage_Analysis.aspx"
                                onclick="ShowProgress();">Coverage Analysis 1</a></li>
                                  <li id="liMgrMis18" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Coverage_Analysis_2.aspx" onclick="ShowProgress();">
                                Coverage Analysis 2</a></li>
                            <li id="liMgrMis19" runat="server"><a href="../../../../MasterFiles/AnalysisReports/JointWk_Analysis.aspx"
                                onclick="ShowProgress();">Joint Work</a></li>
                           <li id="liMgrMis20" runat="server"><a href="../../../../MIS Reports/Visit_Month_Vertical_Wise.aspx" onclick="ShowProgress();">
                                Visit Analysis</a></li>
                         
                        </ul>
                    </li>
                   

                 <li id="ulliProd" runat="server"><a href="#">Product Exposure &raquo;</a>
                        <ul id="ululProd" runat="server">
                            <li id="liMgrMis21" runat="server"><a href="../../../../MIS Reports/Product_Exp_Detail.aspx" onclick="ShowProgress();">
                                Analysis</a></li>
                            <li id="liMgrMis22" runat="server"><a href="../../../../MIS Reports/Product_Exp_specat.aspx" onclick="ShowProgress();">
                                Speciality/Category Wise</a></li>
                            <li id="liMgrMis23" runat="server"><a href="../../../../MIS Reports/Territory_Format.aspx" onclick="ShowProgress();">
                              ListedDr - Productwise Visit</a></li>
                        </ul>
                    </li>

                <li id="ulliCamp" runat="server"><a href="#">Campaign &raquo;</a>
                        <ul id="ululCamp" runat="server">
                            <li id="liMgrMis24" runat="server"><a href="../../../../MIS Reports/ListeddrCamp_View.aspx" onclick="ShowProgress();">
                                View</a></li>
                            <li id="liMgrMis25" runat="server"><a href="../../../../MasterFiles/Reports/Campaign_View.aspx" onclick="ShowProgress();">
                                Status</a></li>
                        </ul>
                    </li>


                    <li id="ullitpExp" runat="server"><a href="#">Exception &raquo;</a>
                        <ul id="ulultpExp" runat="server">
                            <li id="liMgrMis26" runat="server"><a href="../../../../MIS Reports/TP_Deviation.aspx" onclick="ShowProgress();">Tour Plan -Baselevel</a>
                            </li>
                            <li id="tpmgr" runat="server"><a href="../../../../MIS Reports/TP_DeviationMGR.aspx" onclick="ShowProgress();">Tour Plan -Managers</a>
                            </li>
                        </ul>
                    </li>
                     
            </ul>
        </li>--%>
            <li><a href="#">Options &raquo;</a>
                <ul runat="server" id="ul_Opt">
                    <li id="liMgrOpt1" runat="server"><a href="../../../../MasterFiles/Options/ChangePassword.aspx" onclick="ShowProgress();">Change Password</a></li>
                    <li id="liMgrOpt2" runat="server"><a href="../../../../MasterFiles/Mails/Mail_Head.aspx" onclick="ShowProgress();">Mail Box</a></li>
                    <li id="liMgrOpt3" runat="server"><a href="../../../../MasterFiles/MR/FileUpload_MR.aspx">Files Download</a></li>
                    <li id="liMgrOpt4" runat="server"><a href="../../../../MasterFiles/MR/UserManual_View.aspx" onclick="ShowProgress();">User Manual - View</a></li>
                    <li id="liMgrOpt5" runat="server"><a href="../../../../MasterFiles/MGR/Vacant_MR_Login.aspx">Vacant - MR Login Access</a></li>
                    <li id="ulliLeave" runat="server"><a href="#">Leave &raquo;</a>
                        <ul id="ululLeave" runat="server">
                            <li id="liMgrOpt6" runat="server"><a href="../../../../MasterFiles/MGR/Leave_Form_Mgr.aspx" onclick="ShowProgress();">Entry</a></li>
                            <li id="liMgrOpt7" runat="server"><a href="../../../../MasterFiles/MR/Leave_Status.aspx" onclick="ShowProgress();">Status</a></li>

                        </ul>
                    </li>
                    <li id="ulliInduction" runat="server"><a href="#">Induction &raquo;</a>
                        <ul id="ululInduction" runat="server">

                           <%-- ---- DTM Login ------%>
                            <li id="liindentry" runat="server" visible="false"><a href="../../../../MasterFiles/Options/Induction_Format_View_DTM.aspx" onclick="ShowProgress();">Entry / Updation (For TM)</a></li>
                            <li id="lidtmupdation" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/Induction_Format_View_DTM_Updation.aspx" onclick="ShowProgress();">Updation (From RSM)</a></li>
                            <li id="liindview" runat="server" visible="false"><a href="../../../../MasterFiles/MR/Induction_Format_View_Status.aspx" onclick="ShowProgress();">Status (For TM / DTM)</a></li>
                            
                            
                            <%------ RSM Login ------%>
                            <li id="liinrsmentry" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/Induction_Format_View_RSM.aspx" onclick="ShowProgress();">Entry / Updation (For DTM)</a></li>
                             <li id="lirsmupdation" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/Induction_Format_View_RSM_Updation.aspx" onclick="ShowProgress();">Updation (From ZSM)</a></li>
                            <li id="lirsmstatus" runat="server" visible="false"><a href="../../../../MasterFiles/AnalysisReports/Induction_Format_View_RSM_To_DTM_Status.aspx" onclick="ShowProgress();">Status (For DTM / RSM)</a></li>
                           

                             <%------ ZSM Login ------%>
                            <li id="liinzsmentry" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/Induction_Format_View_ZSM.aspx" onclick="ShowProgress();">Entry / Updation (For RSM)</a></li>
                            <li id="lizsmstatus" runat="server" visible="false"><a href="../../../../MasterFiles/ActivityReports/Induction_Format_View_ZSM_To_RSM_Status.aspx" onclick="ShowProgress();">Status (From RSM)</a></li>
                        </ul>
                    </li>
                    <li id="liMgrOpt8" runat="server"><a href="../../../../MasterFiles/Options/Payslip.aspx" onclick="ShowProgress();">
                        <asp:Label ID="lblpay" runat="server" Text="PaySlip View"></asp:Label>
                    </a></li>
                    <li id="li5" runat="server"><a href="../../../../MasterFiles/Options/Payslip_File_View.aspx" onclick="ShowProgress();">PaySlip Files View</a></li>
                    <li id="li12" runat="server"><a href="#">Managerwise Core Doctor&raquo;</a>
                        <ul id="ul5" runat="server">
                            <li id="li13" runat="server"><a href="../../../../MasterFiles/Options/Mgrwise_Core_Doc_Map.aspx" onclick="ShowProgress();">Mapping</a></li>
                            <li id="li14" runat="server"><a href="../../../../MasterFiles/AnalysisReports/Core_Drs.aspx" onclick="ShowProgress();">View</a></li>

                        </ul>
                    </li>
                    <li id="liMrOpt7" runat="server"><a href="../../../../MasterFiles/MR/Doctor-SubCategory-Map.aspx" onclick="ShowProgress();">Doctor - Campaign Map</a></li>
                    <li id="linoteaccessmgr" runat="server"><a href="../../../../MasterFiles/Options/Notfication_Msg.aspx"
                                onclick="ShowProgress();">Notification Message</a></li>
                    <li id="licoachingForm" visible="false" runat="server"><a href="#">Coahing Form</a>
                                                <ul id="ulcoachingForm" runat="server">

                                                </ul>
                                            </li>
                    <li id="Likotakbkopen" runat="server"><a href="https://www.kotak.com/en/personal-banking/accounts/corporate-salary-account/medley-pharmaceuticals-limited.html" onclick="ShowProgress();">Kotak Bank Salary Account Opening</a></li> 
                    <%--  <li id="liOp13" runat="server"><a href="../../../../MasterFiles/Options/Mgrwise_Core_Doc_Map.aspx"
                                onclick="ShowProgress();">Managerwise Core Doctor Map</a></li>--%>
                    <%--    
                        <li id="liOp43" runat="server"><a href="../../../../MasterFiles/Options/Delayed_Release.aspx"
                        onclick="ShowProgress();">Release - Missing Dates / Delay </a></li>   --%>
                </ul>
            </li>
            <li><a href="../../../../Index.aspx" class="first" onclick="ShowProgress();">Logout</a></li>
        </ul>

        <br /> 
  
       <asp:Panel ID="pnlHeader" runat="server" Width="100%" align="center">
        <table width="95%" cellpadding ="0" cellspacing ="0" align="center">
            <tr>
                <td>                   
                    <table id="tblpanel" runat="server" width="100%" border="1">
                        <tr>    
                          <td  style="width:35%" >
                                 <asp:Label ID="lblStatus" runat="server" CssClass="Statuslbl" 
                                  ForeColor="Black" style="font-size:13px; text-align: center;" 
                                Font-Bold="True" Font-Names="Times New Roman"></asp:Label>
                            </td>                      
                         <td class="style5" align="center" style="width:30%">
                            <asp:Label ID="lblHeading" runat="server" style="text-transform: capitalize;
                                font-size:15px; text-align: center;" ForeColor="DarkGreen" CssClass="under" 
                                Font-Bold="True" Font-Names="Verdana">
                            </asp:Label>
                        </td>                             
                           
                            <td align ="right" class="style3" style="width:35%" >                           
                                <asp:Button ID="btnBack" runat="server" CssClass="BUTTON" Height="25px" Width="70px" Text="Back" 
                                    onClick="btnBack_Click" />
                            </td>       
                        </tr>                       
                    </table>
                </td>
            </tr>
         </table>
         </asp:Panel> 
            <%--<asp:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" BorderColor="DarkSlateGray" 
            Color="DarkSlateGray"       Radius="2" TargetControlID="pnlHeader">
        </asp:RoundedCornersExtender>--%>
    </nav>
    <div class="loading" align="center">
        Loading. Please wait.<br />
        <br />
        <img src="../Images/loader.gif" alt="" runat="server" />
    </div>
</div>
<!--end wrapper-->
