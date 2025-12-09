<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default_MR.aspx.cs" Inherits="Default_MR" %>

<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>E-Reporting Sales & Analysis</title>
    <link href="css/bootstraps.min.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
   .bodyBgclr {
       /*background:url(https://www.highcharts.com/samples/graphics/skies.jpg) 0% 0%;*/
       background:url(Images/bgclr.jpg) 0% 0%;
       background-size:cover;
    }
    #divChrtRow1
    {
        background:url(http://www.psdgraphics.com/file/colorful-triangles-background.jpg) 0% 0%;
        background-size:cover;
    }
    #divChrtRow1
    {
        background:url(http://www.highcharts.com/images/stories/logohighcharts.png) 0% 0%;
        background-size:cover;
    }
    table, th, td {
        border: 1px solid black;
        border-collapse: collapse;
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
  
   .TextFont
        {
            text-align: center;
            margin-top: 6px;
            height:25px;
        }
        .blink_me {
    -webkit-animation-name: blinker;
    -webkit-animation-duration: 1s;
    -webkit-animation-timing-function: linear;
    -webkit-animation-iteration-count: infinite;
    
    -moz-animation-name: blinker;
    -moz-animation-duration: 1s;
    -moz-animation-timing-function: linear;
    -moz-animation-iteration-count: infinite;
    
    animation-name: blinker;
    animation-duration: 1s;
    animation-timing-function: linear;
    animation-iteration-count: infinite;
}

@-moz-keyframes blinker {  
    0% { opacity: 1.0; }
    50% { opacity: 0.0; }
    100% { opacity: 1.0; }
}

@-webkit-keyframes blinker {  
    0% { opacity: 1.0; }
    50% { opacity: 0.0; }
    100% { opacity: 1.0; }
}

@keyframes blinker {  
    0% { opacity: 1.0; }
    50% { opacity: 0.0; }
    100% { opacity: 1.0; }
}



.exam #lblFN  { padding: 2em 2em 0 2em; } 
#lblFN {
 width: 130px;
 height: 70px;
 background: Red;
 -moz-border-radius: 30px / 30px;
 -webkit-border-radius: 30px / 30px;
 border-radius: 30px / 30px;padding:3px;
}
.modalBackgroundNew
    {
        background-color: Black;
        filter: alpha(opacity=60);
        opacity: 0.6;
    }
    .modalPopupNew
    {
        background-color: #FFFFFF;
        width: 650px;
        border: 3px solid #0DA9D0;
        padding: 0;
    }
    .modalPopupNew .header
    {
        background-color: #2FBDF1;
        height: 20px;
        color: White;
        line-height: 20px;
        text-align: center;
        font-weight: bold;
        font-size: 14px;
        font-family: Verdana;
    }
    .modalPopupNew .body
    {
    
    }
      .modalPopup
    {
        background-color: #FFFFFF;
        width: 650px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }
    .modalPopup .header
    {
        background-color: #2FBDF1;
        height: 30px;
        color: White;
        line-height: 30px;
        text-align: center;
        font-weight: bold;
        border-top-left-radius: 6px;
        border-top-right-radius: 6px;
    }
    .modalPopup .body
    {
      
    }
    .modalPopup .footer
    {
        padding: 6px;
    }
    .modalPopup .yes, .modalPopup .no
    {
        height: 23px;
        color: White;
        line-height: 23px;
        text-align: center;
        font-weight: bold;
        cursor: pointer;
        border-radius: 4px;
    }
    .modalPopup .yes
    {
        background-color: #2FBDF1;
        border: 1px solid #0DA9D0;
    }
    .modalPopup .no
    {
        background-color: #9F9F9F;
        border: 1px solid #5C5C5C;
    }
    div { padding: 20px; }
 .btn {
     background:blue;
     color:#fff;
     border: 1px solid #900;
     padding: 4px 8px;
     border-radius: 4px;
     -moz-border-radius: 4px;
     -webkit-border-radius: 4px;
     margin: 20px;
     text-transform: uppercase;
     text-decoration: none;
     font: bold 12px Verdana, sans-serif;
     text-shadow: 0 0 1px #000;
     box-shadow: 0 2px 2px #aaa;
     -moz-box-shadow: 0 2px 2px #aaa;
     -webkit-box-shadow: 0 2px 2px #aaa;}
    </style>
    <style type="text/css" xml:space="preserve" class="blink">
        div.blink
        {
            text-decoration: blink;
        }
        .roundCorner
{
    border-radius: 25px;
    background-color: #4F81BD;

    text-align :center;
    font-family:arial, helvetica, sans-serif;
    padding: 5px 10px 10px 10px;
    font-weight:bold;
    width:100px;
    height:30px;
} 
        .loader{ background-color: rgba(0,0,0,0.95); height: 100%; width: 100%; position: fixed; z-index: 999; margin-top: 0px; top: 0px;}
        .loader-centered { position: absolute; left: 50%; top: 50%; height: 200px; width: 200px; margin-top: -100px; margin-left: -100px;}
        .object{ width: 50px; height: 50px; background-color: rgba(255,255,255,0); margin-right: auto; margin-left: auto; border: 4px solid #FFF; left: 73px; top: 73px; position: absolute;}

        .square-one {-webkit-animation: first_object_animate 1s infinite ease-in-out; animation: first_object_animate 1s infinite ease-in-out;} 
        .square-two {-webkit-animation: second_object 1s forwards, second_object_animate 1s infinite ease-in-out; animation: second_object 1s forwards, second_object_animate 1s infinite ease-in-out; }    
        .square-three {-webkit-animation: third_object 1s forwards, third_object_animate 1s infinite ease-in-out; animation: third_object 1s forwards, third_object_animate 1s infinite ease-in-out; }       

        @-webkit-keyframes second_object {
	        100% { width: 100px; height:100px; left: 48px; top: 48px; }
        }		
        @keyframes second_object {
	        100% { width: 100px; height:100px; left: 48px; top: 48px; }
        }
        @-webkit-keyframes third_object {
	        100% { width: 150px; height:150px; left: 23px; top: 23px;}
        }		
        @keyframes third_object {
	        100% { width: 150px; height:150px; left: 23px; top: 23px;}
        }

        @-webkit-keyframes first_object_animate {
          0% { -webkit-transform: perspective(100px); }
          50% { -webkit-transform: perspective(100px) rotateY(-180deg); }
          100% { -webkit-transform: perspective(100px) rotateY(-180deg) rotateX(-180deg); }
        }

        @keyframes first_object_animate {
	        0% { 
		        transform: perspective(100px) rotateX(0deg) rotateY(0deg);
		        -webkit-transform: perspective(100px) rotateX(0deg) rotateY(0deg); 
	        } 50% { 
		        transform: perspective(100px) rotateX(-180deg) rotateY(0deg);
		        -webkit-transform: perspective(100px) rotateX(-180deg) rotateY(0deg) ;
	        } 100% { 
		        transform: perspective(100px) rotateX(-180deg) rotateY(-180deg);
		        -webkit-transform: perspective(100px) rotateX(-180deg) rotateY(-180deg);
	        }
        }

        @-webkit-keyframes second_object_animate {
	        0% { -webkit-transform: perspective(200px); }
	        50% { -webkit-transform: perspective(200px) rotateY(180deg); }
	        100% { -webkit-transform: perspective(200px) rotateY(180deg) rotateX(180deg); }
        }	


        @keyframes second_object_animate {
	        0% { 
		        transform: perspective(200px) rotateX(0deg) rotateY(0deg);
		        -webkit-transform: perspective(200px) rotateX(0deg) rotateY(0deg); 
	        } 50% { 
		        transform: perspective(200px) rotateX(180deg) rotateY(0deg);
		        -webkit-transform: perspective(200px) rotateX(180deg) rotateY(0deg) ;
	        } 100% { 
		        transform: perspective(200px) rotateX(180deg) rotateY(180deg);
		        -webkit-transform: perspective(200px) rotateX(180deg) rotateY(180deg);
	        }
        }

        @-webkit-keyframes third_object_animate {
	        0% { -webkit-transform: perspective(300px); }
	        50% { -webkit-transform: perspective(300px) rotateY(-180deg); }
	        100% { -webkit-transform: perspective(300px) rotateY(-180deg) rotateX(-180deg); }
        }

        @keyframes third_object_animate {
	        0% { 
		        transform: perspective(300px) rotateX(0deg) rotateY(0deg);
		        -webkit-transform: perspective(300px) rotateX(0deg) rotateY(0deg); 
	        } 50% { 
		        transform: perspective(300px) rotateX(-180deg) rotateY(0deg);
		        -webkit-transform: perspective(300px) rotateX(-180deg) rotateY(0deg) ;
	        } 100% { 
		        transform: perspective(300px) rotateX(-180deg) rotateY(-180deg);
		        -webkit-transform: perspective(300px) rotateX(-180deg) rotateY(-180deg);
	        }
        }
    </style>
      
     <script type="text/javascript">
         var timer;
         jQuery(function ($) {
             timer = setTimeout(blnk, 0);
         });


         function blnk() {
             $(".blink2").css({ opacity: 0 }).
         animate({ opacity: 1 }, 500, "linear").
         animate({ opacity: 0 }, 300, "linear",
         function () {
             timer = setTimeout(blnk, 0);
         });
         }
    </script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js" type="text/javascript"></script>  
    <script type="text/javascript">
        $(window).load(function () {
            $(".loader").delay(2000).fadeOut("slow");
        });
    </script>
        
    <%-- --%>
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
    <script type="text/javascript" language="javascript">
        window.onload = function () {
            noBack();
        }
        function noBack() {
            window.history.forward();
        }
    </script>
    <script type="text/javascript">
        jQuery(document).ready(function () {
            jQuery("marquee").hover(function () {
                this.stop();
            }, function () {
                this.start();
            });
        });
    </script>
   
  
</head>
<body class="bodyBgclr" id="bodyBg" runat="server">
        <form id="form1" runat="server">
              <div style="margin: 0px;">
        <ucl:Menu ID="menu1" runat="server" />
    </div>
   </form>
</body>
</html>
