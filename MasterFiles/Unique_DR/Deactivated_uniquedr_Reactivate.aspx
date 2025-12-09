<%@ Page Language="C#" AutoEventWireup="true"CodeFile="Deactivated_uniquedr_Reactivate.aspx.cs"Inherits="MasterFiles_Unique_DR_Deactivated_uniquedr_Reactivate" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="Select/select2.css" rel="stylesheet" />
    <script src="Select/select2.js"></script>

    <script language="javascript" type="text/javascript">
        function Focus(objname, waterMarkText) {
            obj = document.getElementById(objname);
            obj.value = "";
            obj.style.background = "#F0F8FF";
            obj.style.fontWeight = "normal";
            if (obj.value == waterMarkText) {
                obj.value = "";
                obj.className = "WaterMarkedTextBox";
                if (obj.value == "User Name" || obj.value == "" || obj.value == null) {
                    obj.style.color = "gray";
                }
            }
        }
        function Blur(objname, waterMarkText) {
            obj = document.getElementById(objname);
            if (obj.value == "") {
                obj.value = waterMarkText;
                obj.className = "WaterMarkedTextBox";
                obj.style.color = "gray";
                obj.style.size = "12px";
            }

        }
        function confirm_meth() {
            if (confirm("Do you want to Deactivate to Reactive!!Click 'YES'") == true) {
                // location.href = "MasterFiles/Unique_DR/uniquedr_inprogres.aspx"
               // url = "uniquedr_inprogres.aspx";
               // window.location.href = "MasterFiles/Unique_DR/uniquedr_inprogres.aspx";
                // alert("success");
                showModalPopUp();
            }
            else {
                //alert("failure");
                return;

            }
        }
        function showModalPopUp() {
            url = "uniquedr_inprogres.aspx";
            var randomnumber = Math.floor((Math.random() * 100) + 1);
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open(url,
                "ModalPopUp" + randomnumber,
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
            $(popUpObj.document.body).ready(function () {
                var ImgSrc = "https://s3.postimg.org/h5u7rfuvn/08_spinner.gif"
                $(popUpObj.document.body).append('<div><p style="color:blue;margin-top:10%;margin-left:40%;">Loading Please Wait....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:310px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });

        }
        //        function Minimum(obj, min) {
        //            if (obj.value.length < min) {
        //                alert('Please Enter Minimum 6 Characters');
        //                obj.value = "";
        //                obj.className = "WaterMarkedTextBox1";
        //            }
        //        }
    </script>
    <style>
        body {
            margin: 0;
        }

        ul {
            list-style-type: none;
            margin: 0;
            padding: 0;
            background-color: #f1f1f1;
            position: fixed;
            height: 100%;
            overflow: auto;
        }

        li a {
            display: block;
            color: #000;
            padding: 8px 16px;
            text-decoration: none;
        }

            li a.active {
                background-color: #04AA6D;
                color: white;
            }

            li a:hover:not(.active) {
                background-color: #555;
                color: white;
            }
    </style>
    <style type="text/css">
        .aclass {
            border: 1px solid lighgray;
        }

        .aclass {
            width: 50%;
        }

            .aclass tr td {
                background: White;
                font-weight: bold;
                color: Black;
                border: 1px solid black;
                border-collapse: collapse;
            }

            .aclass th {
                border: 1px solid black;
                border-collapse: collapse;
                background: LightBlue;
            }

        .lbl {
            color: Red;
        }


        .space {
            padding: 6px 6px;
        }

        .sp {
            padding-left: 11px;
        }

        .style6 {
            padding: 3px 3px;
            height: 28px;
        }

        .marRight {
            margin-right: 35px;
        }

        .boxshadow {
            -moz-box-shadow: 3px 3px 5px #535353;
            -webkit-box-shadow: 3px 3px 5px #535353;
            box-shadow: 3px 3px 5px #535353;
        }

        .roundbox {
            -moz-border-radius: 6px 6px 6px 6px;
            -webkit-border-radius: 6px;
            border-radius: 6px 6px 6px 6px;
        }

        .grd {
            border: 1;
            border-color: Black;
        }

        .roundbox-top {
            -moz-border-radius: 6px 6px 0 0;
            -webkit-border-radius: 6px 6px 0 0;
            border-radius: 6px 6px 0 0;
        }

        .roundbox-bottom {
            -moz-border-radius: 0 0 6px 6px;
            -webkit-border-radius: 0 0 6px 6px;
            border-radius: 0 0 6px 6px;
        }
    </style>
    <style type="text/css">
        .WaterMarkedTextBox {
            height: 16px;
            line-height: 25px;
            width: 268px;
            padding: 2px 2 2 2px;
            border: 1px solid #BEBEBE;
            background-color: #F0F8FF;
            color: gray;
            font-size: 8pt;
            text-align: center;
        }

        .WaterMarkedTextBox1 {
            height: 16px;
            width: 268px;
            padding: 2px 2 2 2px;
            border: 1px solid #BEBEBE;
            background-color: #F0F8FF;
            color: Red;
            font-size: 8pt;
            text-align: center;
        }

        td.stylespc {
            padding-bottom: 10px;
            padding-right: 10px;
        }
           .gridview1 a
        {
            margin: auto 1%;
            border-style: none;
            border-radius: 50%;
            background-color: #444;
            padding: 5px 7px 5px 7px;
            color: #fff;
            text-decoration: none;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
        }
        .gridview1 a:hover
        {
            background-color: #1e8d12;
            color: #fff;
        }
        .gridview1 td
        {
            border-style: none;
        }
        .gridview1 span
        {
            background-color: #ae2676;
            color: #fff;
            -o-box-shadow: 1px 1px 1px #111;
            -moz-box-shadow: 1px 1px 1px #111;
            -webkit-box-shadow: 1px 1px 1px #111;
            box-shadow: 1px 1px 1px #111;
            border-radius: 50%;
            padding: 5px 7px 5px 7px;
        }
        .mGridImg1
        {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }
        .mGridImg1 td
        {
            padding: 2px;
            border-color: Black;
            background: F2F1ED;
            font-size: small;
            font-family: Calibri;
            
            border-left: solid 1px Black;
            border-right: solid 1px Black;
            border-top: solid 1px Black;
            border-bottom: solid 1px Black;
        }
        
        .mGridImg1 th
        {
            padding: 4px 2px;
            color: white;
            background: #336699;
            border-color: Black;
            border-left: solid 1px Black;
            border-right: solid 1px Black;
            border-top: solid 1px Black;
            border-bottom: solid 1px Black;
            font-weight: normal;
            font-size: small;
            font-family: Calibri;
        }
        .mGridImg1 .pgr
        {
            background: #336699;
        }
        .mGridImg1 .pgr table
        {
            margin: 5px 0;
        }
        .mGridImg1 .pgr td
        {
            border-width: 0;
            text-align: left;
            padding: 0 6px;
            border-left: solid 1px #666;
            font-weight: bold;
            color: Red;
            line-height: 12px;
        }
        .mGridImg1 .pgr a
        {
            color: White;
            text-decoration: none;
        }
        .mGridImg1 .pgr a:hover
        {
            color: #000;
            text-decoration: none;
        }
    </style>
    <script language="javascript" type="text/javascript">

        function isNumber(ev) {
            if (ev.type === "paste" || ev.type === "drop") {
                var textContent = (ev.type === "paste" ? ev.clipboardData : ev.dataTransfer).getData('text');
                return !isNaN(textContent) && textContent.indexOf(".") === -1;
            } else if (ev.type === "keydown") {
                if (ev.ctrlKey || ev.metaKey) {
                    return true
                };
                var keysToAllow = [8, 46, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57];
                return keysToAllow.indexOf(ev.keyCode) > -1;
            } else {
                return true
            }
        }

    </script>
           <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>

    <script type="text/javascript">
       

        $(document).ready(function () {
            //   $('input:text:first').focus();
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
                            $('#btnSearch').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnSearch').click(function () {
                //var txt = document.getElementById("txtDoctor");
                if ($("#txtDoctor").val() == "Doctor Name" && $("#txtunique").val() == "Unique No" && $("#txtMob").val() == "Mobile" && $("#ddlspec").val() == "Speciality" && $("#cboCountry").val() == "Patch" && $("#ddlstate").val() == "State" && $("#ddldiv").val() == "Division" && $("#ddlHQ").val() == "HQ") {
                    alert("Select any One"); $('#txtDoctor').focus(); return false;
                }

                //if ($("#txtDoctor").val().length < 5) {

                //    alert("Please Enter Minimum 5 Characters"); $('#txtDoctor').focus(); return false;
                //}
            });
        });

    </script>
    <script type="text/javascript">
        function nospaces(t) {
            if (t.value.match(/\s/g)) {
                t.value = t.value.replace(/\s/g, '');
            }
        }
    </script>
      <script type="text/javascript">
        function openWindow(C_Doctor_Code, type) {
            var mrcode = $("#hdnSfCode").val();
            var mode = $("#hdnMode").val();
            //   window.open('Common_Doctor_Updation_FDC.aspx?Code=' + code, 'open_window', ' width=640, height=480, left=0, top=0');
            var popUpObj;
            //  var randomnumber = Math.floor((Math.random() * 100) + 1);

            //popUpObj = window.open("VisitDetailsReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("Unique_DR_Updation_View.aspx?C_Doctor_Code=" + C_Doctor_Code,
            //"ModalPopUp" + randomnumber,
      "ModalPopUp",
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=1500," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
            popUpObj.focus();
            //
            $(popUpObj.document.body).ready(function () {
                var ImgSrc = "https://s3.postimg.org/d8ztbxaub/loading14.gif"
                // var ImgSrc = "https://s3.postimg.org/x2mwp52dv/loading1.gif"
                $(popUpObj.document.body).append('<div><p style="color:orange;">Loading Please Wait.....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:350px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });
        }
       


    </script>
</head>

<body>
    <form id="form1" runat="server">
        <div>

            <ul>
                <%--<li id="user" runat="server"><a href="User_Creation.aspx">User Creation</a></li>
                <li><a class="active" href="Unique_DR_Updation.aspx">Dr Updation</a></li>
                <li><a href="Unique_DR_Dump.aspx">Dr list Download</a></li>
                <li><a href="../../../Index.aspx">Logout</a></li>--%>
            </ul>

            <div style="margin-left: 15%">
                <center>
           
   <h4 id="d" runat="server" style="color:red"> DEACTIVATE UNIQUE DOCTOR-REACTIVATE</h4>
             
            <center>
               
                <div class="roundbox boxshadow" style="width: 90%; border: solid 2px steelblue;">
                    <div class="gridheaderleft" style="background: pink;height:30px; color: Black">
                        Search By <span style="float: right">
                            <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" BackColor="LightBlue"
                                Text="Search" Width="60px" Height="25px"></asp:Button>
                            <asp:Button ID="btnClear" OnClick="btnClear_Click" runat="server" BackColor="LightGreen"
                                Text="Clear" Width="60px" Height="25px"></asp:Button>
                        </span>
                    </div>
                    <div class="boxcontenttext" style="background: White;">
                        <div id="pnlPreviewSurveyData">
                            <br />
                            <table>
                                <tr>
                                    <td align="left" class="stylespc">
                                        <asp:TextBox ID="txtDoctor" runat="server" BorderColor="BlueViolet" onfocus="Focus(this.id,'Doctor Name')"
                                            onblur="Blur(this.id,'Doctor Name');" Width="220px" Height="30px" Font-Names="verdana"
                                            Font-Size="12px" CssClass="WaterMarkedTextBox" Text="Doctor Name"></asp:TextBox>
                                    </td>
                                    <td align="left" class="stylespc">
                                        <asp:TextBox ID="txtunique" runat="server" BorderColor="BlueViolet" onfocus="Focus(this.id,'Unique No')"
                                            onblur="Blur(this.id,'Unique No')" Width="220px" Height="30px" Font-Names="verdana"
                                            Font-Size="12px" CssClass="WaterMarkedTextBox" Text="Unique No"></asp:TextBox>
                                    </td>
                                     <td align="left" class="stylespc">
                                        <asp:TextBox ID="txtMob" runat="server" BorderColor="BlueViolet" onfocus="Focus(this.id,'Mobile')"
                                            onblur="Blur(this.id,'Mobile')" Width="220px" Height="30px" onkeypress="fnAllowNumeric(event);"
                                            CssClass="WaterMarkedTextBox" Font-Names="verdana" Font-Size="12px" MaxLength="10"
                                            Text="Mobile"></asp:TextBox>
                                    </td>

                                      <td align="left" class="stylespc">
                                        <asp:DropDownList runat="server" ID="ddlHQ" onblur="Blur(this.id,'HQ')" onfocus="Focus(this.id,'HQ')"
                                           Style="width: 230px; ">
                                        </asp:DropDownList>
                                    </td>
                                   
                                </tr>
                                <tr>
                                  
                                    <td align="left" class="stylespc">
                                        <asp:DropDownList runat="server" ID="ddlspec" onblur="Blur(this.id,'Speciality')" onfocus="Focus(this.id,'Speciality')"
                                           Style="width: 230px; ">
                                             <asp:ListItem Value="Speciality">Speciality</asp:ListItem>
                                                            <asp:ListItem Value="GP MBBS">GP MBBS</asp:ListItem>
<asp:ListItem Value="GP NON MBBS">GP NON MBBS</asp:ListItem>
<asp:ListItem Value="GASTROENTEROLOGIST">GASTROENTEROLOGIST</asp:ListItem>
<asp:ListItem Value="CONSULTING  PHYSICIAN">CONSULTING  PHYSICIAN</asp:ListItem>
<asp:ListItem Value="SURGEON">SURGEON</asp:ListItem>
<asp:ListItem Value="GYNECOLOGIST">GYNECOLOGIST</asp:ListItem>
<asp:ListItem Value="PEDIATRICIAN">PEDIATRICIAN</asp:ListItem>
<asp:ListItem Value="ENT">ENT</asp:ListItem>
<asp:ListItem Value="ORTHOPAEDIC">ORTHOPAEDIC</asp:ListItem>
<asp:ListItem Value="RHEUMATOLOGIST">RHEUMATOLOGIST</asp:ListItem>
<asp:ListItem Value="NEUROLOGIST">NEUROLOGIST</asp:ListItem>
<asp:ListItem Value="DENTIST">DENTIST</asp:ListItem>
<%--<asp:ListItem Value="PHYSICIAN">PHYSICIAN</asp:ListItem>--%>
<asp:ListItem Value="DIABETOLOGIST">DIABETOLOGIST</asp:ListItem>
<asp:ListItem Value="ENDOCRINOLOGIST">ENDOCRINOLOGIST</asp:ListItem>
<asp:ListItem Value="CARDIOLOGIST">CARDIOLOGIST</asp:ListItem>
<asp:ListItem Value="NEPHROLOGIST">NEPHROLOGIST</asp:ListItem>
<asp:ListItem Value="CHEST PHYSICIAN (PULMONOLOGIST)">CHEST PHYSICIAN (PULMONOLOGIST)</asp:ListItem>
<asp:ListItem Value="DERMATOLOGIST">DERMATOLOGIST</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>

                                     <td align="left" class="stylespc">
                                      
                                        <asp:DropDownList runat="server" ID="cboCountry" onblur="Blur(this.id,'Patch')" onfocus="Focus(this.id,'Patch')"
                                           Style="width: 230px;">
                                        </asp:DropDownList>
                                    </td>
                                  
                                    <td align="left" class="stylespc">
                                       
                                       <asp:DropDownList runat="server" ID="ddlstate" onblur="Blur(this.id,'State')" onfocus="Focus(this.id,'State')"
                                           Style="width: 230px;">
                                        </asp:DropDownList>
                                    </td>
                                     <td align="left" class="stylespc">
                                       
                                       <asp:DropDownList runat="server" ID="ddldiv" onblur="Blur(this.id,'Division')" onfocus="Focus(this.id,'Division')"
                                           Style="width: 230px;">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                             
                            </table>
                            <br />
                        </div>
                    </div>
                </div>
               
            </center>
            <br />
            <center>
            <table width="100%" align="center">
                    <tbody>
                        <tr>
                            <td align="center">
                                <asp:HiddenField runat="server" ID="hdnSfCode" />
                                <asp:HiddenField runat="server" ID="hdnMode" />
                                <asp:GridView ID="grdDoctor" runat="server" Width="85%" HorizontalAlign="Center"
                                    EmptyDataText="No Records Found" AutoGenerateColumns="false" GridLines="None"
                                    OnPageIndexChanging="grdDoctor_PageIndexChanging" AllowPaging="true" CssClass="mGridImg1"
                                    AlternatingRowStyle-CssClass="alt" AllowSorting="True" PageSize="20" onrowcommand="grdProduct_RowCommand">
                                    <PagerStyle CssClass="mGridImg1"></PagerStyle>
                                    <HeaderStyle Font-Bold="False" />
                                    <SelectedRowStyle BackColor="BurlyWood" />
                                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdDoctor.PageIndex * grdDoctor.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ref No." Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcom" runat="server" Text='<%#Eval("C_Doctor_Code")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="Unique No" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblunique" runat="server" Text='<%#Eval("Unique_No")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Common Doctor Name" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocName" runat="server" Text='<%#Eval("C_Doctor_Name")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Qualification" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQua" runat="server" Text='<%# Bind("C_Doctor_Qual_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Speciality" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSpl" runat="server" Text='<%# Bind("C_Doctor_Spl_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Address" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAddr" runat="server" Text='<%# Bind("C_Doctor_Address") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Mobile" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMob" runat="server" Text='<%# Bind("C_Doctor_Mobile") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Patch" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCity" runat="server" Text='<%# Bind("Drs_City") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                   <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="HQ" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHQ" runat="server" Text='<%# Bind("C_Doctor_HQ") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Fieldforcename" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblname" runat="server" Text='<%# Bind("sfname") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <%--  <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="State name" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstate" runat="server" Text='<%# Bind("Statename") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                      
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <%--     <a href="#" onclick='openWindow("<%# Eval("C_Doctor_Code") %>");'>Click here to Add</a>--%>
  <asp:LinkButton ID="lnkcount" runat="server" CausesValidation="False" Text='Click Here to Reactive' CommandArgument='<%# Eval("Unique_No") %>' CommandName="Reactivate"
                                                  OnClientClick="return confirm('Do you want to Reactivate the UniqueDr');">
                                                </asp:LinkButton>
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
            </center>
      
                           
                 </center>
            </div>
            <br />
         
            <script>
                $(document).ready(function () {
                    $("#ddlHQ").select2();
                    $("#cboCountry").select2();
                    $("#ddlstate").select2();
                    $("#ddlspec").select2();
                    $("#ddldiv").select2();
                });
            </script>

    </form>
</body>
</html>