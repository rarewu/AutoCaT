//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.IO.Ports;
//using System.Text;
//using Turntable;

//public class Tbl2
//{
//    // 类成员变量模拟原 C++ 代码中的数组
//    public int[] InsStat = new int[3000];
//    public int[] InsSamplCnt = new int[3000];
//    public int CmdLineCntr = 0;
//    string TurnComPort = "COM23";
//    int baudRate = 115200;
//    Jiujiang jiu = null;

//    //public List<Command> Commands = new List<Command>();

//    public Tbl2()
//    {
//        jiu = new Jiujiang(TurnComPort, baudRate, Parity.None, 8, StopBits.One);
//        LoadConfig();
//    }
//    public void LoadConfig(string CmdFileName = "tbl2.cmd")
//    {
//        int tS, tF, iS, iF;
//        int iP, iL, tP, tL;
//        int ss, sampleTime;
//        string tmpStr;
//        string comment;

//        // 打开命令文件
//        if (!File.Exists(CmdFileName))
//        {
//            Console.WriteLine("Cannot open input file.");
//            return;
//        }
//        Commands.Clear();
//        // 读取文件内容
//        using (StreamReader CmdFile = new StreamReader(CmdFileName))
//        {
//            while ((tmpStr = CmdFile.ReadLine()) != null)
//            {
//                // 去掉注释
//                int commentPos = tmpStr.IndexOf(';');
//                if (commentPos >= 0)
//                    tmpStr = tmpStr.Substring(0, commentPos);
//                commentPos = tmpStr.IndexOf('/');
//                if (commentPos >= 0)
//                    tmpStr = tmpStr.Substring(0, commentPos);

//                // 读取有效的行
//                if (tmpStr.Length > 10)
//                {
//                    Command cmd = new Command();
//                    // 解析数据
//                    string[] parts = tmpStr.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
//                    if (parts.Length >= 10)
//                    {
//                        iP = int.Parse(parts[0]);//内轴模式：绝对值/增量，转台仅支持绝对值
//                        iS = int.Parse(parts[1]);//内轴角度
//                        iF = int.Parse(parts[2]);//内轴速度
//                        iL = int.Parse(parts[3]);//内轴Loop
//                        tP = int.Parse(parts[4]);//外轴模式：绝对值/增量，转台仅支持绝对值
//                        tS = int.Parse(parts[5]);//外轴角度
//                        tF = int.Parse(parts[6]);//外轴速度
//                        tL = int.Parse(parts[7]);//外轴Loop
//                        ss = int.Parse(parts[8]);    //采集模式，提前或延后
//                        sampleTime = int.Parse(parts[9]);   //采集时间
//                        //// 将数据存入数组
//                        InsStat[CmdLineCntr] = int.Parse(parts[8]);
//                        InsSamplCnt[CmdLineCntr] = int.Parse(parts[9]);
//                        cmd.IndexL = iL;
//                        cmd.IndexP = iP;
//                        cmd.IndexF = iF;
//                        cmd.IndexS = iS;
//                        cmd.TiltF = tF;
//                        cmd.TiltL = tL;
//                        cmd.TiltP = tP;
//                        cmd.TiltS = tS;
//                        cmd.InsMode = ss;
//                        cmd.SamplingDelay = sampleTime;
//                        Commands.Add(cmd);
//                        // 更新行数计数器
//                        CmdLineCntr++;
//                    }
//                }
//            }
//        }
//        // 最后一个位置设置为 0
//        InsStat[CmdLineCntr] = 0;
//    }
//    public void GoPosition(Command cmd)
//    {
//        //step1.区分出内轴和外轴 S:角度 F:速率
//        if (cmd.IndexP == 2)
//        {
//            jiu.TurntableVel(cmd.IndexF, 20, 1);
//            return;
//        }
//        else if (cmd.TiltP == 2)
//        {
//            jiu.TurntableVel(cmd.TiltF, 20, 2);
//            return;
//        }
//        else
//        {
//            jiu.TurntableAngle(cmd.IndexS, cmd.IndexF, 30, cmd.TiltS, cmd.TiltF, 30);
//        }
//    }
//    public bool ReachPosition()
//    {
//        return jiu.ReachPositionFlag == 1;
//    }

//    internal void Stop()
//    {
//        jiu.TurntableSTOP(0);

//    }
//}

