using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class TestimonialLogicRepository : Repository<Testimonial>
    {
        private AppDbContext _context;
        public TestimonialLogicRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Testimonial Update(Testimonial obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
