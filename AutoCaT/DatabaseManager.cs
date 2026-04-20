using System;
using System.Data.SQLite;
using System.IO;

namespace AutoCaT
{
    public class DatabaseManager
    {
        private const string DATABASE_NAME = "IMUData.db";
        private static readonly string CONNECTION_STRING = $"Data Source={DATABASE_NAME};Version=3;";
        private static DatabaseManager instance;
        private static readonly object lockObject = new object();

        private DatabaseManager()
        {
            InitializeDatabase();
        }

        public static DatabaseManager Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new DatabaseManager();
                        }
                    }
                }
                return instance;
            }
        }

        private void InitializeDatabase()
        {
            try
            {
                if (!File.Exists(DATABASE_NAME))
                {
                    SQLiteConnection.CreateFile(DATABASE_NAME);
                }

                using (var connection = new SQLiteConnection(CONNECTION_STRING))
                {
                    connection.Open();
                    CreateTables(connection);
                    CreateIndexes(connection);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"数据库初始化失败: {ex.Message}", ex);
            }
        }

        private void CreateTables(SQLiteConnection connection)
        {
            string createStatusTable = @"
                CREATE TABLE IF NOT EXISTS imu_status_info (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    sn TEXT NOT NULL,
                    status TEXT NOT NULL,
                    frame_format TEXT NOT NULL,
                    acupoint TEXT NOT NULL,
                    device_index INTEGER NOT NULL,
                    channel_index INTEGER NOT NULL,
                    imu_index INTEGER NOT NULL,
                    update_time DATETIME DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE(sn)
                )";

            string createRealtimeTable = @"
                CREATE TABLE IF NOT EXISTS imu_realtime_data (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    sn TEXT NOT NULL,
                    acupoint TEXT NOT NULL,
                    ax REAL NOT NULL,
                    ay REAL NOT NULL,
                    az REAL NOT NULL,
                    gx REAL NOT NULL,
                    gy REAL NOT NULL,
                    gz REAL NOT NULL,
                    device_index INTEGER NOT NULL,
                    channel_index INTEGER NOT NULL,
                    imu_index INTEGER NOT NULL,
                    timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
                    update_time DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

            using (var command = new SQLiteCommand(createStatusTable, connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(createRealtimeTable, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private void CreateIndexes(SQLiteConnection connection)
        {
            string[] indexes = {
                "CREATE INDEX IF NOT EXISTS idx_status_device_channel ON imu_status_info(device_index, channel_index)",
                "CREATE INDEX IF NOT EXISTS idx_status_sn ON imu_status_info(sn)",
                "CREATE INDEX IF NOT EXISTS idx_realtime_device_channel ON imu_realtime_data(device_index, channel_index)",
                "CREATE INDEX IF NOT EXISTS idx_realtime_sn ON imu_realtime_data(sn)",
                "CREATE INDEX IF NOT EXISTS idx_realtime_timestamp ON imu_realtime_data(timestamp)"
            };

            foreach (string indexSql in indexes)
            {
                using (var command = new SQLiteCommand(indexSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(CONNECTION_STRING);
        }

        public void ClearAllData()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var command = new SQLiteCommand("DELETE FROM imu_realtime_data", connection, transaction))
                    {
                        command.ExecuteNonQuery();
                    }
                    using (var command = new SQLiteCommand("DELETE FROM imu_status_info", connection, transaction))
                    {
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }
        }
    }
}