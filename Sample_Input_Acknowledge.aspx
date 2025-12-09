<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Sample_Input_Acknowledge.aspx.cs" Inherits="MasterFiles_MR_Sample_Input_Acknowledge" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sample Acknowledgement</title>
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
            <table>
                <tr>
                    <td>
                        <u><asp:Label ID="lblsample" runat="server" Text="SAMPLE ACKNOWLEDGEMENT" ForeColor="SaddleBrown" Font-Bold="true"></asp:Label></u>&nbsp;
                        <asp:label ID="lblmonth" runat="server" Text="" ForeColor="SaddleBrown" Font-Bold="true"></asp:label> 
                    </td>
                </tr>
                </table>
            </center><br/>
        <center>
            <table width="70%">
                <tr>
                    <td >
                        <asp:GridView ID="grdsample" runat="server" AutoGenerateColumns="false" CssClass="mGrid" EmptyDataText="No Records Found" width="100%">
                          <Columns>
                           <asp:TemplateField HeaderText="S.No">
                                <ControlStyle Width="90%"></ControlStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%# (grdsample.PageIndex * grdsample.PageSize) + ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product code" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblprdtcode" runat="server" Text='<%#Eval("Product_Code_SlNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblprdtname" runat="server" Text='<%#Eval("Product_Detail_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pack">
                                <ItemTemplate>
                                    <asp:Label ID="lblpack" runat="server" Text='<%#Eval("Product_Sale_Unit") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Despatch Qty">
                                <ItemTemplate>
                                    <asp:Label ID="lbldespatch" runat="server" Text='<%#Eval("Despatch_Qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actual Reced.Qty">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtreceivedqty" runat="server" Text='<%#Eval("Despatch_Qty") %>' Width="50px" MaxLength="3"></asp:TextBox>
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
        <br />
        <br/><br/>
        <center>
        <div>
            <asp:Button ID="btnsavesample" runat="server" Text="Save" Width="60px"  BackColor="LightBlue" OnClick="btnsavesample_click"/>
            </div>
    </center>
        <br/>
       

    </div>
    </form>
</body>
</html>
