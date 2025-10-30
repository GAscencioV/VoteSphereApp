using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Interfaces;
using VoteSphereApp.Infrastructure.Persistence.Context;
using VoteSphereApp.Infrastructure.Persistence.Repositories;

namespace VoteSphereApp.Infrastructure.Persistence
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddPersistenceLayer(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddDbContext<ApplicationDbContext>
            (
                opt => opt.UseSqlServer(configuration.GetConnectionString("DefaultConnectionString"))
            );

            service.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            service.AddScoped<IElectivePositionRepository, ElectivePositionRepository>();
            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<ICitizenRepository, CitizenRepository>();
            service.AddScoped<IPoliticalPartyRepository, PoliticalPartyRepository>();
            service.AddScoped<IPoliticalLeaderAssignmentRepository, PoliticalLeaderAssignmentRepository>();
            service.AddScoped<ICandidateRepository, CandidateRepository>();
            service.AddScoped<IPoliticalAllianceRelationshipRepository, PoliticalAllianceRelationshipRepository>();
            service.AddScoped<IElectionRepository, ElectionRepository>();
            service.AddScoped<IBallotRepository, BallotRepository>();
            service.AddScoped<IVoteRepository, VoteRepository>();

            return service;
        }
    }
}
