Steps to Run the Demo Application

1) Restore the Database
	Restore the ReactDBProd.bak file to your SQL Server instance.

2) Run the Application
	Open the solution in Visual Studio 2022 and start the application.

3) Run the CSV Parser
	On the Home page, upload the tableConvert.com_cf3mh8.csv file by clicking the Upload CSV button.
	Once processed, the results will be displayed below.

4) Access the "Fetch Product" Page
	Use the following credentials to log in. Upon successful login, the "Fetch Product" page will be displayed:
		Email: TEST1@GGG.JJJ
		Password: Abc@123

5) Login and Logout Functionality
	After logging out, access to the Fetch Product page will be restricted.
	Please log in again to regain access.

6) Create a New User (Optional)
	To register a new user, use the below curl command in Postman or any other API testing tool.


curl --location 'http://localhost:63457/api/Account/Register' \
--header 'Accept: */*' \
--header 'Accept-Language: en-US,en;q=0.9' \
--header 'Connection: keep-alive' \
--header 'Origin: http://localhost:63457' \
--header 'Referer: http://localhost:63457/addemployee' \
--header 'Sec-Fetch-Dest: empty' \
--header 'Sec-Fetch-Mode: cors' \
--header 'Sec-Fetch-Site: same-origin' \
--header 'User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36' \
--header 'sec-ch-ua: "Google Chrome";v="131", "Chromium";v="131", "Not_A Brand";v="24"' \
--header 'sec-ch-ua-mobile: ?0' \
--header 'sec-ch-ua-platform: "Windows"' \
--form 'email="Test2@ggg.jjj"' \
--form 'password="Abc@123"' \
--form 'confirmpassword="Abc@123"' \
--form 'fullName="dfgdgsd1"'


