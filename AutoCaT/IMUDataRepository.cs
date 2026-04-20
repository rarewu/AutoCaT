using System;
using System.Collections.Generic;
using System.Data.SQLite;
using AutoCaT.DataFlow;
using System.Linq;

namespace AutoCaT
{
    public class RealtimeDataUpdatedEventArgs : EventArgs
    {
        public List<IMURealtimeData> RealtimeDatas { get; set; }
    }

    public class StatusInfoUpdatedEventArgs : EventArgs
    {
        public List<IMUStatusInfo> StatusInfos { get; set; }
    }
    /// <summary>
    /// IMU数据仓
    /// </summary>
    public class IMUDataRepository
    {
        private readonly DatabaseManager dbManager;

        public event EventHandler<RealtimeDataUpdatedEventArgs> RealtimeDataUpdated;
        public event EventHandler<StatusInfoUpdatedEventArgs> StatusInfoUpdated;

        public IMUDataRepository()
        {
            dbManager = DatabaseManager.Instance;
        }

        public void SaveStatusInfo(IMUStatusInfo statusInfo)
        {
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                string sql = @"
                    INSERT OR REPLACE INTO imu_status_info 
                    (sn, status, frame_format, acupoint, device_index, channel_index, imu_index, update_time)
                    VALUES (@sn, @status, @frame_format, @acupoint, @device_index, @channel_index, @imu_index, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@sn", statusInfo.SN);
                    command.Parameters.AddWithValue("@status", statusInfo.Status);
                    command.Parameters.AddWithValue("@frame_format", statusInfo.FrameFormat);
                    command.Parameters.AddWithValue("@acupoint", statusInfo.Acupoint);
                    command.Parameters.AddWithValue("@device_index", statusInfo.DeviceIndex);
                    command.Parameters.AddWithValue("@channel_index", statusInfo.ChannelIndex);
                    command.Parameters.AddWithValue("@imu_index", statusInfo.IMUIndex);
                    command.ExecuteNonQuery();
                }
            }
            OnStatusInfoUpdated(new List<IMUStatusInfo> { statusInfo });
        }

