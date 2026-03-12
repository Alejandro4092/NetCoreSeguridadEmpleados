using Microsoft.EntityFrameworkCore;
using NetCoreSeguridadEmpleados.Data;
using NetCoreSeguridadEmpleados.Models;

namespace NetCoreSeguridadEmpleados.Repositories
{
    public class RepositoryHospital
    {
        private HospitalContext context;

        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            return await context.Empleados.ToListAsync();
        }

        public async Task<Empleado> FindEmpleadoAsync(int idEmpleado)
        {
            return await context.Empleados.FirstOrDefaultAsync(x => x.IdEmpleados == idEmpleado);
        }

        public async Task<List<Empleado>> GetEmpleadosDepartamentoAsync(int idDepartamento)
        {
            return await this
                .context.Empleados.Where(z => z.IdDepartamento == idDepartamento)
                .ToListAsync();
        }

        public async Task UpdateSalarioEmpleadosAsync(int idDepartamento, int incremento)
        {
            List<Empleado> empleados = await this.GetEmpleadosDepartamentoAsync(idDepartamento);
            foreach (Empleado emp in empleados)
            {
                emp.Salario += incremento;
            }
            await this.context.SaveChangesAsync();
        }

        public async Task<Empleado> LogInEmpleadoAsync(string apellido, int idEmpleado)
        {
            Empleado empleado = await this.context.Empleados.FirstOrDefaultAsync(z =>
                z.Apellido == apellido && z.IdEmpleados == idEmpleado
            );

            return empleado;
        }

        public async Task<bool> TieneSubordinadosAsync(int idEmpleado)
        {
            int subordinados = await this
                .context.Empleados.Where(e => e.Director == idEmpleado)
                .CountAsync();

            return subordinados > 0;
        }

        public async Task DeleteEmpleadoAsync(int idEmpleado)
        {
            var empleado = await this.FindEmpleadoAsync(idEmpleado);
            if (empleado != null)
            {
                this.context.Empleados.Remove(empleado);
                await this.context.SaveChangesAsync();
            }
        }
    }
}
