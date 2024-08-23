using BusinessLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using TransferObject;

namespace CoffeeManagementTest_75_Nhat
{
    [TestClass]
    public class SupplierTest_75_Nhat
    {
        private SupplierBL supplierBL;
        private int expected_75_Nhat;
        private int actual_75_Nhat;

        [TestInitialize]
        public void Init()
        {
            supplierBL = new SupplierBL();
            expected_75_Nhat = 0;
            actual_75_Nhat = 0;
        }

        [TestMethod]
        public void TC1_Add_ValidSupplier_Returns1() //Thêm nhà cung cấp thành công
        {
            Supplier supplier = new Supplier("SUP100", "Nhà cung cấp A", "Địa chỉ A");
            expected_75_Nhat = 1;
            actual_75_Nhat = supplierBL.AddSupplier(supplier);
            Assert.AreEqual(expected_75_Nhat, actual_75_Nhat);
        }

        [TestMethod]
        public void TC2_Add_DuplicateIdSupplier_Returns0OrException() //TC2: Theem nha cung cap bi trung
        {
            Supplier supplier = new Supplier("SUP100", "Nhà cung cấp A", "Địa chỉ B");
            try
            {
                actual_75_Nhat = supplierBL.AddSupplier(supplier);
                Assert.AreEqual(expected_75_Nhat, actual_75_Nhat);
            }
            catch (Exception ex)
            {
                Assert.IsTrue(ex.Message.Contains("trùng") || ex.Message.Contains("duplicate"));
            }
        }

        [TestMethod]
        public void TC3_GetSuppliers_ReturnsList() //TC3: Lấy danh sách nhà cung cấp
        {
            List<Supplier> list = supplierBL.GetSuppliers();
            actual_75_Nhat = list.Count;
            Assert.IsTrue(actual_75_Nhat >= expected_75_Nhat);
        }

        [TestMethod]
        public void TC4_UpdateSupplier_ValidInfo_Returns1() //TC4: Sửa nhà cung cấp thành công
        {
            Supplier supplier = new Supplier("SUP100", "Cập nhật tên", "Cập nhật địa chỉ");
            expected_75_Nhat = 1;
            actual_75_Nhat = supplierBL.UpdateSupplier(supplier);
            Assert.AreEqual(expected_75_Nhat, actual_75_Nhat);
        }

        [TestMethod]
        public void TC5_DeleteSupplier_ValidId_Returns1() //TC5: Xóa nhà cung cấp bằng ID thành công 
        {
            string id = "SUP100";
            expected_75_Nhat = 1;
            actual_75_Nhat = supplierBL.DeleteSupplier(id);
            Assert.AreEqual(expected_75_Nhat, actual_75_Nhat);
        }

        [TestMethod]
        public void TC6_DeleteSupplier_InvalidId_Returns0() //TC6: Xóa nhà cung cấp bằng iD không thành công 
        {
            string id = "SUP_NOT_EXIST";
            expected_75_Nhat = 0; // 0 NCC được xóa
            actual_75_Nhat = supplierBL.DeleteSupplier(id);
            Assert.AreEqual(expected_75_Nhat, actual_75_Nhat);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TC7_AddSupplier_NullInput_ThrowsException() //TC7: Kiểm tra ngoại lệ nếu giá trị thêm vào là null 
        {
            SupplierBL supplierBL = new SupplierBL();
            supplierBL.AddSupplier(null);
        }

        [TestMethod]
        public void TC8_UpdateSupplier_EmptyFields_Returns0OrThrows() //TC8: Kiểm tra giá trị update có trống hay không
        {
            Supplier supplier = new Supplier("", "", "");
            expected_75_Nhat = 0; //0 NCC được sửa 

            try
            {
                actual_75_Nhat = supplierBL.UpdateSupplier(supplier);
                Assert.AreEqual(expected_75_Nhat, actual_75_Nhat);
            }
            catch (Exception)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void TC9_AddSupplier_FromExcel()
        {
            string filePath_75_Nhat = @"E:\KTPM_BaoCao\KTPM_NUnit_75_Nhat\CoffeeManagement\CoffeeManagementTest_75_Nhat\DataTest_75_Nhat\DataSupplier_75_Nhat.xlsx";
            FileInfo fileInfo_75_Nhat = new FileInfo(filePath_75_Nhat);

            using (var package = new ExcelPackage(fileInfo_75_Nhat))
            {
                var worksheet_75_Nhat = package.Workbook.Worksheets["AddSupplier"];
                for (int row = 2; row <= worksheet_75_Nhat.Dimension.End.Row; row++)
                {
                    string id_75_Nhat = worksheet_75_Nhat.Cells[row, 1].Text;
                    string name_75_Nhat = worksheet_75_Nhat.Cells[row, 2].Text;
                    string address_75_Nhat = worksheet_75_Nhat.Cells[row, 3].Text;
                    string expectedStr_75_Nhat = worksheet_75_Nhat.Cells[row, 4].Text;

                    int expected_75_Nhat = int.TryParse(expectedStr_75_Nhat, out int result) ? result : 0;
                    Supplier supplier = new Supplier(id_75_Nhat, name_75_Nhat, address_75_Nhat);
                    int actual_75_Nhat = supplierBL.AddSupplier(supplier);

                    Assert.AreEqual(expected_75_Nhat, actual_75_Nhat, $" TC AddSupplier dòng {row} thất bại. ID: {id_75_Nhat}, Tên: {name_75_Nhat}, Địa chỉ: {address_75_Nhat}, Expected: {expected_75_Nhat}, Actual: {actual_75_Nhat}");
                }
            }
        }

    }
}
