<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Leave_AutoPost.aspx.cs" enableEventValidation="false" Inherits="MasterFiles_Options_Delayed_Release" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Delete Double dates</title>
      <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
        <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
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
              
          }); 
    </script>

    <script type="text/javascript" language="javascript" >
        function validateCheckBoxes() {
            var isValid = false;
            var gridView = document.getElementById('<%= grdRelease.ClientID %>');
            var validator = document.getElementById('RequiredFieldValidator1');
            for (var i = 1; i < gridView.rows.length; i++) {
                var inputs = gridView.rows[i].getElementsByTagName('input');
                if (inputs != null) {
                    if (inputs[0].type == "checkbox") {
                        if (inputs[0].checked) {
                            isValid = true;

                            if (confirm('Do you want to Delete?')) {

                            }
                            else {
                                return false;
                            }
                            return true;

                            if (confirm('Do you want to Delete?')) {
                                if (confirm('Are you sure?')) {
                                    ShowProgress();

                                    return true;

                                }
                                else {
                                    return false;
                                }
                            }
                            else {
                                return false;
                            }
                        }
                    }
                }
            }
            alert("Please Select at least one record.");

            return false;
        }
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
      <script type="text/javascript">
          $(function () {
              var $txt = $('input[id$=txtNew]');
              var $ddl = $('select[id$=ddlFieldForce1]');
              var $items = $('select[id$=ddlFieldForce1] option');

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
    <script type = "text/javascript">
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
    <form id="form1" runat="server">
     <div>
              <div id="Divid" runat="server">
        </div>
    <br />
       <center>
        <table >
             <tr style="height:25px">
                <td align="left" class="stylespc">
                    <asp:Label ID="lblFF" runat="server" Text="FieldForce Name" SkinID="lblMand"></asp:Label>     
                    </td>
                    <td align="left" class="stylespc">   
                    <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
            ToolTip="Enter Text Here"></asp:TextBox>         
                    <asp:DropDownList ID="ddlFieldForce" runat="server" SkinID="ddlRequired" Width="300px" >
                   
                    </asp:DropDownList>
                </td>
            </tr>             
            <tr style="height:25px;" >
                <td align="left" class="stylespc">
                    <asp:Label ID="lblMonth" runat="server" Text="Month" SkinID="lblMand"></asp:Label>                  
               </td>
               <td align="left" class="stylespc">
                    <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired" AutoPostBack="true"  OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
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
              <tr style="height:25px;">
                <td align="left" class="stylespc">
                    <asp:Label ID="lblYear" runat="server" Text="Year" SkinID="lblMand"></asp:Label>                    
                 </td>
                 <td align="left" class="stylespc"> 
                    <asp:DropDownList ID="ddlYear" runat="server" SkinID="ddlRequired" AutoPostBack="true"  
                         onselectedindexchanged="ddlYear_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height:25px;" >
               <td align="left" class="stylespc">
                    <asp:Label ID="lblday" runat="server" Text="From Date" SkinID="lblMand"></asp:Label>                  
               </td>
               <td align="left" class="stylespc">
                    <asp:DropDownList ID="ddlFrmdt" runat="server" SkinID="ddlRequired" >
                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                    </asp:DropDownList>
               
                    <asp:Label ID="Label1" runat="server" Text="To Date" SkinID="lblMand"></asp:Label>                  
              
                    <asp:DropDownList ID="ddlTodt" runat="server" SkinID="ddlRequired" >
                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                    </asp:DropDownList>
                </td>                
            </tr>
            <tr style="height:25px;">
                <td align="left" class="stylespc">
                    <asp:Label ID="Label2" runat="server" Text="Leave Type" SkinID="lblMand"></asp:Label>                    
                 </td>
                 <td align="left" class="stylespc"> 
                    <asp:DropDownList ID="ddltype" runat="server" SkinID="ddlRequired" 
                        >
                    </asp:DropDownList>
                </td>
            </tr>
           
          </table>
        <table style="border: none" width="40%" id="tbl" runat="server">
            <tbody>
                <tr>
                    <td  align="left" class="stylespc">
                        <asp:Label ID="lblEle" runat="server" Text="Eligiblity:-" Font-Bold="true" ForeColor="Green"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblCL" runat="server" Text="CL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblCLL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblPL" runat="server" Text="PL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblPLL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblSL" runat="server" Text="SL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblSLL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblLL" runat="server" Text="LOP:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblLLL" runat="server" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblTL" runat="server" Text="TL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblTLL" runat="server" SkinID="lblMand"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="Label11" runat="server" Text="Balance:-" Font-Bold="true" ForeColor="Red"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label12" runat="server" SkinID="lblMand" Text="CL:"></asp:Label>
                        <asp:Label ID="lblBCL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblB" runat="server" Text="PL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblBPL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label16" runat="server" Text="SL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblBSL" runat="server" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label15" runat="server" Text="LOP:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblBLL" runat="server" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label20" runat="server" Text="TL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblBTL" runat="server" SkinID="lblMand"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td  align="left" class="stylespc">
                                
                        <asp:Label ID="Label13" runat="server" Text="Approval Pending:-" Font-Bold="true"  ForeColor="Red"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label14" runat="server" SkinID="lblMand" Text="CL:"></asp:Label>
                        <asp:Label ID="lblACL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label17" runat="server" Text="PL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblAPL" runat="server" SkinID="lblMand"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label19" runat="server" Text="SL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblASL" runat="server" SkinID="lblMand"></asp:Label>
                                
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label18" runat="server" Text="LOP:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblALL" runat="server" SkinID="lblMand"></asp:Label>
                            &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="Label21" runat="server" Text="TL:" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblATL" runat="server" SkinID="lblMand"></asp:Label>
                    </td>
                </tr>
            </tbody>
         </table>
           <asp:Button ID="btnGo" runat="server" CssClass="BUTTON" Width="30px" Height="25px" Text="Go" onclick="btnGo_Click"  />
      </center>
             
          <br />
          <center>
                    <%--<asp:Button ID="btnGo" runat="server" CssClass="BUTTON" Width="30px" Height="25px" Text="Go" onclick="btnGo_Click"  />--%>
                </center>
        <br />

        <table width="100%" align="center">
                     <tbody>
                    <tr>
                        <td style="width: 4%" />
                        <td align="left" style="width: 50%">
                            <asp:Label ID="SearchBy" Font-Bold="true" runat="server" Text="SearchBy" ForeColor="Purple">
                            </asp:Label>
                            &nbsp;  
                            <asp:DropDownList ID="ddlFields" SkinID="ddlRequired" runat="server" CssClass="DropDownList"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlFields_SelectedIndexChanged">
                                <asp:ListItem Selected="true" Value="">---Select---</asp:ListItem>                           
                                <asp:ListItem Value="StateName">State</asp:ListItem>
                           
                       
                            </asp:DropDownList> 
                            
                          
                            <asp:DropDownList ID="ddlSrc" runat="server" Visible="false" onfocus="this.style.backgroundColor='#E0EE9D'" 
                                SkinID="ddlRequired" TabIndex="4">
                            </asp:DropDownList>
                        <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" Text="Go" Width="30px"  CssClass="BUTTON" Height="25px"  Visible="false" />
               

                           <%-- <asp:LinkButton  ID="btnSearch" OnClick="btnSearch_Click" runat="server" Text="Go" Width="30px" Height="25px"  Visible="false">
                            </asp:LinkButton>--%>
                         <%--   <asp:LinkButton ID="btnSearch" OnClick="btnSearch_Click" runat="server" Text="Go"></asp:LinkButton>--%>
                        </td>
                      
                    </tr>
                </tbody>
            </table>
           <table width="100%" align="center">
        <tbody>               
            <tr>
                <td colspan="2" align="center">
                    <asp:GridView ID="grdRelease" runat="server" Width="85%" HorizontalAlign="Center" 
                        AutoGenerateColumns="false"  EmptyDataText="No Records Found"   
                        GridLines="None" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                        OnRowDataBound="grdSalesForce_RowDataBound">
                        <HeaderStyle Font-Bold="False" />
                        <SelectedRowStyle BackColor="BurlyWood"/>
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <Columns>   
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="20px" ItemStyle-HorizontalAlign="Left" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>    
                           <asp:TemplateField HeaderText="Sf Code" Visible="false">
                                <ItemTemplate>                                   
                                    <asp:Label ID="lblsf_code" runat="server" Text='<%#Eval("Sf_Code")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                                                      
                            <asp:TemplateField HeaderText="Worktype" HeaderStyle-Width="210px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>                                   
                                    <asp:Label ID="lblwrktype" runat="server" Text='<%#Eval("Worktype")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Date" HeaderStyle-Width="120px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblDt" runat="server" Text='<%# Eval("dat") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                               <asp:TemplateField HeaderText="Day" HeaderStyle-Width="80px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblday" runat="server" Text='<%# Eval("Day") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                   
                        </Columns>
                           <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle"  />
                    </asp:GridView>
                </td> 
            </tr> 
        </tbody>
    </table>
    <br />
    <center>
    <table>
        <tr>
            <td>
               <asp:Button ID="btnSubmit" runat="server" Width="70px" Height="25px" Text="Process" OnClientClick="return confirm('Do you want to Insert Leave and delete all records');" CssClass="BUTTON" Visible="false"
                     
                    onclick="btnSubmit_Click"/>
               
            </td>
        </tr>
    </table>
    </center>
       <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
    </div>
    </form>
</body>
</html>