        public void SaveRealtimeData(IMURealtimeData realtimeData)
        {
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                string sql = @"
                    INSERT INTO imu_realtime_data 
                    (sn, acupoint, ax, ay, az, gx, gy, gz, device_index, channel_index, imu_index, timestamp, update_time)
                    VALUES (@sn, @acupoint, @ax, @ay, @az, @gx, @gy, @gz, @device_index, @channel_index, @imu_index, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@sn", realtimeData.SN);
                    command.Parameters.AddWithValue("@acupoint", realtimeData.Acupoint);
                    command.Parameters.AddWithValue("@ax", realtimeData.Ax);
                    command.Parameters.AddWithValue("@ay", realtimeData.Ay);
                    command.Parameters.AddWithValue("@az", realtimeData.Az);
                    command.Parameters.AddWithValue("@gx", realtimeData.Gx);
                    command.Parameters.AddWithValue("@gy", realtimeData.Gy);
                    command.Parameters.AddWithValue("@gz", realtimeData.Gz);
                    command.Parameters.AddWithValue("@device_index", realtimeData.DeviceIndex);
                    command.Parameters.AddWithValue("@channel_index", realtimeData.ChannelIndex);
                    command.Parameters.AddWithValue("@imu_index", realtimeData.IMUIndex);
                    command.ExecuteNonQuery();
                }
            }
            OnRealtimeDataUpdated(new List<IMURealtimeData> { realtimeData });
        }

        public void BatchSaveStatusInfo(List<IMUStatusInfo> statusInfos)
        {
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    string sql = @"
                        INSERT OR REPLACE INTO imu_status_info 
                        (sn, status, frame_format, acupoint, device_index, channel_index, imu_index, update_time)
                        VALUES (@sn, @status, @frame_format, @acupoint, @device_index, @channel_index, @imu_index, CURRENT_TIMESTAMP)";

                    using (var command = new SQLiteCommand(sql, connection, transaction))
                    {
                        foreach (var statusInfo in statusInfos)
                        {
                            command.Parameters.Clear();
                            command.Parameters.AddWithValue("@sn", statusInfo.SN);
                            command.Parameters.AddWithValue("@status", statusInfo.Status);
                            command.Parameters.AddWithValue("@frame_format", statusInfo.FrameFormat);
                            command.Parameters.AddWithValue("@acupoint", statusInfo.Acupoint);
                            command.Parameters.AddWithValue("@device_index", statusInfo.DeviceIndex);
                            command.Parameters.AddWithValue("@channel_index", statusInfo.ChannelIndex);
                            command.Parameters.AddWithValue("@imu_index", statusInfo.IMUIndex);
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }
            OnStatusInfoUpdated(statusInfos);
        }

        public void BatchSaveRealtimeData(List<IMURealtimeData> realtimeDatas)
        {
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    string sql = @"
                        INSERT INTO imu_realtime_data 
                        (sn, acupoint, ax, ay, az, gx, gy, gz, device_index, channel_index, imu_index, timestamp, update_time)
                        VALUES (@sn, @acupoint, @ax, @ay, @az, @gx, @gy, @gz, @device_index, @channel_index, @imu_index, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";

                    using (var command = new SQLiteCommand(sql, connection, transaction))
                    {
                        foreach (var realtimeData in realtimeDatas)
                        {
                            command.Parameters.Clear();
                            command.Parameters.AddWithValue("@sn", realtimeData.SN);
                            command.Parameters.AddWithValue("@acupoint", realtimeData.Acupoint);
                            command.Parameters.AddWithValue("@ax", realtimeData.Ax);
                            command.Parameters.AddWithValue("@ay", realtimeData.Ay);
                            command.Parameters.AddWithValue("@az", realtimeData.Az);
                            command.Parameters.AddWithValue("@gx", realtimeData.Gx);
                            command.Parameters.AddWithValue("@gy", realtimeData.Gy);
                            command.Parameters.AddWithValue("@gz", realtimeData.Gz);
                            command.Parameters.AddWithValue("@device_index", realtimeData.DeviceIndex);
                            command.Parameters.AddWithValue("@channel_index", realtimeData.ChannelIndex);
                            command.Parameters.AddWithValue("@imu_index", realtimeData.IMUIndex);
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }
            OnRealtimeDataUpdated(realtimeDatas);
        }

        protected virtual void OnRealtimeDataUpdated(List<IMURealtimeData> realtimeDatas)
        {
            RealtimeDataUpdated?.Invoke(this, new RealtimeDataUpdatedEventArgs
            {
                RealtimeDatas = realtimeDatas
            });
        }

        protected virtual void OnStatusInfoUpdated(List<IMUStatusInfo> statusInfos)
        {
            StatusInfoUpdated?.Invoke(this, new StatusInfoUpdatedEventArgs
            {
                StatusInfos = statusInfos
            });
        }

        public List<IMUStatusInfo> GetStatusInfo(int? deviceIndex = null, int? channelIndex = null, int offset = 0, int limit = 100)
        {
            var result = new List<IMUStatusInfo>();
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                string sql = "SELECT sn, status, frame_format, acupoint, device_index, channel_index, imu_index FROM imu_status_info";
                
                if (deviceIndex.HasValue || channelIndex.HasValue)
                {
                    sql += " WHERE 1=1";
                    if (deviceIndex.HasValue)
                    {
                        sql += " AND device_index = @device_index";
                    }
                    if (channelIndex.HasValue)
                    {
                        sql += " AND channel_index = @channel_index";
                    }
                }
                
                sql += " ORDER BY device_index, channel_index, imu_index LIMIT @limit OFFSET @offset";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    if (deviceIndex.HasValue)
                    {
                        command.Parameters.AddWithValue("@device_index", deviceIndex.Value);
                    }
                    if (channelIndex.HasValue)
                    {
                        command.Parameters.AddWithValue("@channel_index", channelIndex.Value);
                    }
                    command.Parameters.AddWithValue("@limit", limit);
                    command.Parameters.AddWithValue("@offset", offset);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(IMUStatusInfoFactory.Create(
                                sn: reader.GetString(0),
                                status: reader.GetString(1),
                                frameFormat: reader.GetString(2),
                                acupoint: reader.GetString(3),
                                deviceIndex: reader.GetInt32(4),
                                channelIndex: reader.GetInt32(5),
                                imuIndex: reader.GetInt32(6)));
                        }
                    }
                }
            }
            return result;
        }

        public List<IMURealtimeData> GetLatestRealtimeData(int? deviceIndex = null, int? channelIndex = null, int offset = 0, int limit = 100)
        {
            var result = new List<IMURealtimeData>();
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                string sql = @"
                    SELECT rd.sn, rd.acupoint, rd.ax, rd.ay, rd.az, rd.gx, rd.gy, rd.gz, 
                           rd.device_index, rd.channel_index, rd.imu_index
                    FROM imu_realtime_data rd
                    INNER JOIN (
                        SELECT sn, MAX(update_time) as max_time
                        FROM imu_realtime_data
                        GROUP BY sn
                    ) latest ON rd.sn = latest.sn AND rd.update_time = latest.max_time";
                
                if (deviceIndex.HasValue || channelIndex.HasValue)
                {
                    sql += " WHERE 1=1";
                    if (deviceIndex.HasValue)
                    {
                        sql += " AND rd.device_index = @device_index";
                    }
                    if (channelIndex.HasValue)
                    {
                        sql += " AND rd.channel_index = @channel_index";
                    }
                }
                
                sql += " ORDER BY rd.device_index, rd.channel_index, rd.imu_index";
                
                if (limit > 0)
                {
                    sql += " LIMIT @limit OFFSET @offset";
                }

                using (var command = new SQLiteCommand(sql, connection))
                {
                    if (deviceIndex.HasValue)
                    {
                        command.Parameters.AddWithValue("@device_index", deviceIndex.Value);
                    }
                    if (channelIndex.HasValue)
                    {
                        command.Parameters.AddWithValue("@channel_index", channelIndex.Value);
                    }
                    if (limit > 0)
                    {
                        command.Parameters.AddWithValue("@limit", limit);
                        command.Parameters.AddWithValue("@offset", offset);
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(IMURealtimeDataFactory.Create(
                                sn: reader.GetString(0),
                                acupoint: reader.GetString(1),
                                ax: reader.GetDouble(2),
                                ay: reader.GetDouble(3),
                                az: reader.GetDouble(4),
                                gx: reader.GetDouble(5),
                                gy: reader.GetDouble(6),
                                gz: reader.GetDouble(7),
                                deviceIndex: reader.GetInt32(8),
                                channelIndex: reader.GetInt32(9),
                                imuIndex: reader.GetInt32(10)));
                        }
                    }
                }
            }
            return result;
        }

        public int GetTotalStatusCount(int? deviceIndex = null, int? channelIndex = null)
        {
            using (var connection = dbManager.GetConnection())
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM imu_status_info";
                
                if (deviceIndex.HasValue || channelIndex.HasValue)
                {
                    sql += " WHERE 1=1";
                    if (deviceIndex.HasValue)
                    {
                        sql += " AND device_index = @device_index";
                    }
                    if (channelIndex.HasValue)
                    {
                        sql += " AND channel_index = @channel_index";
                    }
                }

                using (var command = new SQLiteCommand(sql, connection))
                {
                    if (deviceIndex.HasValue)
                    {
                        command.Parameters.AddWithValue("@device_index", deviceIndex.Value);
                    }
                    if (channelIndex.HasValue)
                    {
                        command.Parameters.AddWithValue("@channel_index", channelIndex.Value);
                    }

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }

    public class IMUStatusInfo
    {
        public string SN { get; set; }
        public string Status { get; set; }
        public string FrameFormat { get; set; }
        public string Acupoint { get; set; }
        public int DeviceIndex { get; set; }
        public int ChannelIndex { get; set; }
        public int IMUIndex { get; set; }
        public int McuNumber { get; set; }
        public int ImuNumber { get; set; }

        public bool IsSerialTransport { get; set; }
        public int SerialPortIndex { get; set; } = -1;
    }

    public class IMURealtimeData
    {
        public string SN { get; set; }
        public string Acupoint { get; set; }
        public double Ax { get; set; }
        public double Ay { get; set; }
        public double Az { get; set; }
        public double Gx { get; set; }
        public double Gy { get; set; }
        public double Gz { get; set; }
        public int DeviceIndex { get; set; }
        public int ChannelIndex { get; set; }
        public int IMUIndex { get; set; }
        public int McuNumber { get; set; }
        public int ImuNumber { get; set; }
        public int CanPortNumber { get; set; }  // CAN口编号 1~4
        public int ChannelNumber { get; set; }  // CAN通道编号 1~2
        public bool IsCalibratedFrame { get; set; }
        public DateTime Timestamp { get; set; }

        public bool IsSerialTransport { get; set; }
        public int SerialPortIndex { get; set; } = -1;
    }
}