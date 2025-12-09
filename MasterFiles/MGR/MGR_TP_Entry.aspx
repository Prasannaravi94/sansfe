<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MGR_TP_Entry.aspx.cs" Inherits="MasterFiles_MGR_MGR_TP_Entry" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tour Plan</title>
      <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
      <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
      <link type="text/css" rel="stylesheet" href="../../css/MR.css" />
       <link href="../../css/font-awesome.css" rel="stylesheet" type="text/css" />
      
    <style type="text/css">
    td.stylespc
        {
            padding-bottom: 5px;
            padding-right: 5px;
        }
           .modal
        {
            position: fixed;
            top: 0;
            left: 0;
            background-color: gray;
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
      <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
<script type="text/javascript">
    $(document).ready(function () {


        $('#btngo').click(function () {

            var Month = $('#<%=ddlMonth.ClientID%> :selected').text();
            if (Month == "---Select---") { alert("Select Month."); $('#ddlMonth').focus(); return false; }
            var Year = $('#<%=ddlYear.ClientID%> :selected').text();
            if (Year == "---Select---") { alert("Select Year."); $('#ddlYear').focus(); return false; }         

           
        });
    }); 
    </script>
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
     </script>
       <script type="text/javascript">
          function ValidateEmptyValue() {
         
              var grid = document.getElementById('<%= grdTP.ClientID %>');
              var row = <%=grdTP.Rows.Count %> ;          


         

                  if (grid != null) {
         
                      var allcnt = grid.getElementsByTagName("input");
                      var ddlwrktype = '';
                      var datee = '';
                      var ddlstp = '';
                      var hdndr = '';
                      var hdnchem ='';
                      var index = '';
                      var cnt = 0;
                      //                   for (i = 2; i < allcnt.length; i++) {
                      for (i = 2; i <= row + 1; i++) {
                          if (i.toString().length == 1) {

                              index = cnt.toString() + i.toString();
                          }
                          else {

                              index = i.toString();
                          }
                       
                          ddlwrktype = document.getElementById('grdTP_ctl' + index + '_ddlwrktype');
                          datee = document.getElementById('grdTP_ctl' + index + '_lblDate').innerHTML;
                          ddlstp = document.getElementById('grdTP_ctl' + index + '_ddlSf');
                          //$("#grdTP_ctl02_ddlSf").next().find('.ms-drop').css("display", "block");

                          //$("#grdTP_ctl02_ddlSf").next().find('.ms-search').css("display", "block");
                         
                        
                          if (ddlwrktype.value == '0') {
                              alert('Select Work Type for the date of ' + datee);
                              ddlwrktype.focus();
                              return false;
         
                          }
                          else
         
         
         
                              var hdnwrktype = $('#hdnwrktype').val();
         
                          var ddlwrktxt = ddlwrktype.options[ddlwrktype.selectedIndex].text;
         
                          var found = hdnwrktype.split(",").indexOf(ddlwrktxt) > -1;
         
                          if (found == true) {
         
                           // alert(ddlstp);

                              if (ddlstp.value == '0'||ddlstp.value == ''||ddlstp.value == null) {
                                  alert('Select Fieldforce for the date of ' + datee);                                 
                               
                                  window.setTimeout(function ()
                                  {
                                     
                                      ddlstp.focus();
                                  }, 0);
                                  return false;
                              }
         
                           
         
         
                          }
                          else {
         
         
                          }
                      }
                  }
         
         
                  var confirm_value = document.createElement("INPUT");
                  confirm_value.type = "hidden";
                  confirm_value.name = "confirm_value";
                  if (confirm("Do You want to Submit?")) {
                      confirm_value.value = "Yes";
                  }
                  else {
                      confirm_value.value = "No";
                      return false;
                  }
             // }
          }
         
               
      </script>
   
</head>
<body>
    <form id="form1" runat="server">
      <div>
            <ucl:Menu ID="menu" runat="server" />
         </div>
    <div>
  
     <table width="60%" style="margin-left:20%" runat="server" id="tblSF">
                  <tr style="width:50%">
                   
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblname" Text="Filed Force Name :" runat="server" SkinID="lblMand"></asp:Label>

                        <asp:Label ID="lblsf_name" runat="server" Font-Names="Verdana" ForeColor="#A0522D"
                           Font-Bold="true"></asp:Label>
                     </td>
                     
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblemp" Text="Employee Id :" runat="server" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblempid" runat="server" SkinID="lblMand" Font-Bold="true"></asp:Label>
                     </td>
                 </tr>
                 <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lbldoj" Text="DOJ :" runat="server" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lbldoj2" runat="server" SkinID="lblMand" Font-Bold="true"></asp:Label>
                     </td>
                 
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblreport" Text="Reporting To :" runat="server" SkinID="lblMand"></asp:Label>
                        <asp:Label ID="lblreportname" runat="server" Font-Names="Verdana" ForeColor="#A0522D"
                           Font-Bold="true"></asp:Label>
                        <asp:HiddenField ID="hdnwrktype" runat="server" />
                     </td>
                  </tr>
                 
               </table>
                <br />
        <center>
              <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired">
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
            &nbsp;&nbsp;
              
                        <asp:DropDownList ID="ddlYear" runat="server" Width="80px" SkinID="ddlRequired">
                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                        </asp:DropDownList>
            &nbsp;&nbsp;
            <asp:Button ID="btngo" runat="server" Text="Go" Width="30px" Height="25px" BackColor="LightBlue" OnClick="btngo_Click" />
            &nbsp;&nbsp;
            <asp:Button ID="btnClear" runat="server" Text="Clear" Width="50px" Height="25px" 
                  BackColor="LightBlue" onclick="btnClear_Click" />
            <br />
             <br />
          <%--    <center>
     <asp:Label ID="lblHead" runat="server" Text="Tour Plan for the Month of " Font-Size="Medium"
                        ForeColor="Green" Font-Names="Verdana"></asp:Label>
    </center>--%>
      <table align="center">
                  <tr>
                     <td align="center">
                        <asp:GridView ID="grdTP" runat="server" Width="80%" HorizontalAlign="Center" AutoGenerateColumns="false" 
                           GridLines="None" CssClass="mGridImg" OnRowDataBound="grdTP_RowDataBound" AlternatingRowStyle-CssClass="alt">
                           <HeaderStyle Font-Bold="False" />
                           <PagerStyle CssClass="pgr"></PagerStyle>
                           <SelectedRowStyle BackColor="BurlyWood" />
                           <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                           <Columns>
                              <asp:TemplateField HeaderText="S.No">
                                 <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                 </ItemTemplate>
                              </asp:TemplateField>
                              <asp:TemplateField HeaderText="Date" HeaderStyle-HorizontalAlign="Center">
                                 <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text='<%#  Eval("date") %>' Width="90px"></asp:Label>
                                 </ItemTemplate>
                              </asp:TemplateField>
                              <asp:TemplateField HeaderText="Day" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                 <ItemTemplate>
                                    <asp:Label ID="lblDay_name" runat="server" Text='<%#  Eval("day_name") %>' Width="90px"></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Left"></ItemStyle>
                              </asp:TemplateField>
                              <asp:TemplateField HeaderText="Work Type" HeaderStyle-HorizontalAlign="Center">
                                 <ItemTemplate>
                                    <asp:DropDownList ID="ddlwrktype" runat="server" SkinID="ddlRequired" Width="150px"  CssClass="form-control"
                                       DataSource="<%# FillWorkType() %>"  DataTextField="WorkType_Name_M"
                                       DataValueField="WorkType_Code_M" onchange="disable(this)">
                                    </asp:DropDownList>
                                 </ItemTemplate>
                              </asp:TemplateField>
                             
                               <asp:TemplateField HeaderText="FieldForce Name" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                             <%--<asp:HiddenField ID="hdnweekday" runat="server"  Value='<%#  Eval("weekdays") %>' />
                                             --%>
                                              
                                                <asp:ListBox ID="ddlSf" runat="server" class="btn btn-secondary dropdown-toggle" data-toggle="dropdown" aria-haspopup="true" SelectionMode="Multiple"  data-placeholder="---Select---" CssClass="ddl" width="380px" Height="200px" 
                                                 DataSource="<%# FillSf() %>"  DataTextField="sf_name" 
                                       DataValueField="Sf_Code"></asp:ListBox>
                                   
                                      
                                            </ItemTemplate>
                                        </asp:TemplateField>
                              

                             

                              <asp:TemplateField HeaderText="Objective" HeaderStyle-HorizontalAlign="Center">
                                 <ItemTemplate>
                                    <asp:HiddenField ID="hdnholiday" runat="server" Value='<%#  Eval("Holiday") %>' />
                                    <asp:HiddenField ID="hdnweekoff" runat="server" Value='<%#  Eval("weekoff") %>' />
                                    <asp:HiddenField ID="hdnField_Work" runat="server" Value='<%#  Eval("Field_Work") %>' />
                            <asp:HiddenField ID="hdnworkwith_code" runat="server" Value='<%#  Eval("territory_code") %>' />
                             <asp:HiddenField ID="hdnwrktype_code" runat="server" Value='<%#  Eval("WorkType_Code_M") %>' />
                                    <asp:TextBox ID="txtObjective" runat="server" SkinID="MandTxtBox" Text='<%#  Eval("Objective") %>'
                                       Width="250">                                           
                                    </asp:TextBox>
                                 </ItemTemplate>
                              </asp:TemplateField>
                                <asp:TemplateField HeaderText="chk" HeaderStyle-HorizontalAlign="Center" Visible="false">
                                 <ItemTemplate>
                                <asp:CheckBoxList ID="chkTerritory" runat="server">
                                     
                                    </asp:CheckBoxList>
                             </ItemTemplate>
                             </asp:TemplateField>
                           </Columns>
                        </asp:GridView>
                     </td>
                  </tr>
               </table>
               <br />

               <asp:Button ID="btnSave" runat="server" CssClass="BUTTON" Text="Save" OnClientClick="return ValidateEmptyValue()" 
                  Width="50px" Height="25px" 
                  onclick="btnSave_Click" />
        </center>
    </div>
     <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
      
       <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
        <link type="text/css" href="../../css/multiple-select.css" rel="Stylesheet" />

        <script type="text/javascript" src="../../JsFiles/multiple-select_2.js"></script>
        <script type="text/javascript">

            $('[id*=ddlSf]').multipleSelect({ includeSelectAllOption: true });
        </script> 
    
     <script type="text/javascript">
         function disable(row) {


             var idString = row.id;
             var $i1 = idString.indexOf("_");
             $i1 = $i1 + 4;
             var $i2 = idString.indexOf("_", $i1);
             var cnt = 0;
             var index = '';


             var idString = row.id;
             var $i1 = idString.indexOf("_");
             $i1 = $i1 + 4;
             var $i2 = idString.indexOf("_", $i1);
             var cId = parseInt(idString.substring($i1, $i2))

             if ((idString.substring($i1, $i2) - 1) < 9) {

                 var cIdprev = parseInt(idString.substring($i1, $i2));


                 index = cnt.toString() + cIdprev.toString();




             }
             else {

                 var cIdprev = parseInt(idString.substring($i1, $i2));
                 index = cIdprev;


             }




                        

           


             


             var hdnwrktype = $('#hdnwrktype').val();


             var ddlwrk = document.getElementById('grdTP_ctl' + index + '_ddlwrktype');

             var ddlwrktxt = ddlwrk.options[ddlwrk.selectedIndex].text;

             var found = hdnwrktype.split(",").indexOf(ddlwrktxt) > -1;



             if (found == true) {
                 //alert('focus');

                 //$("#grdTP_ctl" + index + "_ddlstp").prop("disabled", false);
                 if (cId < 10) {
                   
                     $("#grdTP_ctl0" + cId + "_ddlSf").multipleSelect('enable');
                   

                 }

                 else {
                     $("#grdTP_ctl" + cId + "_ddlSf").multipleSelect('enable');

                    

                 }
             }
             else {
                 // $("#grdTP_ctl" + index + "_ddlstp").prop("disabled", true);
                 // alert('test');
                 // alert('false');

                 if (cId < 10)
                 { 
                     // $("#grdTP_ctl0" + cId + "_ddlSf").selectedIndex = 0
                     //var chkterr = document.getElementById('grdTP_ctl0' + cId + '_ddlSf').multipleSelect;
                     //for (var i = 0;i < chkterr.length; i++)
                     //{
                     //    if (chkterr.options[i].selected)
                     //    {
                     //        chkterr.options[i].selected = false   
                     //    }
                     //}
                     $("#grdTP_ctl0" + cId + "_ddlSf").multipleSelect("disable");  
                     
                    
                 }
                 else
                 {                    
                     $("#grdTP_ctl" + cId + "_ddlSf").multipleSelect("disable");                   
                    
                 }

             }

             //getPlannedlist();

         } 
      </script>
          <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
    </form>
</body>
</html>
