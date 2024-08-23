using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using DataLayer;
using System.Data.SqlClient;

namespace BusinessLayer
{
    public class SupplierBL
    {
        private SupplierDL supplierDL;
        public SupplierBL()
        {
            supplierDL = new SupplierDL();
        }

        public List<Supplier> GetSuppliers()
        {
            try
            {
                return (supplierDL.GetSuppliers());
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }
        public int AddSupplier(Supplier supplier)
        {
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));
            try
            {
                return supplierDL.Add(supplier);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }
        public int UpdateSupplier(Supplier supplier)
        {
            try
            {
                return supplierDL.Update(supplier);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public int DeleteSupplier(string supplierId)
        {
            try
            {
                return supplierDL.Delete(supplierId);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }


    }
}
