using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Windows.Forms;

namespace Turntable
{
    public struct TurntableState
    {
        public int state1;
        public int state2;
        public int state3;
        public int state4;

        public int state5;
        public int state6;
        public int state7;
        public int state8;


        public double innervel;
        public double outervel;
        public double innerpos;
        public double outerpos;
    }
    struct TurntableBuffer
    {
        public List<byte> buff;

        public int bufferlength;
        public int top;
        public int bottom;
        public int str;
    }
    internal class Jiujiang
    {
        private SerialPort serialPort;
        public static TurntableState tableState = new TurntableState();
        public int ReachPositionFlag = tableState.state4;
        public Jiujiang(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
        {
            //// 初始化串口
            serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
            serialPort.DataReceived += OnDataReceived; // 可选：处理接收数据
            serialPort.Open();
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!serialPort.IsOpen) return;
                int num = serialPort.BytesToRead;      //获取接收缓冲区中的字节数
                byte[] received_buf = new byte[num];     //声明一个大小为num的字节数据用于存放读出的byte型数据
                serialPort.Read(received_buf, 0, num);   //读取接收缓冲区中num个字节到byte数组中               
                //开始处理转台反馈信息
                DebuffTurntable(received_buf, num);
            }
            catch (Exception ex)
            {
                //log4net.LogManager.GetLogger(GetType()).Error(ex);
                ////MessageBox.Show(ex.Message);
                Debug.Print(ex.ToString());
            }
        }
        public  void DebuffTurntable(byte[] received_buf, int bufferlen)
        {
            int bufflen = bufferlen;
            int startindex = 0;
            int temp = 0;
            int state = 0;
            while (bufflen >= 52)
            {
                // 查找帧头
                if ((received_buf[startindex] == 0xAA) & (received_buf[startindex + 1] == 0xAA) & (received_buf[startindex + 2] == 0x55) & (received_buf[startindex + 3] == 0x55))
                {
                    // 校验数据
                    int checksum = 0;
                    for (int i = 4; i < 51; i++)
                    {
                        checksum = checksum + received_buf[startindex + i];
                    }
                    if (received_buf[startindex + 51] != (checksum & 0xFF))
                    {
                        startindex = startindex + 4;
                        bufflen = bufflen - 4;
                        continue;
                    }
    
                    // 解析完成，删除数据  表示转台状态的为12-13字节
                    tableState.state1 = (received_buf[startindex + 12]) & 0x0F;
                    tableState.state2 = (((received_buf[startindex + 12]) & 0x10) >> 4);
                    tableState.state3 = (((received_buf[startindex + 12]) & 0x20) >> 5);
                    tableState.state4 = (((received_buf[startindex + 12]) & 0x40) >> 6);
                    ReachPositionFlag = tableState.state4;
                    tableState.state5 = (received_buf[startindex + 22]) & 0x0F;
                    tableState.state6 = (((received_buf[startindex + 22]) & 0x10) >> 4);
                    tableState.state7 = (((received_buf[startindex + 22]) & 0x20) >> 5);
                    tableState.state8 = (((received_buf[startindex + 22]) & 0x40) >> 6);

                    temp = received_buf[startindex + 14] + (received_buf[startindex + 15] << 8) + (received_buf[startindex + 16] << 16) + (received_buf[startindex + 17] << 24);
                    tableState.innerpos = temp * 0.0001;
                    temp = received_buf[startindex + 18] + (received_buf[startindex + 19] << 8) + (received_buf[startindex + 20] << 16) + (received_buf[startindex + 21] << 24);
                    tableState.innervel = temp * 0.0001;
                    temp = received_buf[startindex + 24] + (received_buf[startindex + 25] << 8) + (received_buf[startindex + 26] << 16) + (received_buf[startindex + 27] << 24);
                    tableState.outerpos = temp * 0.0001;
                    temp = received_buf[startindex + 28] + (received_buf[startindex + 29] << 8) + (received_buf[startindex + 30] << 16) + (received_buf[startindex + 31] << 24);
                    tableState.outervel = temp * 0.0001;

                    startindex = startindex + 52;
                    bufflen = bufflen - 52;
                    state = 1;
                    break;
                }
                else  // 如果不是数据头，则删除数据
                {
                    startindex = startindex + 1;
                    bufflen = bufflen - 1;
                }
            }
            //处理完后将当前转台状态显示出来。
            if (state == 1)
            {
                int[] s = new int[8] { tableState.state1, tableState.state2, tableState.state3, tableState.state4, tableState.state5, tableState.state6, tableState.state7, tableState.state8 };
                Debug.Print(string.Format("state1:{0},state2:{1},state3:{2},state4:{3},state5:{4},state6:{5},state7:{6},state8:{7}", tableState.state1, tableState.state2, tableState.state3, tableState.state4, tableState.state5, tableState.state6, tableState.state7, tableState.state8));
                //UpdateTurntableState myinvoke = new UpdateTurntableState(mainform.DisplayTurntableState);
                //mainform.BeginInvoke(myinvoke, s);
            }
        }
    
