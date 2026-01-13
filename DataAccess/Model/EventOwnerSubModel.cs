using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class EventOwnerSubModel
    {
        public UserMaster RC { get; set; }
        public UserAnalyticsMaster DG { get; set; }
        public EventOwnerSubModel()
        {
            RC = new UserMaster();
            DG = new UserAnalyticsMaster();
        }
    }
}