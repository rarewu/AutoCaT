////////////////////////////////////////////////////////////////////////////////
// Project  AutoTesting
// File     SIFCAN.cs
// Comment  ZLG USBCANFD200U驱动类
// History  Ver.1.00    2022/7/1    新建
//          Ver.1.01    2022/7/20   增加自动发送功能

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.Remoting.Channels;
using System.Collections.Concurrent;

namespace AutoCaT.Driver
{
    //适配ZLG CAN设备
    public class SIFCAN
    {
        const int NULL = 0;
        const int CANFD_BRS = 0x01; /* bit rate switch (second bitrate for payload data) */
        const int CANFD_ESI = 0x02; /* error state indicator of the transmitting node */
        const int CAN_MAX_DLC = 8;
        const int CAN_MAX_DLEN = 8;
        const int CANFD_MAX_DLC = 15;
        const int CANFD_MAX_DLEN = 64;
        const uint CAN_EFF_FLAG = 0x80000000U; /* EFF/SFF is set in the MSB */
        const uint CAN_RTR_FLAG = 0x40000000U; /* remote transmission request */
        const uint CAN_ERR_FLAG = 0x20000000U; /* error message frame */
        const uint CAN_ID_FLAG = 0x1FFFFFFFU; /* id */
        private int Channel = 0;//channel
        private bool EnableResistance = true;
        private uint device_index = 0;//设备序列 0
        private int channel_index = 0;                       //通道选择，可从excel获得
        int standard_index = 0;//标准 0 ，ISO 1，Bosch 2  ？
        byte model_index = 0;//正常模式
        private string _filterStartid = "00000000";
        private string _filterEndid = "FFFFFFFF";
        IProperty property;
        private mArbitField _arbitField = mArbitField._500Kbps;
        private mDataField _dataField = mDataField._2Mbps;
        private IntPtr device_handle_;                      //设备类指针        
        public IntPtr[] channel_handle_ = new IntPtr[4];                     //通道指针        
        private CanDataReceiveThread recv_data_thread_;     //数据接收线程  一个通道一个？
        private List<CANData> Data = new List<CANData>();
        public int SendCnt;
        public int ReadCnt;
        public bool DataLock = false;
        private object datalock = new object();
        public bool LogEn = false;
        FileStream WFile;
        public int device_type_index_/* = 20*/;                         //设备类型 USBCANFD200U=10；canfd 400=20;
        private int device_netmode = 0;         //本机充当：client=0;server=1
        private string serverIP = "192.168.0.178";
        private string serverPort = "8888";
        bool merge = true;
 
        BlockingCollection<ZCANDataObj> canDataSaveQueue = new BlockingCollection<ZCANDataObj>();
        public SIFCAN()
        {

        }
        public BlockingCollection<ZCANDataObj> GetMessageQueue()
        {
            return canDataSaveQueue;
        }
        public string ServerIP
        {
            get { return serverIP; }
            set { serverIP = value; }
        }
        public string ServerPort
        {
            get { return serverPort; }
            set { serverPort = value; }
        }
        //设备型号
        public int DeviceTypeIndex
        {
            set; get;
        }
        /// <summary>
        /// can设备是否打开
        /// </summary>
        public bool DeviceOpened
        {
            get; set;
        }
        public int Index
        {
            get; set;
        }
        #region properity
        /// <summary>
        /// 设备句柄
        /// </summary>
        public IntPtr DeviceHandle
        {
            get { return device_handle_; }
            set { device_handle_ = value; }
        }

        /// <summary>
        /// 滤波的开始ID
        /// </summary>
        public string Filter_startid
        {
            set { _filterStartid = value; }
            get { return _filterStartid; }
        }
        /// <summary>
        /// 滤波的结束ID
        /// </summary>
        public string Filter_endid
        {
            set { _filterEndid = value; }
            get { return _filterEndid; }
        }
        /// <summary>
        /// 仲裁域
        /// </summary>
        public mArbitField ArbitField
        {
            set { _arbitField = value; }
            get { return _arbitField; }
        }
        /// <summary>
        /// 数据域
        /// </summary>
        public mDataField DataField
        {
            set { _dataField = value; }
            get { return _dataField; }
        }
        #endregion
        public struct CANData
        {
            public bool isCANFD;
            public bool isExtID;
            public uint ID;
            public byte Len;
            public byte[] Data;
            public double PCtimestamp;//s
            public double HWtimestamp;//s
        }

