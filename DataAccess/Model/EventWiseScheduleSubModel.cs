using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class EventWiseScheduleSubModel
    {
        public EventMaster ET { get; set; }
        public EventwisescheduleMaster ES { get; set; }
        public EventWiseScheduleSubModel()
        {
            ET = new EventMaster();
            ES = new EventwisescheduleMaster();
        }
    }
}
