using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.DAL
{
    public class Match_Repo
    {
        private readonly string DbConnection = Constants.DbConnection;

        public bool AddMatch(Match match)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Matches (HomeTeamId, AwayTeamId, HomeGoals, AwayGoals) " +
                               "VALUES (@HomeTeamId, @AwayTeamId, @HomeGoals, @AwayGoals)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HomeTeamId", match.HomeTeamId);
                cmd.Parameters.AddWithValue("@AwayTeamId", match.AwayTeamId);
                cmd.Parameters.AddWithValue("@HomeGoals", match.HomeGoals);
                cmd.Parameters.AddWithValue("@AwayGoals", match.AwayGoals);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool UpdateMatch(Match match)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Matches SET HomeTeamId = @HomeTeamId, AwayTeamId = @AwayTeamId, " +
                               "HomeGoals = @HomeGoals, AwayGoals = @AwayGoals WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", match.Id);
                cmd.Parameters.AddWithValue("@HomeTeamId", match.HomeTeamId);
                cmd.Parameters.AddWithValue("@AwayTeamId", match.AwayTeamId);
                cmd.Parameters.AddWithValue("@HomeGoals", match.HomeGoals);
                cmd.Parameters.AddWithValue("@AwayGoals", match.AwayGoals);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool DeleteMatch(int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Matches WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public List<Match> GetAllMatches()
        {
            List<Match> matches = new List<Match>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, HomeTeamId, AwayTeamId, HomeGoals, AwayGoals FROM Matches";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    matches.Add(new Match
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        HomeTeamId = Convert.ToInt32(reader["HomeTeamId"]),
                        AwayTeamId = Convert.ToInt32(reader["AwayTeamId"]),
                        HomeGoals = Convert.ToInt32(reader["HomeGoals"]),
                        AwayGoals = Convert.ToInt32(reader["AwayGoals"])
                    });
                }
                reader.Close();
            }
            return matches;
        }
    }
}
