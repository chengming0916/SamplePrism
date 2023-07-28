using SamplePrism.ApiServer.Lib;
using SamplePrism.Domain.Models.Tickets;
using SamplePrism.Persistance;
using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace SamplePrism.ApiServer.Controllers
{
    [Export]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class TicketsController : SambaApiController
    {
        private readonly ITicketDao _ticketDao;

        [ImportingConstructor]
        public TicketsController(ITicketDao ticketDao)
        {
            _ticketDao = ticketDao;
        }

        //GET =>  http://localhost:8080/api/{token}/Tickets/
        public IEnumerable<Ticket> GetAllTickets()
        {
            ValidateToken();
            return _ticketDao.GetAllTickets();
        }

        //GET =>  http://localhost:8080/api/{token}/Tickets/{id}
        public Ticket GetTicketById(int id)
        {
            ValidateToken();
            return _ticketDao.GetTicketById(id);
        }
    }
}