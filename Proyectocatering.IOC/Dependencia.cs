using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Proyectocatering.DAL.DBCONTEXT;
using Microsoft.EntityFrameworkCore;
//using Proyectocatering.Dal.implementacion;
//using Proyectocatering.Dal.interfaces;
//using Proyectocatering.Bll.implementacion;
//using Proyectocatering.Bll.interfaces;



namespace Proyectocatering.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddDbContext<CateringMgContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("CadenaSQL"));



            });

        }    
    }
}
