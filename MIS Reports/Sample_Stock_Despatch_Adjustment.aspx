<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Sample_Stock_Despatch_Adjustment.aspx.cs" Inherits="MIS_Reports_Sample_Stock_Despatch_Adjustment" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sample Stock Despatch Adjustment</title>
<link type="text/css" rel="Stylesheet" href="../css/rptMissCall.css" />
    <link type="text/css" rel="stylesheet" href="../css/Grid.css" />
    <link type="text/css" rel="stylesheet" href="../css/style.css" />
     <script type="text/javascript">
         var popUpObj;
         function showModalPopUp(sfcode, fmon, fyr, tmon, tyr, sf_name, div_code) {
             //popUpObj = window.open("VisitDetailsReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
             popUpObj = window.open("rptInputstatus_New_New.aspx?sfcode=" + sfcode + "&FMonth=" + fmon + "&FYear=" + fyr + "&TMonth=" + tmon + "&TYear=" + tyr + "&sf_name=" + sf_name + "&div_code=" + div_code,
    "ModalPopUp",
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=900," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
             popUpObj.focus();
             $(popUpObj.document.body).ready(function () {
                 //var ImgSrc = "https://s3.postimg.org/d8ztbxaub/loading14.gif"
                 var ImgSrc = "https://s27.postimg.org/ke5a9z0o3/11_8_little_loader.gif"
                 $(popUpObj.document.body).append('<div><p style="color:orange;">Loading Please Wait.....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:650px; height: 300px;position: fixed;top: 20%;left: 10%;"  alt="" /></div>');
             });
         }
   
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
        $('form').live("submit", function () {
            ShowProgress();
        });
    </script>
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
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
            $('#btnGo').click(function () {

                var SName = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (SName == "---Select Clear---") { alert("Select Field Force Name."); $('#ddlFieldForce').focus(); return false; }
                 


                var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
            




                var mnth = frmMonth, yr = parseInt(frmYear), validate = '', tmp = '';
                if ((frmMonth <= toMonth && parseInt(frmYear) === parseInt(toYear)) || (parseInt(frmYear) < parseInt(toYear) && (frmMonth <= toMonth || frmMonth >= toMonth))) {
                     
                }
                else {
                    alert("Select Valid Month & Year...");
                    $('#ddlFMonth').focus(); return false;
                }
            });
        }); 
    </script>
    <style type="text/css">
          .ddl
        {
            border:1px solid #1E90FF;
           border-radius:4px;
            margin:2px;
         
            
                  
        
       background-image:url('css/download%20(2).png');
            background-position:88px;
            background-position:88px;
            background-repeat:no-repeat;
            text-indent: 0.01px;/*In Firefox*/
            text-overflow: '';/*In Firefox*/
        }
        .dd
        {
            border:1px solid #1E90FF;
           border-radius:4px;
            margin:2px;
         
         
         
            
                     
         background-image:url('css/download%20(2).png');
            background-position:88px;
            background-repeat:no-repeat;
            text-indent: 0.01px;/*In Firefox*/
            text-overflow: '';/*In Firefox*/
        }
        .ddl1
        {
           
            border:1px solid #1E90FF;
             border-radius:5px;
                    
      width: 190px;
    height: 21px;
    font:bold;
         background-image:url('Images/arrow_sort_d.gif');
          
            background-repeat:no-repeat;
            text-indent: 0.01px;/*In Firefox*/
            text-overflow:
            
        }
    </style>
    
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
</head>
<body>
    <form id="form1" runat="server">
    <div>
          <div id="Divid" runat="server">
        </div>

           <center >
          <%--<asp:UpdatePanel ID="updatepanel4" runat="server">
              <ContentTemplate>--%>
           <br />
             <table >
                 <tr>
                     <td align="left" class="stylespc" width="120px">
                        <asp:Label ID="lbldate" runat="server" SkinID="lblMand" Text="As On Date : "></asp:Label>
                    </td>
                      <td align="left">
                        <asp:Label ID="lbldatevalue" runat="server" SkinID="lblMand" Font-Size="12px"></asp:Label>
                    </td>
                 </tr>
               <tr>
                   <td align="left" class="stylespc" width="120px">
                        <asp:Label ID="lblFF" runat="server" SkinID="lblMand" Text="Fieldforce Name"></asp:Label>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA" 
            ToolTip="Enter Text Here"></asp:TextBox>
                        <asp:DropDownList ID="ddlFieldForce" runat="server" Width="300px" SkinID="ddlRequired" >                        
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlSF" runat="server" SkinID="ddlRequired" Visible="false"  CssClass="ddl">
                        </asp:DropDownList>
                    </td>
               </tr>    
                                      
             </table>  
             <br />                
              <asp:Button ID="btnGo" runat="server" Width="40px" Height="25px" Text="Go" CssClass="BUTTON" OnClick="btnGo_Click" />
        <asp:Button ID="btnclr" runat="server" Width="40px" Height="25px" Text="Clear" CssClass="BUTTON" OnClick="btnClear_Click" />
                            <table width="100%" align="center">
                    <tr>
                        <td align="center">
                            <asp:GridView ID="grdDespatch" runat="server" Width="70%" HorizontalAlign="Center" EmptyDataText="No Records Found"
                                AutoGenerateColumns="false" GridLines="None" CssClass="mGrid" AlternatingRowStyle-CssClass="alt"  
                               AllowSorting="True" RowStyle-Wrap="false">
                                <HeaderStyle Font-Bold="False" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Gift_Code" ItemStyle-HorizontalAlign="Left" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblprd_Code" runat="server" Width="120px" Text='<%#Eval("Product_Code_SlNo")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                  
                                    <asp:TemplateField HeaderText="Product Name" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPrd_Name" runat="server" Width="220px" Text='<%#Eval("Product_Detail_Name")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Opening Bal" ItemStyle-HorizontalAlign="right" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblopening" runat="server" Width="150px" Text='<%# Bind("opening") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                      <asp:TemplateField HeaderText="Despatch Qty" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDespatch" runat="server" Width="150px" Text='<%# Bind("Despatch_Qty") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Issued Qty" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblissued" runat="server" Width="150px" Text='<%# Bind("issued") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Closing Qty" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblclosing" runat="server" Width="150px" Text='<%# Bind("closing") %>'></asp:Label>  
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Adjustment Qty" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate> 
                                              <asp:textbox ID="lblAdjustQty" runat="server" Width="150px"></asp:textbox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   
                                </Columns>
                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                        </td>
                    </tr>
               
            </table>
               <br />                
              <asp:Button ID="btnupdate" runat="server" Width="50px" Text="Update" CssClass="BUTTON" Visible="false" OnClick="btnUpdate_Click" />
                 </center>
    </div>
    </form>
</body>
</html>

