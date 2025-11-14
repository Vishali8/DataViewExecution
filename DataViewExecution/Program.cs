using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataViewExecution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //new Program().CreateAndDisplayDataview();
            // new Program().SortingDataView();
            //new Program().FIlteringrow();
            new Program().AddUpdateDelete();
            Console.ReadKey();
        }
        public void CreateAndDisplayDataview()
        {
            try
            {
                string connectionstring = "data source = (localdb)\\MSSQLLocalDB; database = EmployeeDB; integrated security = SSPI";
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    SqlDataAdapter dataadapter = new SqlDataAdapter("SELECT Id, Name, Email, Mobile, Age, Salary, Department FROM EMPLOYEE", connection);
                    DataTable employeetable = new DataTable();
                    dataadapter.Fill(employeetable);

                    DataView dataview1 = new DataView(employeetable);
                    Console.WriteLine("accessing data view using for loop: ");
                    for (int i = 0; i < dataview1.Count; i++)
                    {
                        Console.WriteLine(dataview1[i].Row[0] + ", " + dataview1[i].Row[1] + ", " + dataview1[i].Row[2] + ", " + dataview1[i].Row[3] + ", " + dataview1[i].Row[4] + ", " + dataview1[i].Row[5] + ", " + dataview1[i].Row[6]);
                    }
                    Console.WriteLine("creating instance using defaultview");
                    DataView dataview2 = employeetable.DefaultView;
                    foreach (DataRowView rowView in dataview2)
                    {
                        DataRow dataRow = rowView.Row;
                        Console.WriteLine("ID: " + dataRow[0] + ", Name: " + dataRow[1] + ", Email: " + dataRow[2] + ", Mobile: " + dataRow[3] + " ,Age: " + dataRow[4] + " ,Salary: " + dataRow[5] + " ,Department: " + dataRow[6]);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SortingDataView()
        {
            try
            {
                string connectionstring = "data source = (localdb)\\MSSQLLocalDB; database = EmployeeDB; integrated security = SSPI";
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    SqlDataAdapter dataadapter = new SqlDataAdapter("SELECT Id, Name, Email, Mobile, Age, Salary, Department FROM EMPLOYEE", connection);
                    DataTable employeetable = new DataTable();
                    dataadapter.Fill(employeetable);

                    DataView dataview1 = new DataView(employeetable);
                    dataview1.Sort = "Name ASC";
                    Console.WriteLine("accessing data view using for loop with sorting: ");
                    for (int i = 0; i < dataview1.Count; i++)
                    {
                        Console.WriteLine(dataview1[i].Row[0] + ", " + dataview1[i].Row[1] + ", " + dataview1[i].Row[2] + ", " + dataview1[i].Row[3] + ", " + dataview1[i].Row[4] + ", " + dataview1[i].Row[5] + ", " + dataview1[i].Row[6]);
                    }
                    Console.WriteLine("creating instance using defaultview with 2 sorting");
                    DataView dataview2 = employeetable.DefaultView;
                    dataview2.Sort = "Name ASC, Department DESC";

                    foreach (DataRowView rowView in dataview2)
                    {
                        DataRow dataRow = rowView.Row;
                        Console.WriteLine("ID: " + dataRow[0] + ", Name: " + dataRow[1] + ", Email: " + dataRow[2] + ", Mobile: " + dataRow[3] + " ,Age: " + dataRow[4] + " ,Salary: " + dataRow[5] + " ,Department: " + dataRow[6]);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void FIlteringrow()
        {
            try
            {
                string connectionstring = "data source = (localdb)\\MSSQLLocalDB; database = EmployeeDB; integrated security = SSPI";
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    SqlDataAdapter dataadapter = new SqlDataAdapter("SELECT Id, Name, Email, Mobile, Age, Salary, Department FROM EMPLOYEE", connection);
                    DataTable employeetable = new DataTable();
                    dataadapter.Fill(employeetable);

                    DataView dataview1 = new DataView(employeetable);
                    dataview1.RowFilter = "Age=28";
                    Console.WriteLine("accessing data view using for loop with filtering: ");
                    for (int i = 0; i < dataview1.Count; i++)
                    {
                        Console.WriteLine(dataview1[i].Row[0] + ", " + dataview1[i].Row[1] + ", " + dataview1[i].Row[2] + ", " + dataview1[i].Row[3] + ", " + dataview1[i].Row[4] + ", " + dataview1[i].Row[5] + ", " + dataview1[i].Row[6]);
                    }
                    Console.WriteLine("creating instance using defaultview with 2 filtering");
                    DataView dataview2 = employeetable.DefaultView;
                    dataview2.RowFilter = "Age=28 AND Department='HR'";
                    foreach (DataRowView rowView in dataview2)
                    {
                        DataRow dataRow = rowView.Row;
                        Console.WriteLine("ID: " + dataRow[0] + ", Name: " + dataRow[1] + ", Email: " + dataRow[2] + ", Mobile: " + dataRow[3] + " ,Age: " + dataRow[4] + " ,Salary: " + dataRow[5] + " ,Department: " + dataRow[6]);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void AddUpdateDelete()
        {
            try
            {
                string connectionstring = "data source = (localdb)\\MSSQLLocalDB; database = EmployeeDB; integrated security = SSPI";
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    SqlDataAdapter dataadapter = new SqlDataAdapter("SELECT Id, Name, Email, Mobile, Age, Salary, Department FROM EMPLOYEE", connection);
                    DataTable employeetable = new DataTable();
                    dataadapter.Fill(employeetable);

                    DataView dataview1 = new DataView(employeetable);
                    dataview1.AllowNew=true;
                    DataRowView newRow = dataview1.AddNew();
                    newRow["Id"] = 108;
                    newRow["Name"] = "New Name";
                    newRow["Mobile"] = "New Mobile";
                    newRow["Age"] = 27;
                    newRow["Salary"] = 20000;
                    newRow["Department"] = "IT";


                    Console.WriteLine("data in dataview table: ");
                    foreach(DataRowView rowview in dataview1)
                    {
                        DataRow row = rowview.Row;
                        Console.WriteLine(row[0] + ", " +row[1] + ", " + row[2] + ", " +row[3] + ", " + row[4] + ", " + row[5] + ", " + row[6]);
                    }
                    Console.WriteLine("data in data table");
                    
                    foreach (DataRow row in employeetable.Rows)
                    {
                        
                        Console.WriteLine("ID: " + row[0] + ", Name: " + row[1] + ", Email: " + row[2] + ", Mobile: " + row[3] + " ,Age: " + row[4] + " ,Salary: " + row[5] + " ,Department: " + row[6]);
                    }

                    // data updation
                    dataview1.AllowEdit = true;
                    foreach(DataRowView rowView in dataview1)
                    {
                        if (Convert.ToString(rowView["Department"]) == "HR")
                        {
                            rowView["Salary"] = Convert.ToInt32(rowView["Salary"]) + 10000;
                        }
                    }

                    Console.WriteLine("After Updation");

                    foreach(DataRowView rowview in dataview1)
                    {
                        DataRow row = rowview.Row;
                        Console.WriteLine(row[0]+", " + row[1]+", " + row[2]+", " + row[3]+", " + row[4]+", "+row[5]+", "+row[6]);
                    }

                    Console.WriteLine("Deleting data: ");
                    dataview1.AllowDelete=true;

                    foreach(DataRowView rowview in dataview1)
                    {
                        if (Convert.ToString(rowview["Department"]) == "HR")
                        {
                            rowview.Delete();
                        }
                    }
                    Console.WriteLine("After deletion: ");
                    foreach(DataRowView rowview in dataview1)
                    {
                        DataRow row = rowview.Row;
                        Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2] + ", " + row[3] + ", " + row[4] + ", " + row[5] + ", " + row[6]);
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
