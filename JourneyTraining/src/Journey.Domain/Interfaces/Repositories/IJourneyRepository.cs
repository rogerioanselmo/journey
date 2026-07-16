using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Journey.Domain.Entities;
using System.Threading.Tasks;

namespace Journey.Domain.Interfaces.Repositories
{
    public interface IJourneyRepository
    {
        public Task<IEnumerable<JourneyEntity>> GetAllJourneyAsync();
    }
}
