<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Payslip_Files_Upload.aspx.cs" Inherits="MasterFiles_Options_Payslip_Files_Upload" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payslip Files Upload</title>
</head>
<body>
    <form id="form1" runat="server">
     <ucl:Menu ID="menu1" runat="server" />
    <br />
    <div>
    <center>
     <asp:FileUpload ID="fileUploadZipFiles" runat="server" />

     <br />
     <br />
        <asp:Button ID="btnExtractZipFiles" runat="server"  Width="120px" Height="25px" BackColor="LightBlue"
            onclick="btnExtractZipFiles_Click" Text="Upload Zip Files" />
    </center>
    </div>
    </form>
</body>
</html>
