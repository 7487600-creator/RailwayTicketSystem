using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace DAL
{
    public class RouteRepository : JsonRepository<Route>
    {
        public RouteRepository() : base("routes.json") { }
    }
}
