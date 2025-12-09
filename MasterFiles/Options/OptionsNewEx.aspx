<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OptionsNewEx.aspx.cs" Inherits="OptionsNewEx" %>

<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Existing/New Drs Addition Lock</title>
       <style type="text/css">
        #tblDocRpt
        {
            margin-left: 300px;
        }
       
    </style>
     <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
      <script type="text/javascript">
          $(document).ready(function () {
           
              $('input:text').bind("keydown", function (e) {
                  var n = $("input:text").length;
                  if (e.which == 13) {
                      e.preventDefault();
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
   <%-- //new--%>
     <script type="text/javascript">
         function checkAllRej() {
             var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');
               if (grid != null) {
                   var inputList = grid.getElementsByTagName("input");
                   var cnt = 0;
                   var index = '';
                   var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorEx0');

                   for (i = 2; i <= inputList.length; i++) {
                       if (i.toString().length == 1) {
                           index = cnt.toString() + i.toString();
                       }
                       else {
                           index = i.toString();
                       }

                       var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorEx');
                       if (chkrejall.checked) {
                           chkrej.checked = true;

                       }
                       else {

                           chkrej.checked = false;


                       }


                   }
               }
           }
           function checkrej() {
               var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');

                   if (grid != null) {


                       var inputList = grid.getElementsByTagName("input");
                       var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorEx0');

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

                           var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorEx');

                           if (chkrej.checked) {



                               CountVisi = CountVisi + 1;
                           }

                           else {
                               Count = Count + 1;

                           }

                           if (Count > 0) {
                               chkrejall.checked = false;
                           }
                           else {
                               chkrejall.checked = true;
                           }



                       }
                   }
               }
            </script>
    <%-------new1-------------%>


    <script type="text/javascript">
        function checkAllRej1() {
            var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');
             if (grid != null) {
                 var inputList = grid.getElementsByTagName("input");
                 var cnt = 0;
                 var index = '';
                 var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorNew0');

                 for (i = 2; i <= inputList.length; i++) {
                     if (i.toString().length == 1) {
                         index = cnt.toString() + i.toString();
                     }
                     else {
                         index = i.toString();
                     }

                     var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorNew');
                     if (chkrejall.checked) {
                         chkrej.checked = true;

                     }
                     else {

                         chkrej.checked = false;


                     }


                 }
             }
         }
         function checkrej1() {
             var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');

               if (grid != null) {


                   var inputList = grid.getElementsByTagName("input");
                   var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorNew0');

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

                       var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorNew');

                       if (chkrej.checked) {



                           CountVisi = CountVisi + 1;
                       }

                       else {
                           Count = Count + 1;

                       }

                       if (Count > 0) {
                           chkrejall.checked = false;
                       }
                       else {
                           chkrejall.checked = true;
                       }



                   }
               }
           }
            </script>

       <script type="text/javascript">
         function checkAllRejD() {
             var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');
               if (grid != null) {
                   var inputList = grid.getElementsByTagName("input");
                   var cnt = 0;
                   var index = '';
                   var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorExD0');

                   for (i = 2; i <= inputList.length; i++) {
                       if (i.toString().length == 1) {
                           index = cnt.toString() + i.toString();
                       }
                       else {
                           index = i.toString();
                       }

                       var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorExD');
                       if (chkrejall.checked) {
                           chkrej.checked = true;

                       }
                       else {

                           chkrej.checked = false;


                       }


                   }
               }
           }
           function checkrejD() {
               var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');

                   if (grid != null) {


                       var inputList = grid.getElementsByTagName("input");
                       var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorExD0');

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

                           var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorExD');

                           if (chkrej.checked) {



                               CountVisi = CountVisi + 1;
                           }

                           else {
                               Count = Count + 1;

                           }

                           if (Count > 0) {
                               chkrejall.checked = false;
                           }
                           else {
                               chkrejall.checked = true;
                           }



                       }
                   }
               }
            </script>
  

     <script type="text/javascript">
         function checkAllRejAD() {
             var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');
               if (grid != null) {
                   var inputList = grid.getElementsByTagName("input");
                   var cnt = 0;
                   var index = '';
                   var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorAExD0');

                   for (i = 2; i <= inputList.length; i++) {
                       if (i.toString().length == 1) {
                           index = cnt.toString() + i.toString();
                       }
                       else {
                           index = i.toString();
                       }

                       var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorAExD');
                       if (chkrejall.checked) {
                           chkrej.checked = true;

                       }
                       else {

                           chkrej.checked = false;


                       }


                   }
               }
         }
          function checkAllReje() {
            var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');
             if (grid != null) {
                 var inputList = grid.getElementsByTagName("input");
                 var cnt = 0;
                 var index = '';
                 
                 var chkrejalll = document.getElementById('grdOptionNewEx_ctl01_chkDoctorANewD');

                 for (i = 2; i <= inputList.length; i++) {
                     if (i.toString().length == 1) {
                         index = cnt.toString() + i.toString();
                     }
                     else {
                         index = i.toString();
                     }

                     var chkreje = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorANewD');
                     if (chkrejalll.checked) {
                         chkreje.checked = true;

                     }
                     else {

                         chkreje.checked = false;


                     }


                 }
             }
         }
           function checkAllEdit() {
            var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');
             if (grid != null) {
                 var inputList = grid.getElementsByTagName("input");
                 var cnt = 0;
                 var index = '';
                 
                 var chkrejalll = document.getElementById('grdOptionNewEx_ctl01_chkCatEdit');

                 for (i = 2; i <= inputList.length; i++) {
                     if (i.toString().length == 1) {
                         index = cnt.toString() + i.toString();
                     }
                     else {
                         index = i.toString();
                     }

                     var chkreje = document.getElementById('grdOptionNewEx_ctl' + index + '_chkCatEdit');
                     if (chkrejalll.checked) {
                         chkreje.checked = true;

                     }
                     else {

                         chkreje.checked = false;


                     }


                 }
             }
         }
           function checkrejAD() {
               var grid = document.getElementById('<%= grdOptionNewEx.ClientID %>');

                   if (grid != null) {


                       var inputList = grid.getElementsByTagName("input");
                       var chkrejall = document.getElementById('grdOptionNewEx_ctl01_chkDoctorAExD0');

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

                           var chkrej = document.getElementById('grdOptionNewEx_ctl' + index + '_chkDoctorAExD');

                           if (chkrej.checked) {



                               CountVisi = CountVisi + 1;
                           }

                           else {
                               Count = Count + 1;

                           }

                           if (Count > 0) {
                               chkrejall.checked = false;
                           }
                           else {
                               chkrejall.checked = true;
                           }



                       }
                   }
               }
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
</head>
  
<body>
    <form id="form1" runat="server">
        <div>
             <ucl:Menu ID="menu1" runat="server" /> 
       <center>
            <br />
            <table id="tblState" align="center">
                <tr>
                    <td>
                        <asp:Label ID="lblFF" runat="server" Text="FieldForce Name" SkinID="lblMand"></asp:Label>
                     </td>
                     <td>
                        <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                            ToolTip="Enter Text Here"></asp:TextBox>

                        <asp:DropDownList ID="ddlFieldForce" runat="server" SkinID="ddlRequired" Width="300px" 
                           
                            ></asp:DropDownList>
                        <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired"></asp:DropDownList>

                    </td>
                </tr>
            </table>
            <br />   
       
            <asp:Button ID="btnGo" runat="server" Width="30px" Height="25px" Text="Go" CssClass="BUTTON" OnClick="btnGo_Click"   />
            <br />
            <br />
           <table width="100%" align="center">
            <tbody>               
                <tr>
                    <td colspan="2" align="center">
                   
                        <asp:GridView ID="grdOptionNewEx"  runat="server" Width="95%" HorizontalAlign="Center" 
                            AutoGenerateColumns="false"  OnRowDataBound="grdOptionNewEx_RowDataBound"
                            GridLines="None" CssClass="mGrid" PagerStyle-CssClass="pgr" EmptyDataText="No Records Found" 
                            AlternatingRowStyle-CssClass="alt" >
                            <HeaderStyle Font-Bold="False" />
                            <PagerStyle CssClass="pgr"></PagerStyle>
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdOptionNewEx.PageIndex * grdOptionNewEx.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                              <asp:TemplateField  ItemStyle-HorizontalAlign="Left" Visible="false">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" HorizontalAlign="Left" ></ItemStyle>                                
                                    <ItemTemplate>
                                        <asp:Label ID="lblsf_code" runat="server" Text='<%# Bind("sf_code") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>    
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left"   HeaderText="FieldForce Name">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" Width="300px" BorderColor="Black"></ItemStyle>                                
                                    <ItemTemplate>
                                        <asp:Label ID="lblsf_name"  runat="server" Text='<%# Bind("sf_name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>   
                                   <asp:TemplateField ItemStyle-HorizontalAlign="Left"   HeaderText="Emp Code">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" Width="100px" BorderColor="Black"></ItemStyle>                                
                                    <ItemTemplate>
                                        <asp:Label ID="lblemp_name"  runat="server" Text='<%# Bind("sf_emp_id") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>  
                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="HQ">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" Width="40px" BorderColor="Black"></ItemStyle>                                
                                    <ItemTemplate>
                                        <asp:Label ID="lblDG"  runat="server" Text='<%# Bind("sf_Designation_Short_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>  
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Designation">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" Width="110px" BorderColor="Black"></ItemStyle>                                
                                    <ItemTemplate>
                                        <asp:Label ID="lblsf_hq"  runat="server" Text='<%# Bind("sf_hq") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField> 


                                
                                <asp:TemplateField ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center" >                                
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></ItemStyle>   
                                       <HeaderTemplate >
                                         <asp:CheckBox ID="chkDoctorEx0" runat="server" Text="Existing Dr Addition Lock" onclick="checkAllRej(this);"/>
                                         </HeaderTemplate>                  
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkDoctorEx" runat="server"  onclick="checkrej(this);"/>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                 <asp:TemplateField ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></ItemStyle>    
                                     
                                      <HeaderTemplate >
                                         <asp:CheckBox ID="chkDoctorNew0" runat="server" Text="New Dr addition Lock" onclick="checkAllRej1(this);"/>
                                         </HeaderTemplate>   
                                                                 
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDoctorNew" runat="server" onclick="checkrej1(this);"/>    
                                        </ItemTemplate>
                                </asp:TemplateField>           
                                
                                
                                 <asp:TemplateField ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></ItemStyle>    
                                     
                                      <HeaderTemplate >
                                         <asp:CheckBox ID="chkDoctorExD0" runat="server" Text="Existing Dr Deactivation Lock" onclick="checkAllRejD(this);"/>
                                         </HeaderTemplate>   
                                                                 
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDoctorExD" runat="server" onclick="checkrejD(this);"/>    
                                        </ItemTemplate>
                                </asp:TemplateField>   
                                
                                  <asp:TemplateField ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></ItemStyle>    
                                     
                                      <HeaderTemplate >
                                         <asp:CheckBox ID="chkDoctorAExD0" runat="server" Text="Add Against Deactivation Existing Lock" onclick="checkAllRejAD(this);"/>
                                         </HeaderTemplate>   
                                                                 
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDoctorAExD" runat="server" onclick="checkrejAD(this);"/>    
                                        </ItemTemplate>
                                </asp:TemplateField>     
                                                                  <asp:TemplateField ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></ItemStyle>    
                                     
                                      <HeaderTemplate >
                                         <asp:CheckBox ID="chkDoctorANewD" runat="server" Text="Add Against Deactivation New Lock" onclick="checkAllReje(this);"/>
                                         </HeaderTemplate>   
                                                                 
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDoctorANewD" runat="server" onclick="chkreje(this);"/>    
                                        </ItemTemplate>
                                </asp:TemplateField>    
                                        
                              
                                <asp:TemplateField ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center">
                                    <ControlStyle Width="90%"></ControlStyle>
                                    <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Black"></ItemStyle>    
                                     
                                      <HeaderTemplate >
                                         <asp:CheckBox ID="chkCatEdit" runat="server" Text="Category/No of Visit/Days Edit" onclick="checkAllEdit(this);"/>
                                         </HeaderTemplate>   
                                                                 
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkCatEdit" runat="server" />    
                                        </ItemTemplate>
                                </asp:TemplateField>    
                            </Columns>
                              <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:GridView>
                    </td> 
                </tr> 
            </tbody>
        </table>


            <br />
            <asp:Button ID="btnSubmit" runat="server" Width="70px" Height="25px" Visible="false" Text="Save" CssClass="BUTTON" OnClick="btnSubmit_Click"  
                    />
            &nbsp;
            <asp:Button ID="btnClear" runat="server" CssClass="BUTTON" Width="60px" Height="25px" Visible="false" Text="Clear" OnClick="btnClear_Click" />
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
