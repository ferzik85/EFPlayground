# EFPlayground
Experiments with EF

# how to setup sql server in wsl2
https://learn.microsoft.com/en-us/sql/linux/quickstart-install-connect-wsl-2?view=sql-server-ver17

core idea: 
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=password" -e "MSSQL_PID=Developer" -e "MSSQL_AGENT_ENABLED=true" -p 14333:1433 --name sqlserver --hostname sqlserver -v sql_volume:/var/opt/mssql/ -d mcr.microsoft.com/mssql/server:2025-latest

check from powershell:
sqlcmd -S localhost,14333 -U sa -P "password" -Q "SELECT @@VERSION"

from SSMS:
Server name: 127.0.0.1,14333
Authentication: SQL Server Authentication
login: sa
password: password
check: Trust server certificate



# EF docs:
https://learn.microsoft.com/en-us/ef/core/get-started/overview/install

# docker
sudo service docker start
docker start sqlserver

# running migration
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet ef migrations add InitialCreate
dotnet ef database update