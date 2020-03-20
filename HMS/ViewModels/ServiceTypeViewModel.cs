using HMS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.ViewModels
{
    public class ServiceTypeViewModel
    {
        public int ServiceTypeID { get; set; }

        [DisplayName("Service Type Name")]
        public string ServiceTypeName { get; set; }
        public bool Active { get; set; }


        public static implicit operator ServiceTypeViewModel(ServiceType ServiceType)
        {
            return new ServiceTypeViewModel
            {
                ServiceTypeID = ServiceType.ServiceTypeID,
                ServiceTypeName = ServiceType.ServiceTypeName,
                Active = ServiceType.Active
            };
        }


        public static implicit operator ServiceType(ServiceTypeViewModel vm)
        {
            return new ServiceType
            {
                ServiceTypeID = vm.ServiceTypeID,
                ServiceTypeName = vm.ServiceTypeName,
                Active = vm.Active
            };
        }
    }
}