        DeviceInfo[] kDeviceType =
       {
            new DeviceInfo(Define.ZCAN_USBCAN1, 1),
            new DeviceInfo(Define.ZCAN_USBCAN2, 2),
            new DeviceInfo(Define.ZCAN_PCI9820I,2),
            new DeviceInfo(Define.ZCAN_USBCAN_E_U, 1),
            new DeviceInfo(Define.ZCAN_USBCAN_2E_U, 2),
            new DeviceInfo(Define.ZCAN_USBCAN_4E_U, 4),
            new DeviceInfo(Define.ZCAN_PCIECANFD_100U, 1),
            new DeviceInfo(Define.ZCAN_PCIECANFD_200U, 2),
            new DeviceInfo(Define.ZCAN_PCIECANFD_200U_EX,2),
            new DeviceInfo(Define.ZCAN_PCIECANFD_400U, 4),
            new DeviceInfo(Define.ZCAN_USBCANFD_200U, 2),
            new DeviceInfo(Define.ZCAN_USBCANFD_400U,4),
            new DeviceInfo(Define.ZCAN_USBCANFD_800U, 8),
            new DeviceInfo(Define.ZCAN_USBCANFD_100U, 1),
            new DeviceInfo(Define.ZCAN_USBCANFD_MINI, 1),
            new DeviceInfo(Define.ZCAN_CANETTCP, 1),
            new DeviceInfo(Define.ZCAN_CANETUDP, 1),
            new DeviceInfo(Define.ZCAN_CANWIFI_TCP, 1),
            new DeviceInfo(Define.ZCAN_CANFDNET_200U_TCP, 2),
            new DeviceInfo(Define.ZCAN_CANFDNET_200U_UDP, 2),
            new DeviceInfo(Define.ZCAN_CANFDNET_400U_TCP, 4),
            new DeviceInfo(Define.ZCAN_CANFDNET_400U_UDP, 4),
            new DeviceInfo(Define.ZCAN_CANFDNET_800U_TCP, 8),
            new DeviceInfo(Define.ZCAN_CANFDNET_800U_UDP, 8),
            new DeviceInfo(Define.ZCAN_CLOUD, 1)
        };
        uint[] kBaudrate =
{
            1000000,//1000kbps
            800000,//800kbps
            500000,//500kbps
            250000,//250kbps
            125000,//125kbps
            100000,//100kbps
            50000,//50kbps
            20000,//20kbps
            10000,//10kbps
            5000 //5kbps
        };
        uint[] kUSBCANFDAbit =
        {
            1000000, // 1Mbps
            800000, // 800kbps
            500000, // 500kbps
            250000, // 250kbps
            125000, // 125kbps
            100000, // 100kbps
            50000, // 50kbps
            800000, // 800kbps
        };
        uint[] kUSBCANFDDbit =
        {
            5000000, // 5Mbps
            4000000, // 4Mbps
            2000000, // 2Mbps
            1000000, // 1Mbps
            800000, // 800kbps
            500000, // 500kbps
            250000, // 250kbps
            125000, // 125kbps
            100000, // 100kbps
        };

