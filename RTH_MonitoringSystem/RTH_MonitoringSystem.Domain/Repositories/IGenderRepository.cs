using RTH_MonitoringSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTH_MonitoringSystem.Domain.Repositories
{
    public interface IGenderRepository
    {
        Task<Gender?> GetByIdAsync(int id);
    }
}
