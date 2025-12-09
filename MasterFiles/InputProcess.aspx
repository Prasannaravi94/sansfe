<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InputProcess.aspx.cs" Inherits="MasterFiles_InputProcess" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Input Process</title>
    <link type="text/css" rel="stylesheet" href="../css/style.css" />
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
    <script type="text/javascript">
        $(document).ready(function () {
            //   $('input:text:first').focus();
            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);
                    if ($('input:text')[curIndex].attributes['onfocus'].value != "this.style.backgroundColor='LavenderBlush'" && ($('input:text')[curIndex].value == '')) {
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

        });
    </script>



    <script src="http://code.jquery.com/jquery-1.8.2.js" type="text/javascript"></script>
    <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <link type="text/css" rel="Stylesheet" href="../../css/style.css" />
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">
        var today = new Date();
        var lastDate = new Date(today.getFullYear(), today.getMonth(0) - 1, 31);
        var year = today.getFullYear() - 1;


        var dd = today.getDate();
        var mm = today.getMonth() + 01; //January is 0!
        var yyyy = today.getFullYear();

        var j = jQuery.noConflict();
        j(document).ready(function () {
            j('.DOBDate').datepicker
            ({
                minDate: dd + '/' + mm + '/' + yyyy,
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });
        });
    </script>




    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#btnGo').click(function () {
                var month = $('#<%=ddlMonth.ClientID%> :selected').text();
                var year = $('#<%=ddlYear.ClientID%> :selected').text();
                if (month == "--Select--") { alert("Select the month"); $('#ddlMonth').focus(); return false; }
                if (year == "--Select--") { alert("Select the year"); $('#ddlYear').focus(); return false; }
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
                <table align="center">
                    <tr style="height: 25px;">
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblMonth" runat="server" Text="Process Month" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired">
                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                <asp:ListItem Value="1" Text="January"></asp:ListItem>
                                <asp:ListItem Value="2" Text="February"></asp:ListItem>
                                <asp:ListItem Value="3" Text="March"></asp:ListItem>
                                <asp:ListItem Value="4" Text="April"></asp:ListItem>
                                <asp:ListItem Value="5" Text="May"></asp:ListItem>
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

                    <tr style="height: 25px;">
                        <td align="left" class="stylespc" width="120px">
                            <asp:Label ID="lblYear" runat="server" Text="Process Year" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:DropDownList ID="ddlYear" runat="server" SkinID="ddlRequired">
                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                <asp:ListItem Value="2020" Text="2020"></asp:ListItem>
                                <asp:ListItem Value="2021" Text="2021"></asp:ListItem>
                                <asp:ListItem Value="2022" Text="2022"></asp:ListItem>
                                <asp:ListItem Value="2023" Text="2023"></asp:ListItem>
                                 <asp:ListItem Value="2024" Text="2024"></asp:ListItem>
                                  <asp:ListItem Value="2025" Text="2025"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="left" class="stylespc"> <asp:Button ID="btnGo" runat="server" Width="30px" Height="25px" Text="Go" CssClass="BUTTON" OnClick="btnGo_Click" /></td>
                    </tr>
                </table>
               
               
                <br />
            </center>
            <table width="100%" align="center">
                <tbody>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:GridView ID="grdGift" runat="server" Width="75%" HorizontalAlign="Center" AutoGenerateColumns="false"
                                EmptyDataText="No Records Found" GridLines="None"
                                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt">
                                <HeaderStyle Font-Bold="False" />
                                <PagerStyle CssClass="pgr"></PagerStyle>
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemStyle Width="50px" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Style="text-align: center" Text='<%# (grdGift.PageIndex * grdGift.PageSize) + ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Gift_Code" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGiftCode" runat="server" Text='<%#Eval("Gift_Code")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Gift_Name" HeaderText="Name" HeaderStyle-ForeColor="white"
                                        ItemStyle-HorizontalAlign="Left">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="GiftName" runat="server" Width="150px" SkinID="TxtBxAllowSymb" MaxLength="150"
                                                Text='<%# Bind("Gift_Name") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGiftName" runat="server" Text='<%# Bind("Gift_Name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Gift_SName" HeaderText="Short Name" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-ForeColor="white">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtGiftSN" SkinID="TxtBxAllowSymb" Width="150px" runat="server" MaxLength="150"
                                                Text='<%# Bind("Gift_SName") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGiftSN" runat="server" Text='<%# Bind("Gift_SName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Gift_Type" HeaderText="Type" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-ForeColor="white">
                                        <ItemStyle Width="120px" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblGiftType" runat="server" Text='<%# Bind("Gift_Type") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlGiftType" runat="server" SkinID="ddlRequired">
                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Literature/Lable" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Special Gift" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Doctor Kit" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="Ordinary Gift" Value="4"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Eff.From">
                                        <ItemStyle Width="100px" />
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtGiftval1" SkinID="TxtBxAllowSymb" Width="60px" runat="server"
                                                MaxLength="5" CssClass="DOBDate" Text='<%# Bind("Gift_Effective_From") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGiftVal2" runat="server" Text='<%# Bind("Gift_Effective_From") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>   
                                    <asp:TemplateField HeaderText="Eff.ToDate">
                                        <ItemStyle Width="100px" />
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtGiftval" SkinID="TxtBxAllowSymb" Width="60px" runat="server"
                                                MaxLength="5" CssClass="DOBDate" Text='<%# Bind("Gift_Effective_To") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblGiftVal" runat="server" Text='<%# Bind("Gift_Effective_To") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>   
                                </Columns>
                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                        </td>
                    </tr>
                   
                    <tr align="center">
                        <td>
                            
                <asp:Button ID="btnProcess" runat="server" Width="70px" Height="25px" Text="Process" CssClass="BUTTON" OnClick="btnProcess_Click" Visible="false"  />
                        </td>
                       
                    </tr>
                </tbody>
            </table>
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../Images/loader.gif" alt="" />
            </div>
        </div>
    </form>
</body>
</html>
