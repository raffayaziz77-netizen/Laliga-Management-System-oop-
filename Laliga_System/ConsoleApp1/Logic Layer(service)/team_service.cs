using System;
using System.Collections.Generic;
using LaLigaApp.DAL;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.Logic
{
    public class team_service
    {
        private readonly Team_Repo _teamRepo = new Team_Repo();

        public List<Team> GetAllTeams()
        {
            return _teamRepo.GetAllTeams();
        }

        public void DeleteTeam(int id)
        {
            var teams = _teamRepo.GetAllTeams();
            if (!teams.Exists(t => t.Id == id))
            {
                throw new LeagueException("Team not found.");
            }
            _teamRepo.DeleteTeam(id);
        }

        public void CreateTeam(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new LeagueException("Team name cannot be empty.");
            }

            if (_teamRepo.GetTeamByName(name.Trim()) != null)
            {
                throw new LeagueException("A team with this name already exists.");
            }

            Team newTeam = new Team { Name = name.Trim(), Points = 0 };
            _teamRepo.AddTeam(newTeam);
        }

        public void UpdateTeam(Team team)
        {
            if (team == null || string.IsNullOrWhiteSpace(team.Name))
            {
                throw new LeagueException("Team name cannot be empty.");
            }
            if (!_teamRepo.UpdateTeam(team))
            {
                throw new LeagueException("Team not found for update.");
            }
        }

        public List<Team> GetStandings()
        {
            var teams = _teamRepo.GetAllTeams();
            teams.Sort((t1, t2) => t2.Points.CompareTo(t1.Points));
            return teams;
        }

        public Team SearchTeam(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return _teamRepo.GetTeamByName(name.Trim());
        }

        public List<Team> SearchTeamByLetters(string letters)
        {
            var teams = _teamRepo.GetAllTeams();
            return teams.FindAll(p =>
                p.Name.IndexOf(letters ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public List<Team> SearchByPoints(int n1, int n2)
        {
            var teams = _teamRepo.GetAllTeams();
            return teams.FindAll(t => t.Points > n1 && t.Points < n2);
        }
    }
}
