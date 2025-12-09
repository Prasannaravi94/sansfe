<?php
$serverName = "134.119.220.250,1433";
$connectionInfo = array(
    "Database" => "Medlay_Thirteen",
    "LoginTimeout" => 30,
    "UID" => "sa",
    "PWD" => "kiYep0-?eprlWR"
);

/* Connect using Windows Authentication. */
$conn = sqlsrv_connect($serverName, $connectionInfo);
$NeedRollBack=false;
if ($conn === false) {
    echo "Unable to connect.</br>";
    die(print_r(sqlsrv_errors(), true));
}
echo($serverName ."Test OK");
?>

