<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddAgainstDeact_App.aspx.cs"
    Inherits="MasterFiles_MGR_AddAgainstDeact_App" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Against Deactivation Approval</title>
     <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
     <link type="text/css" rel="stylesheet" href="../../css/style.css" />

           <script type="text/javascript">
          
        function checkAll() {
            var grid = document.getElementById('<%= grdDoctor.ClientID %>');
            if (grid != null) {
                var inputList = grid.getElementsByTagName("input");
                var cnt = 0;
                var index = '';
                var chkall = document.getElementById('grdDoctor_ctl01_chkAll');
                var chkrejall = document.getElementById('grdDoctor_ctl01_chkRejAll');
                for (i = 2; i < inputList.length; i++) {
                    if (i.toString().length == 1) {
                        index = cnt.toString() + i.toString();
                    }
                    else {
                        index = i.toString();
                    }
                    var chkapp = document.getElementById('grdDoctor_ctl' + index + '_chkListedDR');
                    var chkrej = document.getElementById('grdDoctor_ctl' + index + '_chkRjtDCR');
                    if (chkapp != null && chkrej != null) {
                        if (chkall.checked) {
                            chkapp.checked = true;
                            chkrej.checked = false;
                            chkrejall.checked = false;

                            document.getElementById("btnReject").style.visibility = "hidden";
                            document.getElementById("btnApprove").style.visibility = "visible";
                        }
                        else {
                            chkapp.checked = false;

                            document.getElementById("btnReject").style.visibility = "hidden";
                            document.getElementById("btnApprove").style.visibility = "hidden";
                        }
                        if (chkrejall.checked) {
                            document.getElementById("btnReject").style.visibility = "visible";
                            document.getElementById("btnApprove").style.visibility = "hidden";
                        }
                    }
                }
            }
        }

        function checkAllRej() {
            var grid = document.getElementById('<%= grdDoctor.ClientID %>');
            if (grid != null) {
                var inputList = grid.getElementsByTagName("input");
                var cnt = 0;
                var index = '';
                var chkrejall = document.getElementById('grdDoctor_ctl01_chkRejAll');
                var chkall = document.getElementById('grdDoctor_ctl01_chkAll');
                for (i = 2; i < inputList.length; i++) {
                    if (i.toString().length == 1) {
                        index = cnt.toString() + i.toString();
                    }
                    else {
                        index = i.toString();
                    }
                    var chkapp = document.getElementById('grdDoctor_ctl' + index + '_chkListedDR');
                    var chkrej = document.getElementById('grdDoctor_ctl' + index + '_chkRjtDCR');
                    if (chkapp != null && chkrej != null) {
                        if (chkrejall.checked) {
                            chkrej.checked = true;
                            chkapp.checked = false;
                            chkall.checked = false;

                            document.getElementById("btnReject").style.visibility = "visible";
                            document.getElementById("btnApprove").style.visibility = "hidden";
                        }
                        else {

                            chkrej.checked = false;

                            document.getElementById("btnReject").style.visibility = "hidden";
                            document.getElementById("btnApprove").style.visibility = "hidden";
                        }
                        if (chkall.checked) {
                            document.getElementById("btnReject").style.visibility = "hidden";
                            document.getElementById("btnApprove").style.visibility = "visible";
                        }
                    }

                }
            }
        }
        function checkapp() {
            var grid = document.getElementById('<%= grdDoctor.ClientID %>');

            if (grid != null) {

                var inputList = grid.getElementsByTagName("input");
                var chkrejall = document.getElementById('grdDoctor_ctl01_chkRejAll');
                var chkall = document.getElementById('grdDoctor_ctl01_chkAll');
                var cnt = 0;
                var index = '';
                var Count = 0;
                var CountVisi = 0;

                for (i = 2; i < inputList.length; i++) {

                    if (i.toString().length == 1) {
                        index = cnt.toString() + i.toString();
                    }
                    else {

                        index = i.toString();
                    }


                    var chkapp = document.getElementById('grdDoctor_ctl' + index + '_chkListedDR');
                    var chkrej = document.getElementById('grdDoctor_ctl' + index + '_chkRjtDCR');
                    if (chkapp != null && chkrej != null) {

                        if (chkapp.checked) {

                            document.getElementById("btnReject").style.visibility = "hidden";
                            document.getElementById("btnApprove").style.visibility = "visible";

                            CountVisi = CountVisi + 1;
                        }

                        else {
                            Count = Count + 1;
                        }

                        chkrej.checked = false;
                        chkrejall.checked = false;

                        if (Count > 0) {
                            chkall.checked = false;
                        }
                        else {
                            chkall.checked = true;
                        }
                        if (CountVisi == 0) {
                            document.getElementById("btnApprove").style.visibility = "hidden";
                        }
                    }
                }
            }
        }
        function checkrej() {
            var grid = document.getElementById('<%= grdDoctor.ClientID %>');

            if (grid != null) {


                var inputList = grid.getElementsByTagName("input");
                var chkrejall = document.getElementById('grdDoctor_ctl01_chkRejAll');
                var chkall = document.getElementById('grdDoctor_ctl01_chkAll');
                var cnt = 0;
                var index = '';
                var Count = 0;
                var CountVisi = 0;

                for (i = 2; i < inputList.length; i++) {

                    if (i.toString().length == 1) {
                        index = cnt.toString() + i.toString();
                    }
                    else {

                        index = i.toString();
                    }

                    var chkapp = document.getElementById('grdDoctor_ctl' + index + '_chkListedDR');
                    var chkrej = document.getElementById('grdDoctor_ctl' + index + '_chkRjtDCR');
                    if (chkapp != null && chkrej != null) {
                        if (chkrej.checked) {

                            document.getElementById("btnReject").style.visibility = "visible";
                            document.getElementById("btnApprove").style.visibility = "hidden";

                            CountVisi = CountVisi + 1;
                        }

                        else {

                            Count = Count + 1;
                        }
                        chkapp.checked = false;
                        chkall.checked = false;

                        if (Count > 0) {
                            chkrejall.checked = false;
                        }
                        else {
                            chkrejall.checked = true;
                        }

                        if (CountVisi == 0) {
                            document.getElementById("btnReject").style.visibility = "hidden";
                        }
                    }

                }
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div>
       <br />
    <div style="margin-left:90%">
    <asp:ImageButton ID="btnBack" ImageUrl="~/Images/back3.jpg" runat="server" OnClick="btnBack_Click" /> 

     </div>    
        <br />
       
        <table width="100%" align="center">
            <tbody>
                <tr>
                    <td colspan="2" align="center">
                        <asp:GridView ID="grdDoctor" runat="server" Width="85%" HorizontalAlign="Center"
                            EmptyDataText="No Records Found" AutoGenerateColumns="false" GridLines="None"
                            CssClass="mGridImg" AlternatingRowStyle-CssClass="alt" OnRowDataBound="grdDoctor_RowDataBound" >
                            <HeaderStyle Font-Bold="False" />
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="Approve" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" runat="server" Text="  Approve All" onclick="checkAll(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkListedDR" runat="server" onclick="checkapp(this); " />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Reject" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkRejAll" runat="server" Text="  Reject All" onclick="checkAllRej(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkRjtDCR" runat="server" onclick="checkrej(this);" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Listed Doctor Code" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocCode" runat="server" Text='<%#Eval("ListedDrCode")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Listed Doctor Name" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocName" runat="server" Text='<%#Eval("ListedDr_Name")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Speciality" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSpl" runat="server" Text='<%# Bind("Doc_Spec_ShortName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Category" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcat" runat="server" Text='<%# Bind("Doc_Cat_ShortName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Qualification" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQua" runat="server" Text='<%# Bind("Doc_Qua_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                           <%--     <asp:TemplateField HeaderText="Class" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCls" runat="server" Text='<%# Bind("Doc_ClsName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Territory" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblterr" runat="server" Text='<%# Bind("territory_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SLV No" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblslvno" runat="server" Text='<%# Bind("SLVNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Mode" HeaderStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmode" runat="server" Text='<%# Bind("mode") %>'></asp:Label>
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
        <center>
            <asp:Button ID="btnApprove" runat="server" CssClass="BUTTON" Text="Approve - Add Lst Drs"
                Width="170px" onclick="btnApprove_Click" />&nbsp;
       <asp:Button ID="btnReject" runat="server" CssClass="BUTTON" Text="Reject" 
                Width="70px" onclick="btnReject_Click"
               />
        </center>
    </div>
    </form>
</body>
</html>
