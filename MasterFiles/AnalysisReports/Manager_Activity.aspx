<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Manager_Activity.aspx.cs"
    Inherits="MasterFiles_AnalysisReports_Manager_Activity" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manager Activity</title>
    <style type="text/css">
        .padding
        {
            padding: 3px;
        }
        .chkboxLocation label
        {
            padding-left: 5px;
        }
        td.stylespc
        {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>
    <script type="text/javascript">
        var popUpObj;

        function showModalPopUp(sfcode, fmon, fyr, tyear, tmonth, sf_name, vacant, Chk1) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("rpt_Manager_Activity.aspx?sf_code=" + sfcode + "&Frm_Month=" + fmon + "&vacant=" + vacant + "&Frm_year=" + fyr + " &To_year=" + tyear + " &To_Month=" + tmonth + " &sf_name=" + sf_name + "&Chk1=" + Chk1,
    "ModalPopUp",
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=800," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
            popUpObj.focus();
            // LoadModalDiv();
        }
    </script>
     <script type="text/javascript">
        var popUpObj;

        function showModalPopUp_Dt(sfcode, fmon, fyr, tyear, tmonth, sf_name, vacant, Frmdate, Todate, Chk1) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("rpt_Manager_Activity.aspx?sf_code=" + sfcode + "&Frm_Month=" + fmon + "&vacant=" + vacant + "&Frm_year=" + fyr + " &To_year=" + tyear + " &To_Month=" + tmonth + " &sf_name=" + sf_name+ "&Frmdate=" + Frmdate + "&Todate=" + Todate + "&Chk1=" + Chk1,
    "ModalPopUp",
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=800," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
            popUpObj.focus();
            // LoadModalDiv();
        }
    </script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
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

            $('#btnSubmit').click(function () {

                var Name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (Name == "---Select---") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
                var FYear = $('#<%=ddlFrmYear.ClientID%> :selected').text();
                if (FYear == "---Select---") { alert("Select From Year."); $('#ddlFrmYear').focus(); return false; }
                var FMonth = $('#<%=ddlFrmMonth.ClientID%> :selected').text();
                if (FMonth == "---Select---") { alert("Select From Month."); $('#ddlFrmMonth').focus(); return false; }

                var vacant = 0;
                if ($("#chkdate").is(':checked')) {
                    var vacant = 1;
                }


                var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                var Year1 = $('#<%=ddlFrmYear.ClientID%> :selected').text();
                var Month1 = $('#ddlFrmMonth').find(":selected").index();

                var Year2 = $('#<%=ddlFrmYear.ClientID%> :selected').text();
                var Month2 = $('#ddlFrmMonth').find(":selected").index();


                if (Chkvalue.checked) {
                    if ($("#txtEffFrom").val() == "") { alert("Select From date."); $('#txtEffFrom').focus(); return false; }
                    if ($("#txtEffTo").val() == "") { alert("Select To date."); $('#txtEffTo').focus(); return false; }
                    var Frmdate = document.getElementById('<%=txtEffFrom.ClientID%>').value;
                    var Todate = document.getElementById('<%=txtEffTo.ClientID%>').value;
                    showModalPopUp_Dt(sf_Code, Month1, Year1, Year2, Month2, Name, vacant, Frmdate, Todate, 1);
                }
                else {

                    var mnth = Month1, yr = parseInt(Year1), validate = '', tmp = '';
                    if ((Month1 <= Month2 && parseInt(Year1) === parseInt(Year2)) || (parseInt(Year1) < parseInt(Year2) && (Month1 <= Month2 || Month1 >= Month2))) {

                        showModalPopUp(sf_Code, Month1, Year1, Year2, Month2, Name, vacant,0);
                    }
                    else {
                        alert("Select Valid Month & Year...");
                        return false;
                    }
                }
                
            });
        }); 
    </script>
    <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtNew]');
            var $ddl = $('select[id$=ddlFieldForce]');
            var $items = $('select[id$=ddlFieldForce] option');

            $txt.on('keyup', function () {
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
        <script src="https://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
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
            setTimeout(function () { $('#ui-datepicker-div').addClass('notranslate'); }, 3000);

            j('.DOBDate').datepicker
                ({
                    minDate: dd + '/' + mm + '/' + yyyy,
                    //                minDate: new Date(year, 11, 1),
                    //                maxDate: new Date(year, 11, 31),

                    dateFormat: 'dd/mm/yy'
                    //                yearRange: "2010:2017",
                });

            j('.DOBfROMDate').datepicker
                ({
                    //                minDate: new Date(year, 11, 1),
                    //                maxDate: new Date(year, 11, 31),

                    dateFormat: 'dd/mm/yy'
                    //                yearRange: "2010:2017",
                });
        });


    </script>
    <script type="text/javascript" language="javascript">
        var j = jQuery.noConflict();

        j(document).ready(function () {
            var month = parseInt(j('#<%= ddlFrmMonth.ClientID %>').val(), 10);
            var year = parseInt(j('#<%= ddlFrmYear.ClientID %>').val(), 10);

            if (month > 0 && year > 0) {
                // Months in datepicker are 0-indexed
                var minDate = new Date(year, month - 1, 1);
                var maxDate = new Date(year, month, 0); // Last day of the selected month

                j('.DOBDate').datepicker('option', {
                    minDate: minDate,
                    maxDate: maxDate
                });

                j('.DOBfROMDate').datepicker('option', {
                    minDate: minDate,
                    maxDate: maxDate
                });

            }
            // Function to update the datepicker based on dropdown selections
            function updateDatepicker() {
                var month = parseInt(j('#<%= ddlFrmMonth.ClientID %>').val(), 10);
            var year = parseInt(j('#<%= ddlFrmYear.ClientID %>').val(), 10);
                
            if (month > 0 && year > 0) {
                // Months in datepicker are 0-indexed
                var minDate = new Date(year, month - 1, 1);
                var maxDate = new Date(year, month, 0); // Last day of the selected month

                j('.DOBDate').datepicker('option', {
                    minDate: minDate,
                    maxDate: maxDate
                });

                j('.DOBfROMDate').datepicker('option', {
                    minDate: minDate,
                    maxDate: maxDate
                });
               
            }
        }
           <%-- j('#<%= btngo.ClientID %>').click(function (event) {
                updateDatepicker();
                event.preventDefault(); // Prevent the default form submission behavior
            });--%>
        // Attach change event handlers
        j('#<%= ddlFrmMonth.ClientID %>').change(updateDatepicker);
        j('#<%= ddlFrmYear.ClientID %>').change(updateDatepicker); 
    });
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="Divid" runat="server">
        </div>
        <br />
        <center>
            <table>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblFilter" runat="server" Text="Filed Force Name" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                    <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                             ToolTip="Enter Text Here"></asp:TextBox>
                        <asp:DropDownList ID="ddlFieldForce" runat="server" Width="200px" SkinID="ddlRequired">
                            <%--     <asp:ListItem Selected="True">---Select---</asp:ListItem>--%>
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblFrmMoth" runat="server" Text="Month" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlFrmMonth" runat="server" SkinID="ddlRequired">
                            <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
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
                        
                        </td>
                </tr>
                
                <tr>
                <td align="left" class="stylespc">
                        <asp:Label ID="Label2" runat="server" SkinID="lblMand" Text="Year"></asp:Label>
                        </td>
                           <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlFrmYear" runat="server" SkinID="ddlRequired">
                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                        </asp:DropDownList>
                     </td>
                </tr>
                <%--<tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="Label4" runat="server" SkinID="lblMand" Text="To Month"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlToMonth" runat="server" SkinID="ddlRequired">
                            <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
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
                        <asp:Label ID="lblToYear" runat="server" Text="To Year" SkinID="lblMand"></asp:Label>
                        <span style="margin-left: 14px"></span>
                        <asp:DropDownList ID="ddlToYear" runat="server" SkinID="ddlRequired">
                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>--%>
                 <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblfrom" runat="server" SkinID="lblMand" Text="From Date" Visible="false"></asp:Label>
                        </td>

                        <td align="left" class="stylespc">
                           <asp:TextBox ID="txtEffFrom"  runat="server" SkinID="MandTxtBox"  Visible="false" CssClass="DOBfROMDate"
                        onkeypress="Calendar_enter(event);" onfocus="this.style.backgroundColor='#E0EE9D'"
                        TabIndex="7" onblur="this.style.backgroundColor='White'" />
                            
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblto" runat="server" SkinID="lblMand" Text="To Date"  Visible="false"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                               <asp:TextBox ID="txtEffTo"  runat="server" SkinID="MandTxtBox"  Visible="false" CssClass="DOBfROMDate"
                        onkeypress="Calendar_enter(event);" onfocus="this.style.backgroundColor='#E0EE9D'"
                        TabIndex="7" onblur="this.style.backgroundColor='White'" />
                        </td>
                    </tr>
               <tr>

                <td>
                  <asp:CheckBox ID="chkdate" Text="Without Vacant"  runat="server" />
                  </td>
                </tr>
             <tr>
                        <td>
                            <asp:CheckBox ID="Chkvalue" runat="server" Text=" DateWise"  OnCheckedChanged="Chkvalue_OnCheckedChanged" AutoPostBack="true" />
                        </td>
                    </tr>
            
            </table>
            <br />
            <asp:Button ID="btnSubmit" runat="server" Width="70px" Height="25px" Text="View"
                BackColor="LightBlue" />
            <%--     &nbsp
            <asp:Button ID="btnClear" runat="server" Width="70px" Height="25px" Text="Clear"
                CssClass="btnnew" OnClick="btnClear_Click" />--%>
        </center>
    </div>
    </form>
</body>
</html>
