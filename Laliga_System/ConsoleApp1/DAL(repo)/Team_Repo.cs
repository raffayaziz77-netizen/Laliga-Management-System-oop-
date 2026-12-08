using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.DAL
{
    public class Team_Repo
    {
        private readonly string DbConnection = Constants.DbConnection;

        public bool AddTeam(Team team)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Teams (Name, Points) VALUES (@Name, @Points)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", team.Name);
                cmd.Parameters.AddWithValue("@Points", team.Points);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool UpdateTeam(Team team)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Teams SET Name = @Name, Points = @Points WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", team.Id);
                cmd.Parameters.AddWithValue("@Name", team.Name);
                cmd.Parameters.AddWithValue("@Points", team.Points);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public void SaveAllTeams(List<Team> teams)
        {
            foreach (var team in teams)
            {
                UpdateTeam(team);
            }
        }

        public bool DeleteTeam(int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Teams WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public List<Team> GetAllTeams()
        {
            List<Team> teams = new List<Team>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Points FROM Teams";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string name = reader["Name"].ToString();
                    int points = Convert.ToInt32(reader["Points"]);

                    teams.Add(new Team
                    {
                        Id = id,
                        Name = name,
                        Points = points
                    });
                }
                reader.Close();
            }
            return teams;
        }

        public Team GetTeamByName(string name)
        {
            Team team = null;
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Points FROM Teams WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    team = new Team
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Points = Convert.ToInt32(reader["Points"])
                    };
                }
                reader.Close();
            }
            return team;
        }
    }
}
