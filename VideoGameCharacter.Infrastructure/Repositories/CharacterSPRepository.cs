using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VideoGameCharacter.Domain.Entities;

namespace VideoGameCharacter.Infrastructure.Repositories
{
    public class CharacterSPRepository
    {
        private readonly string _connectionString;

        public CharacterSPRepository(IConfiguration configuration)
        {
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public List<Character> GetAllCharacters()
        {
            // Implementation to call stored procedure and return list of characters
            // This is a placeholder and should be replaced with actual database access code
            List<Character> characters = new List<Character>();

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("usp_GetAllCharacters", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();




            while (reader.Read())
            {
                characters.Add(new Character
                {
                    Id = (int)reader["ID"],
                    Name = (string)reader["Name"],
                    Game = (string)reader["Game"],
                    Role = (string)reader["Role"]
                });

                //    Character character = new Character
                //    {
                //        Id = reader.GetInt32(0),
                //        Name = reader.GetString(1),
                //        Game = reader.GetString(2),
                //        Role = reader.GetString(3)
                //    };
                //    characters.Add(character);
            }

            //return new List<CharacterSPRepository>();
            return characters;
        }

        public void InsertCharacter(Character character)
        {
            // Implementation to call stored procedure to insert a character
            // This is a placeholder and should be replaced with actual database access code
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("usp_InsertCharacter", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", character.Name);
            cmd.Parameters.AddWithValue("@Game", character.Game);
            cmd.Parameters.AddWithValue("@Role", character.Role);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateCharacter(Character character)
        {
            // Implementation to call stored procedure to update a character
            // This is a placeholder and should be replaced with actual database access code
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("usp_UpdateCharacter", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", character.Id);
            cmd.Parameters.AddWithValue("@Name", character.Name);
            cmd.Parameters.AddWithValue("@Game", character.Game);
            cmd.Parameters.AddWithValue("@Role", character.Role);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteCharacter(int id)
        {
            // Implementation to call stored procedure to delete a character
            // This is a placeholder and should be replaced with actual database access code
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("usp_DeleteCharacter", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