    #region 转台控制
    /// <summary>
    /// 转台命令
    /// </summary>
    /// <param name="axenum"></param>
    public void TurntableSTOP(int axenum)
    {
        List<byte> buff = new List<byte>();
        byte[] buff1 = new byte[] { 0xAA, 0xAA, 0x55, 0x55, 0x38, 0x00, 0x00, 0x00 };                                   //帧头 8byte
        byte[] buff21 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };    //内轴参数 13byte
        byte[] buff22 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };    //内轴参数 13byte
        byte[] buff31 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };    //中轴参数 13byte
        byte[] buff32 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };    //中轴参数 13byte
        byte[] buff4 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };     //外轴参数 13byte
        byte[] buff5 = new byte[] { 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF };                                   //帧尾 8byte
        switch (axenum)
        {
            case 0:  // 两轴都停车
                {
                    buff.AddRange(buff1);   //8
                    buff.AddRange(buff21);  //13
                    buff.AddRange(buff31);  //13
                    buff.AddRange(buff4);   //13
                    buff.AddRange(buff5);   //8
                    break;
                }
            case 1: // 内轴停车
                {
                    buff.AddRange(buff1);   //8
                    buff.AddRange(buff21);  //13
                    buff.AddRange(buff32);  //13
                    buff.AddRange(buff4);   //13
                    buff.AddRange(buff5);   //8
                    break;
                }
            case 2:// 外轴停车
                {
                    buff.AddRange(buff1);   //8
                    buff.AddRange(buff22);  //13
                    buff.AddRange(buff31);  //13
                    buff.AddRange(buff4);   //13
                    buff.AddRange(buff5);   //8
                    break;

                }
            default:
                {
                    break;
                }
        }
        //总帧数=39+16=55bybte
        int temp = 0;
        byte[] ab = new byte[2];
        for (int i = 4; i < 55; i++)
        {
            ab[0] = buff[i];
            temp = temp + BitConverter.ToUInt16(ab, 0);
        }

        byte[] checksum = BitConverter.GetBytes(temp);
        buff.Add(checksum[0]);

        byte[] t = new byte[56];
        for (int i = 0; i < 56; i++)
        {
            t[i] = buff[i];
        }

        //调制好的命令发出去
        try
        {
            if (serialPort.IsOpen)
            {
                serialPort.Write(t, 0, 56);
                //Timer_Write(20);
            }
            else
            {
                    //MessageBox.Show("转台命令无法发出...");
                    Debug.Print("转台命令无法发出...");
                }

        }
        catch (Exception ex)
        {
            //捕获到异常，创建一个新的对象，之前的不可以再用
            serialPort = new System.IO.Ports.SerialPort();
            //刷新COM口选项

            //响铃并显示异常给用户
            System.Media.SystemSounds.Beep.Play();
            //button1.Text = "打开串口";
            //button1.BackColor = Color.ForestGreen;
            //MessageBox.Show(ex.Message);
            Debug.Print(ex.Message);
            //comboBox1.Enabled = true;
            //comboBox2.Enabled = true;

        }
        //DateTime tstart;
        //TimeSpan TimeC = new TimeSpan();
        //tstart = DateTime.Now;
        //发完命令还要等待转台反馈
        //while (true)
        //{
        //    if (tableState.state1 == 9 & tableState.state5 == 9)
        //        break;
        //    else
        //    {
        //        if (tableState.innervel > 10 || tableState.outervel > 10)
        //        {
        //            tstart = DateTime.Now;
        //        }
        //        TimeC = DateTime.Now - tstart;
        //        if (TimeC.Seconds > 5)
        //        {
        //            serialPort.Write(t, 0, 56);
        //            tstart = DateTime.Now;
        //        }
        //    }
        //    Thread.Sleep(10);
        //}
    }
    /// <summary>
    /// 位置模式，指定角度、速率、加速度
    /// </summary>
    /// <param name="Angle"></param>
    /// <param name="Vel"></param>
    /// <param name="Acc"></param>
    /// <param name="axenum"></param>
    public void TurntableAngle(int Angle, int Vel, int Acc, int axenum)
    {
        // axenum = 1   对内轴做操作
        // axenum = 2   对中轴做操作
        DateTime tstart;
        TimeSpan TimeC = new TimeSpan();
        Int32 ang = (Int32)(Angle * 10000);
        UInt32 V = (UInt32)(Vel * 10000);
        UInt32 A = Convert.ToUInt32(Acc * 100);

        byte[] b = new byte[] { 0x81 };
        byte[] buff23 = BitConverter.GetBytes(ang);
        byte[] buff24 = BitConverter.GetBytes(V);
        byte[] buff25 = BitConverter.GetBytes(A);

        List<byte> buff = new List<byte>();
        byte[] buff1 = new byte[] { 0xAA, 0xAA, 0x55, 0x55, 0x38, 0x00, 0x00, 0x00 };                                 //帧头
        byte[] buff21 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //内轴参数
        byte[] buff22 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //内轴参数
        byte[] buff31 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //中轴参数
        byte[] buff32 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //中轴参数
        byte[] buff4 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };   //外轴参数
        byte[] buff5 = new byte[] { 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF };

        switch (axenum)
        {
            case 1:
                {
                    buff.AddRange(buff1);

                    buff.AddRange(b);
                    buff.AddRange(buff23);
                    buff.AddRange(buff24);
                    buff.AddRange(buff25);

                    buff.AddRange(buff32);

                    buff.AddRange(buff4);
                    buff.AddRange(buff5);
                    break;
                }
            case 2:
                {
                    buff.AddRange(buff1);

                    buff.AddRange(buff22);

                    buff.AddRange(b);
                    buff.AddRange(buff23);
                    buff.AddRange(buff24);
                    buff.AddRange(buff25);

                    buff.AddRange(buff4);
                    buff.AddRange(buff5);
                    break;

                }
            default:
                {
                    break;
                }
        }

        int temp = 0;

        byte[] ab = new byte[2];
        for (int i = 4; i < 55; i++)
        {
            ab[0] = buff[i];
            temp = temp + BitConverter.ToUInt16(ab, 0);

        }

        byte[] checksum = BitConverter.GetBytes(temp);
        buff.Add(checksum[0]);

        byte[] t = new byte[56];
        for (int i = 0; i < 56; i++)
        {
            t[i] = buff[i];

        }

        //调制好的命令发出去
        try
        {
            if (serialPort.IsOpen)
            {
                serialPort.Write(t, 0, 56);
            }
            else
            {
                    //MessageBox.Show("转台命令无法发出...");
                Debug.Print("转台命令无法发出...");

            }

        }
        catch (Exception ex)
        {
            //捕获到异常，创建一个新的对象，之前的不可以再用
            serialPort = new System.IO.Ports.SerialPort();
            //刷新COM口选项

            //响铃并显示异常给用户
            System.Media.SystemSounds.Beep.Play();
                //MessageBox.Show(ex.Message);
                Debug.Print(ex.Message);
        }
        tstart = DateTime.Now;
        switch (axenum)
        {
            case 1:
                {
                    while (true)
                    {
                        TimeC = DateTime.Now - tstart;
                        if (TimeC.Seconds > 3 && tableState.state1 != 0)
                        {
                            serialPort.Write(t, 0, 56);
                            tstart = DateTime.Now;
                        }
                        if (tableState.state4 == 1)
                        {
                            //this.BeginInvoke(myinvoke, "当前内框角度为" + tableState.innerpos.ToString() + "°\r\n");
                            tableState.state4 = 0;
                            break;
                        }
                        Thread.Sleep(10);
                    }
                    break;
                }
            case 2:
                {
                    while (true)
                    {
                        TimeC = DateTime.Now - tstart;
                        if (TimeC.Seconds > 3 && tableState.state5 != 0)
                        {
                            serialPort.Write(t, 0, 56);
                            tstart = DateTime.Now;
                        }
                        if (tableState.state8 == 1)
                        {

                            //this.BeginInvoke(myinvoke, "当前外框角度为" + tableState.outerpos.ToString() + "°\r\n");
                            tableState.state8 = 0;
                            break;
                        }
                        Thread.Sleep(10);
                    }
                    break;

                }
            default:
                {
                    break;
                }


        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Angle"></param>
    /// <param name="Vel"></param>
    /// <param name="Acc"></param>
    /// <param name="axenum"></param>
    /// <param name="VelTest"></param>
    public void TurntableAngle(int Angle, int Vel, int Acc, int axenum, bool VelTest)//修改位置控制指令，可替代速率模式进行测试
    {
        // axenum = 1   对内轴做操作
        // axenum = 2   对中轴做操作
        DateTime tstart;
        TimeSpan TimeC = new TimeSpan();

        Int32 ang = (Int32)(Angle * 10000);
        UInt32 V = (UInt32)(Vel * 10000);
        UInt32 A = Convert.ToUInt32(Acc * 100);


        byte[] b = new byte[] { 0x81 };
        byte[] buff23 = BitConverter.GetBytes(ang);
        byte[] buff24 = BitConverter.GetBytes(V);
        byte[] buff25 = BitConverter.GetBytes(A);

        List<byte> buff = new List<byte>();
        byte[] buff1 = new byte[] { 0xAA, 0xAA, 0x55, 0x55, 0x38, 0x00, 0x00, 0x00 };                                 //帧头
        byte[] buff21 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //内轴参数
        byte[] buff22 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //内轴参数
        byte[] buff31 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //中轴参数
        byte[] buff32 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //中轴参数
        byte[] buff4 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };   //外轴参数
        byte[] buff5 = new byte[] { 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF };

        switch (axenum)
        {
            case 1:
                {
                    buff.AddRange(buff1);

                    buff.AddRange(b);
                    buff.AddRange(buff23);
                    buff.AddRange(buff24);
                    buff.AddRange(buff25);

                    buff.AddRange(buff32);

                    buff.AddRange(buff4);
                    buff.AddRange(buff5);
                    break;
                }
            case 2:
                {
                    buff.AddRange(buff1);

                    buff.AddRange(buff22);

                    buff.AddRange(b);
                    buff.AddRange(buff23);
                    buff.AddRange(buff24);
                    buff.AddRange(buff25);

                    buff.AddRange(buff4);
                    buff.AddRange(buff5);
                    break;

                }
            default:
                {
                    break;
                }
        }

        int temp = 0;

        byte[] ab = new byte[2];
        for (int i = 4; i < 55; i++)
        {
            ab[0] = buff[i];
            temp = temp + BitConverter.ToUInt16(ab, 0);

        }

        byte[] checksum = BitConverter.GetBytes(temp);
        buff.Add(checksum[0]);

        byte[] t = new byte[56];
        for (int i = 0; i < 56; i++)
        {
            t[i] = buff[i];
        }

        //调制好的命令发出去
        try
        {
            if (serialPort.IsOpen)
            {
                serialPort.Write(t, 0, 56);
            }
            else
            {
                    //MessageBox.Show("转台命令无法发出...");
                    Debug.Print("转台命令无法发出...");
                }

        }
        catch (Exception ex)
        {
            //捕获到异常，创建一个新的对象，之前的不可以再用
            serialPort = new System.IO.Ports.SerialPort();

            //响铃并显示异常给用户
            System.Media.SystemSounds.Beep.Play();
                //MessageBox.Show(ex.Message);
                Debug.Print(ex.Message);
            }
        //UpdateState myinvoke = new UpdateState(DisplaSystemState);
        tstart = DateTime.Now;
        switch (axenum)
        {
            case 1://内框不影响，内框无限位
                {
                    while (true)
                    {
                        TimeC = DateTime.Now - tstart;
                        if (TimeC.Seconds > 3 && tableState.state1 != 0)
                        {
                            serialPort.Write(t, 0, 56);
                            tstart = DateTime.Now;
                        }
                        if (tableState.state4 == 1)
                        {

                            //this.BeginInvoke(myinvoke, "当前内框角度为" + tableState.innerpos.ToString() + "°\r\n");
                            tableState.state4 = 0;
                            break;
                        }
                        Thread.Sleep(10);
                    }
                    break;
                }
            case 2://外框增加限位，需使用位置替代速率模式
                {
                    while (true)
                    {
                        TimeC = DateTime.Now - tstart;
                        if (TimeC.Seconds > 3 && tableState.state5 != 0)
                        {
                            serialPort.Write(t, 0, 56);
                            tstart = DateTime.Now;
                        }
                        if (VelTest)//位置替代速率模式，判断转台是否有运动不判断位置到位
                        {
                            if (tableState.state6 == 1)
                            {
                                //this.BeginInvoke(myinvoke, "当前外框角度为" + tableState.outerpos.ToString() + "°\r\n");
                                tableState.state6 = 0;
                                break;
                            }
                        }
                        else//正常位置模式，只判断位置到位标识
                        {
                            if (tableState.state8 == 1)
                            {
                                //this.BeginInvoke(myinvoke, "当前外框角度为" + tableState.outerpos.ToString() + "°\r\n");
                                tableState.state8 = 0;
                                break;
                            }
                        }
                        Thread.Sleep(10);
                    }
                    break;

                }
            default:
                {
                    break;
                }
        }
    }
    public void TurntableVel(int Vel, int Acc, int axenum)
        {
            // axenum = 1   对内轴做操作
            // axenum = 2   对中轴做操作

            //UInt32 V = (Convert.ToUInt32(Vel))*10000;
            UInt32 V = (UInt32)(Vel * 10000);
            UInt32 A = Convert.ToUInt32(Acc * 100);

            byte[] b = new byte[] { 0x82 };
            byte[] buff24 = BitConverter.GetBytes(V);
            byte[] buff25 = BitConverter.GetBytes(A);
            byte[] buff26 = new byte[] { 0x00, 0x00, 0x00, 0x00 };

            List<byte> buff = new List<byte>();
            byte[] buff1 = new byte[] { 0xAA, 0xAA, 0x55, 0x55, 0x38, 0x00, 0x00, 0x00 };                                 //帧头
            byte[] buff21 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //内轴参数
            byte[] buff22 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //内轴参数
            byte[] buff31 = new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //中轴参数
            byte[] buff32 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };  //中轴参数
            byte[] buff4 = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };   //外轴参数
            byte[] buff5 = new byte[] { 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF };

            switch (axenum)
            {
                case 1:
                    {
                        buff.AddRange(buff1);

                        buff.AddRange(b);
                        buff.AddRange(buff24);
                        buff.AddRange(buff25);
                        buff.AddRange(buff26);

                        buff.AddRange(buff32);

                        buff.AddRange(buff4);
                        buff.AddRange(buff5);
                        break;
                    }
                case 2:
                    {
                        buff.AddRange(buff1);

                        buff.AddRange(buff22);

                        buff.AddRange(b);
                        buff.AddRange(buff24);
                        buff.AddRange(buff25);
                        buff.AddRange(buff26);

                        buff.AddRange(buff4);
                        buff.AddRange(buff5);
                        break;

                    }
                default:
                    {
                        break;
                    }
            }

            int temp = 0;

            byte[] ab = new byte[2];
            for (int i = 4; i < 55; i++)
            {
                ab[0] = buff[i];
                temp = temp + BitConverter.ToUInt16(ab, 0);
            }

            byte[] checksum = BitConverter.GetBytes(temp);
            buff.Add(checksum[0]);

            byte[] t = new byte[56];
            for (int i = 0; i < 56; i++)
            {
                t[i] = buff[i];

            }

            //调制好的命令发出去
            try
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Write(t, 0, 56);
                    //Timer_Write(10);
                }
                else
                {
                    //MessageBox.Show("转台命令无法发出...");
                    Debug.Print("转台命令无法发出...");
                    return;
                }

            }
            catch (Exception ex)
            {
                //捕获到异常，创建一个新的对象，之前的不可以再用
                serialPort = new System.IO.Ports.SerialPort();
                //刷新COM口选项
                //响铃并显示异常给用户
                System.Media.SystemSounds.Beep.Play();
                //MessageBox.Show(ex.Message);
                Debug.Print(ex.Message);
            }
            DateTime tstart;
            TimeSpan TimeC = new TimeSpan();
            tstart = DateTime.Now;
            switch (axenum)
            {
                case 1:
                    {
                        while (true)
                        {

                            TimeC = DateTime.Now - tstart;
                            if (TimeC.Seconds > 3 && tableState.state1 != 1)
                            {
                                serialPort.Write(t, 0, 56);
                                tstart = DateTime.Now;
                            }
                            if (tableState.state1 == 1 & tableState.state3 == 1 & tableState.state4 == 1)
                                break;
                            else
                            {

                            }
                            Thread.Sleep(10);
                        }
                        break;
                    }
                case 2:
                    {
                        while (true)
                        {

                            TimeC = DateTime.Now - tstart;
                            if (TimeC.Seconds > 3 && tableState.state5 != 1)
                            {
                                serialPort.Write(t, 0, 56);
                                tstart = DateTime.Now;
                            }
                            if (tableState.state5 == 1 & tableState.state7 == 1 & tableState.state8 == 1)
                                break;
                            else
                            {

                            }
                            Thread.Sleep(10);
                        }
                        break;

                    }
                default:
                    {
                        break;
                    }


            }

        }

    /// <summary>
    /// 支持内轴和中轴一起动作，暂不支持外轴
    /// </summary>
    /// <param name="angl1"></param>
    /// <param name="vel1"></param>
    /// <param name="acc1"></param>
    /// <param name="angl2"></param>
    /// <param name="vel2"></param>
    /// <param name="acc2"></param>
    public void TurntableAngle(int angl1,int vel1,int acc1,int angl2,int vel2,int acc2)
    {
            //待发送的命令
            List<byte> buff = new List<byte>();

            //轴运动模式，0x81是位置，0x82是速率模式
            byte[] mode = new byte[] { 0x81 };
            //内轴三个参数
            Int32 ang1 = (Int32)(angl1 * 10000);
            UInt32 V1 = (UInt32)(vel1 * 10000);
            UInt32 A1 = Convert.ToUInt32(acc1 * 100);
            byte[] innerAng = BitConverter.GetBytes(ang1);  //4byte
            byte[] innerVel = BitConverter.GetBytes(V1);    //4byte
            byte[] innerAcc = BitConverter.GetBytes(A1);    //4byte
            //中轴三个参数
            Int32 ang2 = (Int32)(angl2 * 10000);
            UInt32 V2 = (UInt32)(vel2 * 10000);
            UInt32 A2 = Convert.ToUInt32(acc2 * 100);
            byte[] midAng = BitConverter.GetBytes(ang2);  //4byte
            byte[] midVel = BitConverter.GetBytes(V2);    //4byte
            byte[] midAcc = BitConverter.GetBytes(A2);    //4byte

            //帧头
            byte[] header = new byte[] { 0xAA, 0xAA, 0x55, 0x55, 0x38, 0x00, 0x00, 0x00 };
            //默认外轴参数全部为0
            byte[] outerPara = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };   //外轴参数
            //帧尾
            byte[] tag = new byte[] { 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF };

            //命令调制
            buff.AddRange(header);
            //添加内轴参数
            buff.AddRange(mode);
            buff.AddRange(innerAng);
            buff.AddRange(innerVel);
            buff.AddRange(innerAcc);
            //添加中轴参数
            buff.AddRange(mode);
            buff.AddRange(midAng);
            buff.AddRange(midVel);
            buff.AddRange(midAcc);
            //添加外轴参数
            buff.AddRange(outerPara);
            buff.AddRange(tag);


            int _checkSum = 0;

            byte[] ab = new byte[2];
            for (int i = 4; i < 55; i++)
            {
                ab[0] = buff[i];
                _checkSum = _checkSum + BitConverter.ToUInt16(ab, 0);
            }

            byte[] checksum = BitConverter.GetBytes(_checkSum);
            buff.Add(checksum[0]);
            //结束命令调制
            //
            byte[] cmd = buff.ToArray();
            //调制好的命令发出去
            try
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Write(cmd, 0, 56);
                }
                else
                {
                    //MessageBox.Show("转台命令无法发出...");
                    Debug.Print("转台命令无法发出...");

                }

            }
            catch (Exception ex)
            {
                //捕获到异常，创建一个新的对象，之前的不可以再用
                serialPort = new System.IO.Ports.SerialPort();
                //刷新COM口选项

                //响铃并显示异常给用户
                System.Media.SystemSounds.Beep.Play();
                //MessageBox.Show(ex.Message);
                Debug.Print(ex.Message);
            }
        }
        #endregion
    }
}
