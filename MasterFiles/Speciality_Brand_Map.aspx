<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Speciality_Brand_Map.aspx.cs"
    Inherits="MasterFiles_Speciality_Brand_Map" %>

<%@ Register Assembly="obout_ColorPicker" Namespace="OboutInc.ColorPicker" TagPrefix="obout" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Speciality Brand Map</title>
    <link type="text/css" rel="stylesheet" href="../css/style.css" />
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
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
    <script type="text/javascript">
        $(document).ready(function () {
            $('input:text:first').focus();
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
                if ($("#txtEffFrom").val() == "") { alert("Please Enter Effective From Date."); $('#txtEffFrom').focus(); return false; }
            });

        }); 
    </script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            //For navigating using left and right arrow of the keyboard
            $("input[type='text'], select").keydown(
function (event) {
    if ((event.keyCode == 39) || (event.keyCode == 9 && event.shiftKey == false)) {
        var inputs = $(this).parents("form").eq(0).find("input[type='text'], select");
        var idx = inputs.index(this);
        if (idx == inputs.length - 1) {
            inputs[0].select()
        } else {
            $(this).parents("table").eq(0).find("tr").not(':first').each(function () {
                $(this).attr("style", "BACKGROUND-COLOR: white; ");
            });

            inputs[idx + 1].focus();
        }
        return false;
    }
    if ((event.keyCode == 37) || (event.keyCode == 9 && event.shiftKey == true)) {
        var inputs = $(this).parents("form").eq(0).find("input[type='text'], select");
        var idx = inputs.index(this);
        if (idx > 0) {
            $(this).parents("table").eq(0).find("tr").not(':first').each(function () {
                $(this).attr("style", "BACKGROUND-COLOR: white; ");
            });


            inputs[idx - 1].focus();
        }
        return false;
    }
});
            //For navigating using up and down arrow of the keyboard
            $("input[type='text'], select").keydown(
function (event) {
    if ((event.keyCode == 40)) {
        if ($(this).parents("tr").next() != null) {
            var nextTr = $(this).parents("tr").next();
            var inputs = $(this).parents("tr").eq(0).find("input[type='text'], select");
            var idx = inputs.index(this);
            nextTrinputs = nextTr.find("input[type='text'], select");
            if (nextTrinputs[idx] != null) {
                $(this).parents("table").eq(0).find("tr").not(':first').each(function () {
                    $(this).attr("style", "BACKGROUND-COLOR: white; ");
                });
                nextTrinputs[idx].focus();
            }
        }
        else {
            $(this).focus();
        }
    }
    if ((event.keyCode == 38)) {
        if ($(this).parents("tr").next() != null) {
            var nextTr = $(this).parents("tr").prev();
            var inputs = $(this).parents("tr").eq(0).find("input[type='text'], select");
            var idx = inputs.index(this);
            nextTrinputs = nextTr.find("input[type='text'], select");
            if (nextTrinputs[idx] != null) {
                $(this).parents("table").eq(0).find("tr").not(':first').each(function () {
                    $(this).attr("style", "BACKGROUND-COLOR: white;");
                });

                nextTrinputs[idx].focus();
            }
            return false;
        }
        else {
            $(this).focus();
        }
    }
});
        });
    </script>
    <script type="text/javascript">
        function onBGColorPicked(sender) {

            var hiddenField = document.getElementById('<%=bgColor.ClientID %>');
            hiddenField.value = sender.getColor();
            var color = hiddenField.value.replace('#', '');

            document.getElementById('txtColor').value = color;
        }
    </script>
    <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <script type="text/javascript">
        function checkAll() {
            var grid = document.getElementById('<%= grdGift.ClientID %>');
            if (grid != null) {
                var inputList = grid.getElementsByTagName("input");
                var cnt = 0;
                var index = '';
                var chkall = document.getElementById('grdGift_ctl01_chkAll');
                for (i = 2; i <= inputList.length; i++) {
                    if (i.toString().length == 1) {
                        index = cnt.toString() + i.toString();
                    }
                    else {
                        index = i.toString();
                    }
                    var chkapp = document.getElementById('grdGift_ctl' + index + '_chkAppDCR');
                    if (chkall.checked) {
                        chkapp.checked = true;
                        //                        document.getElementById("btnApprove").style.visibility = "visible";
                    }
                    else {
                        chkapp.checked = false;
                        //                        document.getElementById("btnApprove").style.visibility = "hidden";
                    }
                }
            }
        }

        function checkapp() {
            var grid = document.getElementById('<%= grdGift.ClientID %>');

            if (grid != null) {

                var inputList = grid.getElementsByTagName("input");
                var chkall = document.getElementById('grdGift_ctl01_chkAll');
                var cnt = 0;
                var index = '';
                var Count = 0;
                var CountVisi = 0;

                for (i = 2; i <= inputList.length; i++) {

                    if (i.toString().length == 1) {
                        index = cnt.toString() + i.toString();
                    }
                    else {

                        index = i.toString();
                    }

                    var chkapp = document.getElementById('grdGift_ctl' + index + '_chkAppDCR');

                    if (chkapp.checked) {
                        CountVisi = CountVisi + 1;
                    }

                    else {
                        Count = Count + 1;
                    }

                    if (Count > 0) {
                        chkall.checked = false;
                    }
                    else {
                        chkall.checked = true;
                    }
                }
            }
        }

    </script>



    <script language="javascript" type="text/javascript">

        function validateTextBox() {
            // Get The base and Child controls
            var index = 0;

            var rowscount = document.getElementById("<%= grdGift.ClientID %>").rows.length;
            var TargetBaseControl = document.getElementById('<%=this.grdGift.ClientID%>');

            var TargetChildControl1 = "ddlBrand";
            // Get the all the control of the type Input in the basse contrl
            var inputList = TargetBaseControl.getElementsByTagName("input");
            // loop thorught the all textboxes

            var cnt = 0;
            var index = '';
            var index1 = '';
            var Count = 0;
            var validation = 0;
            var validationRej = 0;


            for (i = 2; i <= rowscount; i++) {
                if (i.toString().length == 1) {
                    index = cnt.toString() + i.toString();
                }
                else {

                    index = i.toString();
                }
                var chkapp = document.getElementById('grdGift_ctl' + index + '_ddlBrand');

                var chkApprove = document.getElementById('grdGift_ctl' + index + '_chkAppDCR');


                if (chkApprove.checked) 
                {
                    if (chkapp.value == 0) 
                    {
                        if (validation == 0) 
                        {
                            alert('Select Priority');
                            //  $('#TxtSrch').focus();
                            $(chkapp).focus();
                            //                            document.getElementById('grdGift_ctl' + index + '_TextBox1').style.visibility = "visible";
                            //                            document.getElementById('grdGift_ctl' + index + '_txtReason').style.backgroundColor = "#ffdab9";
                        }
//                        else {
                        //                            document.getElementById('grdGift_ctl' + index + '_TextBox1').style.visibility = "hidden";
                        //                            document.getElementById('grdGift_ctl' + index + '_txtReason').style.backgroundColor = "#FFFFFF";
//                        }
                        validation = validation + 1;
                    }
                }
                }
            
            if (validation > 0) {
                return false;
            }
        }
    </script>

