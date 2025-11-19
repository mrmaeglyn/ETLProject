# ETLProject

File "sample-cab-data.csv" should be placed in "ETLProject" folder

After changing the appsettings.json file, it must be copied to "ETLProject\ETLProject.Client\bin\Debug\net8.0".

File CreateScript.sql creates database.

Application creates 29889 rows.

If application would be used for a 10GB CSV input file, we should use batching to read file by parts (e.g. 10 000 rows) and clear "var records = new List<ETLEntity>()" after inserting batch. Then we will keep in memory only part of data (10 000 rows).
