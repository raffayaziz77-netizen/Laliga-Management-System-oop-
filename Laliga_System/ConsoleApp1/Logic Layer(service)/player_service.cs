using System;
using System.Collections.Generic;
using LaLigaApp.DAL;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.Logic
{
    public class player_service
    {
        private readonly Player_Repo _playerRepo = new Player_Repo();
        private readonly Team_Repo _teamRepo = new Team_Repo();

        public List<Player> GetAllPlayers()
        {
            return _playerRepo.GetAllPlayers();
        }

        public void DeletePlayer(int id)
        {
            var players = _playerRepo.GetAllPlayers();
            if (!players.Exists(p => p.Id == id))
            {
                throw new LeagueException("Player not found.");
            }
            _playerRepo.DeletePlayer(id);
        }

        public Player SearchPlayer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return _playerRepo.GetPlayerByName(name.Trim());
        }

        public List<Player> SearchPlayerByLetters(string letters)
        {
            var players = _playerRepo.GetAllPlayers();
            return players.FindAll(p =>
                p.Name.IndexOf(letters ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public void AddPlayer(string name, string position, int teamId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new LeagueException("Player name cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(position))
            {
                throw new LeagueException("Player position cannot be empty.");
            }

            var teams = _teamRepo.GetAllTeams();
            if (!teams.Exists(t => t.Id == teamId))
            {
                throw new LeagueException("Selected Team ID does not exist.");
            }

            Player newPlayer = new Player
            {
                Name = name.Trim(),
                Position = position.Trim(),
                TeamId = teamId
            };

            _playerRepo.AddPlayer(newPlayer);
        }

        public void UpdatePlayer(Player player)
        {
            if (player == null || string.IsNullOrWhiteSpace(player.Name))
            {
                throw new LeagueException("Player name cannot be empty.");
            }
            if (!_playerRepo.UpdatePlayer(player))
            {
                throw new LeagueException("Player not found for update.");
            }
        }
    }
}
