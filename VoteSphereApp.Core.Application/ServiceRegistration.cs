using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;

namespace VoteSphereApp.Core.Application
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services) 
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddScoped(typeof(IBaseService<,>), typeof(BaseService<,>));
            services.AddScoped<IElectivePositionService, ElectivePositionService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICitizenService, CitizenService>();
            services.AddScoped<IPoliticalPartyService, PoliticalPartyService>();
            services.AddScoped<IPoliticalLeaderAssignmentService, PoliticalLeaderAssignmentService>();
            services.AddScoped<ICandidateService, CandidateService>();
            services.AddScoped<IPoliticalAllianceRelationshipService, PoliticalAllianceRelationshipService>();
            services.AddScoped<IElectionService, ElectionService>();
            services.AddScoped<IBallotService, BallotService>();
            services.AddScoped<IVoteService, VoteService>();
            return services;
        }
    }
}