<%--
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
      <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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

        $('#btnView').click(function () {
            showModalPopUp();
        });
    }); 
    </script>--%>


     <script type="text/javascript">

         function OpenNewWindow_delay() {

             //   window.open("DoctorBirthday_View.aspx", "List", "scrollbars=true, resizable=yes,width=700,height=500");

             window.open('Speciality_Brand_Map_View.aspx', null, 'height=800, width=600,left=0,top=0, status=no, resizable=yes, scrollbars=yes, toolbar=no,location=no, menubar=no');
             return false;
         }

    </script>


</head>
<body>
    <form id="form1" runat="server">
    <div>
        <ucl:Menu ID="menu1" runat="server" />
        <br />
        <right>
        <table width="100%">  
        <tr>
         <td align="right">
                <asp:Button ID ="btnView" runat="server" CssClass="BUTTON" Text="View" Width="35px" Height="25px" OnClientClick="return OpenNewWindow_delay();" />
                </td>
                <td width="20px"></td>
                 
        </tr>
        </table>
        </right>
        <center>
    <table border="0" cellpadding="3" cellspacing="3">
             <tr>
                <td align="left" class="stylespc">
                    <asp:Label ID="lblSpec" runat="server" SkinID="lblMand" ><span style="color:Red">*</span>Select the Speciality</asp:Label>
                      </td>
                        <td align="left" class="stylespc">    
                    <asp:DropDownList ID="ddlSpcl" runat="server" 
                        SkinID="ddlRequired" >
                    </asp:DropDownList> 
                </td>
            </tr>
             <tr>
               <asp:HiddenField runat="server" ID="bgColor" />

                <td align="left" class="stylespc">
                    <asp:Label ID="lblProd_Cat" runat="server" SkinID="lblMand" ><span style="color:Red">*</span>Select the Product Category</asp:Label>
                      </td>
                        <td align="left" class="stylespc">
                    <asp:DropDownList ID="ddlProd_Cat" runat="server" 
                        SkinID="ddlRequired" >
                    </asp:DropDownList>
              
                    <asp:DropDownList ID="ddlclr" runat="server" 
                        SkinID="ddlRequired" >
                        <asp:ListItem Value="0">#fa2207 - Red</asp:ListItem>
                        <asp:ListItem Value="1">#81ea06 - Green</asp:ListItem>
                    </asp:DropDownList>
