<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptDocVisitWisePC_f1.aspx.cs" Inherits="MasterFiles_ActivityReports_Default_f1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title></title>
    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <%--<script type="text/javascript">
        var $j = jQuery.noConflict();
        $j(document).ready(function () {
            $j.ajax({
                type: "POST",
                url: "rptDocVisitWisePC.aspx/GetDocVisit",
                contentType: "application/json; charset=utf-8",
                data: '',
                dataType: "json",
                success: function (data) {
                    alert(data.d.length);
                    //var rows = '<table id="tblCall" cellpadding="10" cellspacing="10" class="tblCall" style="min-width:95%;max-width:100%;">';
                    //rows += '<tr>';
                    //rows += '<th style="background-color: #0097AC; border:solid 1px Black;color:white;height:20px">Doctor Name</th>';
                    //rows += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Qty</th>';
                    //rows += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Rate</th>';
                    //rows += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Amount</th>';
                    //rows += '</tr>';
                   
                    var arrary = [];
                    arrary = data.d;                  

                  
                    
                    var FilterValue = data.d[data.d.length - 1].FilterArray;                   
                    //alert(FilterValue);
                    FilterValue = FilterValue.slice(0, -1);
                    var data1 = [];                    
                    data1 = FilterValue.split(',');
                    data1 = unique(data1);
                    var Cnt = 0;
                    for (var i = 0; i < data1.length; i++)
                    {
                        var TotCount = data1;
                        Cnt += 1;
                        var tbRow1='';
                        var tbRow2 = '';


                        
                        tbRow1 += '<table id="tblvisit" cellpadding="10" cellspacing="10" class="tblCall" style="min-width:95%;max-width:100%;">'
                        tbRow1 += '<tr>';
                        tbRow1 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Doctor Name </th>';
                        tbRow1 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Qty </th>';
                        tbRow1 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Rate </th>';
                        tbRow1 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Value </th>';
                        tbRow1 += '</tr>';

                        tbRow2 += '<table id="tblvisit2" cellpadding="10" cellspacing="10" class="tblCall" style="min-width:95%;max-width:100%;">'
                        tbRow2 += '<tr>';
                        tbRow2 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Camptor Name </th>';
                        tbRow2 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Qty </th>';
                        tbRow2 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Rate </th>';
                        tbRow2 += '<th  style="background-color: #0097AC; border:solid 1px Black;color:white;">Value </th>';
                        tbRow2 += '</tr>';
                        
                        for (var j = 0; j < data.d.length; j++) {
                            var rank = data.d[j].Rank;
                            var visit = data.d[j].visit;
                            if ((Cnt == rank) && "v1" == visit) {
                                tbRow1 += "<tr>";
                                tbRow1 += "<td class='tdTable'>" + data.d[j].OPName + "</td>";
                                tbRow1 += "<td class='tdTable'>" + data.d[j].OPQty + "</td>";
                                tbRow1 += "<td class='tdTable'>" + data.d[j].OPRate + "</td>";
                                tbRow1 += "<td class='tdTable'>" + data.d[j].OPValue + "</td>";
                                tbRow1 += "</tr>";

                            }

                            if ((Cnt == rank) && "v2" == visit) {
                                
                                tbRow2 += "<tr'>";
                                tbRow2 += "<td class='tdTable'>" + data.d[j].OPName + "</td>";
                                tbRow2 += "<td class='tdTable'>" + data.d[j].OPQty + "</td>";
                                tbRow2 += "<td class='tdTable'>" + data.d[j].OPRate + "</td>";
                                tbRow2 += "<td class='tdTable'>" + data.d[j].OPValue + "</td>";
                                tbRow2 += "</tr>";
                            }
                        }
                        tbRow1 += "</table>";
                        tbRow2 += "</table>";

                        $j("#DCVisit").append(tbRow1);
                        $j("#DCVisit").append('</br>');
                        $j("#DCVisit").append(tbRow2);
                    }


                    
                    //$j("#DCVisit").append(tbRow1);
                    //$j("#DCVisit").append(tbRow2);

                }
            });
        });
        function unique(list) {

            var result = [];
            for (i = 0; i < list.length; i++) {
                if (result.indexOf(list[i]) == -1) {
                    result.push(list[i])
                }
            }

            return result;
        }
    </script>--%>
   <style type="text/css">
        .tr_det_head
        {
            font-family: Verdana;
            color: White;
            font-size: 9pt;
            height: 22px;
            font-weight: bold;
            font-family: Calibri;
            background: #0097AC;
            border-color: Black;
        }
   </style>
</head>
<body>
    <form id="form1" runat="server">
    <center>
        <div>
            <asp:Label ID="lblHead" SkinID="lblMand" Font-Underline="true" Font-Bold="true" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblDoc" SkinID="lblMand" Font-Underline="true" Font-Bold="true" runat="server"></asp:Label>
        </div>
    </center>
    <div id="DCVisit">
    </div>
        
    </form>
</body>
</html>
