using Microsoft.Win32;
using ScottPlot;
using System.Collections.ObjectModel;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ra0e1_reflow
{
    public class HistoryData
    {
        public double data0 { get; set; }       // PV
        public double data1 { get; set; }       // SV
        public double data2 { get; set; }       // MV
        public double data3 { get; set; }       // SLG1_CH0
        public double data4 { get; set; }       // SLG1_CH1
        public double data5 { get; set; }       // SLG1_CH3
        public double data6 { get; set; }       // SLG2_CH0
        public double data7 { get; set; }       // SLG2_CH1

        public double dt { get; set; }         // 日時 (double型)
    }


    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private enum FT260_STATUS
        {
            FT260_OK,
            FT260_INVALID_HANDLE,
            FT260_DEVICE_NOT_FOUND,
            FT260_DEVICE_NOT_OPENED,
            FT260_DEVICE_OPEN_FAIL,
            FT260_DEVICE_CLOSE_FAIL,
            FT260_INCORRECT_INTERFACE,
            FT260_INCORRECT_CHIP_MODE,
            FT260_DEVICE_MANAGER_ERROR,
            FT260_IO_ERROR,
            FT260_INVALID_PARAMETER,
            FT260_NULL_BUFFER_POINTER,
            FT260_BUFFER_SIZE_ERROR,
            FT260_UART_SET_FAIL,
            FT260_RX_NO_DATA,
            FT260_GPIO_WRONG_DIRECTION,
            FT260_INVALID_DEVICE,
            FT260_INVALID_OPEN_DRAIN_SET,
            FT260_INVALID_OPEN_DRAIN_RESET,
            FT260_I2C_READ_FAIL,
            FT260_OTHER_ERROR
        };

        private enum FT260_I2C_FLAG
        {
            FT260_I2C_NONE = 0,
            FT260_I2C_START = 0x02,
            FT260_I2C_REPEATED_START = 0x03,
            FT260_I2C_STOP = 0x04,
            FT260_I2C_START_AND_STOP = 0x06
        };


        enum FT260_UART_Mode
        {
            FT260_UART_OFF = 0,
            FT260_UART_RTS_CTS_MODE,        // hardware flow control RTS, CTS mode
            FT260_UART_DTR_DSR_MODE,        // hardware flow control DTR, DSR mode
            FT260_UART_XON_XOFF_MODE,       // software flow control mode
            FT260_UART_NO_FLOW_CTRL_MODE    // no flow control mode
        };

        enum FT260_Data_Bit
        {
            FT260_DATA_BIT_7 = 7,
            FT260_DATA_BIT_8 = 8
        };

        enum FT260_Stop_Bit
        {
            FT260_STOP_BITS_1 = 0,
            FT260_STOP_BITS_2 = 2
        };

        enum FT260_Parity
        {
            FT260_PARITY_NONE = 0,
            FT260_PARITY_ODD,
            FT260_PARITY_EVEN,
            FT260_PARITY_MARK,
            FT260_PARITY_SPACE
        };


        // LIBFT260_API FT260_STATUS WINAPI FT260_CreateDeviceList(LPDWORD lpdwNumDevs);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_CreateDeviceList(ref UInt32 lpdwNumDevs);

        // LIBFT260_API FT260_STATUS WINAPI FT260_OpenByVidPid(WORD vid, WORD pid, DWORD deviceIndex, FT260_HANDLE* pFt260Handle);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_OpenByVidPid(ushort vid, ushort pid, UInt32 deviceIndex, ref IntPtr ft260handle);


        //LIBFT260_API FT260_STATUS WINAPI FT260_Close(FT260_HANDLE ft260Handle);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_Close(IntPtr ft260Handle);

        // FT260 UART Functions
        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_Init(FT260_HANDLE ft260Handle);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_UART_Init(IntPtr ft260Handle);

        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_SetBaudRate(FT260_HANDLE ft260Handle, ULONG baudRate);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_UART_SetBaudRate(IntPtr ft260Handle, UInt32 baudRate);

        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_SetFlowControl(FT260_HANDLE ft260Handle, FT260_UART_Mode flowControl);
        [DllImport("LibFT260.dll")] 
        private static extern FT260_STATUS FT260_UART_SetFlowControl(IntPtr ft260Handle, FT260_UART_Mode flowControl);

        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_SetDataCharacteristics(FT260_HANDLE ft260Handle, FT260_Data_Bit dataBits, FT260_Stop_Bit stopBits, FT260_Parity parity);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_UART_SetDataCharacteristics(IntPtr ft260Handle, FT260_Data_Bit data_Bit, FT260_Stop_Bit stop_Bit, FT260_Parity parity);

        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_GetQueueStatus(FT260_HANDLE ft260Handle, LPDWORD lpdwAmountInRxQueue);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_UART_GetQueueStatus(IntPtr ft260Handle, ref UInt32 lpdwAmountInRxQueue);

        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_Read(FT260_HANDLE ft260Handle, LPVOID lpBuffer, DWORD dwBufferLength, DWORD dwBytesToRead, LPDWORD lpdwBytesReturned);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_UART_Read(IntPtr ft260Handle, byte[] rdBuffer, UInt32 dwBufferLength, UInt32 dwBytesToRead, ref UInt32 lpdwBytesReturned);


        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_Write(FT260_HANDLE ft260Handle, LPVOID lpBuffer, DWORD dwBufferLength, DWORD dwBytesToWrite, LPDWORD lpdwBytesWritten);
        [DllImport("LibFT260.dll")]
        private static extern FT260_STATUS FT260_UART_Write(IntPtr ft260Handle, byte[] wrBuffer,UInt32 dwBufferLength,UInt32 dwBytesToWrite, ref UInt32 lpdwBytesWritten);

        //LIBFT260_API FT260_STATUS WINAPI FT260_UART_Reset(FT260_HANDLE ft260Handle);
        [DllImport("LibFT260.dll")]
        
        private static extern FT260_STATUS FT260_UART_Reset(IntPtr ft260Handle);

        const int DEFAULT_VID = 0x0403;  // FT260のベンダーID
        const int DEFAULT_PID = 0x6030;  // FT240のプロダクトID

        IntPtr ft260handle = new IntPtr();
        FT260_STATUS Status = 0;
        bool DLL_Loaded = false;


        double ch0_data;          // PV 
        double ch1_data;          // SV
        double ch2_data;          // MV 
        double ch3_data;          // SLG1_CH0
        double ch4_data;          // SLG1_CH1
        double ch5_data;          // SLG1_CH3
        double ch6_data;          // SLG2_CH0
        double ch7_data;          // SLG2_CH1


        uint trend_data_item_max;   // 各リアルタイム　トレンドデータの保持数

        double[] trend_data0;                 // トレンドデータ 0  PV
        double[] trend_data1;                 // トレンドデータ 1  SV            
        double[] trend_data2;                 // トレンドデータ 2  MV
        double[] trend_data3;                 // トレンドデータ 3  SLG1_CH0
        double[] trend_data4;                 // トレンドデータ 4  SLG1_CH1
        double[] trend_data5;                 // トレンドデータ 5  SLG1_CH3
        double[] trend_data6;                 // トレンドデータ 6  SLG2_CH0
        double[] trend_data7;                 // トレンドデータ 7  SLG2_CH1
       

        double[] trend_dt;                    // トレンドデータ　収集日時

        ScottPlot.Plottables.Scatter trend_scatter_0; // トレンドデータ0  
        ScottPlot.Plottables.Scatter trend_scatter_1; // トレンドデータ1  
        ScottPlot.Plottables.Scatter trend_scatter_2; // トレンドデータ2  
        ScottPlot.Plottables.Scatter trend_scatter_3; // トレンドデータ3  
        ScottPlot.Plottables.Scatter trend_scatter_4; // トレンドデータ4
        ScottPlot.Plottables.Scatter trend_scatter_5; // トレンドデータ5                                             //
        ScottPlot.Plottables.Scatter trend_scatter_6; // トレンドデータ6  
        ScottPlot.Plottables.Scatter trend_scatter_7; // トレンドデータ7  
      
        public List<HistoryData> historyData_list;          // ヒストリデータ　データ収集時に使用

        double y_axis_top;                      // Y軸 温度目盛りの上限値
        double y_axis_bottom;                   // Y軸 温度目盛りの下限値

        DispatcherTimer SendIntervalTimer;  // タイマ　モニタ用　電文送信間隔   
        DispatcherTimer RcvWaitTimer;                   　// タイマ　受信待ち用 

        public static byte[] sendBuf;          // 送信バッファ   
        int sendByteLen;         //　送信データのバイト数

        byte[] rcvBuf;           // 受信バッファ

        UInt32 RcvDataNum;     // 受信データ数
        UInt32 QueDataNum;    // 受信用 Queにあるデータ数
        UInt32 ReadDataNum;   // 実際に受信したデータ数


        DateTime sendDateTime;   // 送信日時
        DateTime receiveDateTime;   // 受信完了日時
        bool receiveTimedOut;


        const UInt16 RCV_BYTE_NUMBER = 36;        

        public MainWindow()
        {
            InitializeComponent();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);  // Shift-JISコードを使用する処理(フレームワーク .NET10) 

            Start_FT260();      // FT260の開始

            sendBuf = new byte[16];     // 送信バッファ領域  
            rcvBuf = new byte[64];      // 受信バッファ領域
          
            SendIntervalTimer = new System.Windows.Threading.DispatcherTimer();　　// タイマーの生成(定周期モニタ用)
            SendIntervalTimer.Tick += new EventHandler(SendIntervalTimer_Tick);  // タイマーイベント
            SendIntervalTimer.Interval = new TimeSpan(0, 0, 0, 0, 200);         // タイマーイベント発生間隔 200msec(コマンド送信周期)

            RcvWaitTimer = new System.Windows.Threading.DispatcherTimer();　 // タイマーの生成(受信待ちタイマ)
            RcvWaitTimer.Tick += new EventHandler(RcvWaitTimer_Tick);        // タイマーイベント
            RcvWaitTimer.Interval = new TimeSpan(0, 0, 0, 0, 500);          // タイマーイベント発生間隔 (受信待ち時間: 500[msec])

            historyData_list = new List<HistoryData>();     // モニタ時のトレンドデータ 記録用　

            Loaded += LoadEvent;      // LoadEvent実行
        }

        //
        // 要素のレイアウトやレンダリングが完了し、操作を受け入れる準備が整ったときに発生
        //
        private void LoadEvent(object sender, EventArgs e)
        {
               Chart_Ini();    // チャートの初期表示
        }

        private void StartSendIntervalTimer()
        {
            SendIntervalTimer.Start();
            Write_Para_Button.IsEnabled = false;
        }

        private void StopSendIntervalTimer()
        {
            SendIntervalTimer.Stop();
            Write_Para_Button.IsEnabled = true;
        }


        
        //
        // FT260 の初期化
        //  UART通信条件: 31.25[Kbps],  8-bit data, 1-Stop, No-parity
        //  ボードの電源ON後に、アプリを開始する。
        //
        private void Start_FT260()
        {
            UInt32 NumDev = 0;

            try
            {
                Status = FT260_CreateDeviceList(ref NumDev);   // HIDデバイスリストの作成とHIDのデバイス数を得る
            }
            catch (DllNotFoundException)
            {
                No_DLL();
                return;
            }
            catch (BadImageFormatException)
            {
                MessageBox.Show(
                    "LibFT260.dll のアーキテクチャがアプリと一致しません。通信機能を無効にして起動します。",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Status != FT260_STATUS.FT260_OK)
            {
                Staus_Err_Msg();
            }

           // HIDNumberTextBox.Text = NumDev.ToString();  // HIDの全デバイス数 (FT260以外も含む) 

            DLL_Loaded = true;

            Status = FT260_OpenByVidPid(DEFAULT_VID, DEFAULT_PID, 1, ref ft260handle);  // Open device  UART: device index = 1 

            if (Status != FT260_STATUS.FT260_OK)
            {
                Staus_Err_Msg();
            }

            Status = FT260_UART_Init(ft260handle);   // UART初期化

            if (Status != FT260_STATUS.FT260_OK)
            {
                Staus_Err_Msg();
            }

            Status = FT260_UART_SetFlowControl(ft260handle,FT260_UART_Mode.FT260_UART_NO_FLOW_CTRL_MODE);  // フロー制御無し
            if (Status != FT260_STATUS.FT260_OK)
            {
                Staus_Err_Msg();
            }

           UInt32 ulBaudrate = 31250;               // 31.25[Kbps]
            
            BaudRateTextBox.Text = ulBaudrate.ToString();

             Status = FT260_UART_SetBaudRate(ft260handle,ulBaudrate);  // ボーレート 設定
           if (Status != FT260_STATUS.FT260_OK)
           {
                Staus_Err_Msg();
           }

            Status = FT260_UART_SetDataCharacteristics(ft260handle, FT260_Data_Bit.FT260_DATA_BIT_8, FT260_Stop_Bit.FT260_STOP_BITS_1, FT260_Parity.FT260_PARITY_NONE);  // 8-bit data, 1-Stop, No-parity
            if (Status != FT260_STATUS.FT260_OK)
            {
                Staus_Err_Msg();
            }

        }

        // DLLが無い
        private void No_DLL()
        {
            var msg = "DLLがありません。\r\n LibFT260.dll (amd64) is not present in the application folder.\r\n 通信機能を無効にして起動します。";

            MessageBox.Show(msg, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning); // メッセージボックスの表示

            // DLL がない環境でも画面は起動したままにし、グラフ表示などの
            // 通信を必要としない機能をデバッグできるようにする。
        }

        // Stausの表示
        private void Staus_Err_Msg()
        {
            var msg = "";

            if (Status == FT260_STATUS.FT260_INVALID_HANDLE)
            {
                msg = "Invalid Handle";
            }
            else if (Status == FT260_STATUS.FT260_DEVICE_NOT_FOUND)
            {
                msg = "FT260 device not found";
            }
            else if (Status == FT260_STATUS.FT260_DEVICE_NOT_OPENED)
            {
                msg = "FT260 device not opened";
            }
            else if (Status == FT260_STATUS.FT260_DEVICE_OPEN_FAIL)
            {
                msg = "FT260 device open fail. Check cable, USB-Connector and power.";
            }
            else if (Status == FT260_STATUS.FT260_DEVICE_CLOSE_FAIL)
            {
                msg = "FT260 device close fail";
            }
            else if (Status == FT260_STATUS.FT260_INCORRECT_INTERFACE)
            {
                msg = "FT260 device incorrect interface";
            }
            else if (Status == FT260_STATUS.FT260_INCORRECT_CHIP_MODE)
            {
                msg = "FT260 device incorrect chip mode";
            }
            else if (Status == FT260_STATUS.FT260_DEVICE_MANAGER_ERROR)
            {
                msg = "FT260 device manager error";
            }
            else if (Status == FT260_STATUS.FT260_IO_ERROR)
            {
                msg = "FT260 device I/O error";
            }
            else if (Status == FT260_STATUS.FT260_INVALID_PARAMETER)
            {
                msg = "FT260 device invalid parameter";
            }
            else if (Status == FT260_STATUS.FT260_NULL_BUFFER_POINTER)
            {
                msg = "FT260 device null buffer pointer";
            }
            else if (Status == FT260_STATUS.FT260_BUFFER_SIZE_ERROR)
            {
                msg = "FT260 device buffer size error";
            }
            else if (Status == FT260_STATUS.FT260_UART_SET_FAIL)
            {
                msg = "FT260 device UART set fail";
            }
            else if (Status == FT260_STATUS.FT260_RX_NO_DATA)
            {
                msg = "FT260 device RX no data";
            }
            else if (Status == FT260_STATUS.FT260_GPIO_WRONG_DIRECTION)
            {
                msg = "FT260 device GPIO wrong direction";
            }
            else if (Status == FT260_STATUS.FT260_INVALID_DEVICE)
            {
                msg = "FT260 invalid device ";
            }
            else if (Status == FT260_STATUS.FT260_I2C_READ_FAIL)
            {
                msg = "FT260 I2C read fail";
            }
            else if (Status == FT260_STATUS.FT260_OTHER_ERROR)
            {
                msg = "FT260 other error, Send/Recive failure.";

            }

            MessageBox.Show(msg, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning); // メッセージボックスの表示

            Close();     // アプリ終了

        }



        //
        // 受信データの文字列を得る
        //
        private string get_rcv_str()
        {
            string rcv_str = "";

            for (int i = 0; i < ReadDataNum; i++)   // 表示用の文字列作成
            {
                if ((i > 0) && (i % 16 == 0))    // 16バイト毎に1行空ける
                {
                    rcv_str = rcv_str + "\r\n";
                }

                rcv_str = rcv_str + rcvBuf[i].ToString("X2") + " ";
            }

            rcv_str = rcv_str + "(" + receiveDateTime.ToString("HH:mm:ss.fff") + ")";   // 受信データ文字列

            return rcv_str;
        }

        //
        // 送信データの文字列を得る
        //
        private string get_send_str()
        {
            string send_str = "";

            for (int i = 0; i < sendByteLen; i++)   
            {
                send_str = send_str + sendBuf[i].ToString("X2") + " ";
            }

            send_str = send_str + "(" + sendDateTime.ToString("HH:mm:ss.fff") + ")";   // 送信データ文字列

            return send_str;
        }


        //
        //  制御データの 読み出しコマンドの作成
        //
        //  sendBuf[0]  0x20 :制御データ読み出しコマンド 
        //         [1]  0x00 : dummy
        //         [2]  0x00 : dummy
        //         [3]  0x00 : dummy
        //         [4]  0x00 : dummy
        //         [5]  0x00 : dummy
        //         [6]  0x00 : dummy
        //         [7]  0x00 : dummy
        //         [8]  0x00 : dummy
        //         [9]  0x00 : dummy
        //         [10]  CRC 上位バイト
        //         [11]  CRC 下位バイト
        //
        private void Monitor_read_cmd()
        {
            UInt16 crc_cd;

            sendBuf[0] = 0x20;     // 送信コマンド  
            sendBuf[1] = 0x00;
            sendBuf[2] = 0x00;
            sendBuf[3] = 0x00;
            sendBuf[4] = 0x00;
            sendBuf[5] = 0x00;
            sendBuf[6] = 0x00;
            sendBuf[7] = 0x00;
            sendBuf[8] = 0x00;
            sendBuf[9] = 0x00;

            crc_cd = CRC_sendBuf_Cal(10);     // CRC計算

            sendBuf[10] = (Byte)(crc_cd >> 8); // CRCは上位バイト、下位バイトの順に送信
            sendBuf[11] = (Byte)(crc_cd & 0x00ff);

            sendByteLen = 12;               // 送信バイト数

        }




        // パラメータの変更
        //  sendBuf[0]  0x03 :パラメータ書き込みコマンド 
        //         [1]  0x00 : dummy
        //         [2]  SV 下位バイト 10倍した値 100なら10.0[%]
        //         [3]  SV 上位バイト
        //         [4]  Kp : dummy
        //         [5]  Kp : dummy
        //         [6]  Ti : dummy
        //         [7]  Ti : dummy
        //         [8]  Td : dummy
        //         [9]  Td : dummy
        //         [10]  CRC 上位バイト
        //         [11]  CRC 下位バイト
        private void Para_write_cmd()
        {
            UInt16 crc_cd;
            bool f_ok;

            f_ok = double.TryParse(Write_SV_TextBox.Text, out double sv_input);
            if (f_ok == false) { return; }
            double sv_inpt_x10 = sv_input * 10.0;
            UInt16 sv_send = (ushort)sv_inpt_x10;


            f_ok = double.TryParse(Write_Kp_TextBox.Text, out double Kp_input);
            if (f_ok == false) { return; }
            double Kp_inpt_x10 = Kp_input * 10.0;
            UInt16 Kp_send = (ushort)Kp_inpt_x10;

            f_ok = double.TryParse(Write_Ti_TextBox.Text, out double Ti_input);
            if (f_ok == false) { return; }
            double Ti_inpt_x10 = Ti_input * 10.0;
            UInt16 Ti_send = (ushort)Ti_inpt_x10;

            f_ok = double.TryParse(Write_Td_TextBox.Text, out double Td_input);
            if (f_ok == false) { return; }
            double Td_inpt_x10 = Td_input * 10.0;
            UInt16 Td_send = (ushort)Td_inpt_x10;



            sendBuf[0] = 0x03;     // 送信コマンド  
            sendBuf[1] = 0x00;
            sendBuf[2] = (Byte)sv_send;
            sendBuf[3] = (Byte)(sv_send >> 8);
            sendBuf[4] = (Byte)Kp_send;
            sendBuf[5] = (Byte)(Kp_send >> 8);
            sendBuf[6] = (Byte)Ti_send;
            sendBuf[7] = (Byte)(Ti_send >> 8);
            sendBuf[8] = (Byte)Td_send;
            sendBuf[9] = (Byte)(Td_send >> 8);

            crc_cd = CRC_sendBuf_Cal(10);     // CRC計算

            sendBuf[10] = (Byte)(crc_cd >> 8); // CRCは上位バイト、下位バイトの順に送信
            sendBuf[11] = (Byte)(crc_cd & 0x00ff);

            sendByteLen = 12;               // 送信バイト数
        }

        // PIDパラメータの書き込みボタン
        //  SV, Kp, Ti, Td の書き込み
        private async void Write_Para_Button_Click(object sender, RoutedEventArgs e)
        {
            Para_write_cmd();     // パラメータの 書き込みコマンド作成

            await Send_Receive(RCV_BYTE_NUMBER);
        }


        // CRCの計算 (送信バッファ用)
        //  CRC-16 CCITT:
        //  多項式: X^16 + X^12 + X^5 + 1　
        //  初期値: 0xffff
        //  MSBファースト
        //  非反転出力
        // 
        public static UInt16 CRC_sendBuf_Cal(UInt16 size)
        {
            UInt16 crc;

            UInt16 i;

            crc = 0xffff;

            for (i = 0; i < size; i++)
            {
                crc = (UInt16)((crc >> 8) | ((UInt16)((UInt32)crc << 8)));
                crc = (UInt16)(crc ^ (sendBuf[i]));
                crc = (UInt16)(crc ^ (UInt16)((crc & 0xff) >> 4));
                crc = (UInt16)(crc ^ (UInt16)((crc << 8) << 4));
                crc = (UInt16)(crc ^ (((crc & 0xff) << 4) << 1));
            }

            return crc;

        }


        // CRCの計算 (受信バッファ用)
        //  CRC-16 CCITT:
        //  多項式: X^16 + X^12 + X^5 + 1　
        //  初期値: 0xffff
        //  MSBファースト
        //  非反転出力
        // 
        private UInt16 CRC_rcvBuf_Cal(UInt16 size)
        {
            UInt16 crc;

            UInt16 i;

            crc = 0xffff;

            for (i = 0; i < size; i++)
            {
                crc = (UInt16)((crc >> 8) | ((UInt16)((UInt32)crc << 8)));

                crc = (UInt16)(crc ^ rcvBuf[i]);
                crc = (UInt16)(crc ^ (UInt16)((crc & 0xff) >> 4));
                crc = (UInt16)(crc ^ (UInt16)((crc << 8) << 4));
                crc = (UInt16)(crc ^ (((crc & 0xff) << 4) << 1));
            }

            return crc;
        }


        // 定周期モニタ用
        // 
        private async void SendIntervalTimer_Tick(object sender, EventArgs e)
        {
            await Send_Receive(RCV_BYTE_NUMBER);       // 送受信の完了待ち (UIスレッドをブロックしない)
            Disp_monitor_data();        // モニタ表示とグラフ表示

        }


        // Start ボタン
        private void Start_Monitor_Button_Click(object sender, RoutedEventArgs e)
        {
            Monitor_read_cmd();         // 制御データの 読み出しコマンドの作成
            StartSendIntervalTimer();   // 定周期　送信用タイマの開始
        }


        // Stop ボタン
        private void Stop_Monitor_Button_Click(object sender, RoutedEventArgs e)
        {
            StopSendIntervalTimer();   // 定周期　送信用タイマの停止
        }


        // Test Send ボタン
        //  await Taskがあるため、 async void Test_となっている
        private async void Test_Send_Button_Click(object sender, RoutedEventArgs e)
        {
            Monitor_read_cmd();         // 制御データの 読み出しコマンドの作成
           
            await Send_Receive(RCV_BYTE_NUMBER);       // 送受信の完了待ち (UIスレッドをブロックしない)

            Disp_monitor_data();        // モニタ表示とグラフ表示
        }



        // モニタ表示とグラフ表示
        //   受信データ :内容
        //     rcvBuf[0] :  0xa0 (制御データ読み出しコマンドのレスポンス)
        //     rcvBuf[1] :  0x00
        //     rcvBuf[2] :  mode_run_stop (1=Run,0=Stop)
        //     rcvBuf[3] :  mode_auto_manual (1=Auto,0=Manual)       
        //     rcvBuf[4] :  PV 温度[C]    下位バイト側   (10倍した値 800なら、80.0[℃] ) 
        //     rcvBuf[5] :             :  上位バイト側        
        //     rcvBuf[6] :  SV 温度[C}    下位バイト側   (10倍した値 800なら、80.0[℃] )
        //     rcvBuf[7] :            :   上位バイト側
        //     rcvBuf[8] :　MV　出力(操作量)[%]　 下位バイト側   (10倍した値 100なら、10.0[%] )
        //     rcvBuf[9] :            :   上位バイト側
        //     rcvBuf[10]:  比例ゲイン Kp  下位バイト側 (10倍した値 10ならば1.0)
        //     rcvBuf[11]:            :   上位バイト側
        //     rcvBuf[12] :　積分時間 Ti [sec] 下位バイト側 (10倍した値 100ならば10[sec])
        //     rcvBuf[13] :            :   上位バイト側
        //     rcvBuf[14] :　微分時間 Td [sec] 下位バイト側 (10倍した値 100ならば10[sec])
        //     rcvBuf[15] :            :   上位バイト側
        //     rcvBuf[16] :　Manual MV　出力(操作量)[%]　 下位バイト側   (10倍した値 100なら、10.0[%] )
        //     rcvBuf[17] :            :   上位バイト側
        //     rcvBuf[18] :SLG-1 Ch0温度  (下位バイト側) (10倍した値 800なら、80.0[℃])
        //     rcvBuf[19] :        :      (上位バイト側)                            
        //     rcvBuf[20] :SLG-1 Ch1温度  (下位バイト側) (10倍した値 800なら、80.0[℃] )
        //     rcvBuf[21] :               (上位バイト側)
        //     rcvBuf[22] :SLG-1 Ch2温度  (下位バイト側) (未使用) 
        //     rcvBuf[23] :               (上位バイト側)				       
        //     rcvBuf[24] :SLG-1 Ch3温度  (下位バイト側) (10倍した値 250なら、25.0[℃] )     
        //     rcvBuf[25] :  　           (上位バイト側)  
        //     rcvBuf[26] :SLG-2 Ch0温度  (下位バイト側) (10倍した値 800なら、80.0[℃] )    
        //     rcvBuf[27] :               (上位バイト側)
        //     rcvBuf[28] :SLG-2 Ch1温度  (下位バイト側) (10倍した値 800なら、80.0[℃] )    
        //     rcvBuf[29] :               (上位バイト側)	    
        //     rcvBuf[30] :SLG-2 Ch2温度  (下位バイト側) (未使用)       :           
        //     rcvBuf[31] :               (上位バイト側)         
        //     rcvBuf[32] :SLG-2 Ch3温度  (下位バイト側) (未使用)  
        //     rcvBuf[33] :               (上位バイト側)
        //     rcvBuf[34] : CRC 上位バイト 
        //     rcvBuf[35] : CRC 下位バイト
        //
        //  ch0_data;  PV 
        //  ch1_data;  SV
        //  ch2_data;  MV 
        //  ch3_data; SLG1(adrs=0x28) Ch0 
        //  ch4_data; SLG1(adrs=0x28) Ch1
        //  ch5_data; SLG1(adrs=0x28) Ch3
        //  ch6_data; SLG2(adrs=0x30) Ch0
        //  ch7_data; SLG2(adrs=0x30) Ch1
        //
        private void Disp_monitor_data()
        {
            UInt16 dt;

            UInt16 crc_cd = CRC_rcvBuf_Cal((ushort)RcvDataNum);         // 全データのCRC計算             

            if (crc_cd != 0)
            {
                AlarmTextBox.Text = "Receive data CRC Err.";
                return;
            }
            else
            {
                AlarmTextBox.Text = "";
            }

            if (rcvBuf[2] == 1)
            {
                Run_Stop_TextBox.Text = "Run";
            }
            else if (rcvBuf[2] == 0)
            {
                Run_Stop_TextBox.Text = "Stop";
            }

            if (rcvBuf[3] == 1)
            {
                Auto_Manual_TextBox.Text = "Auto";
            }
            else if (rcvBuf[3] == 0)
            {
                Auto_Manual_TextBox.Text = "Manual";
            }

           

            UInt16 pv_temp = BitConverter.ToUInt16(rcvBuf, 4);    // PV 現在の測定温度[℃]  rcvBuf[4]から uint16へ
            ch0_data = (double)(pv_temp / 10.0);
            PV_TextBox.Text = ch0_data.ToString("F1");    // 

            UInt16 sv_temp = BitConverter.ToUInt16(rcvBuf, 6); // SV 目標 設定温度
            ch1_data = (double)(sv_temp / 10.0);
            SV_TextBox.Text = ch1_data.ToString("F1");

            UInt16 t_mv = BitConverter.ToUInt16(rcvBuf, 8);                  // MV
            ch2_data = (double)(t_mv / 10.0);
            MV_TextBox.Text = ch2_data.ToString("F1");

            UInt16 t_kp = BitConverter.ToUInt16(rcvBuf, 10);      //　比例ゲイン Kp
            double kp = (double)(t_kp / 10.0);
            Kp_TextBox.Text = kp.ToString("F1");

            UInt16 t_ti = BitConverter.ToUInt16(rcvBuf, 12);     // 積分時間 Ti
            double ki = (double)(t_ti / 10.0);
            Ti_TextBox.Text = ki.ToString("F1");

            UInt16 t_td = BitConverter.ToUInt16(rcvBuf, 14);     // 微分時間 Td
            double kd = (double)(t_td / 10.0);
            Td_TextBox.Text = kd.ToString("F1");

            UInt16 t_m_mv = BitConverter.ToUInt16(rcvBuf, 16);     // Manual MV
            double m_mv = (double)(t_m_mv / 10.0);
            Manual_MV_TextBox.Text = m_mv.ToString("F1");


            dt = BitConverter.ToUInt16(rcvBuf, 18);    // SLG(adrs=0x28) Ch0 rcvBuf[12]から uint16]へ
            ch3_data = (double)(dt / 10.0);
            SLG1_Ch0_TextBox.Text = ch3_data.ToString("F1");

            dt = BitConverter.ToUInt16(rcvBuf, 20);    // SLG(adrs=0x28) Ch1
            ch4_data = (double)(dt / 10.0);
            SLG1_Ch1_TextBox.Text = ch4_data.ToString("F1");

            //  Ch2 未使用
            dt = BitConverter.ToUInt16(rcvBuf, 24);    // SLG(adrs=0x28) Ch3 基板の熱電対端子付近の温度)
            ch5_data = (double)(dt / 10.0);
            SLG1_Ch3_TextBox.Text = ch5_data.ToString("F1");


            dt = BitConverter.ToUInt16(rcvBuf, 26);    // SLG(adrs=0x30) Ch0 rcvBuf[20]から uint16]へ
            ch6_data = (double)(dt / 10.0);
            SLG2_Ch0_TextBox.Text = ch6_data.ToString("F1");

            dt = BitConverter.ToUInt16(rcvBuf, 28);    // SLG(adrs=0x30) Ch1
            ch7_data = (double)(dt / 10.0);
            SLG2_Ch1_TextBox.Text = ch7_data.ToString("F1");



            Store_History();                // ヒストリデータとして保持

            Chart_update();                 // チャートの更新

        }





        //
        //  送受信処理
        //  入力: rcv_byte: 受信データバイト数
        private async Task Send_Receive(UInt16 rcv_byte)
        {
       
            UInt32 RealWriteDataNum = 0;

            Status = FT260_UART_Write(ft260handle, sendBuf, (uint)sendBuf.Length, (uint)sendByteLen, ref RealWriteDataNum); //　送信
            
            if (sendByteLen != RealWriteDataNum)
            {
                var msg = "sendByteLen != RealWriteDataNum";
                MessageBox.Show(msg, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning); // メッセージボックスの表示
            }

            if ((Status != FT260_STATUS.FT260_OK))  
            {
                Staus_Err_Msg();
            }

            sendDateTime = DateTime.Now;   // 送信時刻を得る

            SndTextBox0.Text = get_send_str();  // 送信データの表示


            RcvDataNum = rcv_byte;             // 受信データ数 モニタの場合=34 byte, 書き込みコマンドのレスポンスの場合=12byte
            receiveTimedOut = false;
            RcvWaitTimer.Start();        // 受信監視タイマー　開始

            while ((QueDataNum < RcvDataNum) && (receiveTimedOut == false))
            {
                Status = FT260_UART_GetQueueStatus(ft260handle, ref QueDataNum);   // 受信キューのデータ数を得る

                if (Status != FT260_STATUS.FT260_OK)
                {
                    RcvWaitTimer.Stop();
                    StopSendIntervalTimer();
                    Staus_Err_Msg();
                    return;
                }

                if (QueDataNum < RcvDataNum)     // Queに受信データが揃っていない場合は、10[msec]待つ
                {
                    await Task.Delay(10);       // 10[msec]待つ (待たないと、受信監視タイマが動作しない)
                }
            }

            RcvDataNumTextBox.Text = RcvDataNum.ToString();
            QueDataNumTextBox.Text = QueDataNum.ToString();

            if( QueDataNum > RcvDataNum)    // Queに受信データが多い場合は、受信エラー
            {
                RcvWaitTimer.Stop();
                StopSendIntervalTimer();
                var msg = "Queue data Number > RcvDataNum. \r\n";
                MessageBox.Show(msg, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning); // メッセージボックスの表示

                receiveDateTime = DateTime.Now;     // 受信時刻を得る
                RcvTextBox0.Text = get_rcv_str();   // 受信データの表示

                return;
            }

            if (receiveTimedOut == true)        // 受信タイムアウト
            {
                return;
            }

            RcvWaitTimer.Stop();        // 受信監視タイマの停止 (全データの受信完了)

            Status = FT260_UART_Read(ft260handle, rcvBuf, (uint)rcvBuf.Length, QueDataNum, ref ReadDataNum); // データ受信
            if (Status != FT260_STATUS.FT260_OK)
            {
                Staus_Err_Msg();
            }

            if (ReadDataNum == 0)           // 0byteしか読み出背無い場合、リトライ
            {
                await Task.Delay(50);       // 50[msec]待つ 

                Status = FT260_UART_Read(ft260handle, rcvBuf, (uint)rcvBuf.Length, QueDataNum, ref ReadDataNum); // データ受信
                if (Status != FT260_STATUS.FT260_OK)
                {
                    Staus_Err_Msg();
                }

            }

            ReadDataNumTextBox.Text = ReadDataNum.ToString();


            // QuedataNumと　ReadDataNumが一致しない場合は、受信エラー
            //if( QueDataNum != ReadDataNum)
            //{
            //    RcvWaitTimer.Stop();
            //    SendIntervalTimer.Stop();
            //    var msg = "Queue data Number !=  ReadDataNum. \r\n";
            //    MessageBox.Show(msg, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning); // メッセージボックスの表示

            //    receiveDateTime = DateTime.Now;     // 受信時刻を得る
            //    RcvTextBox0.Text = get_rcv_str();   // 受信データの表示

            //    return;
            //}


            receiveDateTime = DateTime.Now;     // 受信時刻を得る
            RcvTextBox0.Text = get_rcv_str();   // 受信データの表示
           
        }

        //
        // 送信後、500msec以内に受信文が得られないと、受信エラー
        //  
        private void RcvWaitTimer_Tick(object sender, EventArgs e)
        {
            RcvWaitTimer.Stop();        // 受信監視タイマの停止
           
            StopSendIntervalTimer();   // 定周期モニタ用タイマの停止

            var msg = "Receive time out. \r\n";

            MessageBox.Show(msg, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning); // メッセージボックスの表示
            
            receiveTimedOut = true;
            
        }



        //
        //  ヒストリデータとして保持
        //
        //  ch0_data;  PV 
        //  ch1_data;  SV
        //  ch2_data;  MV 
        //  ch3_data;  SLG1_CH0
        //  ch4_data;  SLG1_CH1
        //  ch5_data;  SLG1_CH3
        //  ch6_data;  SLG2_CH0
        //  ch7_data;  SLG2_CH1
        //

        private void Store_History()
        {

            HistoryData historyData = new HistoryData();     // 保存用ヒストリデータ

            historyData.data0 = ch0_data;
            historyData.data1 = ch1_data;
            historyData.data2 = ch2_data;
            historyData.data3 = ch3_data;
            historyData.data4 = ch4_data;
            historyData.data5 = ch5_data;
            historyData.data6 = ch6_data;
            historyData.data7 = ch7_data;


            historyData.dt = receiveDateTime.ToOADate();   // 受信日時を deouble型で格納

            historyData_list.Add(historyData);          // Listへ保持

        }


        //
        //   チャートの更新
        private void Chart_update()
        {
            // 1スキャン前のデータを移動後、最新のデータを入れる
            Array.Copy(trend_data0, 1, trend_data0, 0, trend_data_item_max - 1);
            trend_data0[trend_data_item_max - 1] = ch0_data;

            Array.Copy(trend_data1, 1, trend_data1, 0, trend_data_item_max - 1);
            trend_data1[trend_data_item_max - 1] = ch1_data;

            Array.Copy(trend_data2, 1, trend_data2, 0, trend_data_item_max - 1);
            trend_data2[trend_data_item_max - 1] = ch2_data;

            Array.Copy(trend_data3, 1, trend_data3, 0, trend_data_item_max - 1);
            trend_data3[trend_data_item_max - 1] = ch3_data;

            Array.Copy(trend_data4, 1, trend_data4, 0, trend_data_item_max - 1);
            trend_data4[trend_data_item_max - 1] = ch4_data;

            Array.Copy(trend_data5, 1, trend_data5, 0, trend_data_item_max - 1);
            trend_data5[trend_data_item_max - 1] = ch5_data;

            Array.Copy(trend_data6, 1, trend_data6, 0, trend_data_item_max - 1);
            trend_data6[trend_data_item_max - 1] = ch6_data;

            Array.Copy(trend_data7, 1, trend_data7, 0, trend_data_item_max - 1);
            trend_data7[trend_data_item_max - 1] = ch7_data;


            Array.Copy(trend_dt, 1, trend_dt, 0, trend_data_item_max - 1);
            trend_dt[trend_data_item_max - 1] = receiveDateTime.ToOADate();    // 受信日時 double型に変換して、格納

            Axis_make();            // 軸の作成

            wpfPlot_Trend.Refresh();    // リアルタイム グラフの更新 (上のグラフ)

        }

        private void Chart_Ini()
        {
            trend_data_item_max = 30;             // 各リアルタイム　トレンドデータの保持数(=30 ) 1秒毎に収集すると、30秒分のデータ

            trend_data0 = new double[trend_data_item_max];      // トレンドデータ 0  PV (上のグラフ)
            trend_data1 = new double[trend_data_item_max];      // トレンドデータ 1  SV (上のグラフ)
            trend_data2 = new double[trend_data_item_max];      // トレンドデータ 2  MV (上のグラフ)
            trend_data3 = new double[trend_data_item_max];      // トレンドデータ 3  SLG1のCH0 (上のグラフ)
            trend_data4 = new double[trend_data_item_max];      // トレンドデータ 4  SLG1のCH1 (上のグラフ)  
            trend_data5 = new double[trend_data_item_max];      // トレンドデータ 5  SLG1のCH3 (上のグラフ)
            trend_data6 = new double[trend_data_item_max];      // トレンドデータ 6  SLG2のCH0 (上のグラフ)
            trend_data7 = new double[trend_data_item_max];      // トレンドデータ 7  SLG2のCH1 (上のグラフ)  


            trend_dt = new double[trend_data_item_max];

            DateTime datetime = DateTime.Now;   // 現在の日時

            DateTime[] myDates = new DateTime[trend_data_item_max];  // 日時型

            for (int i = 0; i < trend_data_item_max; i++)  // 初期値の設定
            {
                trend_data0[i] = 20 + (i * 3);            // PV
                trend_data1[i] = 140;                     // SV
                trend_data2[i] = 50;                      // MV
                trend_data3[i] = 20 + i;                  // SLG1 CH0
                trend_data4[i] = 30 + i;                  // SLG1 CH1
                trend_data5[i] = 40 + i;                  // SLG1 CH3
                trend_data6[i] = 50 + i;                  // SLG2 CH0
                trend_data7[i] = 60 + i;                  // SLG2 CH1

                myDates[i] = datetime + new TimeSpan(0, 0, i);  // i秒増やす

                trend_dt[i] = myDates[i].ToOADate();   // (現在の日時 + i 秒)をdouble型に変換
            }


            trend_scatter_0 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data0, ScottPlot.Colors.Blue); //  PV  (上のグラフ)
            trend_scatter_1 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data1, ScottPlot.Colors.DarkGray); // SV (上のグラフ)
            trend_scatter_2 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data2, ScottPlot.Colors.Red);  // MV (上のグラフ)

            trend_scatter_3 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data3, ScottPlot.Colors.DarkCyan);  // SLG1 CH0 (上のグラフ)
            trend_scatter_4 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data4, ScottPlot.Colors.DarkRed);   // SLG1 CH1 (上のグラフ)
            trend_scatter_5 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data5, ScottPlot.Colors.Green);  // SLG1 CH3 (上のグラフ)

            trend_scatter_6 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data6, ScottPlot.Colors.DarkOrange);      //  SLG2 CH0 (上のグラフ)
            trend_scatter_7 = wpfPlot_Trend.Plot.Add.Scatter(trend_dt, trend_data7, ScottPlot.Colors.DarkMagenta);  // SLG2 CH1 (上のグラフ)


            trend_scatter_0.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;   // 上のグラフ Y軸 左側 (PVは、左のY軸を使用)
            trend_scatter_1.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;   // 上のグラフ Y軸 左側 (SVは、左のY軸を使用)
            trend_scatter_2.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Right; // 上のグラフ Y軸 右側 (MV値は、右のY軸)
            trend_scatter_3.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;  // 上のグラフ Y軸 左側 (SLG1 CH0は、左のY軸)
            trend_scatter_4.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;  // 上のグラフ Y軸 左側 (SLG1 CH1は、左のY軸を使用)
            trend_scatter_5.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;  // 上のグラフ Y軸 左側 (SLG1 CH3は、左のY軸を使用)
            trend_scatter_6.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;  // 上のグラフ Y軸 左側 (SLG2 CH0は、左のY軸を使用)
            trend_scatter_7.Axes.YAxis = wpfPlot_Trend.Plot.Axes.Left;  // 上のグラフ Y軸 左側 (SLG2 CH1は、左のY軸を使用)

            wpfPlot_Trend.UserInputProcessor.IsEnabled = false;     // マウスによるパン(グラフの移動)、ズーム(グラフの拡大、縮小)の操作禁止

            Axis_make();            // 軸の作成 

            // 凡例の表示
            // 参考:scottplot.net/cookbook/5.0/Legend/
            //
            wpfPlot_Trend.Plot.Legend.FontSize = 24;

            trend_scatter_0.LegendText = "PV";
            trend_scatter_1.LegendText = "SV";
            trend_scatter_2.LegendText = "MV";
            trend_scatter_3.LegendText = "SLG1-CH0";
            trend_scatter_4.LegendText = "SLG1-CH1";
            trend_scatter_5.LegendText = "SLG1-CH3";
            trend_scatter_6.LegendText = "SLG2-CH0";
            trend_scatter_7.LegendText = "SLG2-CH1";

            wpfPlot_Trend.Plot.ShowLegend(Alignment.UpperLeft, ScottPlot.Orientation.Vertical);

            wpfPlot_Trend.Refresh();        // データ変更後のリフレッシュ (上のグラフ用)

        }

        //
        // 　軸の作成 
        //　上のグラフ: PV,SV,MV
        //  下のグラフ: 

        private void Axis_make()
        {

            // X軸の日時リミットを、最終日時+1秒にする
            DateTime dt_end = DateTime.FromOADate(trend_dt[trend_data_item_max - 1]); // double型を　DateTime型に変換
            TimeSpan dt_sec = new TimeSpan(0, 0, 1);    // 1 秒
            DateTime dt_limit = dt_end + dt_sec;      // DateTime型(最終日時+ 1秒) 
            double dt_ax_limt = dt_limit.ToOADate();   // double型(最終日時+ 1秒) 

            //wpfPlot_Trend.Plot.Axes.SetLimits(trend_dt[0], dt_ax_limt, y_axis_bottom, y_axis_top);  // 上のグラフ X軸の最小=現在の時間 ,X軸の最大=最終日時+1秒,Y軸下限=0, Y軸上限=2000

            wpfPlot_Trend.Plot.Axes.SetLimitsX(trend_dt[0], dt_ax_limt);     // // 上のグラフ X軸の最小=現在の時間 ,X軸の最大=最終日時+1秒
            wpfPlot_Trend.Plot.Axes.SetLimitsY(0, 250, yAxis: wpfPlot_Trend.Plot.Axes.Left);      // PV,SV 上のグラフ Y軸 (左側)  下限=0, 上限=250[℃]
            wpfPlot_Trend.Plot.Axes.SetLimitsY(0, 110, yAxis: wpfPlot_Trend.Plot.Axes.Right);       // MV    上のグラフ Y軸 (右側)  下限=0, 上限=100[%]

            custom_ticks();                             // X軸の目盛りのカスタマイズ
            set_y_axes_label();                         // 上のグラフ用 Y軸(左側、右側)のラベル.
        }


        // 上のグラフ用
        //  Y軸(左側、右側)のラベル
        //　左|                |右
        //   C|                |MV %
        //    |                |
        //    +----------------+
        //
        private void set_y_axes_label()
        {
            wpfPlot_Trend.Plot.Axes.Left.Label.FontName = "Meyrio UI";      // Y軸(左側) ラベルのフォント名
            wpfPlot_Trend.Plot.Axes.Left.Label.FontSize = 24;               // Y軸(左側) ラベルのフォントサイズ変更  :
            wpfPlot_Trend.Plot.Axes.Left.Label.Text = "C";                // Y軸(左側) ラベル (scottplot.net/cookbook/5.0/Styling/AxisCustom/)

            wpfPlot_Trend.Plot.Axes.Right.Label.FontName = "Meyrio UI";     // Y軸(右側) ラベルのフォント名
            wpfPlot_Trend.Plot.Axes.Right.Label.FontSize = 24;              // Y軸(右側) ラベルのフォントサイズ変更  :
            wpfPlot_Trend.Plot.Axes.Right.Label.Text = "MV %";                 // Y軸(右側) ラベル 

        }


        //
        //  目盛りのカスタマイズ 
        // 参考: scottplot.net/cookbook/5.0/CustomizingTicks/
        //
        //       Custom Tick DateTimes
        // Users may define custom ticks using DateTime units
        // 
        private void custom_ticks()
        {
            DateTime dt;
            string label;

            // create a manual DateTime tick generator and add ticks
            ScottPlot.TickGenerators.DateTimeManual ticks = new ScottPlot.TickGenerators.DateTimeManual();

            //for (int i = 0; i < trend_data_item_max; i++)  // 1秒毎に目盛りのラベル表示
            //{
            //    DateTime dt = DateTime.FromOADate(trend_dt[i]);
            //    string label = dt.ToString("HH:mm:ss");
            //    ticks.AddMajor(dt, label);
            //}


            dt = DateTime.FromOADate(trend_dt[1]);  // 先頭 + 1の時刻　目盛りのラベル表示
            label = dt.ToString("HH:mm:ss");
            ticks.AddMajor(dt, label);

            UInt16 t = (ushort)(trend_data_item_max / 2);
            dt = DateTime.FromOADate(trend_dt[t]);  // 中間の時刻　目盛りのラベル表示
            label = dt.ToString("HH:mm:ss");
            ticks.AddMajor(dt, label);

            dt = DateTime.FromOADate(trend_dt[trend_data_item_max - 1]);  // 最後の時刻　目盛りのラベル表示
            label = dt.ToString("HH:mm:ss");
            ticks.AddMajor(dt, label);
            // 上のグラフ用
            wpfPlot_Trend.Plot.Axes.Bottom.TickGenerator = ticks;    　　　　// tell the horizontal axis to use the custom tick generator
            wpfPlot_Trend.Plot.Axes.Bottom.TickLabelStyle.FontSize = 24;     //  X軸　目盛りのフォントサイズ
            wpfPlot_Trend.Plot.Axes.Left.TickLabelStyle.FontSize = 24;       //  Y軸(左側)　目盛りのフォントサイズ
            wpfPlot_Trend.Plot.Axes.Right.TickLabelStyle.FontSize = 24;      //  Y軸(右側)  目盛りのフォントサイズ



        }

        // チェックボックスによるトレンド線の表示 
        //
        //  ch0_data;  PV 
        //  ch1_data;  SV
        //  ch2_data;  MV 
        //  ch3_data;  SLG1_CH0
        //  ch4_data;  SLG1_CH1
        //  ch5_data;  SLG1_CH3
        //  ch6_data;  SLG2_CH0
        //  ch7_data;  SLG2_CH1
        private void CH_N_Show(object sender, RoutedEventArgs e)
        {

            if (trend_scatter_0 is null) return;
            if (trend_scatter_1 is null) return;
            if (trend_scatter_2 is null) return;
            if (trend_scatter_3 is null) return;
            if (trend_scatter_4 is null) return;
            if (trend_scatter_5 is null) return;
            if (trend_scatter_6 is null) return;
            if (trend_scatter_7 is null) return;

            CheckBox checkBox = (CheckBox)sender;

            if (checkBox.Name == "PV_CheckBox")
            {
                trend_scatter_0.IsVisible = true;
            }
            else if (checkBox.Name == "SV_CheckBox")
            {
                trend_scatter_1.IsVisible = true;
            }
            else if (checkBox.Name == "MV_CheckBox")
            {
                trend_scatter_2.IsVisible = true;
            }
            else if (checkBox.Name == "SLG1_CH0_CheckBox")
            {
                trend_scatter_3.IsVisible = true;
            }
            else if (checkBox.Name == "SLG1_CH1_CheckBox")
            {
                trend_scatter_4.IsVisible = true;
            }
            else if (checkBox.Name == "SLG1_CH3_CheckBox")
            {
                trend_scatter_5.IsVisible = true;
            }
            else if (checkBox.Name == "SLG2_CH0_CheckBox")
            {
                trend_scatter_6.IsVisible = true;
            }
            else if (checkBox.Name == "SLG2_CH1_CheckBox")
            {
                trend_scatter_7.IsVisible = true;
            }

            wpfPlot_Trend.Refresh();   // グラフの更新 (上のグラフ)
        }

        // チェックボックスによるトレンド線の非表示
        private void CH_N_Hide(object sender, RoutedEventArgs e)
        {
            if (trend_scatter_0 is null) return;
            if (trend_scatter_1 is null) return;
            if (trend_scatter_2 is null) return;
            if (trend_scatter_3 is null) return;
            if (trend_scatter_4 is null) return;
            if (trend_scatter_5 is null) return;

            if (trend_scatter_6 is null) return;
            if (trend_scatter_7 is null) return;

            CheckBox checkBox = (CheckBox)sender;

            if (checkBox.Name == "PV_CheckBox")
            {
                trend_scatter_0.IsVisible = false;
            }
            else if (checkBox.Name == "SV_CheckBox")
            {
                trend_scatter_1.IsVisible = false;
            }
            else if (checkBox.Name == "MV_CheckBox")
            {
                trend_scatter_2.IsVisible = false;
            }
            else if (checkBox.Name == "SLG1_CH0_CheckBox")
            {
                trend_scatter_3.IsVisible = false;
            }
            else if (checkBox.Name == "SLG1_CH1_CheckBox")
            {
                trend_scatter_4.IsVisible = false;
            }
            else if (checkBox.Name == "SLG1_CH3_CheckBox")
            {
                trend_scatter_5.IsVisible = false;
            }
            else if (checkBox.Name == "SLG2_CH0_CheckBox")
            {
                trend_scatter_6.IsVisible = false;
            }
            else if (checkBox.Name == "SLG2_CH1_CheckBox")
            {
                trend_scatter_7.IsVisible = false;
            }

            wpfPlot_Trend.Refresh();   // グラフの更新 (上のグラフ)

        }


        //
        // 保持しているデータをファイルへ保存
        //  ch0_data;  PV 
        //  ch1_data;  SV
        //  ch2_data;  MV 
        //  ch3_data;  SLG1_CH0
        //  ch4_data;  SLG1_CH1
        //  ch5_data;  SLG1_CH3
        //  ch6_data;  SLG2_CH0
        //  ch7_data;  SLG2_CH1
        //

        private void Save_Button_Click(object sender, RoutedEventArgs e)
        {
            string path;

            string str_one_line;

            SaveFileDialog sfd = new SaveFileDialog();           //　SaveFileDialogクラスのインスタンスを作成 

            sfd.FileName = "temp_trend.csv";                              //「ファイル名」で表示される文字列を指定する

            sfd.Title = "保存先のファイルを選択してください。";        //タイトルを設定する 

            sfd.RestoreDirectory = true;                 //ダイアログボックスを閉じる前に現在のディレクトリを復元するようにする

            if (sfd.ShowDialog() == true)            //ダイアログを表示する
            {
                path = sfd.FileName;

                try
                {
                    System.IO.StreamWriter sw = new System.IO.StreamWriter(path, false, System.Text.Encoding.GetEncoding("Shift-JIS"));

                    str_one_line = DataMemoTextBox.Text; // メモ欄
                    sw.WriteLine(str_one_line);         // 1行保存


                    str_one_line = "DateTime" + "," + "PV " + "," + "SV" + "," + "MV" + "," +
                                    "SLG1_CH0" + "," + "SLG1_CH1" + "," + "SLG1_CH3" + "," +
                                    "SLG2_CH0" + "," + "SLG2_CH1";


                    sw.WriteLine(str_one_line);         // 1行保存

                    foreach (HistoryData historyData in historyData_list)         // historyData_listの内容を保存
                    {
                        DateTime dateTime = DateTime.FromOADate(historyData.dt); // 記録されている日時(double型)を　DateTime型に変換

                        string st_dateTime = dateTime.ToString("yyyy/MM/dd HH:mm:ss.fff");             // DateTime型を文字型に変換　（2021/10/22 11:09:06.125 )

                        string st_dt0 = historyData.data0.ToString("F1");       // PV 
                        string st_dt1 = historyData.data1.ToString("F1");       // SV
                        string st_dt2 = historyData.data2.ToString("F1");       // MV
                        string st_dt3 = historyData.data3.ToString("F1");       // SLG1_CH0
                        string st_dt4 = historyData.data4.ToString("F1");       // SLG1_CH1
                        string st_dt5 = historyData.data5.ToString("F1");       // SLG1_CH3
                        string st_dt6 = historyData.data6.ToString("F1");       // SLG2_CH0
                        string st_dt7 = historyData.data7.ToString("F1");       // SLG2_CH1

                        str_one_line = st_dateTime + "," + st_dt0 + "," + st_dt1 + "," + st_dt2 + "," + st_dt3 + "," + st_dt4 + "," + st_dt5 + "," +
                                       st_dt6 + "," + st_dt7;

                        sw.WriteLine(str_one_line);         // 1行保存
                    }

                    sw.Close();
                }

                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }


        // 収集済みのデータをクリアの確認
        private void Clear_Button_Click(object sender, RoutedEventArgs e)
        {
            string messageBoxText = "収集済みのデータがクリアされます。";
            string caption = "Check clear";

            MessageBoxButton button = MessageBoxButton.YesNoCancel;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.Yes);

            switch (result)
            {
                case MessageBoxResult.Yes:      // Yesを押した場合
                    historyData_list.Clear();   // 収集済みのデータのクリア
                    break;

                case MessageBoxResult.No:
                    break;

                case MessageBoxResult.Cancel:
                    break;
            }
        }

        // トレンド 履歴画面
        private void History_Button_Click(object sender, RoutedEventArgs e)
        {
            var window = new HistoryWindow();      // 注意メッセージのダイアログを開く
            window.Owner = this;
            window.Show();
        }

    }
}