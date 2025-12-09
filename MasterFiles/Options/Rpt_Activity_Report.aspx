<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Rpt_Activity_Report.aspx.cs" Inherits="MasterFiles_Options_Rpt_Activity_Report" %>

<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script src="../../JsFiles/common_form_1.js" type="text/javascript"></script>
    <link type="text/css" rel="stylesheet" href="../../css/common_form_1.css" />
    <title>Activity REPORT VIEW</title>
    <%--<style type="text/css">
        #tblDocRpt
        {
            margin-left: 300px;
        }
         .textSelector
        {
             cursor:pointer 
        }
         .textHQ
        {
             cursor:pointer 
        }
       
    </style>
    
 
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />--%>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        var tempScrollLeft;
        window.addEventListener('scroll', function () {
            tempScrollLeft = $(window).scrollLeft();
        });
        $(document).ready(function () {
            //   $('input:text:first').focus();
            $('input:checkbox').click(function (e) {
                $(window).scrollLeft(tempScrollLeft);
            });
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
            $('#btnGo').click(function () {

                var Force = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (Force == "---Select Clear---") { alert("Select Field Force Name."); $('#ddlFieldForce').focus(); return false; }


            });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtNew]');
            var $ddl = $('select[id$=ddlFieldForce]');
            var $items = $('select[id$=ddlFieldForce] option');

            $txt.keyup(function () {
                searchDdl($txt.val());
            });

            function searchDdl(item) {
                $ddl.empty();
                var exp = new RegExp(item, "i");
                var arr = $.grep($items,
                   function (n) {
                       return exp.test($(n).text());
                   });

                if (arr.length > 0) {
                    countItemsFound(arr.length);
                    $.each(arr, function () {
                        $ddl.append(this);
                        $ddl.get(0).selectedIndex = 0;
                    }
                   );
                }
                else {
                    countItemsFound(arr.length);
                    $ddl.append("<option>No Items Found</option>");
                }
            }

            function countItemsFound(num) {
                $("#para").empty();
                if ($txt.val().length) {
                    $("#para").html(num + " items found");
                }

            }
        });
    </script>
      
    <script type="text/javascript">
        $(document).on("click", ".textSelector", function () {

            $(this).removeClass("textSelector");
            $(this).addClass("check");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");


            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = true;
            }
        });

        $(document).on("click", ".check", function () {

            $(this).removeClass("check");
            $(this).addClass("textSelector");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");



            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = false;
            }
        });

    </script>
    <script type="text/javascript">
        $(document).on("click", ".textHQ", function () {
            $(this).removeClass("textHQ");
            $(this).addClass("check");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");


            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = true;
            }
        });

        $(document).on("click", ".check", function () {

            $(this).removeClass("check");
            $(this).addClass("textHQ");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");



            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = false;
            }
        });

    </script>
    <style>
        td:first-child {
            color: #636d73 !important;
        }

        .display-table .table tr td:first-child {
            padding: 2px 2px !important;
        }
        .display-table .table td {
            padding: 10px 5px !important;
        }
        #grdSSEntry > tbody > tr:nth-child(1) > td:nth-child(1) {
            background-color: Lavender;
            position: sticky;
            left: 0px;
            z-index: 1;
            min-width: 153px;
        }

        #grdSSEntry > tbody > tr:nth-child(1) > td:nth-child(2) {
            background-color: Lavender;
            position: sticky;
            left: 152px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(1) > td:nth-child(3) {
            background-color: Lavender;
            position: sticky;
            left: 200px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(n+3) > td:nth-child(1) {
            position: sticky;
            left: 0px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(n+3) > td:nth-child(2) {
            background-color: white;
            position: sticky;
            left: 152px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(n+3) > td:nth-child(3) {
            background-color: white;
            position: sticky;
            left: 200px;
            z-index: 1;
        }
        .div_fixed_ss {
 /*   position: relative;
    left: 440px;
    top: 40px;
    right: 5px;*/
}
    </style>
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
  <script type="text/javascript">
        $(document).ready(function () {
            
        });
       
        function vsave()
        {
            if (confirm('Do you want to Save?') == false)
            {
                return false;
            }
            return true;
        }
        function vclear() {
            if (confirm('Do you want to Clear?') == false) {
                return false;
            }
            return true;
        }
    </script>
</head>
<body style="overflow-x:scroll">
    <form id="form1" runat="server">
        <div>
             <div id="Divid" runat="server"></div>
            <div class="home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <br />
                        <!--<h2 class="text-center" id="hHeading" runat="server"></h2>-->

                        <center>
                        <table style="width:50%" align="center" border="1">
                            <tr>
                                    <td><asp:Label ID="lblFF" runat="server" CssClass="label">FieldForce Name</asp:Label></td>
                                <td>
                                    <div style="float: left; width: 31%">

                                    <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" Width="450">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlSF" runat="server" CssClass="custom-select2 nice-select" Visible="false"></asp:DropDownList>
                                    <asp:HiddenField ID="hdiv" runat="server" />
                                    <asp:HiddenField ID="hsf" runat="server" />
                                    <asp:HiddenField ID="hsf_name" runat="server" />
                                    <asp:HiddenField ID="hsftype" runat="server" />
                                    </div>   
                               </td>
                           
                                </tr>
                                <tr>
                                
                                    <td><asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="Month"></asp:Label></td>
                                    <td>
                                    <div style="float: left; width: 15%">
                                        
                                        <asp:DropDownList ID="ddlFMonth" runat="server" CssClass="custom-select2 nice-select" Width="150"  OnSelectedIndexChanged="ddlFMonth_SelectedIndexChanged">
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
                                </td>
                                </tr>
                                <tr>
                                    <td><asp:Label ID="lblFYear" runat="server" CssClass="label" Text="Year"></asp:Label></td>
                                        <td><div style="float: left; width: 15%">
                                        
                                        <asp:DropDownList ID="ddlFYear" runat="server" CssClass="custom-select2 nice-select" Width="150" OnSelectedIndexChanged="ddlFYear_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div></td>
                                    </tr>
                            <tr>
                                <td colspan="2" align="center">
                                     <asp:Button ID="btnGo" runat="server" Width="70px" Height="25px" Text="View"
                BackColor="LightBlue" OnClientClick="return Vw()"   />
                                   <asp:label id="lblsel" runat="server" forecolor="red"></asp:label><br />
                                <asp:label id="lbldsp" runat="server" forecolor="red"></asp:label><br />
                                </td>
                            </tr>
                            </table>
                            </center>
                        </div>
                    </div>
                </div>
               
               
            </div>
             

            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../Images/loader.gif" alt="" />
            </div>
        </div>
         <script language="javascript">
             function Vw() {

                var fld = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                var mon = document.getElementById('<%=ddlFMonth.ClientID%>').value;
                var yr = document.getElementById('<%=ddlFYear.ClientID%>').value;

                if (fld == '' || fld == '0' || fld == '-1') {
                    alert('Select the Fieldforce Name');
                    return false;
                }
               var tURL = 'Rpt_Activity_Report_View.aspx?fld=' + fld + '&mon=' + mon + '&yr=' + yr;
                var x = screen.width;
                var y = screen.height;
                x = x - 250;
               y = y - 200;
                newsarticle = eval('window.open (tURL,"Result","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus(); 
                return false;
             }
        </script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>
