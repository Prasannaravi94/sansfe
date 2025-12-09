<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Input_Acknowlege.aspx.cs" Inherits="Input_Acknowlege" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Input Acknowledge</title>
     <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div id="Divid" runat="server">
            </div>
        <br/>
        <center>
            <asp:Label ID="lblhead" runat="server" Text="Sample/Input Acknowledgement" ForeColor="Brown" Font-Size="Large" Font-Bold="true"></asp:Label>
            </center>
        <br/>
        <table align="right">

            <tr>
               
                <td align="right">
                     <asp:Button ID="btnHome" runat="server" Width="150px" Height="30px" CssClass="roundCorner" ForeColor="White" BackColor="Green" Text="Direct to Home Page"  OnClick="btngohome_click"/>&nbsp;
                    <asp:Button ID="btnLogout" runat="server" Width="90px" Height="30px" CssClass="roundCorner"
                        Text="Logout" OnClick="btnLogout_Click" BackColor="Red" ForeColor="White" />
                     </td>
                </tr>
        </table>
        <br/><br/>
    <div>
   
        <center>
            <br>
             <center>
            <u><asp:Label ID="lblinput" runat="server" Text="INPUT ACKNOWLEDGEMENT" ForeColor="SaddleBrown" Font-Bold="true"></asp:Label></u>&nbsp;
            <asp:label ID="lblipmonth" runat="server" Text="" Font-Bold="true" ForeColor="SaddleBrown"></asp:label>
            <table width="70%">
                <tr>
                    <td></td>
                    </tr>
                <tr>
                    <td>
                          <asp:GridView ID="grdinput" runat="server" AutoGenerateColumns="false" CssClass="mGrid" EmptyDataText="No Records Found" width="100%">
                          <Columns>
                           <asp:TemplateField HeaderText="S.No">
                                <ControlStyle Width="90%"></ControlStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%# (grdinput.PageIndex * grdinput.PageSize) + ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="Input Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblinputname" runat="server" Text='<%#Eval("Gift_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               
                                <asp:TemplateField HeaderText="Despatch Qty">
                                <ItemTemplate>
                                    <asp:Label ID="lbldespatchiput" runat="server" Text='<%#Eval("Despatch_Qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actual Reced.Qty">
                                <ItemTemplate>
                                    <asp:TextBox ID="lblreceivedqtyinput" runat="server" Text='<%#Eval("Despatch_Qty") %>' Width="50px" MaxLength="3"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                              </Columns>
                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                            BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                            VerticalAlign="Middle"/>
                              </asp:GridView>
                     </td>

                    </tr>
                </table>
            </center>
         <center>
             <br/>
        <div>
            <asp:Button ID="Button1" runat="server" Text="Save" Width="60px"  BackColor="LightBlue"/>
            </div>
    </center>
    </div>
    </form>
</body>
</html>
