<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Coaching_Form.aspx.cs" Inherits="MasterFiles_Options_Coaching_Form" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Coaching Form</title>
   
        <script src="http://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
        <link href="//fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap" rel="stylesheet" />
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link type="text/css" rel="stylesheet" href="//cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/css/bootstrap-select.min.css" />
    <link rel="stylesheet" href="../../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../../assets/css/nice-select.css" />
    <link rel="stylesheet" href="../../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../../assets/css/style.css" />
    <link rel="stylesheet" href="../../../assets/css/responsive.css" />
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script src="../../JsFiles/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>


     <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link type="text/css" rel="stylesheet" href="//cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/css/bootstrap-select.min.css" />
    <link rel="stylesheet" href="../../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../../assets/css/nice-select.css" />
    <link rel="stylesheet" href="../../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../../assets/css/style.css" />
    <link rel="stylesheet" href="../../../assets/css/responsive.css" />
    <script src="../../JsFiles/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script src="//ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script src="//ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
     <link rel="stylesheet" href="//code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css">
  <script src="//code.jquery.com/jquery-3.6.0.js"></script>
  <script src="//code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript">
        var today = new Date();
        var lastDate = new Date(today.getFullYear(), today.getMonth(0) - 1, 31);
        var year = today.getFullYear() - 1;


        var dd = today.getDate();
        var mm = today.getMonth() + 01; //January is 0!
        var yyyy = today.getFullYear();

        var j = jQuery.noConflict();
        j(document).ready(function () {
            j('.FDate').datepicker
            ({
               // minDate: dd + '/' + mm + '/' + yyyy,
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });

            j('.TDate').datepicker
            ({
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });
        });              
    </script>
            <style type="text/css">
            .nice-select .selectpicker {
            display: none;
        }

            .nice-select .selectpicker > span {
                display: none !important;
            }

        div > div.nice-select.selectpicker {
            display: none !important;
        }
      </style>
        <%--<link type="text/css" rel="stylesheet" href="../../css/style.css" />--%>


  <%--  <script type="text/javascript">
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

                var TYear = $('#<%=ddlToYear.ClientID%> :selected').text();
                if (TYear == "---Select---") { alert("Select From Year."); $('#ddlToYear').focus(); return false; }
                var TMonth = $('#<%=ddlToMonth.ClientID%> :selected').text();
                if (TMonth == "---Select---") { alert("Select From Month."); $('#ddlToMonth').focus(); return false; }


                var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                var Year1 = $('#<%=ddlFrmYear.ClientID%> :selected').text();
                var Month1 = $('#ddlFrmMonth').find(":selected").index();
                var Year2 = $('#<%=ddlToYear.ClientID%> :selected').text();
                var Month2 = $('#ddlToMonth').find(":selected").index();

                var mnth = Month1, yr = parseInt(Year1), validate = '', tmp = '';
                if ((Month1 <= Month2 && parseInt(Year1) === parseInt(Year2)) || (parseInt(Year1) < parseInt(Year2) && (Month1 <= Month2 || Month1 >= Month2))) {
                    showModalPopUp(sf_Code, Month1, Year1, Year2, Month2, Name);
                }
                else {
                    alert("Select Valid Month & Year...");
                    return false;
                }
            });
        });
    </script--%>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#testImg").hide();
            $('#linkcheck').click(function () {
                window.setTimeout(function () {
                    $("#testImg").show();
                }, 500);
            })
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
                         <link type="text/css" href="../../css/multiple-select.css" rel="Stylesheet" />

    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
    <script type="text/javascript">
        function btnsave() {
            var table, value,code;
            var grdDataValues = "",grddata="";
            table = $("#<%=grdActivity.ClientID%> tr").length;
            //tbody = table.tBodies[0];
            for (var i = 2; i < table + 1; i=i+1) {
                var num = i <= 9 ? 0 + "" + i + "" : i;
                var mandatory = document.getElementById("grdActivity_ctl" + [num] + "_hdnMandatory").value;

                if (mandatory == "Yes") {

                    var d = $("#grdActivity_ctl" + num + "_lblCap").closest('tr');
                    var Contol_Id = document.getElementById("grdActivity_ctl" + num + "_hdncont_id").value;
                    var Creation_Name = document.getElementById("grdActivity_ctl" + num + "_hiddencreatename").value;
                    if (Contol_Id == "1") {
                        value = d.find("#grdActivity_ctl" + num + "_txt_1").val();
                        code = "0";
                        if (value == "") {
                            alert("Enter Text " + Creation_Name + "")
                            return false;
                        }
                    }
                    else if (Contol_Id == "2") {
                        code = "0";
                        value = d.find("#grdActivity_ctl" + num + "_txt_numeric_2").val();
                                                if (value == "") {
                            alert("Enter Text " + Creation_Name + "")
                        }
                    }
                    else if (Contol_Id == "3") {
                        code = "0";
                        value = d.find("#grdActivity_ctl" + num + "_txtArea_3").val();
                                                if (value == "") {
                                                    alert("Enter Text " + Creation_Name + "")
                                                    return false;
                        }
                    }
                    else if (Contol_Id == "4") {
                        code = "0";
                        value = d.find("#grdActivity_ctl" + num + "_txtDate_4").val();
                                                if (value == "") {
                                                    alert("select Date " + Creation_Name + "")
                                                    return false;
                        }
                    }
                    else if (Contol_Id == "5") {
                        var t1 = d.find("#grdActivity_ctl" + num + "_txtDate_5").val();
                        var t2 = d.find("#grdActivity_ctl" + num + "_txtDate2_5").val();
                        value = t1 + "-" + t2;
                       code = "0";
                        if (t1 == "" || t2 == "")
                        {
                            alert("select " + t1 + " and " + t2 + "")
                            return false;
                        }
                        
                    }
                    else if (Contol_Id == "6") {
                        code = d.find("#grdActivity_ctl" + num + "_ddlsingle6 :selected").val();
                       value  = d.find("#grdActivity_ctl" + num + "_ddlsingle6 :selected").text();
                         if (value == "") {
                             alert("select " + Creation_Name + "")
                             return false;
                        }
                    }
                    else if (Contol_Id == "7") {
                        //var options = d.find("#grdActivity_ctl" + num + "_listbox_Multiple").selectedOptions;
                        var options = document.getElementById('grdActivity_ctl' + num + '_listbox_Multiple').selectedOptions
                        var values = Array.from(options).map(({ value }) => value);
                        var Codes = Array.from(options).map(({ text }) => text);
                  var val = '';
                  for (var j = 0; j < values.length; j++) {
                  val = val + values[j] + ',';
                  }
                  var code1 = '';
                  for (var m = 0; m < Codes.length; m++) {
                      code1 = code1 + Codes[m] + ',';
                  }
                  value =code1 ;
                  code = val;
                         if (value == "") {
                             alert("select " + Creation_Name + "")
                             return false;
                        }
       
                         
                    }
                    else if (Contol_Id == "8") {
                        value = d.find("#grdActivity_ctl" + num + "_ddlcustomizedtablesingle_8 :selected").text();
                        code = d.find("#grdActivity_ctl" + num + "_ddlcustomizedtablesingle_8 :selected").val();
                             if (value == '---Select---') {
                             alert("select " + Creation_Name + "")
                             return false;
                        }
                    }
                    else if (Contol_Id == "9") {
                        var options = document.getElementById('grdActivity_ctl' + num + '_ddlcustomizedtablemultiple_9').selectedOptions
                  //var options = d.find("#grdActivity_ctl" + num + "_ddlcustomizedtablemultiple_9").selectedOptions;
                  var values = Array.from(options).map(({ value }) => value);
                  var val = '';
                  for (var k = 0; k < values.length; k++) {
                  val = val + values[k] + ',';
                        }
                        value = val;
                         if (value == "") {
                             alert("select " + Creation_Name + "")
                             return false;
                        }
                     code = "0";
                    }
                     else if (Contol_Id == "0") {
                        var options = "";
                        var value = "";
                     code = "0";
                    }
                    grdDataValues = grdDataValues =="NaN" ? "0" : grdDataValues + value + '$';
                    grddata = grddata == "NaN" ? "0" : grddata + code + '$';

                    document.getElementById("Hiddenfield1").value = grddata;
                    document.getElementById("hiddenvalue").value = grdDataValues;
                }
                else {
                                        var d = $("#grdActivity_ctl" + num + "_lblCap").closest('tr');
                    var Contol_Id = document.getElementById("grdActivity_ctl" + num + "_hdncont_id").value;
                    var Creation_Name = document.getElementById("grdActivity_ctl" + num + "_hiddencreatename").value;
                    if (Contol_Id == "1") {
                        value = d.find("#grdActivity_ctl" + num + "_txt_1").val();
                        code = "0";
                    }
                    else if (Contol_Id == "2") {
                        value = d.find("#grdActivity_ctl" + num + "_txt_numeric_2").val();
                       code = "0";
                    }
                    else if (Contol_Id == "3") {
                        value = d.find("#grdActivity_ctl" + num + "_txtArea_3").val();
                    }
                    else if (Contol_Id == "4") {
                        value = d.find("#grdActivity_ctl" + num + "_txtDate_4").val();
                       code = "0";

                    }
                    else if (Contol_Id == "5") {
                        var t1 = d.find("#grdActivity_ctl" + num + "_txtDate_5").val();
                        var t2 = d.find("#grdActivity_ctl" + num + "_txtDate2_5").val();
                        value = t1 + "-" + t2;
                       code = "0";
                    }
                    else if (Contol_Id == "6") {
					code = d.find("#grdActivity_ctl" + num + "_ddlsingle6 :selected").val();
                        value = d.find("#grdActivity_ctl" + num + "_ddlsingle6 :selected").text();
                        
                    }
                    else if (Contol_Id == "7") {
                        //var options = d.find("#grdActivity_ctl" + num + "_listbox_Multiple").selectedOptions;
                        var options = document.getElementById('grdActivity_ctl' + num + '_listbox_Multiple').selectedOptions
                        var values = Array.from(options).map(({ value }) => value);
                        var Codes = Array.from(options).map(({ text }) => text);
                  var val = '';
                  for (var l = 0; l < values.length; l++) {
                  val = val + values[l] + ',';
                        }
                        var code1 = '';
                                         for (var m = 0; m < Codes.length; m++) {
                  code1 = code1 + Codes[m] + ',';
                        }
                          code = code1;
                        value = val;
                           
                    }
                    else if (Contol_Id == "8") {
                        value = d.find("#grdActivity_ctl" + num + "_ddlcustomizedtablesingle_8 :selected").text();
                        code = d.find("#grdActivity_ctl" + num + "_ddlcustomizedtablesingle_8 :selected").val();
                        if (value == '---Select---') {
                            alert("select " + Creation_Name + "")
                        }
                    }
                    else if (Contol_Id == "9") {
                        var options = document.getElementById('grdActivity_ctl' + num + '_ddlcustomizedtablemultiple_9').selectedOptions
                  //var options = d.find("#grdActivity_ctl" + num + "_ddlcustomizedtablemultiple_9").selectedOptions;
                        var values = Array.from(options).map(({ value }) => value);
                          var Codes = Array.from(options).map(({ text }) => text);
                  var val = '';
                  for (var n = 0; n < values.length; n++) {
                  val = val + values[n] + ',';
                        }
                                                var code1 = '';
                                         for (var o = 0; o < Codes.length; o++) {
                  code1 = code1 + Codes[o] + ',';
                        }
                          code = code1;
                          value = val;
                        
                    }
                    else if (Contol_Id == "0") {
                        var options = "";
                        var value = "";
                     code = "0";
                    }
                    grdDataValues = grdDataValues == "NaN" ? "0" : grdDataValues + value + '$';
                    grddata = grddata == "NaN" ? "0" : grddata + code + '$';

                    document.getElementById("Hiddenfield1").value = grddata;
                    document.getElementById("hiddenvalue").value = grdDataValues;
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

            <%--<h2 class="text-center">Coachin Form</h2>--%>
            <div>
<%--       <asp:ToolkitScriptManager id="aj" runat="server"></asp:ToolkitScriptManager>--%>
        <br />
    <center>
    <asp:Label ID="lblact" runat="server" Text="" Font-Bold="true"  Font-Size="18px" ></asp:Label>
    </center>
<br />
    <center>
<div class="container home-section-main-body position-relative clearfix">
 <div class="row justify-content-center">
 <div class="col-lg-11">
            <asp:GridView ID="grdActivity" runat="server" Width="100%" HorizontalAlign="Center" GridLines="None" 
             AutoGenerateColumns="false" CssClass="table" AlternatingRowStyle-CssClass="alt" EmptyDataText="No Records Found" 
           OnRowCreated="grdActivity_RowCreated" Visible="false"
            >
            <HeaderStyle Font-Bold="False" />
            <SelectedRowStyle BackColor="BurlyWood" />
            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
            <Columns>
               
                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="20" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                    <ItemTemplate>
                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Create_Id" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblCreate" runat="server" Text='<%#Eval("Creation_Id")%>'></asp:Label>
                        
                    </ItemTemplate>
                </asp:TemplateField>
                 
              <asp:TemplateField HeaderText="Control id"  ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblcont_id" runat="server" Text='<%# Bind("Control_Id") %>'></asp:Label>
                        
                    </ItemTemplate>
                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Control" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblMode" runat="server" Text='<%# Bind("Control_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Parameter" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblAct_Name" runat="server" Text='<%# Bind("Control_Para") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="true" ItemStyle-Width="200" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large" >
                    <ItemTemplate>
                        <asp:hiddenfield ID="hdncont_id" runat="server" value='<%# Bind("Control_Id") %>'></asp:hiddenfield>
                        <asp:hiddenfield ID="hiddencreate" runat="server" value='<%#Eval("Creation_Id")%>'></asp:hiddenfield>
                        <asp:hiddenfield ID="hiddencreatename" runat="server" value='<%#Eval("Caption_Name")%>'></asp:hiddenfield>
                        <asp:Label ID="lblCap" runat="server" Text='<%# Bind("Caption_Name_New") %>'></asp:Label>
                        <asp:hiddenfield ID="hdnMandatory" runat="server" value='<%# Bind("Mandatory") %>'></asp:hiddenfield>
                    </ItemTemplate>
                </asp:TemplateField>
          <%--   <asp:TemplateField HeaderText="Mandator" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="true" ItemStyle-Width="200" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large"  >
                    <ItemTemplate>
                        <asp:label ID="lblMandatory" runat="server" Text='<%# Bind("Mandatory") %>'></asp:label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                  <asp:TemplateField HeaderText="Coaching" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                <ControlStyle Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small" ForeColor="darkblue" />
                <ItemStyle BorderColor="LightGray" BorderStyle="Solid" BorderWidth="1px" Font-Bold="False"
                    ForeColor="darkblue" />
                <ItemTemplate>
                 
                    <asp:Panel ID="pnlView" runat="server">
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
                
            </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>
     </div>
     </div>
    </div>
        
        <center>
        <asp:Button runat="server" ID="btnsumbit" CssClass="savebutton" OnClick="btnsumbit_Click" OnClientClick="return btnsave();" Text="Save"/>
                                    <asp:hiddenfield ID="hiddenvalue" runat="server" value=""></asp:hiddenfield>
            <asp:hiddenfield ID="Hiddenfield1" runat="server" value=""></asp:hiddenfield>
            </center>
      
    </center>
    </div>
            <br />
            <br />
        </div>
        <link type="text/css" href="../../css/multiple-select.css" rel="Stylesheet" />

        <script type="text/javascript" src="../../JsFiles/multiple-select_2.js"></script>
        <script type="text/javascript">

            $('[id*=listbox_Multiple]').multipleSelect(
                {
                    enableFiltering: true,
                    maxHeight: 250,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: true,
                    buttonWidth: '150px'
                });
            $('[id*=ddlcustomizedtablemultiple_9]').multipleSelect(
                {
                    enableFiltering: true,
                    maxHeight: 250,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: true,
                    buttonWidth: '150px'
                });

        </script>

                      <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>

        <script type="text/javascript" src="//cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/js/bootstrap-select.min.js"></script>
        <link type="text/css" rel="stylesheet" href="//cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/css/bootstrap-select.min.css" />
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>

    
</body>
</html>
