using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.Models
{
    public class MServiceType
    {
        public int serviceTypeID {  get; set; }
        public string serviceType { get; set; } = null!;

        public int DefaultVisitFee { get; set; }

        public int visitDurationMinutes { get; set; }

        public bool isActive {  get; set; }


        public MServiceType(int serviceTypeID, string serviceType, int defaultVisitFee, int visitDurationMinutes, bool isActive)
        {
            this.serviceTypeID = serviceTypeID;
            this.serviceType = serviceType;
            DefaultVisitFee = defaultVisitFee;
            this.visitDurationMinutes = visitDurationMinutes;
            this.isActive = isActive;
        }

        public MServiceType(int serviceTypeID, string serviceType, int defaultVisitFee, int visitDurationMinutes)
        {
            this.serviceTypeID = serviceTypeID;
            this.serviceType = serviceType;
            DefaultVisitFee = defaultVisitFee;
            this.visitDurationMinutes = visitDurationMinutes;
        }

        public MServiceType(string serviceType,int defaultVisitFee,int visitDurationMinutes,bool isActive)
        {
            this.serviceType = serviceType;
            DefaultVisitFee = defaultVisitFee;
            this.visitDurationMinutes = visitDurationMinutes;
            this.isActive = isActive;
        }
    }
}
