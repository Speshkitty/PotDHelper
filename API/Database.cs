using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API
{
    public static class Database
    {
        private static string GetRDSConnectionString()
        {
            string dbname = Environment.GetEnvironmentVariable("RDS_DB_NAME")!;

            if (string.IsNullOrEmpty(dbname)) return "";

            string username = Environment.GetEnvironmentVariable("RDS_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("RDS_PASSWORD")!;
            string hostname = Environment.GetEnvironmentVariable("RDS_HOSTNAME")!;
            string port = Environment.GetEnvironmentVariable("RDS_PORT")!;

            return $"Server={hostname};Port={port};Database={dbname};Username={username};Password={password};";
        }

        internal static void AddNewLocation(ref Location l)
        {
            using NpgsqlConnection conn = new NpgsqlConnection(GetRDSConnectionString());
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO positions (map_id, xloc, yloc, zloc, num_traps_seen, num_treasure_seen) VALUES ($1, $2, $3, $4, $5, $6) RETURNING id";
                cmd.Parameters.AddRange(
                    new NpgsqlParameter[] {
                        new NpgsqlParameter() { Value = l.MapID },
                        new NpgsqlParameter() { Value = l.X },
                        new NpgsqlParameter() { Value = l.Y },
                        new NpgsqlParameter() { Value = l.Z },
                        new NpgsqlParameter() { Value = l.TrapFoundHere ? 1 : 0 },
                        new NpgsqlParameter() { Value = l.TreasureFoundHere ? 1 : 0 }
                    });
                l.ID = (int)cmd.ExecuteScalar()!;
            }

            conn.Close();
        }
        internal static List<Location> GetLocationsForArea(int area)
        {
            using NpgsqlConnection conn = new NpgsqlConnection(GetRDSConnectionString());
            conn.Open();
            List<Location> toReturn = new List<Location>();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT id, xloc, yloc, zloc, map_id, verified, num_traps_seen, num_treasure_seen FROM positions WHERE map_id=$1";
                cmd.Parameters.Add(new NpgsqlParameter() { Value = area });
                NpgsqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Location loc = new Location()
                    {
                        ID = (int)dr["id"],
                        X = float.Parse(dr["xloc"].ToString()!),
                        Y = float.Parse(dr["yloc"].ToString()!),
                        Z = float.Parse(dr["zloc"].ToString()!),
                        MapID = (int)dr["map_id"],
                        NumTrapsSeen = (int)dr["num_traps_seen"],
                        NumTreasureSeen = (int)dr["num_treasure_seen"]
                    };

                    if(loc.NumTrapsSeen < 10 && loc.NumTreasureSeen == 0)
                    {
                        continue;
                    }

                    toReturn.Add(loc);
                }
            }

            conn.Close();
            return toReturn;
        }
        internal static void UpdateLocation(int locationId, bool hasTrap = false, bool hasTreasure = false)
        {
            using NpgsqlConnection conn = new NpgsqlConnection(GetRDSConnectionString());
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                if (hasTrap && hasTreasure)
                {
                    cmd.CommandText = $"UPDATE positions SET num_traps_seen = num_traps_seen + 1, num_treasure_seen = num_treasure_seen + 1 WHERE id=$1";
                }
                else if (hasTrap)
                {
                    cmd.CommandText = $"UPDATE positions SET num_traps_seen = num_traps_seen + 1 WHERE id=$1";
                }
                else if (hasTreasure)
                {
                    cmd.CommandText = $"UPDATE positions SET num_treasure_seen = num_treasure_seen + 1 WHERE id=$1";
                }
                cmd.Parameters.Add(new NpgsqlParameter() { Value = locationId });
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }

        internal static void UpsertLocation(ref Location l)
        {
            using NpgsqlConnection conn = new NpgsqlConnection(GetRDSConnectionString());
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"INSERT INTO positions (map_id, xloc, yloc, zloc, num_traps_seen, num_treasure_seen) VALUES ($1, $2, $3, $4, $5, $6) " +
                    "ON CONFLICT ON CONSTRAINT locations " +
                    $"DO UPDATE SET num_traps_seen = positions.num_traps_seen + {(l.TrapFoundHere ? 1 : 0)}, num_treasure_seen = positions.num_treasure_seen + {(l.TreasureFoundHere ? 1 : 0)} " +
                    $"WHERE positions.map_id=$1 AND positions.xloc=$2 AND positions.yloc=$3 AND positions.zloc=$4 " +
                    "RETURNING id";
                cmd.Parameters.AddRange(
                new NpgsqlParameter[] {
                        new NpgsqlParameter() { Value = l.MapID },
                        new NpgsqlParameter() { Value = l.X },
                        new NpgsqlParameter() { Value = l.Y },
                        new NpgsqlParameter() { Value = l.Z },
                        new NpgsqlParameter() { Value = (l.TrapFoundHere ? 1 : 0) },
                        new NpgsqlParameter() { Value = (l.TreasureFoundHere ? 1 : 0) }
                });
                l.ID = (int)cmd.ExecuteScalar()!;
            }

            conn.Close();
        }

        internal static void AddAudit(Location l, string CharacterName, string ServerName, string Version)
        {
            using NpgsqlConnection conn = new NpgsqlConnection(GetRDSConnectionString());
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"INSERT INTO uploads (map_id, xloc, yloc, zloc, character_name, server, treasure_num, trap_num, location_id, version_num) VALUES ($1, $2, $3, $4, $5, $6, $7, $8, $9, $10)";
                cmd.Parameters.AddRange(
                    new NpgsqlParameter[] {
                        new NpgsqlParameter() { Value = l.MapID },
                        new NpgsqlParameter() { Value = l.X },
                        new NpgsqlParameter() { Value = l.Y },
                        new NpgsqlParameter() { Value = l.Z },
                        new NpgsqlParameter() { Value = CharacterName },
                        new NpgsqlParameter() { Value = ServerName },
                        new NpgsqlParameter() { Value = l.NumTreasureSeen },
                        new NpgsqlParameter() { Value = l.NumTrapsSeen },
                        new NpgsqlParameter() { Value = l.ID },
                        new NpgsqlParameter() { Value = Version }
                    });
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }
    }
}
