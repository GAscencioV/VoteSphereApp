using AutoMapper;
using VoteSphereApp.Core.Application.Dtos.Account;
using VoteSphereApp.Core.Application.Dtos.Ballot;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment;
using VoteSphereApp.Core.Application.Dtos.PoliticalAllianceRelationship;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Application.Dtos.Vote;
using VoteSphereApp.Core.Application.ViewModels.Account;
using VoteSphereApp.Core.Application.ViewModels.Ballot;
using VoteSphereApp.Core.Application.ViewModels.Candidate;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.Election;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;
using VoteSphereApp.Core.Application.ViewModels.ElectivePositionAssignment;
using VoteSphereApp.Core.Application.ViewModels.PoliticalAllianceRelationship;
using VoteSphereApp.Core.Application.ViewModels.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.User;
using VoteSphereApp.Core.Application.ViewModels.Vote;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Mapping
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region ElectivePosition
            CreateMap<ElectivePosition, ElectivePositionDto>().ReverseMap();
            CreateMap<ElectivePositionViewModel, ElectivePositionDto>().ReverseMap();
            CreateMap<SaveElectivePositionViewModel, ElectivePositionDto>().ReverseMap();

            #endregion

            #region User
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserViewModel, UserDto>()
                .ForMember(src => src.Password, act => act.Ignore())
                .ReverseMap();

            CreateMap<CreateUserViewModel, UserDto>()
                .ReverseMap()
                .ForMember(src => src.ConfirmPassword, act => act.Ignore());

            CreateMap<EditUserViewModel, UserDto>().ReverseMap();

            #endregion

            #region Account
            CreateMap<LoginViewModel, LoginDto>().ReverseMap();

            #endregion

            #region Citizen

            CreateMap<Citizen, CitizenDto>().ReverseMap();
            CreateMap<CitizenViewModel, CitizenDto>().ReverseMap();
            CreateMap<SaveCitizenViewModel, CitizenDto>().ReverseMap();

            #endregion

            #region PoliticalParty

            CreateMap<PoliticalParty, PoliticalPartyDto>().ReverseMap();
            CreateMap<PoliticalPartyViewModel, PoliticalPartyDto>().ReverseMap();
            CreateMap<CreatePoliticalPartyViewModel, PoliticalPartyDto>()
                .ForMember(pp => pp.Logo, act => act.Ignore())
                .ReverseMap()
                .ForMember(pp => pp.Logo, act => act.Ignore());
            CreateMap<UpdatePoliticalPartyViewModel, PoliticalPartyDto>()
                .ForMember(pp => pp.Logo, act => act.Ignore())
                .ReverseMap()
                .ForMember(pp => pp.Logo, act => act.Ignore());

            #endregion

            #region PoliticalLeaderAssignment

            CreateMap<PoliticalLeaderAssignment, PoliticalLeaderAssignmentDto>().ReverseMap();
            CreateMap<PoliticalLeaderAssignmentViewModel, PoliticalLeaderAssignmentDto>().ReverseMap();
            CreateMap<CreatePoliticalLeaderAssignmentViewModel, PoliticalLeaderAssignmentDto>()
                .ForMember(src => src.PoliticalParty, act => act.Ignore())
                .ForMember(src => src.User, act => act.Ignore())
                .ReverseMap();

            #endregion

            #region Candidate

            CreateMap<Candidate, CandidateDto>().ReverseMap();
            CreateMap<CandidateViewModel, CandidateDto>().ReverseMap();
            CreateMap<CreateCandidateViewModel, CandidateDto>()
                .ForMember(pp => pp.ProfileImage, act => act.Ignore())
                .ReverseMap()
                .ForMember(pp => pp.ProfileImage, act => act.Ignore());
            CreateMap<UpdateCandidateViewModel, CandidateDto>()
                .ForMember(pp => pp.ProfileImage, act => act.Ignore())
                .ReverseMap()
                .ForMember(pp => pp.ProfileImage, act => act.Ignore());

            #endregion

            #region ElectivePositionAssigment

            CreateMap<ElectivePositionAssignmentViewModel, ElectivePositionAssignmentDto>().ReverseMap();

            #endregion

            #region PoliticalAlliance

            CreateMap<PoliticalAllianceRelationship, PoliticalAllianceRelationshipDto>().ReverseMap();
            CreateMap<PoliticalAllianceRelationshipViewModel, PoliticalAllianceRelationshipDto>().ReverseMap();
            CreateMap<CreatePoliticalAllianceRelationshipViewModel, PoliticalAllianceRelationshipDto>().ReverseMap();

            #endregion

            #region Election

            CreateMap<Election, ElectionDto>().ReverseMap();
            CreateMap<CreateElectionViewModel, ElectionDto>().ReverseMap();
            CreateMap<ElectionViewModel, ElectionDto>().ReverseMap();

            #endregion

            #region Ballot

            CreateMap<Ballot, BallotDto>().ReverseMap();
            CreateMap<BallotViewModel, BallotDto>().ReverseMap();

            #endregion

            #region Vote

            CreateMap<Vote, VoteDto>()
                .ForMember(v => v.BallotsId, act => act.Ignore())
                .ForMember(v => v.Ballots, act => act.Ignore())
                .ReverseMap()
                .ForMember(v => v.Ballots, act => act.Ignore())
                ;
            CreateMap<VoteViewModel, VoteDto>().ReverseMap();
            CreateMap<CreateVoteViewModel, VoteDto>()
                .ReverseMap()
                .ForMember(src => src.DNI, act => act.Ignore());
            CreateMap<ValidateDNIImageViewModel, ValidateDNIImageDto>()
                .ForMember(src => src.DNIImage, act => act.Ignore())
                .ReverseMap()
                .ForMember(src => src.DNIImage, act => act.Ignore());

            #endregion
        }
    }
}