        /// <summary>
        /// 打开设备
        /// </summary>
        /// <returns></returns>
        public bool OpenDevice(uint deviceindex)
        {
            //打开设备
            //device_handle_ = Method.ZCAN_OpenDevice(kDeviceType[device_type_index_].device_type, device_index, 0);
            device_handle_ = Method.ZCAN_OpenDevice(kDeviceType[device_type_index_].device_type, deviceindex, 0);
            if (NULL == (int)device_handle_)
            {
                MessageBox.Show("打开设备失败,请检查设备类型和设备索引号是否正确", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            if (null == device_handle_ || device_handle_ == IntPtr.Zero) return false;
            return true;
        }
        //设置网络工作模式
        private bool setNetMode(int ch)
        {
            string path = ch + "/work_mode";
            string value = device_netmode.ToString(); ;//默认canfd400为server,本机为client
            return 1 == Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
        }
        /// <summary>
        /// CAN初始化
        /// </summary>
        /// <returns></returns>
        public bool InitCAN()
        {
            bool setresult = false;
            if (NULL == (int)device_handle_)
            {
                return false;
            }
            uint type = kDeviceType[device_type_index_].device_type;//20表 canfd 400         
            bool netDevice = type == Define.ZCAN_CANETTCP || type == Define.ZCAN_CANETUDP || type == Define.ZCAN_CANWIFI_TCP ||
                type == Define.ZCAN_CANFDNET_400U_TCP || type == Define.ZCAN_CANFDNET_400U_UDP ||
                type == Define.ZCAN_CANFDNET_200U_TCP || type == Define.ZCAN_CANFDNET_200U_UDP || type == Define.ZCAN_CANFDNET_800U_TCP ||
                type == Define.ZCAN_CANFDNET_800U_UDP;
            bool canfdnetDevice = type == Define.ZCAN_CANFDNET_400U_TCP || type == Define.ZCAN_CANFDNET_400U_UDP ||
                type == Define.ZCAN_CANFDNET_200U_TCP || type == Define.ZCAN_CANFDNET_200U_UDP || type == Define.ZCAN_CANFDNET_800U_TCP ||
                type == Define.ZCAN_CANFDNET_800U_UDP;
            bool pcieCanfd = type == Define.ZCAN_PCIECANFD_100U ||
                type == Define.ZCAN_PCIECANFD_200U ||
                type == Define.ZCAN_PCIECANFD_400U ||
                type == Define.ZCAN_PCIECANFD_200U_EX;
            bool usbCanfd = type == Define.ZCAN_USBCANFD_100U ||
                type == Define.ZCAN_USBCANFD_200U ||
                type == Define.ZCAN_USBCANFD_400U ||
                type == Define.ZCAN_USBCANFD_MINI ||
                type == Define.ZCAN_USBCANFD_800U;
            bool canfdDevice = usbCanfd || pcieCanfd;

            if (netDevice)
            {
                bool tcpDevice = type == Define.ZCAN_CANETTCP || type == Define.ZCAN_CANWIFI_TCP || type == Define.ZCAN_CANFDNET_400U_TCP || type == Define.ZCAN_CANFDNET_200U_TCP || type == Define.ZCAN_CANFDNET_800U_TCP;
                bool server = tcpDevice && device_netmode == 1;
                if (tcpDevice)
                {
                    setNetMode(0);
                    setNetMode(1);
                    if (server)
                    {
                        setLocalPort(serverPort);
                    }
                    else
                    {
                        setRemoteAddr(serverIP);
                        setRemotePort(serverPort);
                    }
                }
            }
            else
            {
                if (usbCanfd && type != Define.ZCAN_USBCANFD_800U)
                {
                    if (!setCANFDStandard(0)) //设置CANFD标准,0 – CANFD ISO 1 – CANFD Non-ISO
                    {
                        MessageBox.Show("设置CANFD标准失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return false;
                    }

                }
                if (usbCanfd)
                {
                    if (type == Define.ZCAN_USBCANFD_200U || type == Define.ZCAN_USBCANFD_400U || type == Define.ZCAN_USBCANFD_800U)
                    {

                        if (!setDataMerge())
                        {
                            MessageBox.Show("合并设置失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return false;
                        }
                    }
                    setresult = setFdBaudrate(kUSBCANFDAbit[2], kUSBCANFDDbit[2]);//500k 2m
                }
                if (!setresult)
                {
                    MessageBox.Show("设置波特率失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }
            ZCAN_CHANNEL_INIT_CONFIG config_ = new ZCAN_CHANNEL_INIT_CONFIG();
            if (usbCanfd)
            {
                config_.can_type = Define.TYPE_CANFD;
                config_.canfd.mode = 0;
            }
            IntPtr pConfig = Marshal.AllocHGlobal(Marshal.SizeOf(config_));
            Marshal.StructureToPtr(config_, pConfig, true);
            int channelcount = 4;
            if (usbCanfd)
                channelcount = 2;
            for (int i = 0; i < channelcount; i++)
            {
                channel_handle_[i] = Method.ZCAN_InitCAN(device_handle_, (uint)i, pConfig);
            }

            Marshal.FreeHGlobal(pConfig);
            if (canfdnetDevice)  //CANFDNET设备开启合并接收
            {
                if (!setDataMerge())
                {
                    MessageBox.Show("合并设置失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }
            if (usbCanfd)
            {
                if (!setResistanceEnable())
                {
                    MessageBox.Show("使能终端电阻失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }
            return channel_handle_ != null;
        }
        public bool ResetCAN(IntPtr[] channel_handle_)
        {
            int channel_index_ = 0;
            string path = channel_index_ + "/clear_auto_send";
            string value = "0";
            uint result = Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
            for (int i = 0; i < 2; i++)
            {
                if (Method.ZCAN_ResetCAN(channel_handle_[i]) != Define.STATUS_OK)
                {
                    MessageBox.Show("复位失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }
            return true;
        }
        private bool setFdBaudrate(uint abaud, uint dbaud)
        {
            int channel_index_ = 0;
            string path = channel_index_ + "/canfd_abit_baud_rate";
            string value = abaud.ToString();
            if (1 != Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value)))
            {
                return false;
            }
            path = channel_index_ + "/canfd_dbit_baud_rate";
            value = dbaud.ToString();
            if (1 != Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value)))
            {
                return false;
            }
            return true;
        }
        //设置CANFD标准
        private bool setCANFDStandard(int canfd_standard)
        {
            int channel_index_ = 0;
            string path = channel_index_ + "/canfd_standard";
            string value = canfd_standard.ToString();
            //char* pathCh = (char*)System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(path).ToPointer();
            //char* valueCh = (char*)System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(value).ToPointer();
            uint ret = Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
            return ret == 1;
        }

        public void ReleaseRecvThread()
        {
            if (recv_data_thread_ != null)
                recv_data_thread_.setStart(false);
        }
        public bool StartChannel(int channelcount)
        {
            for (int i = 0; i < channelcount; i++)
            {
                if (Method.ZCAN_StartCAN(channel_handle_[i]) != Define.STATUS_OK)
                {
                    return false;
                }
            }

            // 创建接收线程，使用合并接收模式
            if (null == recv_data_thread_)
            {
                recv_data_thread_ = new CanDataReceiveThread();
                recv_data_thread_.setStart(true);
                recv_data_thread_.RecvData += AddData;  //合并接收
                recv_data_thread_.setDeviceHandle(device_handle_);
            }

            if (merge)
            {
                recv_data_thread_.setMerge_flag(1);//通知接收业务，开启合并接收 
            }
            else
            {
                recv_data_thread_.setMerge_flag(0);//通知接收业务，开启合并接收  
            }
            return true;
        }

        public void LogStart(string log_pth, int channel)
        {
            string _log_path = Path.Combine(log_pth, "CANLOG\\");
            if (!Directory.Exists(_log_path))
            {
                Directory.CreateDirectory(_log_path);
            }
            WFile = new FileStream(_log_path + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-ffff_") + "Ch" + channel + ".csv", FileMode.Create, FileAccess.Write);
        }
        private void LogFlush()
        {
            if (WFile != null && WFile.CanWrite)
            {
                WFile.Flush();
            }
        }
        public void LogClose()
        {
            if (WFile != null && WFile.CanWrite)
            {
                WFile.Flush();
                WFile.Close();
            }
        }

        // 触发事件的方法
        protected virtual void OnMergeDataReceived(ZCANDataObj data)
        {
            // 检查是否有事件订阅者
            // DataReceived?.Invoke(this, new MergeDataReceivedEventArgs(data));
        }

        /// <summary>
        /// CANFD数据接收
        /// </summary>
        /// <param name="data"></param>
        /// <param name="len"></param>
        private void AddData(ZCANDataObj[] data, uint len)
        {
 
            for (uint i = 0; i < len; ++i)
            {
                ZCANDataObj canfd = data[i];
                int ch = data[i].chnl;
                uint id = data[i].zcanCANFDData.frame.can_id;
                try
                {
                    canDataSaveQueue.Add(canfd);
                }
                catch
                {
                    Console.WriteLine("SIFCAN Queue error!");
                }
            }
        }
        //设置本地端口
        private bool setLocalPort(string port)
        {
            string path = channel_index + "/local_port";
            string value = port;
            uint ret = Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
            return true;
        }

        //设置远程地址
        private bool setRemoteAddr(string ip)
        {
            string path = channel_index + "/ip";
            string value = ip;
            return 1 == Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
        }

        //设置远程端口
        private bool setRemotePort(string port)
        {
            string path = channel_index + "/work_port";
            string value = port;
            return 1 == Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
        }

        public bool IsEFF(uint id)//1:extend frame 0:standard frame
        {
            return !!Convert.ToBoolean(id & CAN_EFF_FLAG);
        }

        public bool IsRTR(uint id)//1:remote frame 0:data frame
        {
            return !!Convert.ToBoolean(id & CAN_RTR_FLAG);
        }

        public bool IsERR(uint id)//1:error frame 0:normal frame
        {
            return !!Convert.ToBoolean(id & CAN_ERR_FLAG);
        }

        //设置开启合并接收
        private bool setDataMerge()
        {
            byte merge_ = 1;

            string path = "set_device_recv_merge";
            string value = merge_.ToString();
            return 1 == Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
        }
        //设置终端电阻使能
        private bool setResistanceEnable()
        {
            int channel_index_ = 0;
            string path = channel_index_ + "/initenal_resistance";
            //string value = (checkBox_resistance.Checked ? "1" : "0");
            string value = "1";
            //char* pathCh = (char*)System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(path).ToPointer();
            //char* valueCh = (char*)System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(value).ToPointer();
            return 1 == Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
        }
        public uint GetId(uint id)
        {
            return id & CAN_ID_FLAG;
        }

        /// <summary>
        /// 获得CanId
        /// </summary>
        /// <param name="id"></param>
        /// <param name="eff"></param>
        /// <param name="rtr"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private uint MakeCanId(uint id, int eff, int rtr, int err)//1:extend frame 0:standard frame
        {
            uint ueff = (uint)(!!Convert.ToBoolean(eff) ? 1 : 0);
            uint urtr = (uint)(!!Convert.ToBoolean(rtr) ? 1 : 0);
            uint uerr = (uint)(!!Convert.ToBoolean(err) ? 1 : 0);
            return id | ueff << 31 | urtr << 30 | uerr << 29;
        }

        public byte[] GetCanDataByID(uint id)
        {
            byte[] result = null;
            CANData[] _data = new CANData[100];
            int len = 0;
            lock (_data)
            {
                len = Data.Count > 100 ? 100 : Data.Count;
                Data.CopyTo(0, _data, 0, len);
                Data.RemoveRange(0, len);
            }
            for (int i = 0; i < len; i++)
            {
                if (_data[i].ID == id)
                {
                    //Data.RemoveAt(i);
                    return _data[i].Data;
                }
            }
            return result;
        }

        public byte[] MultFrame;

        public List<CANData> GetCANData()
        {
            lock (datalock)
            {
                List<CANData> buf = Data;
                return buf;
            }
        }

        public void ClearData()
        {
            Data.Clear();
        }
        public void ClearData(int index, int count)
        {
            Data.RemoveRange(index, count);
        }

        public bool SendCanFdFrame(int channelIndex, uint canId, byte[] payload)
        {
            if (payload == null)
            {
                return false;
            }

            if (channelIndex < 0 || channelIndex >= channel_handle_.Length)
            {
                return false;
            }

            IntPtr channelHandle = channel_handle_[channelIndex];
            if (channelHandle == IntPtr.Zero)
            {
                return false;
            }

            var tx = new ZCAN_TransmitFD_Data
            {
                frame = new canfd_frame
                {
                    can_id = canId,
                    len = (byte)Math.Min(payload.Length, 64),
                    flags = 0,
                    __res0 = 0,
                    __res1 = 0,
                    data = new byte[64]
                },
                transmit_type = 0
            };

            Array.Copy(payload, 0, tx.frame.data, 0, tx.frame.len);

            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ZCAN_TransmitFD_Data)));
            try
            {
                Marshal.StructureToPtr(tx, ptr, false);
                uint sent = Method.ZCAN_TransmitFD(channelHandle, ptr, 1);
                return sent == 1;
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

    }
    public enum mArbitField : uint
    {
        _1Mbps = 1000000, // 1Mbps
        _800Kbps = 800000,// 800kbps
        _500Kbps = 500000, // 500kbps
        _250Kbps = 250000, // 250kbps
        _125Kbps = 125000, // 125kbps
        _100Kbps = 100000, // 100kbps
        _50Kbps = 50000 // 50kbps
    }
    //数据域
    public enum mDataField : uint
    {
        _5Mbps = 5000000, // 5Mbps
        _4Mbps = 4000000, // 4Mbps
        _2Mbps = 2000000, // 2Mbps
        _1Mbps = 1000000, // 1Mbps
        _800Kbps = 800000, // 800kbps
        _500Kbps = 500000, // 500kbps
        _250Kbps = 250000, // 250kbps
        _125Kbps = 125000, // 125kbps
        _100Kbps = 100000, // 100kbps
    };
    /// <summary>
    /// CAN数据接收线程
    /// </summary>
    class CanDataReceiveThread
    {
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void RecvCANDataEventHandler(ZCAN_Receive_Data[] data, uint len);//CAN数据接收事件委托

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void RecvFDDataEventHandler(ZCAN_ReceiveFD_Data[] data, uint len);//CANFD数据接收事件委托

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void RecvDataEventHandler(ZCANDataObj[] data, uint len);//CANFD数据接收事件委托

        //[UnmanagedFunctionPointer(CallingConvention.StdCall)]
        //public delegate void RecvLINDataEventHandler(ZCAN_LIN_MSG[] data, uint len);//CANFD数据接收事件委托


        const int TYPE_CAN = 0;
        const int TYPE_CANFD = 1;
        bool m_bStart;
        byte merge_ = 1;//初始开启合并接收
        IntPtr channel_handle_;
        IntPtr device_handle_;
        Thread recv_thread_;
        object locker = new object();
        public RecvCANDataEventHandler OnRecvCANDataEvent;
        public RecvFDDataEventHandler OnRecvFDDataEvent;
        public RecvDataEventHandler OnRecvDataEvent;
        //public RecvLINDataEventHandler OnRecvLINDataEvent;
        public CanDataReceiveThread()
        {

        }
        public event RecvCANDataEventHandler RecvCANData
        {
            add { OnRecvCANDataEvent += new RecvCANDataEventHandler(value); }
            remove { OnRecvCANDataEvent -= new RecvCANDataEventHandler(value); }
        }

        public event RecvFDDataEventHandler RecvFDData
        {
            add { OnRecvFDDataEvent += new RecvFDDataEventHandler(value); }
            remove { OnRecvFDDataEvent -= new RecvFDDataEventHandler(value); }
        }

        public event RecvDataEventHandler RecvData
        {
            add { OnRecvDataEvent += new RecvDataEventHandler(value); }
            remove { OnRecvDataEvent -= new RecvDataEventHandler(value); }
        }


        public void setStart(bool start)
        {
            m_bStart = start;
            if (start)
            {
                recv_thread_ = new Thread(RecvDataFunc);
                recv_thread_.IsBackground = true;
                recv_thread_.Start();
            }
            else
            {
                recv_thread_.Join();
                recv_thread_ = null;
            }
        }
        public void setMerge_flag(byte merge)
        {
            lock (locker)
            {
                merge_ = merge;
            }
        }
        public void setChannelHandle(IntPtr channel_handle)
        {
            lock (locker)
            {
                channel_handle_ = channel_handle;
            }
        }
        //设置开启合并接收
        private bool setDataMerge()
        {
            byte merge_ = 1;
            int channel_index_ = 0;
            string path = channel_index_ + "/set_device_recv_merge";
            string value = merge_.ToString();
            return 1 == Method.ZCAN_SetValue(device_handle_, path, Encoding.ASCII.GetBytes(value));
        }
        public void setDeviceHandle(IntPtr device_handle)
        {
            lock (locker)
            {
                device_handle_ = device_handle;
            }
        }
        const int readLen = 200;
        protected void RecvDataFunc()
        {
            //ZCAN_Receive_Data[] can_data = new ZCAN_Receive_Data[10000];
            //ZCAN_ReceiveFD_Data[] canfd_data = new ZCAN_ReceiveFD_Data[10000];
            ZCANDataObj[] data_obj = new ZCANDataObj[30000];
            //ZCAN_LIN_MSG[] lin_data = new ZCAN_LIN_MSG[10000];
            uint len = 0;
            while (m_bStart)
            {
                lock (locker)
                {
                    if (merge_ == 1)
                    {
                        //合并接收
                        // 注意：在合并接收模式下，ZCAN_GetReceiveNum的channel_handle参数可能被忽略
                        // 但为了兼容，我们仍然传递一个有效的通道句柄
                        len = Method.ZCAN_GetReceiveNum(device_handle_, 2); //合并接收类型type为2
                        if (len > 0)
                        {
                            int size = Marshal.SizeOf(typeof(ZCANDataObj));
                            IntPtr ptr = Marshal.AllocHGlobal(readLen * size);
                            len = Method.ZCAN_ReceiveData(device_handle_, ptr, readLen, 50);         //传设备的句柄
                            for (int i = 0; i < len; ++i)
                            {
                                data_obj[i] = (ZCANDataObj)Marshal.PtrToStructure(
                                    (IntPtr)((long)ptr + i * size), typeof(ZCANDataObj));
                            }
                            OnRecvDataEvent(data_obj, len);
                            Marshal.FreeHGlobal(ptr);
                        }

                    }
                }
                Thread.Sleep(1);
            }
        }

    }
    #region ZLG CAN data structure
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN
    {
        public uint acc_code;
        public uint acc_mask;
        public uint reserved;
        public byte filter;
        public byte timing0;
        public byte timing1;
        public byte mode;
    };

    [StructLayout(LayoutKind.Sequential)]
    public struct CANFD
    {
        public uint acc_code;
        public uint acc_mask;
        public uint abit_timing;
        public uint dbit_timing;
        public uint brp;
        public byte filter;
        public byte mode;
        public ushort pad;
        public uint reserved;
    };

    [StructLayout(LayoutKind.Sequential)]
    public struct can_frame
    {
        public uint can_id;  /* 32 bit MAKE_CAN_ID + EFF/RTR/ERR flags */
        public byte can_dlc; /* frame payload length in byte (0 .. CAN_MAX_DLEN) */
        public byte __pad;   /* padding */
        public byte __res0;  /* reserved / padding */
        public byte __res1;  /* reserved / padding */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] data/* __attribute__((aligned(8)))*/;
    };

    [StructLayout(LayoutKind.Sequential)]
    public struct canfd_frame
    {
        public uint can_id;  /* 32 bit MAKE_CAN_ID + EFF/RTR/ERR flags */
        public byte len;     /* frame payload length in byte */
        public byte flags;   /* additional flags for CAN FD,i.e error code */
        public byte __res0;  /* reserved / padding */
        public byte __res1;  /* reserved / padding */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] data/* __attribute__((aligned(8)))*/;
    };

    [StructLayout(LayoutKind.Explicit)]
    public struct ZCAN_CHANNEL_INIT_CONFIG
    {
        [FieldOffset(0)]
        public uint can_type; //type:TYPE_CAN TYPE_CANFD

        [FieldOffset(4)]
        public ZCAN can;

        [FieldOffset(4)]
        public CANFD canfd;
    };

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ZCANDataObj
    {
        public byte dataType;                                       //1-can/canfd数据。
        public byte chnl;                                           //数据通道 
        public ushort flag;                                         //未使用
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] extraData;                                    //未使用  
        public ZCANCANFDData zcanCANFDData;                         //报文结构体
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] reserve;                                      //用于字节对齐 
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ZCANCANFDData
    {
        public ulong timeStamp;
        public uint flag;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] extraData;                                    //未使用  
        public canfd_frame frame;                                   //实际报文结构体
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_Transmit_Data
    {
        public can_frame frame;
        public uint transmit_type;
    };

    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_Receive_Data
    {
        public can_frame frame;
        public ulong timestamp;//us
    };
    /// <summary>
    /// CANFD数据
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_TransmitFD_Data
    {
        public canfd_frame frame;
        public uint transmit_type;
    };
    /// <summary>
    /// 定时发送CAN数据
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_AUTO_TRANSMIT_OBJ
    {
        public ushort enable;
        public ushort index;
        public uint interval;//定时发送事件，单位毫秒
        public ZCAN_Transmit_Data obj;//报文
    }
    /// <summary>
    /// 定时发送CANFD数据
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCANFD_AUTO_TRANSMIT_OBJ
    {
        public ushort enable;
        public ushort index;
        public uint interval;//定时发送事件，单位毫秒
        public ZCAN_TransmitFD_Data obj;//报文
    }

    public struct DeviceInfo
    {
        public uint device_type;  //设备类型
        public uint channel_count;//设备的通道个数
        public DeviceInfo(uint type, uint count)
        {
            device_type = type;
            channel_count = count;
        }
    };
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_ReceiveFD_Data
    {
        public canfd_frame frame;
        public ulong timestamp;//us
    };

    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_CHANNEL_ERROR_INFO
    {
        public uint error_code;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] passive_ErrData;
        public byte arLost_ErrData;
    };

    //for zlg cloud
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCLOUD_DEVINFO
    {
        public int devIndex;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] type;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] id;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] name;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] owner;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] model;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] fwVer;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] hwVer;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] serial;
        public int status;             // 0:online, 1:offline
        public byte bGpsUploads;
        public byte channelCnt;   // each channel enable can upload
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public ZCLOUD_CHNINFO[] channels;
    };

