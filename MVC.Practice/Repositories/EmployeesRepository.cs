using Microsoft.AspNetCore.Connections;
using MVC.Practice.Interface;
using MVC.Practice.Models;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MVC.Practice.Repositories
{
    public class EmployeesRepository : IEmployeesRepository
    {
        private readonly IConfigurationManager configurationManager;

        //public EmployeesRepository(IConfigurationManager configurationManager)
        //{
        //    this.configurationManager = configurationManager;
        //}
        //public async Task<string> GetEmployeeListNormal()
        //{
        //    return "hello";
        //    //A new expression requires an argument list or(), [], or { }
        //    //after type
        //    //return new List<EmployeeModel>;
        //    // return await new Array(
        //    //    new EmployeeModel()
        //    //    {
        //    //        Id = 1,
        //    //        Name = "ashish",
        //    //        Address = "marutinage",
        //    //        City = "navsari",
        //    //        State = "gujarat",
        //    //        DeprtId = 1
        //    //    },
        //    //     new EmployeeModel
        //    //     {
        //    //         Id = 1,
        //    //         Name = "ashish",
        //    //         Address = "marutinage",
        //    //         City = "navsari",
        //    //         State = "gujarat",
        //    //         DeprtId = 1
        //    //     }
        //    //);

        //    //var items = new List<EmployeeModel>();
        //    //foreach (var imp in employees)
        //    //{
        //    //}           
        //}

        //public async Task<List<EmployeeModel>> GetEmployeeList()
        //{
        //    string connectionString = this.configurationManager.GetConnectionString("ConnectionStrings");
        //    var useSqlServer = new SqlconnectionString(connectionString);
        //    useSqlServer.open();
        //    string query = "select * from tblProduct"
        //    var cmd = new sqlCommand(query, connectionString);
        //    sqlDataReader dr = await cmd.SqldataExecutionAsync();

        //    var employes = new List<EmployeeModel>();
        //    while (dr.read())
        //    {
        //        var empoy = new EmployeeModel
        //        {
        //            Name = Convert.ToString(dr["name"]),
        //            Address = Convert.ToString(dr["Address"]),
        //            City = Convert.ToString(dr["city"]),
        //            State = Convert.ToString(dr["state"]),
        //            Id = Convert.ToInt32(dr["id"]),

        //        };
        //        employes.Add(empoy);
        //    }
        //    return employes;
        //}

        //public async Task<EmployeeModel> GetEmployee(int id)
        //{
        //    string connectionString = this.configurationManager.GetConnectionString("ConnectionStrings");
        //    var useSqlServer = new SqlconnectionString(connectionString);
        //    useSqlServer.open();
        //    string query = "select * from tblProduct where id = @id";
        //    var cmd = new sqlCommand(query, connectionString);
        //    cmd.parameter.addwithvalue("@id", id);
        //    sqlDataReader dr =await cmd.SqldataExecution();

        //    var employes = new List<EmployeeModel>();
        //    while (dr.read())
        //    {
        //        var empoy = new EmployeeModel
        //        {
        //            Name = Convert.ToString(dr["name"]),
        //            Address = Convert.ToString(dr["Address"]),
        //            City = Convert.ToString(dr["city"]),
        //            State = Convert.ToString(dr["state"]),
        //            Id = Convert.ToInt32(dr["id"]),

        //        };
        //        employes.Add(empoy);
        //    }
        //    return employes;
        //}

        //public bool AddEmployee(EmployeeModel employeeObj)
        //{
        //    string connectionString = this.configurationManager.GetConnectionString("ConnectionStrings");
        //    var useSqlServer = new SqlconnectionString(connectionString);
        //    useSqlServer.open();
        //    string query = "insert into tblProduct(name,address,city,state,deprtId)values(@name,@address,@city,@state,@deprtId)";
        //    var cmd = new sqlCommand(query, connectionString);
        //    cmd.parameter.addwithvalue("@Name", employeeObj.Name);
        //    cmd.parameter.addwithvalue("@Address", employeeObj.Address);
        //    cmd.parameter.addwithvalue("@State", employeeObj.State);
        //    cmd.parameter.addwithvalue("@DeprtId", employeeObj.DeprtId);

        //    cmd.parameter.addwithvalue("@City", employeeObj.City);
            
        //    int executeResponse = cmd.sqlNoneExecute();

        //    if (executeResponse >0)
        //    {
        //        return true;

        //    }
        //    return false;
        //}

        //public bool editEmployee(EmployeeModel employeeObj)
        //{
        //    string connectionString = this.configurationManager.GetConnectionString("ConnectionStrings");
        //    var useSqlServer = new SqlconnectionString(connectionString);
        //    useSqlServer.open();
        //    string query = "update tblProduct set name = @name,address=@address,city=@city,state=@state,DeprtId= @DeprtId where id= @id";
        //    var cmd = new sqlCommand(query, connectionString);
        //    cmd.parameter.addwithvalue("@id", employeeObj.Id);
        //    cmd.parameter.addwithvalue("@Name", employeeObj.Name);
        //    cmd.parameter.addwithvalue("@Address", employeeObj.Address);
        //    cmd.parameter.addwithvalue("@State", employeeObj.State);
        //    cmd.parameter.addwithvalue("@City", employeeObj.City);
        //    cmd.parameter.addwithvalue("@DeprtId", employeeObj.DeprtId);
        //    int executeResponse = cmd.sqlNoneExecute();

        //    if (executeResponse > 0)
        //    {
        //        return true;

        //    }
        //    return false;
        //}

        //public async Task<List<CityModel>> CityModelList(int StateId)
        //{
        //    string connectionString = this.configurationManager.GetConnectionString("ConnectionStrings");
        //    var useSqlServer = new SqlConnectionString(connectionString);
        //    useSqlServer.open();
        //    string query = "select * from cities where stateid = @StateId"
        //    var cmd = new sqlCommand(query, connectionString);
        //    cmd.parameter.addWithValue("@StateId" StateId)
        //    sqlDataReader dr = await cmd.SqldataExecution();

        //    var cities = new List<CityModel>();
        //    while (dr.read())
        //    {
        //        var empoy = new CityModel
        //        {
        //            StateId = Convert.ToString(dr["StateId"]),
        //            CityName = Convert.ToString(dr["CityName"]),
        //            CityId = Convert.ToString(dr["CityId"]),
                    
        //        };
        //        cities.Add(empoy);
        //    }
        //    return cities;
        //}

        //public async Task<List<StateModel>> stateModelList()
        //{
        //    string connectionString = this.configurationManager.GetConnectionString("ConnectionStrings");
        //    var useSqlServer = new SqlConnectionString(connectionString);
        //    useSqlServer.open();
        //    string query = "select * from tbleState"
        //    var cmd = new sqlCommand(query, connectionString);
        //    cmd.parameter.addWithValue("@StateId" StateId)
        //    sqlDataReader dr = await cmd.SqldataExecutionAsync();

        //    var states = new List<StateModel>();
        //    while (dr.read())
        //    {
        //        var empoy = new StateModel
        //        {
        //            StateId = Convert.ToString(dr["StateId"]),
        //            StateName = Convert.ToString(dr["CityName"]),
        //        };
        //        states.Add(empoy);
        //    }
        //    return states;
        //}

    }
}
