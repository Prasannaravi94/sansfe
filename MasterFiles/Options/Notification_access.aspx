<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notification_access.aspx.cs" Inherits="Notification_access" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <title>Notification_access</title>
    <script type="text/javascript">

        // Function to load and initialize checkbox states from local storage
        function loadCheckboxStates() {
            const chkAll = document.getElementById('chkAll');


            const savedState = JSON.parse(localStorage.getItem('checkboxStates')) || {
            };

            if (savedState.chkAll) {
                chkAll.checked = true;
            }

            //if (savedState.checkbox2) {
            //    checkbox2.checked = true;
            //}
        }
        function saveCheckboxStates() {
            const chkAll = document.getElementById('chkAll');
          

            const checkboxStates = {
                chkAll: chkAll.checked,

            };

            localStorage.setItem('checkboxStates', JSON.stringify(checkboxStates));
        }

        // Load initial checkbox states
        loadCheckboxStates();

        // Attach event listeners to checkboxes to save state changes
        document.getElementById('chkAll').addEventListener('change', saveCheckboxStates);
       
      

        function checkAll(objRef) {
            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {

                        inputList[i].checked = true;
                    }
                    else {

                        inputList[i].checked = false;
                    }
                }
            }
        }
      </script> 
</head>
<body>
    <style type="text/css">
        #btnsave
{
     font-size:14px;
    font-family:Calibri;
    background-color:lightblue;   
}
        #btnsave:hover {
            background-color: #666699;
            -webkit-border-radius: 8px;
            -moz-border-radius: 8px;
            border-radius: 8px;
            color: White;
        
        input[type="submit" i] {
    appearance: auto;
    user-select: none;
    white-space-collapse: preserve;
    text-wrap: nowrap;
    align-items: flex-start;
    text-align: center;
    cursor: default;
    box-sizing: border-box;
    background-color: buttonface;
    color: buttontext;
    padding-block: 1px;
    padding-inline: 6px;
    border-width: 2px;
    border-style: outset;
    border-color: buttonborder;
    border-image: initial;
}
    </style>
          <link type="text/css" rel="stylesheet" href="../css/style.css" />
    <form id="form1" runat="server">
           <ucl:Menu ID="menu1" runat="server" />
      <%--    <asp:Label ID="Label1" runat="server" BackColor="Aqua" Text="Notification Access"></asp:Label>--%>
      <%--  <span id="menu1_lblHeading" class="under" style="color:#8A2EE6;font-family:Verdana;font-weight:bold;text-transform: capitalize; font-size: 14px; text-align: center;">Notification Access</span>--%>
        
      <table style="width:90%" "align:center">
       
             
            
                <tr>
<td align="center" style="width: 30%">
                                    <span id="menu1_lblHeading" class="under" style="color:#8A2EE6;font-family:Verdana;font-weight:bold;text-transform: capitalize; font-size: 14px; text-align: center;">Notification Access</span>
                                </td>
                    </tr></table>
             <table style="width:90%">
                <tr>
                    <td align="center">
                        <asp:GridView ID="grdRelease" runat="server" Width="85%" HorizontalAlign="Center"
                            AutoGenerateColumns="False" EmptyDataText="No Records Found"
                            OnRowDataBound="grdWTAllowance_RowDataBound"  
                            GridLines="None" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt">
                            <HeaderStyle Font-Bold="False" />

                            <PagerStyle CssClass="pgr"></PagerStyle>

                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="20px" ItemStyle-HorizontalAlign="Left" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Check" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" Text="select All" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectAll_CheckedChanged" onclick = "checkAll(this);" />
                                    </HeaderTemplate>
                                       <ItemTemplate>
                                    <asp:CheckBox ID="chkRelease" runat="server" />
                                </ItemTemplate>
                                </asp:TemplateField>

                                <%--<asp:TemplateField HeaderText="" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White">
                           <HeaderTemplate >
                             <asp:CheckBox ID="chkAll" Text="Select All" runat="server" onclick = "checkAll(this);" />
                           </HeaderTemplate>
                            <ItemTemplate>                            
                                <asp:CheckBox ID="chkRelease" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>   --%>



                                <%--  <%--<ItemTemplate>                            
                                <asp:CheckBox ID="chkRelease" runat="server" />
                            </ItemTemplate>--%>
                                <%--   <asp:CheckBox ID="chkSelectAll" runat="server" Text="Select All" AutoPostBack="true" OnCheckedChanged="chkSelectAll_CheckedChanged" />--%>

                                <%--                    <ControlStyle Font-Names="Algerian" />

                    <HeaderStyle ForeColor="White" Width="100px"></HeaderStyle>

                    <ItemStyle HorizontalAlign="Center"></ItemStyle>

                </asp:TemplateField>--%>



                            <%--    <asp:TemplateField HeaderText="sf code" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblsf_code" runat="server" Text='<%# Eval("sf_code") %>'></asp:Label>
                                        <asp:HiddenField ID="hdnflg" runat="server" Value='<%# Bind("flag") %>' />
                                    </ItemTemplate>--%>

                              <%--      <HeaderStyle ForeColor="White" Width="100px"></HeaderStyle>
                                </asp:TemplateField>--%>

                                
                             <asp:TemplateField HeaderText="sf_code" Visible="false">
                                                                <ControlStyle Width="50%" CssClass="TEXTAREA"></ControlStyle>
                                                                <ItemStyle BorderStyle="Solid" BorderWidth="1px" HorizontalAlign="Left"></ItemStyle>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblsf_code" runat="server" Text='<%#   Bind("sf_code") %>'></asp:Label>
                                                                 <asp:HiddenField ID="hdnflg" runat="server" Value='<%#  Bind("flag") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                <asp:TemplateField HeaderText="FieldForce Name" HeaderStyle-Width="210px" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>

                                        <asp:Label ID="lbllstdrName" runat="server" Text='<%#Eval("Sf_Name")%>'></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle ForeColor="White" Width="210px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HQ" HeaderStyle-Width="180px" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHQ" runat="server" Text='<%# Eval("Sf_HQ") %>'></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle ForeColor="White" Width="180px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Designation" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesi" runat="server" Text='<%# Eval("sf_Designation_Short_Name") %>'></asp:Label>
                                    </ItemTemplate>

                                    <HeaderStyle ForeColor="White" Width="100px"></HeaderStyle>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:GridView>
                    </td>
                </tr>
            </tbody>
   </table>
         
          <asp:Button ID="btnsave" runat="server"  class="BUTTON"  OnClick="btnsave_Click" Width="45px" Height="25px" style="margin-left: 526px" Text="SAVE" />
        </form>
</body>
</html>
