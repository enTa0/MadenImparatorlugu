using Microsoft.Data.Sqlite;

namespace MadenImparatorlugu
{
    public class Database
    {
        public static string ConnectionString =
            "Data Source=maden.db";

        public static void Initialize()
        {
            using (SqliteConnection con =
                new SqliteConnection(ConnectionString))
            {
                con.Open();

                string sql = @"CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    PasswordSalt TEXT NOT NULL,
                    Money INTEGER DEFAULT 0,
                    Score INTEGER DEFAULT 0,
                    Level INTEGER DEFAULT 1,
                    Copper INTEGER DEFAULT 0,
                    Silver INTEGER DEFAULT 0,
                    Gold INTEGER DEFAULT 0,
                    PickaxeLevel INTEGER DEFAULT 1,
                    MachineCount INTEGER DEFAULT 0
                )";

                SqliteCommand cmd = new SqliteCommand(sql, con);
                cmd.ExecuteNonQuery();
            }
        }

        public static Player GetPlayer(int userId)
        {
            using (SqliteConnection con =
                new SqliteConnection(ConnectionString))
            {
                con.Open();

                string sql = "SELECT * FROM Users WHERE Id = @id";

                SqliteCommand cmd = new SqliteCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", userId);

                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Player player = new Player
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString()!,
                            Money = Convert.ToInt32(reader["Money"]),
                            Score = Convert.ToInt32(reader["Score"]),
                            Level = Convert.ToInt32(reader["Level"]),
                            Copper = Convert.ToInt32(reader["Copper"]),
                            Silver = Convert.ToInt32(reader["Silver"]),
                            Gold = Convert.ToInt32(reader["Gold"]),
                            PickaxeLevel = Convert.ToInt32(reader["PickaxeLevel"]),
                            MachineCount = Convert.ToInt32(reader["MachineCount"])
                        };
                        player.UpdateLevel();
                        return player;
                    }
                }
            }

            throw new Exception("Oyuncu bulunamadı.");
        }

        public static void SavePlayer(Player player)
        {
            using (SqliteConnection con =
                new SqliteConnection(ConnectionString))
            {
                con.Open();

                string sql = @"UPDATE Users SET
            Money = @money,
            Score = @score,
            Level = @level,
            Copper = @copper,
            Silver = @silver,
            Gold = @gold,
            PickaxeLevel = @pickaxe,
            MachineCount = @machine
            WHERE Id = @id";

                SqliteCommand cmd = new SqliteCommand(sql, con);

                cmd.Parameters.AddWithValue("@money", player.Money);
                cmd.Parameters.AddWithValue("@score", player.Score);
                cmd.Parameters.AddWithValue("@level", player.Level);
                cmd.Parameters.AddWithValue("@copper", player.Copper);
                cmd.Parameters.AddWithValue("@silver", player.Silver);
                cmd.Parameters.AddWithValue("@gold", player.Gold);
                cmd.Parameters.AddWithValue("@pickaxe", player.PickaxeLevel);
                cmd.Parameters.AddWithValue("@machine", player.MachineCount);
                cmd.Parameters.AddWithValue("@id", player.Id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}