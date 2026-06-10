using AutoMapper;
using RobotContro.Data;
using RobotContro.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RobotContro.AutoMap
{
    /// <summary>
    /// MappingsProfile
    /// </summary>
    public class MappingsProfile : Profile
    {
        /// <summary>
        /// MappingsProfile
        /// </summary>
        public MappingsProfile()
        {
           
            EntityToModel();
        }

        void EntityToModel()
        {
            CreateMap<AdminUser, AdminUserModel>();
        }
    }
}
