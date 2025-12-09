<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddAgainstDeactivatedDR.aspx.cs" Inherits="MasterFiles_MR_ListedDoctor_AddAgainstDeactivatedDR" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl_TP.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_TP_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add against Deactivated Doctor</title>

    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
    <style type="text/css">
        .modal {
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

        .marRight {
            margin-right: 35px;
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
    <script type="text/javascript">
        function btnback_click() {
            var url = "LstDoctorList.aspx"
            $(location).attr('href', url);

            return false;
        }
    </script>
    <link href="../../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
    <script type="text/javascript">

        function Validate_1() {
            var gridView = $("table[id*=grdListedDR]");
            var dropdownList = $("table[id*=grdListedDR] select");

            var GvLength = $("table[id*=grdListedDR] tr:not(:first)").length;

            selected = $("table[id*=grdListedDR]  tr td select");

            Len = $("table[id*=grdListedDR]  tr td select").length;
            //alert(Len);

            Textbox = $("table[id*=grdListedDR] tr td input:text");

            TxtLen = $("table[id*=grdListedDR] tr td input:text").length;
            var Freq = $(selected[4]).closest("td").find("select[id$='ddlFreq'] option:selected").text();


            if (GvLength > 0) {

                for (var i = 0; i < Len; i++) {

                    var ddlTerritory = $(selected[i]).closest("td").find("select[id$='ddlTerr'] option:selected").text();
                    var ddlSpecial = $(selected[i]).closest("td").find("select[id$='ddlspcl'] option:selected").text();
                    var ddlCategory = $(selected[i]).closest("td").find("select[id$='ddlFreq'] option:selected").text();
                    var ddlQualication = $(selected[i]).closest("td").find("select[id$='ddlQual'] option:selected").text();
                    var ddlGend = $(selected[i]).closest("td").find("select[id$='ddlGend'] option:selected").text();
               

                    var ddlSession = $(selected[i]).closest("td").find("select[id$='ddlSession'] option:selected").text();

                    var ddlProd1 = $(selected[i]).closest("td").find("select[id$='ddlProd1'] option:selected").text();
                    var ddlProd2 = $(selected[i]).closest("td").find("select[id$='ddlProd2'] option:selected").text();
                    var ddlProd3 = $(selected[i]).closest("td").find("select[id$='ddlProd3'] option:selected").text();

                    var ddlDay1 = $(selected[i]).closest("td").find("select[id$='ddlDay1'] option:selected").text();
                    var ddlDay2 = $(selected[i]).closest("td").find("select[id$='ddlDay2'] option:selected").text();
                    var ddlDay3 = $(selected[i]).closest("td").find("select[id$='ddlDay3'] option:selected").text();

                    //                   var Address = $(Textbox[i]).closest("td").find("[id$='ListedDR_Address1']").val();
                    //                   var Lst_DOB = $(Textbox[i]).closest("td").find("[id$='ListedDR_DOB']").val();
                    //                   var Lst_DOW = $(Textbox[i]).closest("td").find("[id$='ListedDR_DOW']").val();
                    //                   var No_Of_Visit = $(Textbox[i]).closest("td").find("[id$='No_of_Visit']").val();
                    //                   var Lst_Mobile = $(Textbox[i]).closest("td").find("[id$='ListedDR_Mobile']").val();
                    //                   var Lst_Phone = $(Textbox[i]).closest("td").find("[id$='ListedDR_Phone']").val();
                    //                   var Lst_Email = $(Textbox[i]).closest("td").find("[id$='ListedDR_EMail']").val();



                    for (var j = 0; j < TxtLen; j++) {

                        var Lst_Dr_Name = $(Textbox[j]).closest("td").find("[id$='ListedDR_Name']").val();
                        var Town_Name = $(Textbox[j]).closest("td").find("[id$='txttown']").val();

                        if (Lst_Dr_Name == "") {

                            alert("Please Enter Doctor Name");

                            return false;

                        }
                        else if (Town_Name == "") {

                            alert("Please Enter Town Name");

                            return false;

                        }
                        else {
                        }
                    }

                    if (ddlTerritory == "---Select---") {

                        alert("Please Select Patches");

                        return false;
                    }

                    else if (ddlSpecial == "---Select---") {
                        alert("Please Select Speciality");

                        return false;
                    }
                    else if (ddlCategory == "---Select---") {
                        alert("Please Select Frequency");

                        return false;
                    }
                    else if (ddlQualication == "---Select---") {
                        alert("Please Select Qualification");

                        return false;
                    }
                    else if (ddlGend == "---Select---") {
                        alert("Please Select Gender");

                        return false;
                    }
                 
                    else if (i == 5 || i == 6 || i == 7) {
                        if (Freq == 1) {
                         
                            if (ddlDay1 == "---Select---") {

                                alert("select Day1 Dropdown");


                                return false;
                            }
                        }
                        else if (Freq == 2) {
                            if (ddlDay1 == "---Select---") {
                                alert("select Day1 Dropdown");

                                return false;
                            }
                            else if (ddlDay2 == "---Select---") {
                                alert("select Day2 Dropdown");

                                return false;
                            }

                        }
                        else if (Freq == 3) {
                            if (ddlDay1 == "---Select---") {
                                alert("select Day1 Dropdown");

                                return false;
                            }
                            else if (ddlDay2 == "---Select---") {
                                alert("select Day2 Dropdown");

                                return false;
                            }
                            else if (ddlDay3 == "---Select---") {
                                alert("select Day3 Dropdown");

                                return false;
                            }

                        }



                    }

                    else if (ddlSession == "---Select---") {
                        alert("Please Select Session");

                        return false;
                    }
                    else if (ddlProd1 == "---Select---") {

                        alert("Select Brand1");

                        return false;
                    }
                    else if (ddlProd2 == "---Select---") {
                        alert("Select Brand2");

                        return false;
                    }
                    else if (ddlProd3 == "---Select---") {
                        alert("Select Brand3");

                        return false;
                    }

                    else if (Lst_Dr_Name == "") {

                        alert("Please Enter Doctor Name");

                        return false;

                    }

                    else if (Town_Name == "") {

                        alert("Please Enter Town Name");

                        return false;

                    }
                    else {
                    }

                }




            }

        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>
            <asp:Panel ID="pnlback" runat="server" HorizontalAlign="Right" Width="97%">
                <asp:Button ID="btnBack" CssClass="BUTTON" Height="25px" Width="60px" OnClientClick="return btnback_click();" Text="Back" runat="server" />
            </asp:Panel>
            <asp:Panel ID="pnlsf" runat="server" HorizontalAlign="Right" CssClass="marRight">
                <asp:Label ID="lblTerrritory" runat="server" Visible="true" Font-Names="Tahoma"></asp:Label>
            </asp:Panel>

            <br />
            <center>

                <table align="center">
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="updatepanel1" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="grdListedDR" runat="server" HorizontalAlign="Center"
                                        AutoGenerateColumns="false" OnRowDataBound="grdListedDR_RowDataBound"
                                        GridLines="None" CssClass="mGridImg"
                                        AlternatingRowStyle-CssClass="alt">
                                        <HeaderStyle Font-Bold="False" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="Listed Doctor Name" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="180px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="ListedDR_Name" Width="180px" onkeypress="AlphaNumeric_NoSpecialChars(event);" SkinID="TxtBxAllowSymb" runat="server" Text='<%#Eval("ListedDR_Name")%>'></asp:TextBox>

                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Address" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="150px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="ListedDR_Address1" runat="server" onkeypress="AlphaNumeric(event);" SkinID="TxtBxAllowSymb" MaxLength="200" Width="150px" Text='<%#Eval("ListedDR_Address1")%>'></asp:TextBox>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Class" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlCatg"  AutoPostBack="True" OnSelectedIndexChanged="ddlCatg_SelectedIndexChanged" Enabled="false" runat="server" SkinID="ddlRequired" Width="70px" DataSource="<%# FillCategory() %>" DataTextField="Doc_Cat_SName" DataValueField="Doc_Cat_Code">
                                                    </asp:DropDownList>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Speciality" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlspcl" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillSpeciality() %>" DataTextField="Doc_Special_SName" DataValueField="Doc_Special_Code">
                                                    </asp:DropDownList>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Qualification" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlQual" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillQualification() %>" DataTextField="Doc_QuaName" DataValueField="Doc_QuaCode">
                                                    </asp:DropDownList>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Category" Visible="false" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                  <%--  <asp:DropDownList ID="ddlClass" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillClass() %>" DataTextField="Doc_ClsSName" DataValueField="Doc_ClsCode">
                                                    </asp:DropDownList>--%>
                                                    <asp:Label ID="ddlClass" runat="server" Text='<%#Eval("Doc_ClsSName")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Territory" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlTerr" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillTerritory() %>" DataTextField="Territory_Name" DataValueField="Territory_Code">
                                                    </asp:DropDownList>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Territory" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>

                                                    <asp:TextBox ID="txtTerritory" runat="server" SkinID="TxtBxAllowSymb" Width="200px"></asp:TextBox>
                                                    <asp:HiddenField ID="hdnTerritoryId" runat="server"></asp:HiddenField>
                                                    <asp:PopupControlExtender ID="txtTerritory_PopupControlExtender" runat="server" Enabled="True"
                                                        ExtenderControlID="" TargetControlID="txtTerritory" PopupControlID="Panel2" OffsetY="22">
                                                    </asp:PopupControlExtender>
                                                    <asp:Panel ID="Panel2" runat="server" Height="116px" Width="200px" BorderStyle="Solid"
                                                        BorderWidth="2px" Direction="LeftToRight" ScrollBars="Auto" BackColor="#CCCCCC"
                                                        Style="display: none">
                                                        <asp:CheckBoxList ID="ChkTerritory" runat="server" Width="180px"
                                                            DataTextField="Territory_Name" DataValueField="Territory_Code" AutoPostBack="True"
                                                            OnSelectedIndexChanged="ChkTerritory_SelectedIndexChanged" onclick="checkAll(this);">
                                                        </asp:CheckBoxList>
                                                    </asp:Panel>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Freq." HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlFreq" Width="40px" runat="server" SkinID="ddlRequired"
                                                       >
                                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="1">1</asp:ListItem>
                                                        <asp:ListItem Value="2">2</asp:ListItem>
                                                        <asp:ListItem Value="3">3</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Mobile No" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="ListedDR_Mobile" Width="90px" onkeypress="CheckNumeric(event);" SkinID="TxtBxAllowSymb"
                                                        runat="server" MaxLength="12" Text='<%# Bind("ListedDR_Mobile") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="EMail ID" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="ListedDR_EMail" Width="90px" SkinID="TxtBxAllowSymb" runat="server" MaxLength="25"
                                                        Text='<%# Bind("ListedDR_EMail") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Town Name" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txttown" Width="90px" onkeypress="AlphaNumeric_NoSpecialChars(event);" SkinID="TxtBxAllowSymb" runat="server" Text='<%#Eval("Town_Name")%>'></asp:TextBox>--%>
                                                     <asp:DropDownList ID="txttown" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillTown() %>" DataTextField="Alias_Name" DataValueField="Alias_Name">
                                                    </asp:DropDownList>

                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DAY1/DAY2/DAY3" HeaderStyle-HorizontalAlign="Center">
                                                <ItemStyle Width="300px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlDay1" runat="server" Width="60px" SkinID="ddlRequired">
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
                                                    <asp:DropDownList ID="ddlDay2" runat="server" Width="60px" SkinID="ddlRequired">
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
                                                    <asp:DropDownList ID="ddlDay3" runat="server" Width="60px" SkinID="ddlRequired">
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

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Gender" HeaderStyle-HorizontalAlign="Center" >
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlGend"  runat="server" SkinID="ddlRequired">
                                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="M">Male</asp:ListItem>
                                                        <asp:ListItem Value="F">Female</asp:ListItem>
                                                    
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Morning /Evening Call" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="90px">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlSession" Width="70px" runat="server" SkinID="ddlRequired">
                                                        <asp:ListItem Value="-1" Text="---Select---"></asp:ListItem>
                                                        <asp:ListItem Value="M">M</asp:ListItem>
                                                        <asp:ListItem Value="E">E</asp:ListItem>
                                                        <asp:ListItem Value="M/E">M/E</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Brand Name (1/2/3/4)" HeaderStyle-HorizontalAlign="Center">
                                                <ItemStyle Width="300px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlProd1" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillProd() %>" DataTextField="Product_Brd_Name" DataValueField="Product_Brd_Code">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlProd2" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillProd() %>" DataTextField="Product_Brd_Name" DataValueField="Product_Brd_Code">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlProd3" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillProd() %>" DataTextField="Product_Brd_Name" DataValueField="Product_Brd_Code">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlProd4" runat="server" SkinID="ddlRequired" Width="90px" DataSource="<%# FillProd() %>" DataTextField="Product_Brd_Name" DataValueField="Product_Brd_Code">
                                                    </asp:DropDownList>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <br />
                            <asp:GridView ID="grdOrgDR" runat="server"
                                HorizontalAlign="Center"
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

                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnSave" CssClass="BUTTON" runat="server" Width="130px" Height="25px" Text="Send to Approval" OnClientClick="return Validate_1();"
                                OnClick="btnSave_Click" />

                            <asp:Button ID="btnClear" CssClass="BUTTON" runat="server" Width="60px" Height="25px" Text="Clear"
                                OnClick="btnClear_Click" />
                        </td>
                    </tr>
                </table>
            </center>
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../../Images/loader.gif" alt="" />
            </div>
        </div>
    </form>
</body>
</html>