    [StructLayout(LayoutKind.Sequential)]
    public struct ZCLOUD_USER_DATA
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] username;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] mobile;


        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] dllVer;

        public uint devCnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public ZCLOUD_DEVINFO[] devices;

    };
    //for zlg cloud
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCLOUD_CHNINFO
    {
        public byte enable;
        public byte type;
        public byte isUpload;
        public byte isDownload;
    };

    public class Define
    {
        public const int TYPE_CAN = 0;
        public const int TYPE_CANFD = 1;
        public const int ZCAN_USBCAN1 = 3;
        public const int ZCAN_USBCAN2 = 4;
        public const int ZCAN_PCI9820I = 16;
        public const int ZCAN_CANETUDP = 12;
        public const int ZCAN_CANETTCP = 17;
        public const int ZCAN_CANWIFI_TCP = 25;
        public const int ZCAN_USBCAN_E_U = 20;
        public const int ZCAN_USBCAN_2E_U = 21;
        public const int ZCAN_USBCAN_4E_U = 31;
        public const int ZCAN_PCIECANFD_100U = 38;
        public const int ZCAN_PCIECANFD_200U = 39;
        public const int ZCAN_PCIECANFD_200U_EX = 62;
        public const int ZCAN_PCIECANFD_400U = 61;
        public const int ZCAN_USBCANFD_200U = 41;
        public const int ZCAN_USBCANFD_400U = 76;
        public const int ZCAN_USBCANFD_100U = 42;
        public const int ZCAN_USBCANFD_MINI = 43;
        public const int ZCAN_USBCANFD_800U = 59;
        public const int ZCAN_CLOUD = 46;
        public const int ZCAN_CANFDNET_200U_TCP = 48;
        public const int ZCAN_CANFDNET_200U_UDP = 49;
        public const int ZCAN_CANFDNET_400U_TCP = 52;
        public const int ZCAN_CANFDNET_400U_UDP = 53;
        public const int ZCAN_CANFDNET_800U_TCP = 57;
        public const int ZCAN_CANFDNET_800U_UDP = 58;
        public const int STATUS_ERR = 0;
        public const int STATUS_OK = 1;
    };

    public class Method
    {
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr ZCAN_OpenDevice(uint device_type, uint device_index, uint reserved);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_CloseDevice(IntPtr device_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pInitConfig -> ZCAN_CHANNEL_INIT_CONFIG
        public static extern IntPtr ZCAN_InitCAN(IntPtr device_handle, uint can_index, IntPtr pInitConfig);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_SetValue(IntPtr device_handle, string path, byte[] value);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_SetValue(IntPtr device_handle, string path, IntPtr value);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr ZCAN_GetValue(IntPtr device_handle, string path);


        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_StartCAN(IntPtr channel_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ResetCAN(IntPtr channel_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ClearBuffer(IntPtr channel_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pTransmit -> ZCAN_Transmit_Data
        public static extern uint ZCAN_Transmit(IntPtr channel_handle, IntPtr pTransmit, uint len);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pTransmit -> ZCAN_TransmitFD_Data
        public static extern uint ZCAN_TransmitFD(IntPtr channel_handle, IntPtr pTransmit, uint len);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pTransmit -> ZCAN_TransmitFD_Data
        public static extern uint ZCAN_TransmitData(IntPtr device_handle, IntPtr pTransmit, uint len);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_GetReceiveNum(IntPtr channel_handle, byte type);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_Receive(IntPtr channel_handle, IntPtr data, uint len, int wait_time = -1);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ReceiveFD(IntPtr channel_handle, IntPtr data, uint len, int wait_time = -1);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ReceiveData(IntPtr device_handle, IntPtr data, uint len, int wait_time = -1);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pErrInfo -> ZCAN_CHANNEL_ERROR_INFO
        public static extern uint ZCAN_ReadChannelErrInfo(IntPtr channel_handle, IntPtr pErrInfo);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr GetIProperty(IntPtr device_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern bool ZCLOUD_IsConnected();

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern void ZCLOUD_SetServerInfo(string httpAddr, ushort httpPort,
            string mqttAddr, ushort mqttPort);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCLOUD_ConnectServer(string username, string password);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCLOUD_DisconnectServer();

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr ZCLOUD_GetUserData(int updata);

        ///////////LIN相关接口函数////////

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr ZCAN_InitLIN(IntPtr device_handle, uint lin_index, IntPtr pLINinitConfig);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_StartLIN(IntPtr channel_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ResetLIN(IntPtr channel_handle);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_TransmitLIN(IntPtr channel_handle, IntPtr pTransmit, uint len);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ReceiveLIN(IntPtr channel_handle, IntPtr data, uint len, int wait_time);

        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_SetLINPublish(IntPtr channel_handle, IntPtr data, uint nPublishCount);  //注册响应报文
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int SetValueFunc(string path, byte[] value);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr GetValueFunc(string path);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr GetPropertysFunc(string path, string value);

    public struct IProperty
    {
        public SetValueFunc SetValue;
        public GetValueFunc GetValue;
        public GetPropertysFunc GetPropertys;
    };

    #endregion
}