<%--
          <asp:TextBox ID="txtColor" SkinID="MandTxtBox" onkeypress="Calendar_enter(event);" Enabled="false"  AutoCompleteType="None" runat="server" />

   <obout:ColorPicker ID="cpBGColor" runat="server"  
      PickButton="False" TargetProperty="style.backgroundColor" OnClientPicked="onBGColorPicked">
   </obout:ColorPicker>--%>
                </td>
                <td>

                </td>
                 <td>

                </td>
                <td>
                <asp:Button ID ="btnGo" runat="server" CssClass="BUTTON" Text="Go" Width="35px" Height="25px"
                onclick="btnGo_Click" />
                </td>
            </tr>

        </table> 

        <br />


            <table width="50%" align="center">
            <tr>


<%--                    <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold;
                    text-transform: capitalize; font-size: 14px; text-align: center;">--%>
                    <td >
                     <asp:Label ID="lblHead" runat="server" 
                        Text="Select the Brand" Font-Underline="True" 
                        Font-Bold="True" BorderStyle="None" Font-Names="Andalus" Font-Size="20px" 
                        Width="367px"></asp:Label>
                </td>
            </tr>
            </table>

    <br />

        <table width="100%" align="center">
        <tbody>
            <tr>
                <td colspan="2" align="center">
                    <asp:GridView ID="grdGift" runat="server" Width="65%" HorizontalAlign="Center" AutoGenerateColumns="false"
                        AllowPaging="false" EmptyDataText="No Records Found" GridLines="None"
                        CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"  OnRowDataBound="grdDCR_RowDataBound"
                        AllowSorting="True" >
                        <HeaderStyle Font-Bold="False" />
                        <PagerStyle CssClass="pgr"></PagerStyle>
                        <SelectedRowStyle BackColor="BurlyWood" />
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <Columns>
                            <asp:TemplateField HeaderText="" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" runat="server" Text="  Select All" onclick="checkAll(this);" />
                                </HeaderTemplate>
                                <ItemStyle Width="60px" />
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkAppDCR" runat="server" onclick="checkapp(this);" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Product Code" HeaderStyle-ForeColor="white" Visible="false"
                                ItemStyle-HorizontalAlign="Left">
                                 <ItemStyle Width="350px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblProductCode" runat="server" Text='<%# Bind("Product_Code_SlNo") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                            </asp:TemplateField>

                              <asp:TemplateField  HeaderText="Brand Code" HeaderStyle-ForeColor="white" Visible="false"
                                ItemStyle-HorizontalAlign="Left">
                                 <ItemStyle Width="350px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblBrndCode" runat="server" Text='<%# Bind("Product_Brd_Code") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                            </asp:TemplateField>


                             <asp:TemplateField  HeaderText="Product Name" HeaderStyle-ForeColor="white"
                                ItemStyle-HorizontalAlign="Left">
                                 <ItemStyle Width="350px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblProductName" runat="server" Text='<%# Bind("Product_Detail_Name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Brand Name" HeaderStyle-ForeColor="white"
                                ItemStyle-HorizontalAlign="Left">
                                 <ItemStyle Width="350px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblBrndName" runat="server" Text='<%# Bind("Product_Brd_Name") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="priority Type" ItemStyle-HorizontalAlign="Left" HeaderStyle-ForeColor="white">
                              <ItemStyle Width="150px" />
                               <ItemTemplate>
                                    <asp:DropDownList ID="ddlBrand" runat="server" SkinID="ddlRequired">
                                      <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                        <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                        <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                        <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                        <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                        <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                        <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                        <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                        <asp:ListItem Text="13" Value="13"></asp:ListItem>
                                        <asp:ListItem Text="14" Value="14"></asp:ListItem>
                                        <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                        <asp:ListItem Text="16" Value="16"></asp:ListItem>
                                        <asp:ListItem Text="17" Value="17"></asp:ListItem>
                                        <asp:ListItem Text="18" Value="18"></asp:ListItem>
                                        <asp:ListItem Text="19" Value="19"></asp:ListItem>
                                        <asp:ListItem Text="20" Value="20"></asp:ListItem>
                                        <asp:ListItem Text="21" Value="21"></asp:ListItem>
                                        <asp:ListItem Text="22" Value="22"></asp:ListItem>
                                        <asp:ListItem Text="23" Value="23"></asp:ListItem>
                                        <asp:ListItem Text="24" Value="24"></asp:ListItem>
                                        <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                         
                                    </asp:DropDownList>

<%--                                    <asp:RequiredFieldValidator ControlToValidate="ddlBrand" ID="RequiredFieldValidator6"
                                            ErrorMessage="*Required" InitialValue="0" runat="server"
                                            Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                     
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                            BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                            VerticalAlign="Middle" />
                    </asp:GridView>
                </td>
            </tr>
        </tbody>
    </table>

    <br />

    <table>
        <tr>
            <td>
                <asp:Button ID="btnSubmit" CssClass="BUTTON" runat="server" Width="70px" Height="25px" Text="Save"
                    onclick="btnSubmit_Click"  OnClientClick="javascript:return validateTextBox();"/>
            </td>
        </tr>
    </table>
      </center>
        <div class="loading" align="center">
            Loading. Please wait.ading. Please wait.<br />
            <br />
            <img src="../Images/loader.gif" alt="" />
        </div>
    </div>
    </form>
</body>
</html>
