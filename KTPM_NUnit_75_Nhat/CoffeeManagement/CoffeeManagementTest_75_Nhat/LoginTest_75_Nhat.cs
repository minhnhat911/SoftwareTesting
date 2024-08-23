using BusinessLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using System;
using System.IO;
using TransferObject;

namespace CoffeeManagementTest_75_Nhat
{
    [TestClass]
    public class LoginTest_75_Nhat
    {
        private LoginBL loginBL;
        public TestContext TestContext { get; set; }


        [TestInitialize]
        public void Setup() //Setup dữ liệu dùng chung 
        {
            loginBL = new LoginBL();
        }

        [TestMethod]
        public void TC1_Login_CorrectUsernamePassword_ReturnsTrue() //TC1: Pass đúng username, password
        {
            Account acc = new Account("admin", "123");
            bool result = loginBL.Login(acc);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TC2_Login_WrongPassword_ReturnsFalse() //TC2: PASS Test IsFalse username, password
        {
            Account acc = new Account("admin", "wrong");
            bool result = loginBL.Login(acc);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TC3_Login_EmptyUsername_ReturnsFalse() //TC3: PASS Test IsFalse không nhập username,chỉ nhập password
        {
            Account acc = new Account("", "123456");
            bool result = loginBL.Login(acc);
            Assert.IsFalse(result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TC4_Login_NullInput_ThrowsException() //TC4: PASS Test có xuất ra ngoại lệ ArgumentNullException không
        {
            LoginBL loginBL = new LoginBL();
            loginBL.Login(null);
        }

        //Liên kết Testdata với project
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            @".\DataTest_75_Nhat\TestData_75_Nhat.csv",
            "TestData_75_Nhat#csv",
            DataAccessMethod.Sequential)]

        [TestMethod]
        public void TC5_TestWithDataSource_75_Nhat()
        {
            // Lấy dữ liệu từ file
            string username_75_Nhat = TestContext.DataRow[0].ToString();
            string password_75_Nhat = TestContext.DataRow[1].ToString();
            string ExpectedResult_75_Nhat = TestContext.DataRow[2].ToString();

            // Parse ExpectedResult từ string về bool
            bool expected_75_Nhat = bool.Parse(ExpectedResult_75_Nhat);

            // Gọi hàm login
            Account acc = new Account(username_75_Nhat, password_75_Nhat);
            bool actual_75_Nhat = loginBL.Login(acc);

            // So sánh kết quả thực tế với mong đợi
            Assert.AreEqual(expected_75_Nhat, actual_75_Nhat, $"Login test failed for user: {username_75_Nhat}, pass: {password_75_Nhat}");
        }

        // Test Case 6 - Kiểm thử từ file Excel
        [TestMethod]
        public void TC6_TestWithExcelData_75_Nhat()
        {
            string filePath_75_Nhat = @".\DataTest_75_Nhat\TestLoginExcel_75_Nhat.xlsx"; // Đường dẫn tới file Excel
            FileInfo fileInfo_75_Nhat = new FileInfo(filePath_75_Nhat);

            using (var package = new ExcelPackage(fileInfo_75_Nhat))
            {
                ExcelWorksheet worksheet_75_Nhat = package.Workbook.Worksheets[0]; // Chọn sheet đầu tiên trong file Excel

                // Duyệt qua các dòng trong sheet
                for (int row = 2; row <= worksheet_75_Nhat.Dimension.End.Row; row++) // Bắt đầu từ dòng 2 (dòng 1 là header)
                {
                    string username_75_Nhat = worksheet_75_Nhat.Cells[row, 1].Text; // Cột 1 là username
                    string password_75_Nhat = worksheet_75_Nhat.Cells[row, 2].Text; // Cột 2 là password
                    string expectedResult_75_Nhat = worksheet_75_Nhat.Cells[row, 3].Text; // Cột 3 là expected result

                    bool expected_75_Nhat = bool.Parse(expectedResult_75_Nhat); // Chuyển đổi expectedResult thành bool

                    // Gọi hàm login
                    Account acc = new Account(username_75_Nhat, password_75_Nhat);
                    bool actual_75_Nhat = loginBL.Login(acc);

                    // So sánh kết quả thực tế với kết quả mong đợi
                    Assert.AreEqual(expected_75_Nhat, actual_75_Nhat, $"Login test failed for user: {username_75_Nhat}, pass: {password_75_Nhat}");
                }
            }
        }
    }
}

