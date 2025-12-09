<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DoctorCampaign.aspx.cs" Inherits="MasterFiles_DoctorCampaign" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Doctor - Campaign</title>
    <link type="text/css" rel="stylesheet" href="../css/style.css" />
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
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
       //     $('input:text:first').focus();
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
                            $('#btnSubmit').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnSubmit').click(function () {
                if ($("#txtDoc_SubCat_SName").val() == "") { alert("Enter Short Name."); $('#txtDoc_SubCat_SName').focus(); return false; }
                if ($("#txtDocSubCatName").val() == "") { alert("Enter Campaign Name."); $('#txtDocSubCatName').focus(); return false; }
                if ($("#txtEffFrom").val() == "") { alert("Enter Effective From."); $('#txtEffFrom').focus(); return false; }
                if ($("#txtEffTo").val() == "") { alert("Enter Effective To."); $('#txtEffTo').focus(); return false; }
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <ucl:Menu ID="menu1" runat="server" />
        <br />
        <center>
            <table border="0" cellpadding="3" cellspacing="3" id="tblDocSubCatDtls" align="center"
                style="width: 30%">
                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblDoc_SubCat_SName" runat="server" SkinID="lblMand" 
                            Height="19px" Width="100px"><span style="Color:Red">*</span>Short Name</asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtDoc_SubCat_SName" SkinID="MandTxtBox" TabIndex="1" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" runat="server" MaxLength="12" onkeypress="AlphaNumeric_NoSpecialChars(event);">
                        </asp:TextBox>
                    </td>
                </tr>
                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblDocSubCatName" runat="server" SkinID="lblMand" 
                            Height="18px" Width="120px"><span style="Color:Red">*</span>Campaign Name</asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtDocSubCatName" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" TabIndex="2" runat="server" Width="200px"
                            MaxLength="120" onkeypress="AlphaNumeric_NoSpecialChars(event);">
                        </asp:TextBox>
                    </td>
                </tr>
                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblEffFrom" runat="server" SkinID="lblMand" 
                            Width="120px"><span style="Color:Red">*</span>Effective From</asp:Label>
                    </td>
                     <td align="left" class="stylespc">
                        <asp:TextBox ID="txtEffFrom" runat="server" onkeypress="Calendar_enter(event);" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" TabIndex="6"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtEffFrom"
                            runat="server" />
                    </td>
                </tr>
                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblEffTo" runat="server" SkinID="lblMand" Width="120px"><span style="Color:Red">*</span>Effective To</asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtEffTo" runat="server" SkinID="MandTxtBox" onkeypress="Calendar_enter(event);" onfocus="this.style.backgroundColor='#E0EE9D'"
                            TabIndex="7" onblur="this.style.backgroundColor='White'" />
                        <asp:CalendarExtender ID="CalendarExtender2" Format="dd/MM/yyyy" TargetControlID="txtEffTo"
                            runat="server" />
                    </td>
                </tr>
                         <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lbldrtag" runat="server" SkinID="lblMand" Text =" No. of Drs Tagged" 
                            Height="18px" Width="120px"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtDr_tagg" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" TabIndex="5" runat="server" Width="50px"
                            MaxLength="3" onkeypress="CheckNumeric(event);">
                        </asp:TextBox>
                    </td>
                </tr>

                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblvisit" runat="server" SkinID="lblMand" Text =" No. of Visit" 
                            Height="18px" Width="120px"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtvisit" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" TabIndex="6" runat="server" Width="50px"
                            MaxLength="2" onkeypress="CheckNumeric(event);">
                        </asp:TextBox>
                    </td>
                </tr>

                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblinput" runat="server" SkinID="lblMand" Text =" Input" 
                            Height="18px" Width="120px"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                         <asp:UpdatePanel ID="updatepanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtinput" ReadOnly="true" SkinID="TxtBoxStyle" Width="300px" runat="server"></asp:TextBox>
                                <asp:PopupControlExtender ID="txtinput_PopupControlExtender" runat="server" DynamicServicePath=""
                                    Enabled="True" ExtenderControlID="" TargetControlID="txtinput" PopupControlID="Panel1"
                                    OffsetY="22">
                                </asp:PopupControlExtender>
                                <asp:Panel ID="Panel1" runat="server" Height="116px" Width="305px" BorderStyle="Solid"
                                    BorderWidth="2px" Direction="LeftToRight" ScrollBars="Auto" BackColor="#CCCCCC"
                                    Style="display: none">
                                    <asp:CheckBoxList ID="Chkinput" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Chkinput_SelectedIndexChanged">
                                       
                                    </asp:CheckBoxList>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                 <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblRs" runat="server" SkinID="lblMand" Text =" Expected Business in Rs /-" 
                            Height="18px" Width="150px"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtRs" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" TabIndex="6" runat="server" Width="100px"
                            MaxLength="10" onkeypress="CheckNumeric(event);">
                        </asp:TextBox>
                    </td>
                </tr>

                 <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblstate" runat="server" SkinID="lblMand" Text =" State" 
                            Height="18px" Width="120px"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                         <asp:UpdatePanel ID="updatepanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtstate" ReadOnly="true" SkinID="TxtBoxStyle" Width="300px" runat="server"></asp:TextBox>
                                <asp:PopupControlExtender ID="PopupControlExtender1" runat="server" DynamicServicePath=""
                                    Enabled="True" ExtenderControlID="" TargetControlID="txtstate" PopupControlID="Panel2"
                                    OffsetY="22">
                                </asp:PopupControlExtender>
                                <asp:Panel ID="Panel2" runat="server" Height="116px" Width="305px" BorderStyle="Solid"
                                    BorderWidth="2px" Direction="LeftToRight" ScrollBars="Auto" BackColor="#CCCCCC"
                                    Style="display: none">
                                    <asp:CheckBoxList ID="chkstate" runat="server" AutoPostBack="True" OnSelectedIndexChanged="chkstate_SelectedIndexChanged">
                                       
                                    </asp:CheckBoxList>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblsms" runat="server" SkinID="lblMand" Text =" SMS Code" 
                            Height="18px" Width="120px"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtsms" SkinID="MandTxtBox" onfocus="this.style.backgroundColor='#E0EE9D'"
                            onblur="this.style.backgroundColor='White'" TabIndex="6" runat="server" Width="100px"
                            MaxLength="10" onkeypress="AlphaNumeric_NoSpecialChars(event);">
                        </asp:TextBox>
                    </td>
                </tr>

                <tr>
                 <td class="stylespc" align="left">
                    <asp:Label ID="lblfor" runat="server" SkinID="lblMand" Width="130px" Text =" For"></asp:Label>
                </td>
                <td class="stylespc" align="left">
                    <asp:DropDownList ID="ddlfor" runat="server" onblur="this.style.backgroundColor='White'"
                        onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired"  AutoPostBack="true"
                        TabIndex="7" onselectedindexchanged="ddlfor_SelectedIndexChanged">
                        <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                        <asp:ListItem Text="Category" Value="Category"></asp:ListItem>
                        <asp:ListItem Text="Speciality" Value="Speciality"></asp:ListItem>
                        <asp:ListItem Text="Class" Value="Class"></asp:ListItem>
                        <asp:ListItem Text="Brand" Value="Brand"></asp:ListItem>
                        <asp:ListItem Text="Product" Value="Product"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                </tr>
                <tr>
                <td>
                </td>
                 <td class="stylespc" align="left">
                   <asp:CheckBoxList ID="chk_for" runat="server" CssClass="chkboxLocation" CellPadding="10" RepeatColumns="3" Font-Names="Verdana" Font-Size="11px"  RepeatDirection="vertical" Width="550px"></asp:CheckBoxList>
                 </td>
                </tr>
                <tr>
                 <td class="stylespc" align="left">
                  <asp:CheckBox ID="chkall_drs" Checked="true" Text ="Show All Drs for Campaign Tagging" Width="250px" runat="server" />
                 </td>
                </tr>
            </table>
            <br />
            <asp:Button ID="btnSubmit" runat="server" Width="60px" Height="25px" CssClass="BUTTON" Text="Save" OnClick="btnSubmit_Click" />
        </center>
        <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../Images/loader.gif" alt="" />
        </div>
    </div>
    </form>
</body>
</html>
