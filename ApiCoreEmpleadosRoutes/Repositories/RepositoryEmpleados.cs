using ApiCoreEmpleadosRoutes.Data;
using Microsoft.EntityFrameworkCore;
using NugetApiModels.Models;
namespace ApiCoreEmpleadosRoutes.Repositories
{
    public class RepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleados(EmpleadosContext context)
        {
            this.context = context;

        }

        public async Task<List<Empleado>> GetEmpleadosAsync(
            )
        {
            return await this.context.empleados.ToListAsync();

        }
        public async Task<Empleado> FindEmpleadoAsync(int id)
        {
            return await this.context.empleados.FirstOrDefaultAsync(x => x.EmpNo == id);
        }

        public async Task<List<string>> GetOficiosAsync()
        {
            var consulta = (from datos in this.context.empleados
                            select datos.Oficio).Distinct();

            return await consulta.ToListAsync();
        }
        public async Task<List<Empleado>> GetEmpleadosOficiosAsync(string oficio)
        {
            return await this.context.empleados.Where(x => x.Oficio == oficio).ToListAsync();
        }
        public async Task<List<Empleado>> GetEmpleadosSalarioDepartamentoASync(int salario, int idDepartamento)
        {
            return await this.context.empleados.Where(x => x.Salario >= salario && x.DeptNo == idDepartamento).ToListAsync();
        }
    }
}
