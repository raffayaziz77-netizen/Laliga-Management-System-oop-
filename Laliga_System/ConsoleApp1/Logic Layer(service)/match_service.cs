using System;
using System.Collections.Generic;
using LaLigaApp.DAL;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.Logic
{
    public class match_service
    {
        private readonly Match_Repo _matchRepo = new Match_Repo();
        private readonly Team_Repo _teamRepo = new Team_Repo();

        public List<Match> GetAllMatches()
        {
            return _matchRepo.GetAllMatches();
        }

        public void DeleteMatch(int id)
        {
            var matches = _matchRepo.GetAllMatches();
            if (!matches.Exists(m => m.Id == id))
            {
                throw new LeagueException("Match not found.");
            }
            _matchRepo.DeleteMatch(id);
        }

        public void RecordMatch(int homeTeamId, int awayTeamId, int homeGoals, int awayGoals)
        {
            if (homeTeamId == awayTeamId)
            {
                throw new LeagueException("A team cannot play a match against itself.");
            }
            if (homeGoals < 0 || awayGoals < 0)
            {
                throw new LeagueException("Goals cannot be negative.");
            }

            var teams = _teamRepo.GetAllTeams();
            var homeTeam = teams.Find(t => t.Id == homeTeamId);
            var awayTeam = teams.Find(t => t.Id == awayTeamId);

            if (homeTeam == null || awayTeam == null)
            {
                throw new LeagueException("One or both teams could not be found.");
            }

            Match newMatch = new Match
            {
                HomeTeamId = homeTeamId,
                AwayTeamId = awayTeamId,
                HomeGoals = homeGoals,
                AwayGoals = awayGoals
            };

            _matchRepo.AddMatch(newMatch);

            if (homeGoals > awayGoals)
            {
                homeTeam.Points += 3;
                _teamRepo.UpdateTeam(homeTeam);
            }
            else if (awayGoals > homeGoals)
            {
                awayTeam.Points += 3;
                _teamRepo.UpdateTeam(awayTeam);
            }
            else
            {
                homeTeam.Points += 1;
                awayTeam.Points += 1;
                _teamRepo.UpdateTeam(homeTeam);
                _teamRepo.UpdateTeam(awayTeam);
            }
        }
    }
}
