using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;

namespace DataLayer
{
    public class SupplierDL:DataProvider
    {

        public List<Supplier> GetSuppliers()
        {
            string sql = "SELECT * FROM Supplier";
            string id, name, address;
            List<Supplier> suppliers = new List<Supplier>();
            try
            {
                Connect();
                SqlDataReader reader = MyExcuteReader(sql, CommandType.Text);
                while (reader.Read())
                {
                    id = reader[0].ToString();
                    name = reader["name"].ToString();
                    address = reader[2].ToString();
                    Supplier supplier = new Supplier(id, name, address);
                    suppliers.Add(supplier);
                }
                reader.Close();
                return suppliers;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }

        public int Add(Supplier supplier)
        {
            string sql = "INSERT INTO Supplier (id, name, address) VALUES ('" + supplier.Id + "','" + supplier.Name + "','" + supplier.Address + "')";
            try
            {               
                return MyExcuteNonQuery(sql, CommandType.Text);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }

        public int Update(Supplier supplier)
        {
            string sql = "UPDATE Supplier SET name = '" + supplier.Name + "', address = '" + supplier.Address + "' WHERE id = '" + supplier.Id + "'";
            try
            {
                return MyExcuteNonQuery(sql, CommandType.Text);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }


        public int Delete(string id)
        {
            string sql = "DELETE FROM Supplier WHERE id = @id";
            try
            {
                Connect();
                SqlCommand cmd = new SqlCommand(sql, Connection);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect();
            }
        }

        }
}





