using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoCaT.DataFlow;

namespace AutoCaT
{
    public class TestDataGenerator
    {
        private readonly IMUDataRepository dataRepository;
        private readonly Random random;
        private bool isGenerating;
        private CancellationTokenSource cancellationTokenSource;

        public TestDataGenerator()
        {
            dataRepository = new IMUDataRepository();
            random = new Random();
        }

        public void GenerateInitialData()
        {
            try
            {
                Console.WriteLine("开始生成初始测试数据...");
                
                var statusInfos = new List<IMUStatusInfo>();
                var realtimeDatas = new List<IMURealtimeData>();
                
                // 为3个CANFD设备，每个设备2个通道，每个通道144个IMU生成数据
                for (int devIndex = 0; devIndex < 3; devIndex++)
                {
                    for (int chIndex = 0; chIndex < 2; chIndex++)
                    {
                        for (int imuIndex = 0; imuIndex < 144; imuIndex++)
                        {
                            string sn = $"IMU-{devIndex + 1}-{chIndex + 1}-{imuIndex + 1:D3}";
                            string acupoint = $"穴位-{imuIndex + 1:D3}";
                            
                            // 生成状态信息
                            string frameFormat = random.Next(2) == 0 ? "CD" : "8B";
                            statusInfos.Add(IMUStatusInfoFactory.Create(
                                sn: sn,
                                status: "正常",
                                frameFormat: frameFormat,
                                acupoint: acupoint,
                                deviceIndex: devIndex,
                                channelIndex: chIndex,
                                imuIndex: imuIndex));
                            
                            // 生成实时数据
                            realtimeDatas.Add(IMURealtimeDataFactory.Create(
                                sn: sn,
                                acupoint: acupoint,
                                ax: GenerateRandomValue(-10, 10),
                                ay: GenerateRandomValue(-10, 10),
                                az: GenerateRandomValue(-10, 10),
                                gx: GenerateRandomValue(-200, 200),
                                gy: GenerateRandomValue(-200, 200),
                                gz: GenerateRandomValue(-200, 200),
                                deviceIndex: devIndex,
                                channelIndex: chIndex,
                                imuIndex: imuIndex));
                        }
                    }
                }
                
                // 批量插入数据
                dataRepository.BatchSaveStatusInfo(statusInfos);
                dataRepository.BatchSaveRealtimeData(realtimeDatas);
                
                Console.WriteLine($"成功生成 {statusInfos.Count} 条状态信息和 {realtimeDatas.Count} 条实时数据");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"生成初始测试数据失败: {ex.Message}");
                throw;
            }
        }

        public async Task StartRealtimeDataGeneration(int intervalMs = 100)
        {
            if (isGenerating)
            {
                Console.WriteLine("实时数据生成已经在运行中");
                return;
            }

            isGenerating = true;
            cancellationTokenSource = new CancellationTokenSource();
            
            Console.WriteLine($"开始实时数据生成，间隔: {intervalMs}ms");
            
            try
            {
                await Task.Run(async () =>
                {
                    while (!cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        try
                        {
                            var realtimeDatas = new List<IMURealtimeData>();
                            
                            // 为所有IMU生成新的实时数据
                            for (int devIndex = 0; devIndex < 3; devIndex++)
                            {
                                for (int chIndex = 0; chIndex < 2; chIndex++)
                                {
                                    for (int imuIndex = 0; imuIndex < 144; imuIndex++)
                                    {
                                        string sn = $"IMU-{devIndex + 1}-{chIndex + 1}-{imuIndex + 1:D3}";
                                        string acupoint = $"穴位-{imuIndex + 1:D3}";
                                        
                                        realtimeDatas.Add(IMURealtimeDataFactory.Create(
                                            sn: sn,
                                            acupoint: acupoint,
                                            ax: GenerateRandomValue(-10, 10),
                                            ay: GenerateRandomValue(-10, 10),
                                            az: GenerateRandomValue(-10, 10),
                                            gx: GenerateRandomValue(-200, 200),
                                            gy: GenerateRandomValue(-200, 200),
                                            gz: GenerateRandomValue(-200, 200),
                                            deviceIndex: devIndex,
                                            channelIndex: chIndex,
                                            imuIndex: imuIndex));
                                    }
                                }
                            }
                            
                            // 批量插入实时数据
                            dataRepository.BatchSaveRealtimeData(realtimeDatas);
                            
                            await Task.Delay(intervalMs, cancellationTokenSource.Token);
                        }
                        catch (TaskCanceledException)
                        {
                            break;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"实时数据生成错误: {ex.Message}");
                        }
                    }
                }, cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"启动实时数据生成失败: {ex.Message}");
                isGenerating = false;
            }
        }

        public void StopRealtimeDataGeneration()
        {
            if (isGenerating && cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
                cancellationTokenSource.Dispose();
                cancellationTokenSource = null;
                isGenerating = false;
                Console.WriteLine("已停止实时数据生成");
            }
        }

        private double GenerateRandomValue(double min, double max)
        {
            return min + (max - min) * random.NextDouble();
        }

        public void ClearAllData()
        {
            try
            {
                DatabaseManager.Instance.ClearAllData();
                Console.WriteLine("已清空所有测试数据");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"清空测试数据失败: {ex.Message}");
                throw;
            }
        }
    }
}