echo off

cd .\Expressium.LivingDoc.UnitTests\bin\Debug\net8.0

del .\Samples\Coffeeshop.html
Expressium.LivingDoc.Cli.exe --history --input .\Samples\coffeeshop.ndjson .\Samples\History\Coffee*.ndjson --output .\Samples\Coffeeshop.html --title "Expressium.Coffeeshop.Web.API.Tests" .\Samples\properties.json
start .\Samples\Coffeeshop.html
