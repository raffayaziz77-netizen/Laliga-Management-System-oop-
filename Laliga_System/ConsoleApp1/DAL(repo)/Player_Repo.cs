using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.DAL
{
    public class Player_Repo
    {
        private readonly string DbConnection = Constants.DbConnection;

        public bool AddPlayer(Player player)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Players (Name, Position, TeamId) VALUES (@Name, @Position, @TeamId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", player.Name);
                cmd.Parameters.AddWithValue("@Position", player.Position);
                cmd.Parameters.AddWithValue("@TeamId", player.TeamId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool UpdatePlayer(Player player)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Players SET Name = @Name, Position = @Position, TeamId = @TeamId WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", player.Id);
                cmd.Parameters.AddWithValue("@Name", player.Name);
                cmd.Parameters.AddWithValue("@Position", player.Position);
                cmd.Parameters.AddWithValue("@TeamId", player.TeamId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool DeletePlayer(int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Players WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public List<Player> GetAllPlayers()
        {
            List<Player> players = new List<Player>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Position, TeamId FROM Players";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    players.Add(new Player
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Position = reader["Position"].ToString(),
                        TeamId = Convert.ToInt32(reader["TeamId"])
                    });
                }
                reader.Close();
            }
            return players;
        }

        public Player GetPlayerByName(string name)
        {
            Player player = null;
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Position, TeamId FROM Players WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    player = new Player
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Position = reader["Position"].ToString(),
                        TeamId = Convert.ToInt32(reader["TeamId"])
                    };
                }
                reader.Close();
            }
            return player;
        }
    }
}
