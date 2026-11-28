using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Server;

namespace AgvHmiApp
{
    public class RackViewModel : INotifyPropertyChanged
    {
        private int _occupied;
        private string _name = "";
        private string _statusText = "";
        private Brush _statusColor = Brushes.Green;
        private string _restStatus = "⚡ Sẵn sàng";
        private Brush _restStatusColor = Brushes.ForestGreen;
        private string _lastServicedText = "Vừa khởi động";

        public string Id { get; set; } = "";
        public string PartName { get; set; } = "";
        public Point StopPointOnTrack { get; set; }

        public DateTime LastServicedTime { get; set; } = DateTime.Now;
        public double TargetRestSeconds { get; set; } = 4.0;
        public double RestSecondsRemaining { get; set; } = 0.0;

        public int Occupied
        {
            get => _occupied;
            set { _occupied = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(); }
        }

        public Brush StatusColor
        {
            get => _statusColor;
            set { _statusColor = value; OnPropertyChanged(); }
        }

        public string RestStatus
        {
            get => _restStatus;
            set { _restStatus = value; OnPropertyChanged(); }
        }

        public Brush RestStatusColor
        {
            get => _restStatusColor;
            set { _restStatusColor = value; OnPropertyChanged(); }
        }

        public string LastServicedText
        {
            get => _lastServicedText;
            set { _lastServicedText = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class AiMatrixRow : INotifyPropertyChanged
    {
        private string _slotDisplay = "";
        private string _occupancyRate = "";
        private string _lstmProb = "";
        private string _xgbProb = "";
        private string _maxProb = "";
        private string _winner = "";
        private string _statusText = "";

        public string Id { get; set; } = "";
        public string PartName { get; set; } = "";

        public string SlotDisplay
        {
            get => _slotDisplay;
            set { _slotDisplay = value; OnPropertyChanged(); }
        }

        public string OccupancyRate
        {
            get => _occupancyRate;
            set { _occupancyRate = value; OnPropertyChanged(); }
        }

        public string LstmProb
        {
            get => _lstmProb;
            set { _lstmProb = value; OnPropertyChanged(); }
        }

        public string XgbProb
        {
            get => _xgbProb;
            set { _xgbProb = value; OnPropertyChanged(); }
        }

        public string MaxProb
        {
            get => _maxProb;
            set { _maxProb = value; OnPropertyChanged(); }
        }

        public string Winner
        {
            get => _winner;
            set { _winner = value; OnPropertyChanged(); }
        }

        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class MiniSlotModel : INotifyPropertyChanged
    {
        private Brush _color = Brushes.White;
        public string TagId { get; set; } = "";

        public Brush Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class WmsRackGroup : INotifyPropertyChanged
    {
        private string _countText = "";
        public string RackId { get; set; } = "";
        public string HeaderText { get; set; } = "";

        public string CountText
        {
            get => _countText;
            set { _countText = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MiniSlotModel> MiniSlots { get; set; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class CsvRecordModel
    {
        public string Timestamp { get; set; } = "";
        public DateTime ParsedTime { get; set; }
        public string RackId { get; set; } = "";
        public string PartName { get; set; } = "";
        public int Occupied { get; set; }
        public int TotalSlots { get; set; } = 20;
        public string OccupancyRate { get; set; } = "";
        public string LstmProb { get; set; } = "";
        public string XgbProb { get; set; } = "";
        public string MaxProb { get; set; } = "";
        public string Winner { get; set; } = "";
        public string RiskLabel { get; set; } = "";
    }

    public class OrderQueueItem
    {
        public string RackId { get; set; } = "";
        public int TargetQuantity { get; set; }
        public bool IsLogisticsInbound { get; set; } = false;
        public bool IsLogisticsOutbound { get; set; } = false;
        public string LogisticsOrderId { get; set; } = "";
    }

    public class LogisticsOrderModel : INotifyPropertyChanged
    {
        private string _statusText = "⏳ Đang chờ";
        public string OrderId { get; set; } = "";
        public string TypeText { get; set; } = "";
        public string RackId { get; set; } = "";
        public string PartName { get; set; } = "";
        public string AgvId { get; set; } = "";
        public string TimeCreated { get; set; } = "";

        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class AgvTelemetryModel : INotifyPropertyChanged
    {
        private string _id = "";
        private string _zone = "";
        private double _battery = 100.0;
        private string _batteryText = "🔋 100%";
        private Brush _batteryColor = Brushes.ForestGreen;
        private string _status = "Tuần tra";
        private Brush _statusColor = Brushes.ForestGreen;
        private string _destinationText = "🎯 Tuần tra";
        private string _cargo = "Hàng: Trống";
        private Brush _cardBorderBrush = Brushes.LightSlateGray;
        private string _blockedAlert = "";

        public string Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Zone { get => _zone; set { _zone = value; OnPropertyChanged(); } }
        public double Battery { get => _battery; set { _battery = value; OnPropertyChanged(); } }
        public string BatteryText { get => _batteryText; set { _batteryText = value; OnPropertyChanged(); } }
        public Brush BatteryColor { get => _batteryColor; set { _batteryColor = value; OnPropertyChanged(); } }
        public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
        public Brush StatusColor { get => _statusColor; set { _statusColor = value; OnPropertyChanged(); } }
        public string DestinationText { get => _destinationText; set { _destinationText = value; OnPropertyChanged(); } }
        public string Cargo { get => _cargo; set { _cargo = value; OnPropertyChanged(); } }
        public Brush CardBorderBrush { get => _cardBorderBrush; set { _cardBorderBrush = value; OnPropertyChanged(); } }
        public string BlockedAlert { get => _blockedAlert; set { _blockedAlert = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class LogisticsOrderItem : INotifyPropertyChanged
    {
        private string _orderId = "";
        private string _typeText = "INBOUND";
        private string _rackId = "";
        private string _partName = "";
        private string _agvId = "";
        private string _statusText = "Đang quy hoạch...";
        private Brush _statusColor = Brushes.ForestGreen;
        private string _timeCreated = "";

        public string OrderId { get => _orderId; set { _orderId = value; OnPropertyChanged(); } }
        public string TypeText { get => _typeText; set { _typeText = value; OnPropertyChanged(); } }
        public string RackId { get => _rackId; set { _rackId = value; OnPropertyChanged(); } }
        public string PartName { get => _partName; set { _partName = value; OnPropertyChanged(); } }
        public string AgvId { get => _agvId; set { _agvId = value; OnPropertyChanged(); } }
        public string StatusText { get => _statusText; set { _statusText = value; OnPropertyChanged(); } }
        public Brush StatusColor { get => _statusColor; set { _statusColor = value; OnPropertyChanged(); } }
        public string TimeCreated { get => _timeCreated; set { _timeCreated = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class AgvHmiEntity
    {
        public string Id { get; set; } = "";
        public string Zone { get; set; } = ""; 
        public Point[] PatrolNodes { get; set; } = Array.Empty<Point>();
        public int CurrentPatrolIndex { get; set; } = 0;
        public double CurrentSpeed { get; set; } = 48.0;
        public double X { get; set; }
        public double Y { get; set; }
        public int Battery { get => (int)Math.Round(BatteryLevel); set => BatteryLevel = value; }
        public double BatteryLevel { get; set; } = 100.0;
        public bool IsCharging { get; set; } = false;
        public Brush Color { get; set; } = Brushes.Blue;
        public string Heading { get; set; } = "RIGHT";

        public string MissionStatus { get; set; } = "Patrolling"; 
        public string TargetAction { get; set; } = ""; 
        public string AssignedRackId { get; set; } = "";
        public string CarryingPartName { get; set; } = "";
        public double OperationTimer { get; set; } = 0.0;
        public double TotalOperationTimer { get; set; } = 1.6;

        public string? BlockedByAgvId { get; set; } = null;
        public double BlockedDuration { get; set; } = 0.0;
        public string DestinationText { get; set; } = "Tuần tra";

        public string? ActiveOrderId { get; set; } = null;
        public string? ActiveOrderType { get; set; } = null;
        public List<Point> PlannedFullRoute { get; set; } = new();

        public List<Point> ActiveWaypoints { get; set; } = new();
    }

    public partial class MainWindow : Window
    {
        private const string IOT_SECRET_KEY = "DENSO_FPT_SCADA_SECRET_KEY";

        private readonly int[] TRACK_COLS = { 130, 310, 490, 670 };
        private readonly int[] TRACK_ROWS = { 60, 160, 260, 360, 460 };
        private const double BASE_SPEED = 48.0;

        private readonly Point DEPOT_IN_TOP = new(40, 160);
        private readonly Point DEPOT_OUT_TOP = new(40, 60);

        private readonly Point DEPOT_IN_BOTTOM = new(40, 460);
        private readonly Point DEPOT_OUT_BOTTOM = new(40, 360);

        private readonly Point CHARGER_TOP = new(40, 110);
        private readonly Point CHARGER_BOTTOM = new(40, 410);

        private readonly Dictionary<string, AgvHmiEntity> _agvs = new();
        private readonly ObservableCollection<RackViewModel> _rackCards = new();
        private readonly ObservableCollection<AgvTelemetryModel> _agvTelemetryCards = new();
        private readonly ObservableCollection<AiMatrixRow> _aiMatrixRows = new();
        private readonly ObservableCollection<WmsRackGroup> _wmsGroups = new();
        private readonly ObservableCollection<LogisticsOrderItem> _logisticsOrders = new();
        private int _inboundOrderCounter = 1000;
        private int _outboundOrderCounter = 2000;

        private readonly ObservableCollection<CsvRecordModel> _displayRecords = new();
        private readonly List<CsvRecordModel> _recordsCache = new();
        private readonly object _csvLock = new();

        private readonly DispatcherTimer _renderTimer = new();
        private readonly DispatcherTimer _aiDispatcherTimer = new();
        private readonly DispatcherTimer _rackRestTimer = new();
        private DateTime _lastTick = DateTime.Now;

        private string _selectedAgvId = "AGV-01";
        private bool _isManualMode = false;
        private bool _isEStopped = false;
        private IMqttClient? _mqttClient;
        private MqttServer? _embeddedMqttServer;
        private string? _currentModalRackId;
        private string _csvFilePath = "";
        private bool _isFilterInitialized = false;

        private readonly List<OrderQueueItem> _orderQueue = new();
        private bool _isExecutingQueue = false;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ItemsRackCards.ItemsSource = _rackCards;
            ItemsAgvCards.ItemsSource = _agvTelemetryCards;
            GridAiMatrix.ItemsSource = _aiMatrixRows;
            ItemsWmsGrid.ItemsSource = _wmsGroups;
            GridCsvData.ItemsSource = _displayRecords;
            GridLogisticsOrders.ItemsSource = _logisticsOrders;

            InitFleetRoutes();
            InitWarehouseData();
            InitFilterControls();
            InitLogisticsControls();
            InitDatasetFile();
            BindUiEvents();

            AddLog("FMS Controller: Đã kích hoạt hệ thống SCADA nâng cao: Giám sát lộ trình, Pin, Trạm sạc và Cảnh báo kẹt xe.");

            DrawHmiWorld();

            Task.Run(InitDirectMqttsAsync);

            _renderTimer.Interval = TimeSpan.FromMilliseconds(16);
            _renderTimer.Tick += RenderLoop;
            _renderTimer.Start();

            _aiDispatcherTimer.Interval = TimeSpan.FromSeconds(0.6);
            _aiDispatcherTimer.Tick += AiMissionDispatchLoop;
            _aiDispatcherTimer.Start();

            _rackRestTimer.Interval = TimeSpan.FromSeconds(1.0);
            _rackRestTimer.Tick += RackRestTimerTick;
            _rackRestTimer.Start();
        }

        private void BindUiEvents()
        {
            this.KeyDown += Window_KeyDown;

            TabBtnScada.Click += SwitchTab_Click;
            TabBtnAi.Click += SwitchTab_Click;
            TabBtnWms.Click += SwitchTab_Click;
            TabBtnSecurity.Click += SwitchTab_Click;
            TabBtnLogistics.Click += SwitchTab_Click;

            BtnExecuteInbound.Click += BtnExecuteInbound_Click;
            BtnExecuteOutbound.Click += BtnExecuteOutbound_Click;
            BtnJumpToScada.Click += (s, e) => SwitchTab_Click(TabBtnScada, new RoutedEventArgs());
            BtnClearLogisticsLog.Click += (s, e) => LstLogisticsLogs.Items.Clear();
            CboInboundRack.SelectionChanged += CboInboundRack_SelectionChanged;
            CboOutboundRack.SelectionChanged += CboOutboundRack_SelectionChanged;

            BtnSubTabRacks.Click += (s, e) => SwitchSubTab("RACKS");
            BtnSubTabAgvs.Click += (s, e) => SwitchSubTab("AGVS");

            BtnAddOrder.Click += BtnAddOrder_Click;
            BtnExecuteOrders.Click += BtnExecuteOrders_Click;
            BtnClearOrders.Click += BtnClearOrders_Click;

            BtnAgv1.Click += BtnSelectAgv_Click;
            BtnAgv2.Click += BtnSelectAgv_Click;
            BtnAgv3.Click += BtnSelectAgv_Click;
            BtnAgv4.Click += BtnSelectAgv_Click;
            BtnAgv5.Click += BtnSelectAgv_Click;

            BtnMoveUp.Click += BtnManualMove_Click;
            BtnMoveLeft.Click += BtnManualMove_Click;
            BtnMoveStop.Click += BtnManualMove_Click;
            BtnMoveRight.Click += BtnManualMove_Click;
            BtnMoveDown.Click += BtnManualMove_Click;
            BtnManualCargo.Click += BtnManualCargo_Click;

            BtnToggleMode.Click += BtnToggleMode_Click;
            BtnEStop.Click += BtnEStop_Click;

            CboFilterRack.SelectionChanged += FilterSelectionChanged;
            CboFilterHour.SelectionChanged += FilterSelectionChanged;
            DpFromDate.SelectedDateChanged += DatePicker_SelectedDateChanged;
            DpToDate.SelectedDateChanged += DatePicker_SelectedDateChanged;
            BtnSetToday.Click += BtnSetToday_Click;
            BtnReloadCsv.Click += BtnReloadCsv_Click;
            BtnExportCsv.Click += BtnExportCsv_Click;

            BtnCloseModalTop.Click += CloseModal_Click;
            BtnCloseModalBottom.Click += CloseModal_Click;
        }

        private void AddLog(string msg)
        {
            LstLogs.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
            if (LstLogs.Items.Count > 30) LstLogs.Items.RemoveAt(LstLogs.Items.Count - 1);
        }

        private void RackRestTimerTick(object? sender, EventArgs e)
        {
            var now = DateTime.Now;
            foreach (var rack in _rackCards)
            {
                bool isBeingServiced = _agvs.Values.Any(a => a.AssignedRackId == rack.Id && 
                    (a.MissionStatus == "Dropping_At_Rack" || a.MissionStatus == "Picking_At_Rack"));
                if (isBeingServiced)
                {
                    rack.RestStatus = "⏳ Đang bốc/dỡ...";
                    rack.RestStatusColor = Brushes.MediumVioletRed;
                    continue;
                }

                if (rack.RestSecondsRemaining > 0)
                {
                    rack.RestSecondsRemaining -= 1.0;
                    rack.RestStatus = $"⏳ Nghỉ: {Math.Ceiling(rack.RestSecondsRemaining)}s";
                    rack.RestStatusColor = Brushes.DarkOrange;
                }
                else
                {
                    rack.RestStatus = "⚡ Sẵn sàng";
                    rack.RestStatusColor = Brushes.ForestGreen;
                }

                var elapsed = now - rack.LastServicedTime;
                if (elapsed.TotalSeconds < 60)
                    rack.LastServicedText = $"{Math.Round(elapsed.TotalSeconds)}s trước";
                else
                    rack.LastServicedText = $"{Math.Round(elapsed.TotalMinutes)}p trước";
            }
        }

        private void InitFilterControls()
        {
            CboFilterRack.Items.Clear();
            CboOrderRack.Items.Clear();
            for (int i = 1; i <= 12; i++)
            {
                string rId = $"RACK-{i:00}";
                CboFilterRack.Items.Add(rId);
                CboOrderRack.Items.Add(rId);
            }
            CboFilterRack.SelectedIndex = 0;
            CboOrderRack.SelectedIndex = 0;

            DpFromDate.SelectedDate = new DateTime(2026, 9, 1);
            DpToDate.SelectedDate = DateTime.Today;

            _isFilterInitialized = true;
        }

        public void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            string rackId = CboOrderRack.SelectedItem?.ToString() ?? "RACK-01";
            if (!int.TryParse(TxtOrderQuantity.Text.Trim(), out int qty) || qty < 0 || qty > 20)
            {
                MessageBox.Show("Vui lòng nhập số lượng khay hợp lệ (0-20)!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var card = _rackCards.FirstOrDefault(r => r.Id == rackId);
            if (card == null) return;

            var existing = _orderQueue.FirstOrDefault(o => o.RackId == rackId);
            if (existing != null) existing.TargetQuantity = qty;
            else _orderQueue.Add(new OrderQueueItem { RackId = rackId, TargetQuantity = qty });

            UpdateOrderQueueUi();
            string act = qty > card.Occupied ? "Nạp thêm" : (qty < card.Occupied ? "Hạ bớt" : "Đã đủ");
            AddLog($"➕ ĐÃ THÊM LỆNH: {rackId} mục tiêu {qty}/20 khay ({act}).");
        }

        public void BtnExecuteOrders_Click(object sender, RoutedEventArgs e)
        {
            if (_orderQueue.Count == 0)
            {
                MessageBox.Show("Hàng đợi đang trống!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _isExecutingQueue = true;
            foreach (var item in _orderQueue)
            {
                var card = _rackCards.FirstOrDefault(r => r.Id == item.RackId);
                if (card != null) card.RestSecondsRemaining = 0;
            }

            UpdateOrderQueueUi();
            AddLog($"🚀 BẮT ĐẦU: Thi hành {_orderQueue.Count} lệnh qua tuyến 1 chiều...");
            AiMissionDispatchLoop(null, EventArgs.Empty);
        }

        public void BtnClearOrders_Click(object sender, RoutedEventArgs e)
        {
            _orderQueue.Clear();
            _isExecutingQueue = false;
            UpdateOrderQueueUi();
            AddLog("Đã xóa hết hàng đợi.");
        }

        private void UpdateOrderQueueUi()
        {
            if (_orderQueue.Count == 0)
            {
                TxtActiveOrderCount.Text = "0 mục tiêu đang chờ";
                TxtQueueSummary.Text = "Chế độ thường: Tự động duy trì nạp khay cho kệ cần hàng";
                TxtQueueSummary.Foreground = new SolidColorBrush(Color.FromRgb(2, 132, 199));
            }
            else
            {
                string statusText = _isExecutingQueue ? "Đang thi hành: " : "Đang chờ phát lệnh: ";
                TxtActiveOrderCount.Text = $"{_orderQueue.Count} lệnh trong hàng đợi";
                var summaryList = _orderQueue.Select(o => $"{o.RackId}➔{o.TargetQuantity}").ToList();
                TxtQueueSummary.Text = statusText + string.Join(" | ", summaryList);
                TxtQueueSummary.Foreground = _isExecutingQueue ? new SolidColorBrush(Color.FromRgb(22, 163, 74)) : new SolidColorBrush(Color.FromRgb(217, 119, 6));
            }
        }

        private async Task InitDirectMqttsAsync()
        {
            try
            {
                var mqttServerOptions = new MqttServerOptionsBuilder()
                    .WithDefaultEndpoint().WithDefaultEndpointPort(8883).Build();
                var serverFactory = new MqttFactory();
                _embeddedMqttServer = serverFactory.CreateMqttServer(mqttServerOptions);
                await _embeddedMqttServer.StartAsync();
                Dispatcher.Invoke(() => AddLog("Đã khởi chạy Broker MQTT nội bộ Port 8883."));
            }
            catch { }

            try
            {
                var factory = new MqttFactory();
                _mqttClient = factory.CreateMqttClient();
                var options = new MqttClientOptionsBuilder()
                    .WithTcpServer("localhost", 8883)
                    .WithTlsOptions(o => { o.UseTls(); o.WithCertificateValidationHandler(_ => true); })
                    .WithCleanSession().Build();

                await _mqttClient.ConnectAsync(options);
                Dispatcher.Invoke(() => {
                    TxtConnStatus.Text = "MQTTS Bảo Mật (Port 8883 Online)";
                    AddLog("HMI đã kết nối MQTTS thành công.");
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() => {
                    TxtConnStatus.Text = "HMI Độc Lập (Mô Phỏng)";
                    AddLog($"Chế độ mô phỏng HMI: {ex.Message}");
                });
            }
        }

        private async Task SendMqttCommandAsync(string agvId, string action)
        {
            if (_mqttClient != null && _mqttClient.IsConnected)
            {
                try
                {
                    long ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    string dataToSign = $"{agvId}:{action}:{ts}";
                    using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(IOT_SECRET_KEY));
                    string signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign)));
                    var payloadObj = new { target = agvId, action = action, timestamp = ts, signature = signature };

                    var msg = new MqttApplicationMessageBuilder()
                        .WithTopic($"agv/{agvId}/control")
                        .WithPayload(JsonSerializer.Serialize(payloadObj))
                        .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
                        .Build();
                    await _mqttClient.PublishAsync(msg);
                }
                catch { }
            }
        }

        private List<Point> BuildPathToDepot(AgvHmiEntity car)
        {
            var path = new List<Point>();
            if (car.Zone == "Zone_Top")
            {
                path.AddRange(BuildClockwisePath(car, new Point(130, 160)));
                path.Add(DEPOT_IN_TOP);
            }
            else
            {
                path.AddRange(BuildClockwisePath(car, new Point(130, 460)));
                path.Add(DEPOT_IN_BOTTOM);
            }
            return path;
        }

        private List<Point> BuildPathToCharger(AgvHmiEntity car)
        {
            var path = new List<Point>();
            if (car.Zone == "Zone_Bottom")
            {
                path.AddRange(BuildClockwisePath(car, new Point(130, 460)));
                path.Add(DEPOT_IN_BOTTOM);
                path.Add(CHARGER_BOTTOM);
            }
            else
            {
                path.AddRange(BuildClockwisePath(car, new Point(130, 160)));
                path.Add(DEPOT_IN_TOP);
                path.Add(CHARGER_TOP);
            }
            return path;
        }

        private void ResumePatrolFromCharger(AgvHmiEntity car)
        {
            car.ActiveWaypoints.Clear();
            car.MissionStatus = "Exiting_Depot";
            car.DestinationText = "Tuần tra";
            if (car.Zone == "Zone_Bottom")
            {
                car.ActiveWaypoints.Add(DEPOT_OUT_BOTTOM);
                car.ActiveWaypoints.Add(new Point(130, 360));
            }
            else
            {
                car.ActiveWaypoints.Add(DEPOT_OUT_TOP);
                car.ActiveWaypoints.Add(new Point(130, 60));
            }
        }

        private List<Point> BuildInboundFullRoute(AgvHmiEntity car, Point rackStopPoint)
        {
            var full = new List<Point> { new(car.X, car.Y) };
            full.AddRange(BuildPathToDepot(car));
            full.AddRange(BuildPathFromDepotToRack(car, rackStopPoint));
            return full;
        }

        private List<Point> BuildOutboundFullRoute(AgvHmiEntity car, Point rackStopPoint)
        {
            var full = new List<Point> { new(car.X, car.Y) };
            full.AddRange(BuildClockwisePath(car, rackStopPoint));
            full.AddRange(BuildPathToDepot(car));
            return full;
        }

        private void InitLogisticsControls()
        {
            CboInboundRack.Items.Clear();
            CboOutboundRack.Items.Clear();
            foreach (var r in _rackCards)
            {
                CboInboundRack.Items.Add($"{r.Id} - {r.PartName}");
                CboOutboundRack.Items.Add($"{r.Id} - {r.PartName}");
            }
            if (CboInboundRack.Items.Count > 0) CboInboundRack.SelectedIndex = 0;
            if (CboOutboundRack.Items.Count > 0) CboOutboundRack.SelectedIndex = 0;

            string[] agvOptions = {
                "[Tự Động Chọn AGV Tối Ưu]",
                "AGV-01 (Zone Top)",
                "AGV-02 (Zone Top)",
                "AGV-03 (Zone Center)",
                "AGV-04 (Zone Bottom)",
                "AGV-05 (Zone Bottom)"
            };
            CboInboundAgv.ItemsSource = agvOptions;
            CboInboundAgv.SelectedIndex = 0;
            CboOutboundAgv.ItemsSource = agvOptions;
            CboOutboundAgv.SelectedIndex = 0;

            AddLogisticsLog("Hệ thống Logistics (Nhận & Trả Hàng) đã sẵn sàng hoạt động.");
        }

        private void CboInboundRack_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CboInboundRack.SelectedIndex >= 0 && CboInboundRack.SelectedIndex < _rackCards.Count)
            {
                var rack = _rackCards[CboInboundRack.SelectedIndex];
                TxtInboundPartName.Text = rack.PartName;
            }
        }

        private void CboOutboundRack_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CboOutboundRack.SelectedIndex >= 0 && CboOutboundRack.SelectedIndex < _rackCards.Count)
            {
                var rack = _rackCards[CboOutboundRack.SelectedIndex];
                TxtOutboundRackInfo.Text = $"Hiện có: {rack.Occupied}/20 khay [{rack.PartName}]";
            }
        }

        private void AddLogisticsLog(string message)
        {
            Dispatcher.Invoke(() =>
            {
                string timeStr = DateTime.Now.ToString("HH:mm:ss");
                LstLogisticsLogs.Items.Insert(0, $"[{timeStr}] {message}");
                if (LstLogisticsLogs.Items.Count > 200)
                    LstLogisticsLogs.Items.RemoveAt(LstLogisticsLogs.Items.Count - 1);
            });
            AddLog(message);
        }

        private void UpdateLogisticsOrderStatus(string orderId, string status)
        {
            Dispatcher.Invoke(() =>
            {
                var ord = _logisticsOrders.FirstOrDefault(o => o.OrderId == orderId);
                if (ord != null)
                {
                    ord.StatusText = status;
                    if (status.Contains("✅") || status.Contains("Hoàn thành"))
                    {
                        ord.StatusColor = Brushes.ForestGreen;
                    }
                    else if (status.Contains("Bốc") || status.Contains("rút") || status.Contains("nạp"))
                    {
                        ord.StatusColor = Brushes.MediumOrchid;
                    }
                    else
                    {
                        ord.StatusColor = Brushes.DodgerBlue;
                    }
                }
            });
        }

        private void BtnExecuteInbound_Click(object sender, RoutedEventArgs e)
        {
            if (CboInboundRack.SelectedIndex < 0 || CboInboundRack.SelectedIndex >= _rackCards.Count) return;
            var rack = _rackCards[CboInboundRack.SelectedIndex];
            if (rack.Occupied >= 20)
            {
                MessageBox.Show($"Kệ {rack.Id} đã đầy khay (20/20)! Vui lòng chọn kệ khác.", "Cảnh Báo Kho", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string partName = string.IsNullOrWhiteSpace(TxtInboundPartName.Text) ? rack.PartName : TxtInboundPartName.Text.Trim();
            string targetZone = int.Parse(rack.Id.Replace("RACK-", "")) <= 6 ? "Zone_Top" : "Zone_Bottom";

            AgvHmiEntity? bestCar = null;
            string selectedAgvOption = CboInboundAgv.SelectedItem?.ToString() ?? "";
            if (selectedAgvOption.StartsWith("AGV-"))
            {
                string forcedId = selectedAgvOption.Substring(0, 6);
                if (_agvs.ContainsKey(forcedId)) bestCar = _agvs[forcedId];
            }

            if (bestCar == null)
            {
                var candidates = _agvs.Values
                    .Where(a => a.Zone == targetZone && a.MissionStatus == "Patrolling" && a.ActiveWaypoints.Count == 0 && string.IsNullOrEmpty(a.ActiveOrderId))
                    .ToList();
                if (!candidates.Any())
                {
                    candidates = _agvs.Values.Where(a => a.MissionStatus == "Patrolling" && a.ActiveWaypoints.Count == 0 && string.IsNullOrEmpty(a.ActiveOrderId)).ToList();
                }
                if (candidates.Any())
                {
                    Point depotInGate = targetZone == "Zone_Top" ? DEPOT_IN_TOP : DEPOT_IN_BOTTOM;
                    bestCar = candidates.OrderBy(c => Math.Abs(c.X - depotInGate.X) + Math.Abs(c.Y - depotInGate.Y)).First();
                }
            }

            if (bestCar == null)
            {
                MessageBox.Show("Hiện tại toàn bộ AGV đang bận làm nhiệm vụ. Vui lòng đợi xe hoàn tất lượt chạy!", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _inboundOrderCounter++;
            string orderId = $"#IN-{_inboundOrderCounter}";

            var fullRoute = BuildInboundFullRoute(bestCar, rack.StopPointOnTrack);
            bestCar.PlannedFullRoute = fullRoute;
            bestCar.ActiveWaypoints = BuildPathToDepot(bestCar);
            bestCar.MissionStatus = "Going_To_Depot";
            bestCar.TargetAction = "ADD";
            bestCar.AssignedRackId = rack.Id;
            bestCar.CarryingPartName = partName;
            bestCar.ActiveOrderId = orderId;
            bestCar.ActiveOrderType = "INBOUND";
            bestCar.DestinationText = "Vào Kho Depot";

            var orderItem = new LogisticsOrderItem
            {
                OrderId = orderId,
                TypeText = "📥 NHẬN HÀNG",
                RackId = rack.Id,
                PartName = partName,
                AgvId = bestCar.Id,
                StatusText = "Đang đi tới Cổng Đầu Vào (Depot In)...",
                StatusColor = Brushes.DodgerBlue,
                TimeCreated = DateTime.Now.ToString("HH:mm:ss")
            };
            _logisticsOrders.Insert(0, orderItem);
            TxtLogisticsOrderCount.Text = $"{_logisticsOrders.Count} Đơn hàng";

            AddLogisticsLog("══════════════════════════════════════════════════════════");
            AddLogisticsLog($"📥 [KHỞI TẠO ĐƠN HÀNG {orderId}]: Nhận hàng tại Đầu Vào ➔ Cấp vào {rack.Id} ({partName})");
            AddLogisticsLog($"🤖 [ĐIỀU PHỐI AGV]: Giao cho {bestCar.Id} (Vị trí hiện tại: X={Math.Round(bestCar.X)}, Y={Math.Round(bestCar.Y)})");
            AddLogisticsLog($"📍 [QUY HOẠCH LỘ TRÌNH ĐẦY ĐỦ]: Đã vẽ toàn bộ {fullRoute.Count} điểm chốt trên bản đồ:");
            AddLogisticsLog($"   {string.Join(" ➔ ", fullRoute.Select(p => $"({(int)p.X},{(int)p.Y})"))}");
            AddLogisticsLog($"🚀 {bestCar.Id} bắt đầu di chuyển đến Cổng Vào lấy hàng...");

            _ = SendMqttCommandAsync(bestCar.Id, "INBOUND_START");
        }

        private void BtnExecuteOutbound_Click(object sender, RoutedEventArgs e)
        {
            if (CboOutboundRack.SelectedIndex < 0 || CboOutboundRack.SelectedIndex >= _rackCards.Count) return;
            var rack = _rackCards[CboOutboundRack.SelectedIndex];
            if (rack.Occupied <= 0)
            {
                MessageBox.Show($"Kệ {rack.Id} hiện đang trống (0/20 khay), không thể rút hàng!", "Cảnh Báo Kho", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string targetZone = int.Parse(rack.Id.Replace("RACK-", "")) <= 6 ? "Zone_Top" : "Zone_Bottom";

            AgvHmiEntity? bestCar = null;
            string selectedAgvOption = CboOutboundAgv.SelectedItem?.ToString() ?? "";
            if (selectedAgvOption.StartsWith("AGV-"))
            {
                string forcedId = selectedAgvOption.Substring(0, 6);
                if (_agvs.ContainsKey(forcedId)) bestCar = _agvs[forcedId];
            }

            if (bestCar == null)
            {
                var candidates = _agvs.Values
                    .Where(a => a.Zone == targetZone && a.MissionStatus == "Patrolling" && a.ActiveWaypoints.Count == 0 && string.IsNullOrEmpty(a.ActiveOrderId))
                    .ToList();
                if (!candidates.Any())
                {
                    candidates = _agvs.Values.Where(a => a.MissionStatus == "Patrolling" && a.ActiveWaypoints.Count == 0 && string.IsNullOrEmpty(a.ActiveOrderId)).ToList();
                }
                if (candidates.Any())
                {
                    bestCar = candidates.OrderBy(c => Math.Abs(c.X - rack.StopPointOnTrack.X) + Math.Abs(c.Y - rack.StopPointOnTrack.Y)).First();
                }
            }

            if (bestCar == null)
            {
                MessageBox.Show("Hiện tại toàn bộ AGV đang bận làm nhiệm vụ. Vui lòng đợi xe hoàn tất lượt chạy!", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _outboundOrderCounter++;
            string orderId = $"#OUT-{_outboundOrderCounter}";

            var fullRoute = BuildOutboundFullRoute(bestCar, rack.StopPointOnTrack);
            bestCar.PlannedFullRoute = fullRoute;
            bestCar.ActiveWaypoints = BuildClockwisePath(bestCar, rack.StopPointOnTrack);
            bestCar.MissionStatus = "Going_To_Pick_Rack";
            bestCar.TargetAction = "REMOVE";
            bestCar.AssignedRackId = rack.Id;
            bestCar.CarryingPartName = "";
            bestCar.ActiveOrderId = orderId;
            bestCar.ActiveOrderType = "OUTBOUND";
            bestCar.DestinationText = $"Lấy hàng {rack.Id}";

            var orderItem = new LogisticsOrderItem
            {
                OrderId = orderId,
                TypeText = "📤 TRẢ HÀNG",
                RackId = rack.Id,
                PartName = rack.PartName,
                AgvId = bestCar.Id,
                StatusText = $"Đang di chuyển đến {rack.Id} rút hàng...",
                StatusColor = Brushes.OrangeRed,
                TimeCreated = DateTime.Now.ToString("HH:mm:ss")
            };
            _logisticsOrders.Insert(0, orderItem);
            TxtLogisticsOrderCount.Text = $"{_logisticsOrders.Count} Đơn hàng";

            AddLogisticsLog("══════════════════════════════════════════════════════════");
            AddLogisticsLog($"📤 [KHỞI TẠO ĐƠN HÀNG {orderId}]: Lấy khay từ {rack.Id} ({rack.PartName}) ➔ Trả ra Cổng Đầu Ra");
            AddLogisticsLog($"🤖 [ĐIỀU PHỐI AGV]: Giao cho {bestCar.Id} (Vị trí hiện tại: X={Math.Round(bestCar.X)}, Y={Math.Round(bestCar.Y)})");
            AddLogisticsLog($"📍 [QUY HOẠCH LỘ TRÌNH ĐẦY ĐỦ]: Đã vẽ toàn bộ {fullRoute.Count} điểm chốt trên bản đồ:");
            AddLogisticsLog($"   {string.Join(" ➔ ", fullRoute.Select(p => $"({(int)p.X},{(int)p.Y})"))}");
            AddLogisticsLog($"🚀 {bestCar.Id} bắt đầu di chuyển đến {rack.Id} rút khay hàng...");

            _ = SendMqttCommandAsync(bestCar.Id, "OUTBOUND_START");
        }

        private List<Point> BuildPathFromDepotToRack(AgvHmiEntity car, Point rackStopPoint)
        {
            var path = new List<Point>();
            if (car.Zone == "Zone_Top")
            {
                if (Math.Abs(car.Y - 160) < 15) path.Add(DEPOT_OUT_TOP);
                path.Add(new Point(130, 60));
                var sub = BuildClockwisePathFrom(new Point(130, 60), "Zone_Top", rackStopPoint);
                path.AddRange(sub);
            }
            else
            {
                if (Math.Abs(car.Y - 460) < 15) path.Add(DEPOT_OUT_BOTTOM);
                path.Add(new Point(130, 360));
                var sub = BuildClockwisePathFrom(new Point(130, 360), "Zone_Bottom", rackStopPoint);
                path.AddRange(sub);
            }
            return path;
        }

        private List<Point> BuildClockwisePath(AgvHmiEntity car, Point target)
        {
            return BuildClockwisePathFrom(new Point(car.X, car.Y), car.Zone, target);
        }

        private List<Point> BuildClockwisePathFrom(Point start, string zone, Point target)
        {
            var path = new List<Point>();

            if (start.X < 125)
            {
                if (zone == "Zone_Top")
                {
                    if (Math.Abs(start.Y - 160) < 15) path.Add(DEPOT_OUT_TOP);
                    start = new Point(130, 60);
                    path.Add(start);
                }
                else
                {
                    if (Math.Abs(start.Y - 460) < 15) path.Add(DEPOT_OUT_BOTTOM);
                    start = new Point(130, 360);
                    path.Add(start);
                }
            }

            if (zone == "Zone_Top")
            {
                var loop = new List<Point>
                {
                    new(130, 60), new(310, 60), new(490, 60), new(670, 60), 
                    new(670, 160), new(490, 160), new(310, 160), new(130, 160) 
                };

                int startIdx = GetForwardNodeIndex(start, loop);
                int targetIdx = loop.FindIndex(p => Math.Abs(p.X - target.X) < 5 && Math.Abs(p.Y - target.Y) < 5);
                if (targetIdx == -1) targetIdx = 0;

                int idx = startIdx;
                while (true)
                {
                    path.Add(loop[idx]);
                    if (idx == targetIdx) break;
                    idx = (idx + 1) % loop.Count;
                }
            }
            else if (zone == "Zone_Bottom")
            {
                var loop = new List<Point>
                {
                    new(130, 360), new(310, 360), new(490, 360), new(670, 360), 
                    new(670, 460), new(490, 460), new(310, 460), new(130, 460) 
                };

                int startIdx = GetForwardNodeIndex(start, loop);
                int targetIdx = loop.FindIndex(p => Math.Abs(p.X - target.X) < 5 && Math.Abs(p.Y - target.Y) < 5);
                if (targetIdx == -1) targetIdx = 0;

                int idx = startIdx;
                while (true)
                {
                    path.Add(loop[idx]);
                    if (idx == targetIdx) break;
                    idx = (idx + 1) % loop.Count;
                }
            }
            else
            {
                path.Add(target);
            }

            return path;
        }

        private int GetForwardNodeIndex(Point cur, List<Point> loop)
        {
            for (int i = 0; i < loop.Count; i++)
            {
                if (Math.Abs(cur.X - loop[i].X) < 5 && Math.Abs(cur.Y - loop[i].Y) < 5)
                {
                    return (i + 1) % loop.Count;
                }
            }

            double yMin = loop.Min(p => p.Y);
            double yMax = loop.Max(p => p.Y);
            double xMin = loop.Min(p => p.X);
            double xMax = loop.Max(p => p.X);

            if (Math.Abs(cur.Y - yMin) < 15)
            {
                int next = loop.FindIndex(p => Math.Abs(p.Y - yMin) < 5 && p.X > cur.X + 5);
                if (next != -1) return next;
                return loop.FindIndex(p => Math.Abs(p.X - xMax) < 5 && Math.Abs(p.Y - yMin) < 5);
            }
            if (Math.Abs(cur.X - xMax) < 15)
            {
                return loop.FindIndex(p => Math.Abs(p.X - xMax) < 5 && Math.Abs(p.Y - yMax) < 5);
            }
            if (Math.Abs(cur.Y - yMax) < 15)
            {
                int next = loop.FindLastIndex(p => Math.Abs(p.Y - yMax) < 5 && p.X < cur.X - 5);
                if (next != -1) return next;
                return loop.FindIndex(p => Math.Abs(p.X - xMin) < 5 && Math.Abs(p.Y - yMax) < 5);
            }
            return loop.FindIndex(p => Math.Abs(p.X - xMin) < 5 && Math.Abs(p.Y - yMin) < 5);
        }

        private void ResumePatrolClockwise(AgvHmiEntity car)
        {
            car.CarryingPartName = "";
            car.AssignedRackId = "";
            car.ActiveWaypoints.Clear();

            if (car.X < 125)
            {
                car.MissionStatus = "Exiting_Depot";
                if (car.Zone == "Zone_Top")
                {
                    car.ActiveWaypoints.Add(DEPOT_OUT_TOP);
                    car.ActiveWaypoints.Add(new Point(130, 60));
                }
                else
                {
                    car.ActiveWaypoints.Add(DEPOT_OUT_BOTTOM);
                    car.ActiveWaypoints.Add(new Point(130, 360));
                }
            }
            else
            {
                car.MissionStatus = "Patrolling";
                if (car.Zone == "Zone_Top" || car.Zone == "Zone_Bottom")
                {
                    var loop = car.PatrolNodes.ToList();
                    car.CurrentPatrolIndex = GetForwardNodeIndex(new Point(car.X, car.Y), loop);
                    Point nextTarget = car.PatrolNodes[car.CurrentPatrolIndex];
                    double dx = nextTarget.X - car.X;
                    double dy = nextTarget.Y - car.Y;
                    car.Heading = Math.Abs(dx) >= Math.Abs(dy) ? (dx > 0 ? "RIGHT" : "LEFT") : (dy > 0 ? "DOWN" : "UP");
                }
            }
        }

        private void ExecuteManualMove(string action)
        {
            if (!_isManualMode || _isEStopped) return;
            if (!_agvs.ContainsKey(_selectedAgvId)) return;

            var car = _agvs[_selectedAgvId];
            if (action == "STOP")
            {
                AddLog($"[THỦ CÔNG] DỪNG XE {car.Id}!");
                _ = SendMqttCommandAsync(_selectedAgvId, "STOP");
                return;
            }

            double step = 20.0;
            double curX = car.X;
            double curY = car.Y;

            double nearestRow = TRACK_ROWS.OrderBy(r => Math.Abs(curY - r)).First();
            double nearestCol = TRACK_COLS.OrderBy(c => Math.Abs(curX - c)).First();

            bool onHorizontalTrack = Math.Abs(curY - nearestRow) < 6.0;
            bool onVerticalTrack = Math.Abs(curX - nearestCol) < 6.0;

            if (action == "LEFT" || action == "RIGHT")
            {
                if (!onHorizontalTrack)
                {
                    if (Math.Abs(curY - nearestRow) <= 15.0)
                    {
                        car.Y = nearestRow;
                        onHorizontalTrack = true;
                    }
                    else
                    {
                        AddLog($"⚠️ [THỦ CÔNG] {car.Id} phải tới ngã tư mới được rẽ ngang!");
                        return;
                    }
                }

                car.Y = nearestRow;
                car.Heading = action;

                double minX = (nearestRow == 60 || nearestRow == 160 || nearestRow == 360 || nearestRow == 460) ? 40 : 130;
                double maxX = 670;

                if (action == "LEFT") car.X = Math.Max(minX, curX - step);
                else car.X = Math.Min(maxX, curX + step);
            }
            else if (action == "UP" || action == "DOWN")
            {
                if (curX < 125)
                {
                    AddLog($"⚠️ [THỦ CÔNG] Nhánh kho chỉ có ray ngang, không thể rẽ dọc!");
                    return;
                }

                if (!onVerticalTrack)
                {
                    if (Math.Abs(curX - nearestCol) <= 15.0)
                    {
                        car.X = nearestCol;
                        onVerticalTrack = true;
                    }
                    else
                    {
                        AddLog($"⚠️ [THỦ CÔNG] {car.Id} phải tới cột giao lộ mới được rẽ dọc!");
                        return;
                    }
                }

                car.X = nearestCol;
                car.Heading = action;

                double minY = 60;
                double maxY = 460;

                if (action == "UP") car.Y = Math.Max(minY, curY - step);
                else car.Y = Math.Min(maxY, curY + step);
            }

            _ = SendMqttCommandAsync(_selectedAgvId, action);
        }

        private void ExecuteManualCargoOperation()
        {
            if (!_isManualMode || _isEStopped) return;
            if (!_agvs.ContainsKey(_selectedAgvId)) return;

            var car = _agvs[_selectedAgvId];
            Point currentPos = new Point(car.X, car.Y);

            bool isNearDepot = (Math.Abs(car.X - 40) < 30);
            if (isNearDepot)
            {
                if (string.IsNullOrEmpty(car.CarryingPartName))
                {
                    car.CarryingPartName = "Linh kiện Kho Ngoài";
                    AddLog($"📦 [THỦ CÔNG] {car.Id} đã bốc hàng từ Kho Ngoài!");
                }
                else
                {
                    car.CarryingPartName = "";
                    AddLog($"📦 [THỦ CÔNG] {car.Id} đã trả hàng về Kho Ngoài (Xe rỗng).");
                }
                return;
            }

            RackViewModel? nearestRack = null;
            double minRackDist = double.MaxValue;
            foreach (var rack in _rackCards)
            {
                double d = Math.Sqrt(Math.Pow(currentPos.X - rack.StopPointOnTrack.X, 2) + Math.Pow(currentPos.Y - rack.StopPointOnTrack.Y, 2));
                if (d < minRackDist) { minRackDist = d; nearestRack = rack; }
            }

            if (nearestRack != null && minRackDist <= 36.0)
            {
                var wmsGroup = _wmsGroups.FirstOrDefault(g => g.RackId == nearestRack.Id);
                if (!string.IsNullOrEmpty(car.CarryingPartName))
                {
                    if (nearestRack.Occupied < 20 && wmsGroup != null)
                    {
                        var emptySlot = wmsGroup.MiniSlots.FirstOrDefault(s => !s.Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase));
                        if (emptySlot != null) emptySlot.Color = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                        int newOcc = nearestRack.Occupied + 1;
                        wmsGroup.CountText = $"{newOcc}/20 Khay";
                        RecalculateAiPrediction(nearestRack.Id, newOcc);
                        AddLog($"✅ [THỦ CÔNG] {car.Id} nạp khay vào {nearestRack.Id} (Tồn mới: {newOcc}/20).");
                        car.CarryingPartName = "";
                    }
                }
                else
                {
                    if (nearestRack.Occupied > 0 && wmsGroup != null)
                    {
                        var occSlot = wmsGroup.MiniSlots.LastOrDefault(s => s.Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase));
                        if (occSlot != null) occSlot.Color = new SolidColorBrush(Color.FromRgb(241, 245, 249));
                        int newOcc = nearestRack.Occupied - 1;
                        wmsGroup.CountText = $"{newOcc}/20 Khay";
                        RecalculateAiPrediction(nearestRack.Id, newOcc);
                        car.CarryingPartName = nearestRack.PartName;
                        AddLog($"📦 [THỦ CÔNG] {car.Id} rút khay [{nearestRack.PartName}] từ {nearestRack.Id}.");
                    }
                }
                return;
            }

            AddLog($"⚠️ [THỦ CÔNG] {car.Id} không ở gần Kho Ngoài hoặc Kệ hàng!");
        }

        public void BtnManualCargo_Click(object sender, RoutedEventArgs e)
        {
            ExecuteManualCargoOperation();
            this.Focus();
        }

        public void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_isManualMode || _isEStopped) return;
            string action = "";
            switch (e.Key)
            {
                case Key.Up: case Key.W: action = "UP"; break;
                case Key.Down: case Key.S: action = "DOWN"; break;
                case Key.Left: case Key.A: action = "LEFT"; break;
                case Key.Right: case Key.D: action = "RIGHT"; break;
                case Key.Space: action = "STOP"; break;
                case Key.E: ExecuteManualCargoOperation(); e.Handled = true; return;
            }

            if (!string.IsNullOrEmpty(action))
            {
                e.Handled = true;
                ExecuteManualMove(action);
            }
        }

        public void BtnManualMove_Click(object sender, RoutedEventArgs e)
        {
            if (!_isManualMode || _isEStopped) return;
            string act = (sender as Button)?.Tag?.ToString() ?? "";
            if (!string.IsNullOrEmpty(act)) ExecuteManualMove(act);
            this.Focus();
        }

        public async void BtnToggleMode_Click(object sender, RoutedEventArgs e)
        {
            if (_isEStopped) { RecoverFromEStop(); return; }

            _isManualMode = !_isManualMode;
            if (_isManualMode)
            {
                TxtCurrentMode.Text = "CHẾ ĐỘ: THỦ CÔNG";
                TxtCurrentMode.Foreground = Brushes.DarkOrange;
                BtnToggleMode.Content = "TRẢ VỀ TỰ ĐỘNG";
                AddLog($"Chuyển {_selectedAgvId} sang THỦ CÔNG.");
                this.Focus();
            }
            else
            {
                TxtCurrentMode.Text = "CHẾ ĐỘ: TỰ ĐỘNG";
                TxtCurrentMode.Foreground = Brushes.Green;
                BtnToggleMode.Content = "LÁI THỦ CÔNG";

                if (_agvs.ContainsKey(_selectedAgvId))
                {
                    ResumePatrolClockwise(_agvs[_selectedAgvId]);
                    AddLog($"🔄 {_selectedAgvId} đã trở về luồng tự động 1 chiều!");
                }
            }

            await SendMqttCommandAsync(_selectedAgvId, _isManualMode ? "MODE_MANUAL" : "MODE_AUTO");
        }

        private async void AiMissionDispatchLoop(object? sender, EventArgs e)
        {
            if (_isEStopped || _isManualMode) return;

            bool isTopDepotLocked = _agvs.Values.Any(a => a.Zone == "Zone_Top" && (
                a.MissionStatus == "Going_To_Depot" || a.MissionStatus == "Loading_At_Depot" ||
                a.MissionStatus == "Returning_Cargo_To_Depot" || a.MissionStatus == "Unloading_At_Depot" ||
                a.MissionStatus == "Exiting_Depot" || a.MissionStatus == "Going_To_Charger" || a.MissionStatus == "Charging"));

            bool isBottomDepotLocked = _agvs.Values.Any(a => a.Zone == "Zone_Bottom" && (
                a.MissionStatus == "Going_To_Depot" || a.MissionStatus == "Loading_At_Depot" ||
                a.MissionStatus == "Returning_Cargo_To_Depot" || a.MissionStatus == "Unloading_At_Depot" ||
                a.MissionStatus == "Exiting_Depot" || a.MissionStatus == "Going_To_Charger" || a.MissionStatus == "Charging"));

            // 1. TỰ ĐỘNG ĐIỀU PHỐI VỀ TRẠM SẠC KHI PIN YẾU (<= 25%)
            foreach (var car in _agvs.Values)
            {
                if (car.BatteryLevel <= 25.0 && !car.IsCharging && car.MissionStatus == "Patrolling" &&
                    car.ActiveWaypoints.Count == 0 && string.IsNullOrEmpty(car.CarryingPartName))
                {
                    bool isZoneDepotLocked = car.Zone == "Zone_Bottom" ? isBottomDepotLocked : isTopDepotLocked;
                    if (!isZoneDepotLocked)
                    {
                        car.MissionStatus = "Going_To_Charger";
                        car.AssignedRackId = "";
                        car.DestinationText = "Trạm sạc ⚡";
                        car.ActiveWaypoints = BuildPathToCharger(car);

                        if (car.Zone == "Zone_Bottom") isBottomDepotLocked = true;
                        else isTopDepotLocked = true;

                        AddLog($"🔋 [PIN YẾU] {car.Id} (Còn {Math.Round(car.BatteryLevel)}%) ➔ Tự động về Trạm Sạc!");
                        _ = SendMqttCommandAsync(car.Id, "GOTO_CHARGER");
                    }
                }
            }

            if (_isExecutingQueue && _orderQueue.Count > 0)
            {
                for (int i = _orderQueue.Count - 1; i >= 0; i--)
                {
                    var ord = _orderQueue[i];
                    var rCard = _rackCards.FirstOrDefault(r => r.Id == ord.RackId);
                    if (rCard != null && rCard.Occupied == ord.TargetQuantity)
                    {
                        bool anyCarEnRoute = _agvs.Values.Any(a => a.AssignedRackId == ord.RackId);
                        if (!anyCarEnRoute)
                        {
                            _orderQueue.RemoveAt(i);
                            UpdateOrderQueueUi();
                            AddLog($"🎉 LỆNH HOÀN THÀNH: {ord.RackId} đạt đúng {ord.TargetQuantity}/20 khay!");
                        }
                    }
                }

                if (_orderQueue.Count == 0)
                {
                    _isExecutingQueue = false;
                    UpdateOrderQueueUi();
                    AddLog("✅ ĐÃ HOÀN THÀNH TẤT CẢ LỆNH TRONG HÀNG ĐỢI!");
                    return;
                }

                foreach (var order in _orderQueue.ToList())
                {
                    var rack = _rackCards.FirstOrDefault(r => r.Id == order.RackId);
                    if (rack == null || rack.Occupied == order.TargetQuantity) continue;

                    bool isRackBeingHandled = _agvs.Values.Any(a => a.AssignedRackId == rack.Id);
                    if (isRackBeingHandled) continue;

                    string targetZone = int.Parse(rack.Id.Replace("RACK-", "")) <= 6 ? "Zone_Top" : "Zone_Bottom";
                    bool isZoneDepotLocked = targetZone == "Zone_Top" ? isTopDepotLocked : isBottomDepotLocked;

                    var availableCars = _agvs.Values
                        .Where(a => a.Zone == targetZone && a.MissionStatus == "Patrolling" && a.ActiveWaypoints.Count == 0)
                        .ToList();

                    if (availableCars.Any())
                    {
                        Point depotInGate = targetZone == "Zone_Top" ? DEPOT_IN_TOP : DEPOT_IN_BOTTOM;
                        var bestCar = availableCars
                            .OrderBy(c => Math.Abs(c.X - depotInGate.X) + Math.Abs(c.Y - depotInGate.Y))
                            .First();

                        if (rack.Occupied < order.TargetQuantity && !isZoneDepotLocked)
                        {
                            bestCar.AssignedRackId = rack.Id;
                            bestCar.TargetAction = "ADD";
                            bestCar.CarryingPartName = "";
                            bestCar.MissionStatus = "Going_To_Depot";
                            bestCar.DestinationText = "Vào Kho Depot";
                            bestCar.ActiveWaypoints = BuildPathToDepot(bestCar);

                            if (targetZone == "Zone_Top") isTopDepotLocked = true;
                            else isBottomDepotLocked = true;

                            AddLog($"FIFO NẠP THÊM [{targetZone}]: {bestCar.Id} đi vào làn [VÀO KHO].");
                            await SendMqttCommandAsync(bestCar.Id, "GOTO_DEPOT");
                        }
                        else if (rack.Occupied > order.TargetQuantity)
                        {
                            bestCar.AssignedRackId = rack.Id;
                            bestCar.TargetAction = "REMOVE";
                            bestCar.CarryingPartName = "";
                            bestCar.MissionStatus = "Going_To_Pick_Rack";
                            bestCar.DestinationText = $"Rút hàng {rack.Id}";
                            bestCar.ActiveWaypoints = BuildClockwisePath(bestCar, rack.StopPointOnTrack);

                            AddLog($"FIFO HẠ BỚT [{targetZone}]: {bestCar.Id} đi tới {rack.Id} rút 1 khay.");
                            await SendMqttCommandAsync(bestCar.Id, "GOTO_RACK_PICK");
                        }
                    }
                }
            }
        }

        private void RenderLoop(object? sender, EventArgs e)
        {
            var now = DateTime.Now;
            double dt = (now - _lastTick).TotalSeconds;
            _lastTick = now;
            if (dt <= 0 || dt > 0.1) dt = 0.016;

            var keys = _agvs.Keys.ToList();

            foreach (var id in keys)
            {
                var car = _agvs[id];
                if ((_isManualMode && id == _selectedAgvId) || _isEStopped) continue;

                // TIÊU HAO PIN KHI DI CHUYỂN HOẶC NẠP PIN KHI Ở TRẠM SẠC
                if (car.MissionStatus == "Charging")
                {
                    car.CurrentSpeed = 0;
                    car.IsCharging = true;
                    car.BatteryLevel = Math.Min(100.0, car.BatteryLevel + 6.0 * dt);
                    if (car.BatteryLevel >= 100.0)
                    {
                        car.BatteryLevel = 100.0;
                        car.IsCharging = false;
                        AddLog($"🔋 [TRẠM SẠC] {car.Id} đã sạc đầy 100% ➔ Rời trạm sạc tiếp tục tuần tra.");
                        ResumePatrolFromCharger(car);
                    }
                    continue;
                }
                else if (car.CurrentSpeed > 0 && !car.IsCharging)
                {
                    car.BatteryLevel = Math.Max(5.0, car.BatteryLevel - 0.25 * dt);
                }

                if (car.MissionStatus == "Loading_At_Depot" || 
                    car.MissionStatus == "Dropping_At_Rack" ||
                    car.MissionStatus == "Picking_At_Rack" ||
                    car.MissionStatus == "Unloading_At_Depot")
                {
                    car.CurrentSpeed = 0;
                    car.OperationTimer -= dt;
                    if (car.OperationTimer <= 0)
                    {
                        OnOperationTimerFinished(car);
                    }
                    continue;
                }

                // CHỈ PHANH KHI CÓ VẬT CẢN THỰC SỰ NẰM PHÍA TRƯỚC HƯỚNG TIẾN
                bool mustYield = CheckForwardObstacleBrake(car, keys, dt);
                if (mustYield)
                {
                    car.CurrentSpeed = 0;
                    continue;
                }
                else
                {
                    car.CurrentSpeed = BASE_SPEED;
                }

                if (car.ActiveWaypoints.Count > 0)
                {
                    Point targetNode = car.ActiveWaypoints[0];
                    MoveCarLinear(car, targetNode, car.CurrentSpeed * dt);

                    double dist = Math.Sqrt(Math.Pow(targetNode.X - car.X, 2) + Math.Pow(targetNode.Y - car.Y, 2));
                    if (dist < 1.0)
                    {
                        car.X = targetNode.X;
                        car.Y = targetNode.Y;
                        car.ActiveWaypoints.RemoveAt(0);

                        if (car.ActiveWaypoints.Count == 0)
                        {
                            OnReachedWaypointDestination(car);
                        }
                    }
                    continue;
                }

                if (car.MissionStatus == "Patrolling")
                {
                    Point targetPatrol = car.PatrolNodes[car.CurrentPatrolIndex];
                    MoveCarLinear(car, targetPatrol, car.CurrentSpeed * dt);

                    double dist = Math.Sqrt(Math.Pow(targetPatrol.X - car.X, 2) + Math.Pow(targetPatrol.Y - car.Y, 2));
                    if (dist < 1.0)
                    {
                        car.X = targetPatrol.X;
                        car.Y = targetPatrol.Y;
                        car.CurrentPatrolIndex = (car.CurrentPatrolIndex + 1) % car.PatrolNodes.Length;
                    }
                }
            }

            DrawHmiWorld();
            UpdateAgvTelemetryUi();
        }

        private void MoveCarLinear(AgvHmiEntity car, Point target, double step)
        {
            double dx = target.X - car.X;
            double dy = target.Y - car.Y;

            if (Math.Abs(dx) > 0.5)
            {
                double move = Math.Sign(dx) * Math.Min(step, Math.Abs(dx));
                car.X += move;
                car.Heading = dx > 0 ? "RIGHT" : "LEFT";
            }
            else if (Math.Abs(dy) > 0.5)
            {
                double move = Math.Sign(dy) * Math.Min(step, Math.Abs(dy));
                car.Y += move;
                car.Heading = dy > 0 ? "DOWN" : "UP";
            }
        }

        private void OnReachedWaypointDestination(AgvHmiEntity car)
        {
            if (car.MissionStatus == "Going_To_Depot")
            {
                car.CurrentSpeed = 0;
                car.MissionStatus = "Loading_At_Depot";
                car.OperationTimer = 1.6;
                car.TotalOperationTimer = 1.6;
                car.DestinationText = "Bốc hàng Depot";

                var targetRack = _rackCards.FirstOrDefault(r => r.Id == car.AssignedRackId);
                string partName = targetRack != null ? targetRack.PartName : "Linh kiện";
                AddLog($"📦 [KHO NGOÀI] {car.Id} đang bốc khay [{partName}] tại làn vào kho...");
                if (!string.IsNullOrEmpty(car.ActiveOrderId))
                {
                    UpdateLogisticsOrderStatus(car.ActiveOrderId, $"Đang bốc [{partName}] tại Cổng Vào...");
                    AddLogisticsLog($"📦 [{car.ActiveOrderId}] {car.Id} đã đến Cổng Đầu Vào (Depot In), bắt đầu bốc khay [{partName}]...");
                }
            }
            else if (car.MissionStatus == "Carrying_To_Rack")
            {
                var targetRack = _rackCards.FirstOrDefault(r => r.Id == car.AssignedRackId);
                if (targetRack != null)
                {
                    car.X = targetRack.StopPointOnTrack.X;
                    car.Y = targetRack.StopPointOnTrack.Y;
                    car.CurrentSpeed = 0;
                    car.MissionStatus = "Dropping_At_Rack";
                    car.OperationTimer = 1.6;
                    car.TotalOperationTimer = 1.6;
                    car.DestinationText = targetRack.Id;
                    targetRack.RestStatus = $"⏳ Đang nạp [{car.CarryingPartName}]...";
                    targetRack.RestStatusColor = Brushes.MediumVioletRed;
                    AddLog($"🛑 [KỆ HÀNG] {car.Id} dừng tại {targetRack.Id}: Đang nạp khay...");
                    if (!string.IsNullOrEmpty(car.ActiveOrderId))
                    {
                        UpdateLogisticsOrderStatus(car.ActiveOrderId, $"Đang nạp vào kệ {targetRack.Id}...");
                        AddLogisticsLog($"📍 [{car.ActiveOrderId}] {car.Id} đã tới kệ {targetRack.Id}, bắt đầu hạ nạp khay [{car.CarryingPartName}]...");
                    }
                }
            }
            else if (car.MissionStatus == "Going_To_Pick_Rack")
            {
                var targetRack = _rackCards.FirstOrDefault(r => r.Id == car.AssignedRackId);
                if (targetRack != null)
                {
                    car.X = targetRack.StopPointOnTrack.X;
                    car.Y = targetRack.StopPointOnTrack.Y;
                    car.CurrentSpeed = 0;
                    car.MissionStatus = "Picking_At_Rack";
                    car.OperationTimer = 1.6;
                    car.TotalOperationTimer = 1.6;
                    car.DestinationText = targetRack.Id;
                    targetRack.RestStatus = $"⏳ Đang rút bớt khay [{targetRack.PartName}]...";
                    targetRack.RestStatusColor = Brushes.DarkOrange;
                    AddLog($"🛑 [KỆ HÀNG] {car.Id} dừng tại {targetRack.Id}: Đang rút bớt 1 khay...");
                    if (!string.IsNullOrEmpty(car.ActiveOrderId))
                    {
                        UpdateLogisticsOrderStatus(car.ActiveOrderId, $"Đang rút khay từ {targetRack.Id}...");
                        AddLogisticsLog($"📍 [{car.ActiveOrderId}] {car.Id} đã tới kệ {targetRack.Id}, bắt đầu nâng rút khay [{targetRack.PartName}]...");
                    }
                }
            }
            else if (car.MissionStatus == "Returning_Cargo_To_Depot")
            {
                car.CurrentSpeed = 0;
                car.MissionStatus = "Unloading_At_Depot";
                car.OperationTimer = 1.6;
                car.TotalOperationTimer = 1.6;
                car.DestinationText = "Dỡ trả Depot";
                AddLog($"📦 [KHO NGOÀI] {car.Id} đang dỡ khay [{car.CarryingPartName}] trả lại kho...");
                if (!string.IsNullOrEmpty(car.ActiveOrderId))
                {
                    UpdateLogisticsOrderStatus(car.ActiveOrderId, $"Đang dỡ trả hàng tại Cổng Ra...");
                    AddLogisticsLog($"🚚 [{car.ActiveOrderId}] {car.Id} đã về tới Cổng Đầu Ra (Depot Out), đang hạ trả khay [{car.CarryingPartName}]...");
                }
            }
            else if (car.MissionStatus == "Going_To_Charger")
            {
                car.CurrentSpeed = 0;
                car.MissionStatus = "Charging";
                car.IsCharging = true;
                car.DestinationText = "Trạm sạc ⚡";
                AddLog($"⚡ [TRẠM SẠC] {car.Id} đã vào dock sạc tự động!");
            }
            else if (car.MissionStatus == "Exiting_Depot")
            {
                car.MissionStatus = "Patrolling";
                car.DestinationText = "Tuần tra";
                if (car.Zone == "Zone_Top" || car.Zone == "Zone_Bottom")
                {
                    var loop = car.PatrolNodes.ToList();
                    car.CurrentPatrolIndex = GetForwardNodeIndex(new Point(car.X, car.Y), loop);
                    Point nextTarget = car.PatrolNodes[car.CurrentPatrolIndex];
                    double dx = nextTarget.X - car.X;
                    double dy = nextTarget.Y - car.Y;
                    car.Heading = Math.Abs(dx) >= Math.Abs(dy) ? (dx > 0 ? "RIGHT" : "LEFT") : (dy > 0 ? "DOWN" : "UP");
                }
            }
        }

        private void OnOperationTimerFinished(AgvHmiEntity car)
        {
            if (car.MissionStatus == "Loading_At_Depot")
            {
                var targetRack = _rackCards.FirstOrDefault(r => r.Id == car.AssignedRackId);
                if (targetRack != null)
                {
                    car.CarryingPartName = targetRack.PartName;
                    car.MissionStatus = "Carrying_To_Rack";
                    car.DestinationText = targetRack.Id;
                    car.ActiveWaypoints = BuildPathFromDepotToRack(car, targetRack.StopPointOnTrack);
                    AddLog($"🚚 {car.Id} bốc xong ➔ Đi ra qua làn [RA KHO] đến {targetRack.Id}...");
                    if (!string.IsNullOrEmpty(car.ActiveOrderId))
                    {
                        UpdateLogisticsOrderStatus(car.ActiveOrderId, $"Đang chở hàng đến {targetRack.Id}...");
                        AddLogisticsLog($"🚀 [{car.ActiveOrderId}] {car.Id} bốc xong kiện hàng, bắt đầu di chuyển trên tuyến đường đến kệ {targetRack.Id}...");
                    }
                }
            }
            else if (car.MissionStatus == "Dropping_At_Rack")
            {
                var targetRack = _rackCards.FirstOrDefault(r => r.Id == car.AssignedRackId);
                if (targetRack != null)
                {
                    var wmsGroup = _wmsGroups.FirstOrDefault(g => g.RackId == targetRack.Id);
                    if (targetRack.Occupied < 20 && wmsGroup != null)
                    {
                        var emptySlot = wmsGroup.MiniSlots.FirstOrDefault(s => !s.Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase));
                        if (emptySlot != null) emptySlot.Color = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                        int newOcc = targetRack.Occupied + 1;
                        wmsGroup.CountText = $"{newOcc}/20 Khay";
                        RecalculateAiPrediction(targetRack.Id, newOcc);
                        AddLog($"✅ NẠP XONG: {car.Id} nạp khay vào {targetRack.Id} (Tồn mới: {newOcc}/20).");
                    }
                    targetRack.LastServicedTime = DateTime.Now;
                    targetRack.RestSecondsRemaining = targetRack.TargetRestSeconds;
                }

                if (!string.IsNullOrEmpty(car.ActiveOrderId))
                {
                    UpdateLogisticsOrderStatus(car.ActiveOrderId, "✅ Hoàn tất nhập kho");
                    AddLogisticsLog($"🎉 [{car.ActiveOrderId}] HOÀN TẤT NHẬN HÀNG: {car.Id} đã nạp thành công linh kiện [{targetRack?.PartName ?? "Khay"}] vào {targetRack?.Id}. Tuyến đường kết thúc.");
                    car.ActiveOrderId = string.Empty;
                    car.ActiveOrderType = string.Empty;
                    car.PlannedFullRoute.Clear();
                }

                car.DestinationText = "Tuần tra";
                ResumePatrolClockwise(car);
                AddLog($"🔄 {car.Id} cất hàng xong ➔ Tiếp tục tuần tra xuôi chiều kim đồng hồ.");
            }
            else if (car.MissionStatus == "Picking_At_Rack")
            {
                var targetRack = _rackCards.FirstOrDefault(r => r.Id == car.AssignedRackId);
                if (targetRack != null)
                {
                    var wmsGroup = _wmsGroups.FirstOrDefault(g => g.RackId == targetRack.Id);
                    if (targetRack.Occupied > 0 && wmsGroup != null)
                    {
                        var occSlot = wmsGroup.MiniSlots.LastOrDefault(s => s.Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase));
                        if (occSlot != null) occSlot.Color = new SolidColorBrush(Color.FromRgb(241, 245, 249));
                        int newOcc = targetRack.Occupied - 1;
                        wmsGroup.CountText = $"{newOcc}/20 Khay";
                        RecalculateAiPrediction(targetRack.Id, newOcc);
                        car.CarryingPartName = targetRack.PartName;
                        AddLog($"📦 RÚT XONG: {car.Id} rút 1 khay từ {targetRack.Id} ➔ Về Kho Ngoài qua làn [VÀO KHO].");
                    }
                    targetRack.LastServicedTime = DateTime.Now;
                    targetRack.RestSecondsRemaining = targetRack.TargetRestSeconds;
                }

                car.MissionStatus = "Returning_Cargo_To_Depot";
                car.DestinationText = "Kho Depot";
                car.ActiveWaypoints = BuildPathToDepot(car);

                if (!string.IsNullOrEmpty(car.ActiveOrderId))
                {
                    UpdateLogisticsOrderStatus(car.ActiveOrderId, "Đang mang hàng về Cổng Ra...");
                    AddLogisticsLog($"🚀 [{car.ActiveOrderId}] {car.Id} đã rút xong khay [{car.CarryingPartName}], đang di chuyển về Cổng Đầu Ra (Depot Out)...");
                }
            }
            else if (car.MissionStatus == "Unloading_At_Depot")
            {
                if (!string.IsNullOrEmpty(car.ActiveOrderId))
                {
                    UpdateLogisticsOrderStatus(car.ActiveOrderId, "✅ Hoàn tất xuất kho");
                    AddLogisticsLog($"🎉 [{car.ActiveOrderId}] HOÀN TẤT TRẢ HÀNG: {car.Id} đã trả khay [{car.CarryingPartName}] tại Cổng Đầu Ra thành công. Tuyến đường kết thúc.");
                    car.ActiveOrderId = string.Empty;
                    car.ActiveOrderType = string.Empty;
                    car.PlannedFullRoute.Clear();
                }

                car.DestinationText = "Tuần tra";
                AddLog($"✅ HOÀN TẤT: {car.Id} đã trả khay về Kho Ngoài ➔ Ra kho theo chiều quy định.");
                ResumePatrolClockwise(car);
            }
        }

        // =========================================================================
        // THUẬT TOÁN PHANH TIỀN PHƯƠNG & GIÁM SÁT VẬT CẢN / KẸT XE
        // =========================================================================
        private bool CheckForwardObstacleBrake(AgvHmiEntity car, List<string> keys, double dt)
        {
            string? blockingCarId = null;

            foreach (var otherId in keys)
            {
                if (otherId == car.Id) continue;
                var other = _agvs[otherId];

                // Nếu 2 xe đang ở 2 cổng Depot khác nhau -> Cho phép chạy song song
                if (Math.Abs(car.X - 40) < 5 && Math.Abs(other.X - 40) < 5 && Math.Abs(car.Y - other.Y) > 50) continue;

                double dx = other.X - car.X;
                double dy = other.Y - car.Y;

                // QUY TẮC BẮT BUỘC: CHỈ PHANH KHI XE KIA Ở ĐÚNG PHÍA TRƯỚC MẶT THEO HƯỚNG XE TIẾN
                bool isObstacleDirectlyAhead = false;
                switch (car.Heading)
                {
                    case "RIGHT":
                        // Xe kia phải nằm cùng ray ngang (|dy| <= 16) và ở PHÍA TRƯỚC bên phải (0 < dx <= 55)
                        if (dx > 0 && dx <= 55.0 && Math.Abs(dy) <= 16.0) isObstacleDirectlyAhead = true;
                        break;
                    case "LEFT":
                        // Xe kia phải nằm cùng ray ngang (|dy| <= 16) và ở PHÍA TRƯỚC bên trái (dx < 0 và |dx| <= 55)
                        if (dx < 0 && dx >= -55.0 && Math.Abs(dy) <= 16.0) isObstacleDirectlyAhead = true;
                        break;
                    case "DOWN":
                        // Xe kia phải nằm cùng ray dọc (|dx| <= 16) và ở PHÍA TRƯỚC bên dưới (0 < dy <= 55)
                        if (dy > 0 && dy <= 55.0 && Math.Abs(dx) <= 16.0) isObstacleDirectlyAhead = true;
                        break;
                    case "UP":
                        // Xe kia phải nằm cùng ray dọc (|dx| <= 16) và ở PHÍA TRƯỚC bên trên (dy < 0 và |dy| <= 55)
                        if (dy < 0 && dy >= -55.0 && Math.Abs(dx) <= 16.0) isObstacleDirectlyAhead = true;
                        break;
                }

                if (isObstacleDirectlyAhead)
                {
                    blockingCarId = otherId;
                    break;
                }

                // Kiểm soát điểm nhập làn từ Kho Ngoài (X=40 muốn vào X=130):
                bool isCarExitingDepot = (car.X < 125 && (Math.Abs(car.Y - 60) < 10 || Math.Abs(car.Y - 360) < 10));
                bool isOtherPassingJunction = (Math.Abs(other.X - 130) < 18 && (car.Y - other.Y) > 0 && (car.Y - other.Y) <= 55.0 && other.Heading == "UP");
                if (isCarExitingDepot && isOtherPassingJunction)
                {
                    blockingCarId = otherId;
                    break;
                }
            }

            if (blockingCarId != null)
            {
                car.BlockedByAgvId = blockingCarId;
                car.BlockedDuration += dt;
                if (car.BlockedDuration >= 5.0 && ((int)(car.BlockedDuration * 10) % 30 == 0))
                {
                    AddLog($"⚠️ [KẸT ĐƯỜNG] {car.Id} đang bị {blockingCarId} chặn đường {Math.Round(car.BlockedDuration, 1)}s!");
                }
                return true;
            }
            else
            {
                car.BlockedByAgvId = null;
                car.BlockedDuration = 0;
                return false;
            }
        }

        private void SwitchSubTab(string tab)
        {
            if (tab == "RACKS")
            {
                PanelRacksView.Visibility = Visibility.Visible;
                PanelAgvsView.Visibility = Visibility.Collapsed;
                BtnSubTabRacks.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
                BtnSubTabRacks.Foreground = Brushes.White;
                BtnSubTabRacks.FontWeight = FontWeights.ExtraBold;
                BtnSubTabAgvs.Background = new SolidColorBrush(Color.FromRgb(241, 245, 249));
                BtnSubTabAgvs.Foreground = new SolidColorBrush(Color.FromRgb(71, 85, 105));
                BtnSubTabAgvs.FontWeight = FontWeights.Bold;
                TxtSubTabStatus.Text = "KỆ WMS ONLINE";
            }
            else
            {
                PanelRacksView.Visibility = Visibility.Collapsed;
                PanelAgvsView.Visibility = Visibility.Visible;
                BtnSubTabAgvs.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
                BtnSubTabAgvs.Foreground = Brushes.White;
                BtnSubTabAgvs.FontWeight = FontWeights.ExtraBold;
                BtnSubTabRacks.Background = new SolidColorBrush(Color.FromRgb(241, 245, 249));
                BtnSubTabRacks.Foreground = new SolidColorBrush(Color.FromRgb(71, 85, 105));
                BtnSubTabRacks.FontWeight = FontWeights.Bold;
                TxtSubTabStatus.Text = "FLEET TELEMETRY 5 AGV";
            }
        }

        public void AgvCard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement el && el.Tag != null)
            {
                string agvId = el.Tag.ToString()!;
                _selectedAgvId = agvId;
                AddLog($"[HMI] Đang chọn giám sát điều khiển {agvId}.");

                BtnAgv1.Background = BtnAgv2.Background = BtnAgv3.Background = BtnAgv4.Background = BtnAgv5.Background = Brushes.White;
                BtnAgv1.Foreground = BtnAgv2.Foreground = BtnAgv3.Foreground = BtnAgv4.Foreground = BtnAgv5.Foreground = Brushes.Black;

                Button? targetBtn = _selectedAgvId switch
                {
                    "AGV-01" => BtnAgv1,
                    "AGV-02" => BtnAgv2,
                    "AGV-03" => BtnAgv3,
                    "AGV-04" => BtnAgv4,
                    "AGV-05" => BtnAgv5,
                    _ => null
                };
                if (targetBtn != null)
                {
                    targetBtn.Background = Brushes.Black;
                    targetBtn.Foreground = Brushes.White;
                }
                this.Focus();
            }
        }

        private void UpdateAgvTelemetryUi()
        {
            foreach (var car in _agvs.Values)
            {
                var model = _agvTelemetryCards.FirstOrDefault(m => m.Id == car.Id);
                if (model == null)
                {
                    model = new AgvTelemetryModel { Id = car.Id, Zone = car.Zone };
                    _agvTelemetryCards.Add(model);
                }

                model.Battery = Math.Round(car.BatteryLevel, 1);
                string batIcon = car.IsCharging ? "⚡" : (car.BatteryLevel > 50 ? "🔋" : (car.BatteryLevel > 20 ? "🪫" : "⚠️"));
                model.BatteryText = $"{batIcon} {Math.Round(car.BatteryLevel)}%";
                model.BatteryColor = car.BatteryLevel > 50 ? Brushes.ForestGreen :
                                    (car.BatteryLevel > 20 ? Brushes.DarkOrange : Brushes.Crimson);

                if (!string.IsNullOrEmpty(car.BlockedByAgvId))
                {
                    model.Status = $"⚠️ DỪNG CHỜ {car.BlockedByAgvId}";
                    model.StatusColor = Brushes.Crimson;
                    model.CardBorderBrush = Brushes.Red;
                    model.BlockedAlert = $"Bị cản {Math.Round(car.BlockedDuration, 1)}s";
                }
                else if (car.IsCharging)
                {
                    model.Status = "⚡ ĐANG SẠC PIN NHANH";
                    model.StatusColor = Brushes.Goldenrod;
                    model.CardBorderBrush = Brushes.Gold;
                    model.BlockedAlert = "";
                }
                else if (car.OperationTimer > 0)
                {
                    double progress = Math.Clamp(1.0 - (car.OperationTimer / Math.Max(0.1, car.TotalOperationTimer)), 0.0, 1.0);
                    model.Status = $"⏳ BỐC/DỠ ({(int)(progress * 100)}%)";
                    model.StatusColor = Brushes.MediumOrchid;
                    model.CardBorderBrush = Brushes.MediumOrchid;
                    model.BlockedAlert = "";
                }
                else if (car.MissionStatus == "Carrying_To_Rack")
                {
                    model.Status = $"🚚 GIAO ĐẾN {car.AssignedRackId}";
                    model.StatusColor = Brushes.DodgerBlue;
                    model.CardBorderBrush = Brushes.LightSkyBlue;
                    model.BlockedAlert = "";
                }
                else if (car.MissionStatus == "Going_To_Depot")
                {
                    model.Status = "📦 ĐI VÀO KHO NGOÀI";
                    model.StatusColor = Brushes.Teal;
                    model.CardBorderBrush = Brushes.CadetBlue;
                    model.BlockedAlert = "";
                }
                else if (car.MissionStatus == "Going_To_Pick_Rack")
                {
                    model.Status = $"📦 ĐI LẤY KHAY {car.AssignedRackId}";
                    model.StatusColor = Brushes.OrangeRed;
                    model.CardBorderBrush = Brushes.Orange;
                    model.BlockedAlert = "";
                }
                else if (car.MissionStatus == "Returning_Cargo_To_Depot")
                {
                    model.Status = "📦 TRẢ KHAY VỀ DEPOT";
                    model.StatusColor = Brushes.SeaGreen;
                    model.CardBorderBrush = Brushes.MediumSeaGreen;
                    model.BlockedAlert = "";
                }
                else if (car.MissionStatus == "Going_To_Charger")
                {
                    model.Status = "⚡ ĐANG VỀ TRẠM SẠC";
                    model.StatusColor = Brushes.Goldenrod;
                    model.CardBorderBrush = Brushes.Gold;
                    model.BlockedAlert = "";
                }
                else
                {
                    model.Status = "🔄 ĐANG TUẦN TRA XUÔI";
                    model.StatusColor = Brushes.ForestGreen;
                    model.CardBorderBrush = Brushes.LightSlateGray;
                    model.BlockedAlert = "";
                }

                model.DestinationText = string.IsNullOrEmpty(car.DestinationText) ? "🎯 Tuần tra" : $"🎯 {car.DestinationText}";
                model.Cargo = string.IsNullOrEmpty(car.CarryingPartName) ? "Hàng: [Trống]" : $"📦 1x {car.CarryingPartName}";
            }
        }

        private void InitFleetRoutes()
        {
            var topNodes = new Point[] 
            { 
                new(130, 60), new(310, 60), new(490, 60), new(670, 60), 
                new(670, 160), new(490, 160), new(310, 160), new(130, 160) 
            };

            var bottomNodes = new Point[] 
            { 
                new(130, 360), new(310, 360), new(490, 360), new(670, 360), 
                new(670, 460), new(490, 460), new(310, 460), new(130, 460) 
            };

            var centerNodes = new Point[] 
            { 
                new(130, 260), new(310, 260), new(490, 260), new(670, 260),
                new(490, 260), new(310, 260) 
            };

            RegisterAgv("AGV-01", "Zone_Top", topNodes, 0, Brushes.Gold);       // Node 0: (130, 60)
            RegisterAgv("AGV-02", "Zone_Top", topNodes, 4, Brushes.Goldenrod);  // Node 4: (670, 160)

            RegisterAgv("AGV-04", "Zone_Bottom", bottomNodes, 0, Brushes.DeepSkyBlue); // Node 0: (130, 360)
            RegisterAgv("AGV-05", "Zone_Bottom", bottomNodes, 4, Brushes.DarkCyan);    // Node 4: (670, 460)

            RegisterAgv("AGV-03", "Zone_Center", centerNodes, 1, Brushes.MediumOrchid);
        }

        private void RegisterAgv(string id, string zone, Point[] patrolNodes, int startIndex, Brush color)
        {
            double initialBattery = id switch
            {
                "AGV-01" => 92.0,
                "AGV-02" => 84.0,
                "AGV-03" => 76.0,
                "AGV-04" => 88.0,
                "AGV-05" => 68.0,
                _ => 90.0
            };

            _agvs[id] = new AgvHmiEntity
            {
                Id = id,
                Zone = zone,
                PatrolNodes = patrolNodes,
                CurrentPatrolIndex = (startIndex + 1) % patrolNodes.Length,
                X = patrolNodes[startIndex].X,
                Y = patrolNodes[startIndex].Y,
                Color = color,
                BatteryLevel = initialBattery,
                DestinationText = "Tuần tra"
            };

            int nextIdx = (startIndex + 1) % patrolNodes.Length;
            double dx = patrolNodes[nextIdx].X - patrolNodes[startIndex].X;
            double dy = patrolNodes[nextIdx].Y - patrolNodes[startIndex].Y;
            _agvs[id].Heading = Math.Abs(dx) >= Math.Abs(dy) ? (dx > 0 ? "RIGHT" : "LEFT") : (dy > 0 ? "DOWN" : "UP");

            _agvTelemetryCards.Add(new AgvTelemetryModel { Id = id, Zone = zone, Battery = initialBattery });
        }

        private void InitWarehouseData()
        {
            string[] names = {
                "STM32F407", "Sensor E3Z", "Trở 10k 0805", "Nguồn 5V-3A",
                "ESP32-WROOM", "Tụ nhôm 470uF", "Relay 12VDC", "Driver TB6600",
                "Encoder 600P", "Step Motor 57", "IC ULN2003", "Cầu chì 5A"
            };

            Point[] trackStopPoints = {
                new(310, 60),   // Rack 1
                new(490, 60),   // Rack 2
                new(670, 60),   // Rack 3
                new(310, 160),  // Rack 4
                new(490, 160),  // Rack 5
                new(670, 160),  // Rack 6
                new(310, 360),  // Rack 7
                new(490, 360),  // Rack 8
                new(670, 360),  // Rack 9
                new(310, 460),  // Rack 10
                new(490, 460),  // Rack 11
                new(670, 460)   // Rack 12
            };

            _rackCards.Clear();
            _aiMatrixRows.Clear();
            _wmsGroups.Clear();

            int count = 0;
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    count++;
                    string id = $"RACK-{count:00}";
                    string part = names[count - 1];
                    int occ = (count % 3 == 0) ? 18 : ((count % 3 == 1) ? 4 : 11);

                    _rackCards.Add(new RackViewModel
                    {
                        Id = id, PartName = part,
                        Name = $"Kệ {count:00}: {part} ({occ}/20)",
                        Occupied = occ,
                        StopPointOnTrack = trackStopPoints[count - 1]
                    });

                    _aiMatrixRows.Add(new AiMatrixRow
                    {
                        Id = id, PartName = part,
                        SlotDisplay = $"{occ} / 20",
                        OccupancyRate = $"{(occ * 100 / 20)}%"
                    });

                    var wmsGroup = new WmsRackGroup
                    {
                        RackId = id, HeaderText = $"{id} - {part}", CountText = $"{occ}/20 Khay"
                    };

                    for (int slotIdx = 0; slotIdx < 20; slotIdx++)
                    {
                        bool isOcc = slotIdx < occ;
                        wmsGroup.MiniSlots.Add(new MiniSlotModel
                        {
                            TagId = $"{id}:{slotIdx}",
                            Color = isOcc ? new SolidColorBrush(Color.FromRgb(22, 163, 74)) : new SolidColorBrush(Color.FromRgb(241, 245, 249))
                        });
                    }
                    _wmsGroups.Add(wmsGroup);

                    RecalculateAiPrediction(id, occ);
                }
            }
        }

        private void DrawHmiWorld()
        {
            HmiCanvas.Children.Clear();

            foreach (var y in TRACK_ROWS)
            {
                var line = new Line { X1 = TRACK_COLS[0], Y1 = y, X2 = TRACK_COLS[^1], Y2 = y, Stroke = Brushes.White, StrokeThickness = 5 };
                HmiCanvas.Children.Add(line);
            }
            foreach (var x in TRACK_COLS)
            {
                var line = new Line { X1 = x, Y1 = TRACK_ROWS[0], X2 = x, Y2 = TRACK_ROWS[^1], Stroke = Brushes.White, StrokeThickness = 5 };
                HmiCanvas.Children.Add(line);
            }

            var spurOutTop = new Line { X1 = 40, Y1 = 60, X2 = 130, Y2 = 60, Stroke = Brushes.LightSkyBlue, StrokeThickness = 4, StrokeDashArray = new DoubleCollection { 3, 2 } };
            var spurInTop = new Line { X1 = 40, Y1 = 160, X2 = 130, Y2 = 160, Stroke = Brushes.LightGreen, StrokeThickness = 4, StrokeDashArray = new DoubleCollection { 3, 2 } };

            var spurOutBottom = new Line { X1 = 40, Y1 = 360, X2 = 130, Y2 = 360, Stroke = Brushes.LightSkyBlue, StrokeThickness = 4, StrokeDashArray = new DoubleCollection { 3, 2 } };
            var spurInBottom = new Line { X1 = 40, Y1 = 460, X2 = 130, Y2 = 460, Stroke = Brushes.LightGreen, StrokeThickness = 4, StrokeDashArray = new DoubleCollection { 3, 2 } };

            HmiCanvas.Children.Add(spurOutTop);
            HmiCanvas.Children.Add(spurInTop);
            HmiCanvas.Children.Add(spurOutBottom);
            HmiCanvas.Children.Add(spurInBottom);

            var depotInnerTop = new Line { X1 = 40, Y1 = 160, X2 = 40, Y2 = 60, Stroke = Brushes.DeepSkyBlue, StrokeThickness = 3, StrokeDashArray = new DoubleCollection { 2, 2 } };
            var depotInnerBottom = new Line { X1 = 40, Y1 = 460, X2 = 40, Y2 = 360, Stroke = Brushes.DeepSkyBlue, StrokeThickness = 3, StrokeDashArray = new DoubleCollection { 2, 2 } };
            HmiCanvas.Children.Add(depotInnerTop);
            HmiCanvas.Children.Add(depotInnerBottom);

            foreach (var x in TRACK_COLS)
            {
                foreach (var y in TRACK_ROWS)
                {
                    var dot = new Ellipse { Width = 8, Height = 8, Fill = Brushes.White };
                    Canvas.SetLeft(dot, x - 4);
                    Canvas.SetTop(dot, y - 4);
                    HmiCanvas.Children.Add(dot);
                }
            }

            var depotBorder = new Rectangle
            {
                Width = 65, Height = 420,
                Fill = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
                Stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                StrokeThickness = 2.5,
                RadiusX = 6, RadiusY = 6
            };
            Canvas.SetLeft(depotBorder, 10);
            Canvas.SetTop(depotBorder, 50);
            HmiCanvas.Children.Add(depotBorder);

            var txtDepotIcon = new TextBlock
            {
                Text = "🏭 KHO NGOÀI\n(DEPOT)\n\n[LÀN RA T]\n  ▲\n[LÀN VÀO T]\n\n\n[LÀN RA D]\n  ▲\n[LÀN VÀO D]",
                FontSize = 8.5, FontWeight = FontWeights.ExtraBold,
                Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                TextAlignment = TextAlignment.Center, Width = 63
            };
            Canvas.SetLeft(txtDepotIcon, 11);
            Canvas.SetTop(txtDepotIcon, 160);
            HmiCanvas.Children.Add(txtDepotIcon);

            // VẼ 2 TRẠM SẠC ĐIỆN DOCKING
            void DrawChargingDock(Point pt, string dockName)
            {
                var dockBox = new Rectangle
                {
                    Width = 48, Height = 22,
                    Fill = new SolidColorBrush(Color.FromArgb(230, 20, 30, 45)),
                    Stroke = new SolidColorBrush(Color.FromRgb(250, 204, 21)),
                    StrokeThickness = 1.5,
                    RadiusX = 4, RadiusY = 4,
                    IsHitTestVisible = false
                };
                Canvas.SetLeft(dockBox, pt.X - 24);
                Canvas.SetTop(dockBox, pt.Y - 11);
                HmiCanvas.Children.Add(dockBox);

                var txtDock = new TextBlock
                {
                    Text = $"⚡ {dockName}",
                    FontSize = 8.0, FontWeight = FontWeights.ExtraBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(250, 204, 21)),
                    TextAlignment = TextAlignment.Center, Width = 48,
                    IsHitTestVisible = false
                };
                Canvas.SetLeft(txtDock, pt.X - 24);
                Canvas.SetTop(txtDock, pt.Y - 5);
                HmiCanvas.Children.Add(txtDock);
            }

            DrawChargingDock(CHARGER_TOP, "SẠC 1");
            DrawChargingDock(CHARGER_BOTTOM, "SẠC 2");

            DrawZoneBorder(new Point(120, 50), 570, 120, Color.FromArgb(70, 234, 179, 8));
            DrawZoneBorder(new Point(120, 350), 570, 120, Color.FromArgb(70, 6, 182, 212));
            DrawZoneBorder(new Point(120, 245), 570, 30, Color.FromArgb(100, 168, 85, 247));

            int count = 0;
            int[] colCenters = { 220, 400, 580 };
            int[] rowCenters = { 110, 210, 310, 410 };

            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    count++;
                    var card = _rackCards[count - 1];

                    Brush fillBrush = card.Occupied >= 16 ? new SolidColorBrush(Color.FromRgb(220, 38, 38)) :
                                     (card.Occupied <= 5 ? new SolidColorBrush(Color.FromRgb(217, 119, 6)) :
                                                           new SolidColorBrush(Color.FromRgb(22, 163, 74)));

                    double rx = colCenters[c] - 70;
                    double ry = rowCenters[r] - 30;

                    var rect = new Rectangle
                    {
                        Width = 140, Height = 60,
                        Fill = fillBrush,
                        Stroke = Brushes.White,
                        StrokeThickness = 1.5,
                        RadiusX = 4, RadiusY = 4,
                        Cursor = Cursors.Hand,
                        Tag = card.Id
                    };
                    rect.MouseDown += (s, ev) => OpenModalForRack(((Rectangle)s).Tag.ToString()!);

                    Canvas.SetLeft(rect, rx);
                    Canvas.SetTop(rect, ry);
                    HmiCanvas.Children.Add(rect);

                    var txtTitle = new TextBlock
                    {
                        Text = card.Id + ": " + card.PartName,
                        FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Brushes.White,
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(txtTitle, rx + 8);
                    Canvas.SetTop(txtTitle, ry + 8);
                    HmiCanvas.Children.Add(txtTitle);

                    var txtSub = new TextBlock
                    {
                        Text = $"Khay: {card.Occupied}/20 | {card.RestStatus}",
                        FontSize = 9.0, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White,
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(txtSub, rx + 8);
                    Canvas.SetTop(txtSub, ry + 28);
                    HmiCanvas.Children.Add(txtSub);

                    var txtTime = new TextBlock
                    {
                        Text = $"PV: {card.LastServicedText}",
                        FontSize = 8.5, Foreground = new SolidColorBrush(Color.FromArgb(180, 255, 255, 255)),
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(txtTime, rx + 8);
                    Canvas.SetTop(txtTime, ry + 44);
                    HmiCanvas.Children.Add(txtTime);
                }
            }

            // VẼ TOÀN BỘ TUYẾN ĐƯỜNG ĐÃ QUY HOẠCH TRƯỚC (PRE-PLANNED FULL ROUTE) & ĐƯỜNG HIỆN TẠI
            foreach (var kvp in _agvs)
            {
                var car = kvp.Value;
                bool isSel = (car.Id == _selectedAgvId);

                // 1. Tuyến đường đầy đủ được vẽ trước (Pre-planned trajectory)
                if (car.PlannedFullRoute.Count > 1)
                {
                    Point pPrev = car.PlannedFullRoute[0];
                    for (int i = 1; i < car.PlannedFullRoute.Count; i++)
                    {
                        Point pCur = car.PlannedFullRoute[i];
                        var fullRouteLine = new Line
                        {
                            X1 = pPrev.X, Y1 = pPrev.Y,
                            X2 = pCur.X, Y2 = pCur.Y,
                            Stroke = new SolidColorBrush(Color.FromArgb(140, 245, 158, 11)), // Màu vàng hổ phách nổi bật
                            StrokeThickness = 3.5,
                            StrokeDashArray = new DoubleCollection { 4, 3 },
                            IsHitTestVisible = false
                        };
                        HmiCanvas.Children.Add(fullRouteLine);
                        pPrev = pCur;
                    }
                }

                // 2. Các điểm chốt Waypoint còn lại đang tiến đến
                if (car.ActiveWaypoints.Count > 0)
                {
                    Point prev = new Point(car.X, car.Y);
                    foreach (var wp in car.ActiveWaypoints)
                    {
                        var routeLine = new Line
                        {
                            X1 = prev.X, Y1 = prev.Y,
                            X2 = wp.X, Y2 = wp.Y,
                            Stroke = isSel ? Brushes.DeepSkyBlue : new SolidColorBrush(Color.FromArgb(200, 56, 189, 248)),
                            StrokeThickness = isSel ? 2.8 : 2.0,
                            StrokeDashArray = new DoubleCollection { 3, 2 },
                            IsHitTestVisible = false
                        };
                        HmiCanvas.Children.Add(routeLine);
                        prev = wp;
                    }

                    var targetMarker = new Ellipse
                    {
                        Width = 16, Height = 16,
                        Stroke = Brushes.Crimson, StrokeThickness = 2.5,
                        Fill = new SolidColorBrush(Color.FromArgb(140, 239, 68, 68)),
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(targetMarker, prev.X - 8);
                    Canvas.SetTop(targetMarker, prev.Y - 8);
                    HmiCanvas.Children.Add(targetMarker);
                }
            }

            // VẼ CHI TIẾT TỪNG XE AGV VÀ CÁC CHỈ SỐ TELEMETRY
            foreach (var kvp in _agvs)
            {
                var car = kvp.Value;
                bool isSel = (car.Id == _selectedAgvId);
                bool hasCargo = !string.IsNullOrEmpty(car.CarryingPartName);
                bool isBlocked = !string.IsNullOrEmpty(car.BlockedByAgvId);
                bool isOperating = car.OperationTimer > 0;

                // 1. Vòng hào quang khi chọn hoặc cảnh báo đỏ nhấp nháy khi bị chặn
                if (isBlocked)
                {
                    var alertHalo = new Ellipse
                    {
                        Width = 38, Height = 38,
                        Stroke = Brushes.Red, StrokeThickness = 2.5,
                        StrokeDashArray = new DoubleCollection { 2, 2 }
                    };
                    Canvas.SetLeft(alertHalo, car.X - 19);
                    Canvas.SetTop(alertHalo, car.Y - 19);
                    HmiCanvas.Children.Add(alertHalo);
                }
                else if (isSel)
                {
                    var halo = new Ellipse { Width = 36, Height = 36, Stroke = Brushes.DeepSkyBlue, StrokeThickness = 2.5 };
                    Canvas.SetLeft(halo, car.X - 18);
                    Canvas.SetTop(halo, car.Y - 18);
                    HmiCanvas.Children.Add(halo);
                }

                // 2. Thân xe AGV
                var agvBody = new Ellipse
                {
                    Width = 26, Height = 26,
                    Fill = car.Color,
                    Stroke = isBlocked ? Brushes.Red : (hasCargo ? Brushes.Gold : Brushes.White),
                    StrokeThickness = isBlocked ? 3.0 : (hasCargo ? 3 : 2)
                };
                Canvas.SetLeft(agvBody, car.X - 13);
                Canvas.SetTop(agvBody, car.Y - 13);
                HmiCanvas.Children.Add(agvBody);

                // Mũi tên hướng tiến
                string arrow = car.Heading switch { "LEFT" => "◀", "DOWN" => "▼", "UP" => "▲", _ => "▶" };
                var txtArrow = new TextBlock { Text = arrow, FontSize = 10, FontWeight = FontWeights.ExtraBold, Foreground = Brushes.Black, IsHitTestVisible = false };
                Canvas.SetLeft(txtArrow, car.X - 4);
                Canvas.SetTop(txtArrow, car.Y - 7);
                HmiCanvas.Children.Add(txtArrow);

                // 3. Thanh Pin Mini (Battery Bar)
                double batPct = Math.Clamp(car.BatteryLevel, 0.0, 100.0);
                Brush batBrush = batPct > 50 ? new SolidColorBrush(Color.FromRgb(34, 197, 94)) :
                                (batPct > 20 ? new SolidColorBrush(Color.FromRgb(234, 179, 8)) :
                                               new SolidColorBrush(Color.FromRgb(239, 68, 68)));

                var batBg = new Rectangle
                {
                    Width = 30, Height = 4,
                    Fill = new SolidColorBrush(Color.FromArgb(180, 15, 23, 42)),
                    Stroke = Brushes.White, StrokeThickness = 0.6,
                    RadiusX = 1, RadiusY = 1
                };
                Canvas.SetLeft(batBg, car.X - 15);
                Canvas.SetTop(batBg, car.Y + 16);
                HmiCanvas.Children.Add(batBg);

                var batFill = new Rectangle
                {
                    Width = Math.Max(1.0, 28 * (batPct / 100.0)), Height = 2.8,
                    Fill = batBrush,
                    RadiusX = 0.8, RadiusY = 0.8
                };
                Canvas.SetLeft(batFill, car.X - 14);
                Canvas.SetTop(batFill, car.Y + 16.6);
                HmiCanvas.Children.Add(batFill);

                string batText = car.IsCharging ? $"⚡{Math.Round(batPct)}%" : $"{Math.Round(batPct)}%";
                var txtBat = new TextBlock
                {
                    Text = batText,
                    FontSize = 7.5, FontWeight = FontWeights.ExtraBold,
                    Foreground = batBrush,
                    TextAlignment = TextAlignment.Center, Width = 36
                };
                Canvas.SetLeft(txtBat, car.X - 18);
                Canvas.SetTop(txtBat, car.Y + 21);
                HmiCanvas.Children.Add(txtBat);

                // 4. Thanh tiến độ bốc / dỡ hàng
                if (isOperating)
                {
                    double progress = Math.Clamp(1.0 - (car.OperationTimer / Math.Max(0.1, car.TotalOperationTimer)), 0.0, 1.0);
                    var opBg = new Rectangle
                    {
                        Width = 32, Height = 4,
                        Fill = new SolidColorBrush(Color.FromArgb(180, 15, 23, 42)),
                        Stroke = Brushes.MediumOrchid, StrokeThickness = 0.6
                    };
                    Canvas.SetLeft(opBg, car.X - 16);
                    Canvas.SetTop(opBg, car.Y - 18);
                    HmiCanvas.Children.Add(opBg);

                    var opFill = new Rectangle
                    {
                        Width = Math.Max(1.0, 30 * progress), Height = 2.8,
                        Fill = Brushes.MediumOrchid
                    };
                    Canvas.SetLeft(opFill, car.X - 15);
                    Canvas.SetTop(opFill, car.Y - 17.4);
                    HmiCanvas.Children.Add(opFill);
                }

                // 5. Nhãn trạng thái / đích đến / vật cản
                string statusLabel;
                Brush labelBrush = Brushes.White;

                if (isBlocked)
                {
                    statusLabel = $"⚠️ Chờ {car.BlockedByAgvId}";
                    labelBrush = new SolidColorBrush(Color.FromRgb(248, 113, 113));
                }
                else if (car.IsCharging)
                {
                    statusLabel = "⚡ Đang sạc";
                    labelBrush = new SolidColorBrush(Color.FromRgb(250, 204, 21));
                }
                else if (isOperating)
                {
                    statusLabel = "⏳ Đang bốc/dỡ";
                    labelBrush = new SolidColorBrush(Color.FromRgb(192, 132, 252));
                }
                else if (hasCargo)
                {
                    statusLabel = $"📦 Đến {car.AssignedRackId}";
                    labelBrush = new SolidColorBrush(Color.FromRgb(253, 224, 71));
                }
                else if (car.ActiveWaypoints.Count > 0)
                {
                    statusLabel = $"➔ {car.DestinationText}";
                    labelBrush = new SolidColorBrush(Color.FromRgb(56, 189, 248));
                }
                else
                {
                    statusLabel = car.MissionStatus;
                }

                string labelText = $"{car.Id}\n[{statusLabel}]";

                var txtId = new TextBlock
                {
                    Text = labelText,
                    FontSize = 8.5, FontWeight = FontWeights.Bold,
                    Foreground = labelBrush,
                    IsHitTestVisible = false,
                    TextAlignment = TextAlignment.Center
                };
                Canvas.SetLeft(txtId, car.X - 45);
                Canvas.SetTop(txtId, car.Y - 35);
                HmiCanvas.Children.Add(txtId);
            }
        }

        private void DrawZoneBorder(Point p, double w, double h, Color col)
        {
            var r = new Rectangle
            {
                Width = w, Height = h,
                Stroke = new SolidColorBrush(col), StrokeThickness = 2.5,
                Fill = new SolidColorBrush(Color.FromArgb(15, col.R, col.G, col.B)),
                IsHitTestVisible = false
            };
            Canvas.SetLeft(r, p.X);
            Canvas.SetTop(r, p.Y);
            HmiCanvas.Children.Add(r);
        }

        public void RackCard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement el && el.Tag != null) OpenModalForRack(el.Tag.ToString()!);
        }

        private void OpenModalForRack(string rackId)
        {
            var group = _wmsGroups.FirstOrDefault(g => g.RackId == rackId);
            var card = _rackCards.FirstOrDefault(c => c.Id == rackId);
            if (group == null || card == null) return;

            _currentModalRackId = rackId;
            TxtModalTitle.Text = $"CHI TIẾT: {card.Name} (20 KHAY)";
            TxtModalDesc.Text = $"Số khay đang chứa: {card.Occupied}/20. Bấm vào ô để điều chỉnh số lượng khay:";

            GridModalSlots.Children.Clear();
            for (int i = 0; i < 20; i++)
            {
                int slotIdx = i;
                bool isOcc = group.MiniSlots[i].Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase);

                var slotBtn = new Button
                {
                    Content = $"Slot #{i + 1:00}\n{(isOcc ? "CHỨA" : "TRỐNG")}",
                    FontSize = 9.5, FontWeight = FontWeights.Bold, Margin = new Thickness(3),
                    Background = isOcc ? new SolidColorBrush(Color.FromRgb(22, 163, 74)) : new SolidColorBrush(Color.FromRgb(241, 245, 249)),
                    Foreground = isOcc ? Brushes.White : Brushes.DimGray,
                    BorderBrush = Brushes.Black, BorderThickness = new Thickness(1.5)
                };

                slotBtn.Click += (s, args) =>
                {
                    ToggleSlotState(rackId, slotIdx);
                    OpenModalForRack(rackId);
                };

                GridModalSlots.Children.Add(slotBtn);
            }

            ModalRackDetail.Visibility = Visibility.Visible;
        }

        public void BtnWmsDirectClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag == null) return;
            string[] parts = btn.Tag.ToString()!.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[1], out int slotIdx))
            {
                ToggleSlotState(parts[0], slotIdx);
            }
        }

        private void ToggleSlotState(string rackId, int slotIdx)
        {
            var group = _wmsGroups.FirstOrDefault(g => g.RackId == rackId);
            if (group == null) return;

            var slot = group.MiniSlots[slotIdx];
            bool currentlyOcc = slot.Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase);

            slot.Color = currentlyOcc ? new SolidColorBrush(Color.FromRgb(241, 245, 249)) : new SolidColorBrush(Color.FromRgb(22, 163, 74));
            int newOcc = group.MiniSlots.Count(s => s.Color.ToString().Contains("16A34A", StringComparison.OrdinalIgnoreCase));
            group.CountText = $"{newOcc}/20 Khay";

            RecalculateAiPrediction(rackId, newOcc);
            AddLog($"WMS: {rackId} - Slot #{slotIdx + 1:00} -> {(currentlyOcc ? "Bỏ khay" : "Thêm khay")} (Tồn mới: {newOcc}/20)");
        }

        public void CloseModal_Click(object sender, RoutedEventArgs e)
        {
            ModalRackDetail.Visibility = Visibility.Collapsed;
        }

        public async void BtnEStop_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEStopped)
            {
                _isEStopped = true;
                _isManualMode = true;
                foreach (var kvp in _agvs) kvp.Value.CurrentSpeed = 0;

                TxtCurrentMode.Text = "E-STOPPED (ĐANG DỪNG)";
                TxtCurrentMode.Foreground = Brushes.Red;
                BtnEStop.Content = "KHÔI PHỤC VẬN HÀNH";
                BtnEStop.Background = Brushes.ForestGreen;
                BtnEStop.BorderBrush = Brushes.DarkGreen;
                AddLog("⚠️ ĐÃ KÍCH HOẠT DỪNG KHẨN CẤP TOÀN HỆ THỐNG!");

                await SendMqttCommandAsync("ALL", "STOP");
            }
            else
            {
                RecoverFromEStop();
            }
        }

        private async void RecoverFromEStop()
        {
            _isEStopped = false;
            _isManualMode = false;
            foreach (var kvp in _agvs) kvp.Value.CurrentSpeed = BASE_SPEED;

            TxtCurrentMode.Text = "CHẾ ĐỘ: TỰ ĐỘNG";
            TxtCurrentMode.Foreground = Brushes.Green;
            BtnToggleMode.Content = "LÁI THỦ CÔNG";
            BtnEStop.Content = "DỪNG KHẨN CẤP";
            BtnEStop.Background = new SolidColorBrush(Color.FromRgb(220, 38, 38));
            BtnEStop.BorderBrush = new SolidColorBrush(Color.FromRgb(185, 28, 28));
            AddLog("✅ HỆ THỐNG ĐÃ KHÔI PHỤC HOẠT ĐỘNG BÌNH THƯỜNG!");

            await SendMqttCommandAsync("ALL", "RESUME");
        }

        public void BtnSelectAgv_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b)
            {
                _selectedAgvId = b.Content.ToString()!;
                AddLog($"Đã chọn xe {_selectedAgvId}");

                BtnAgv1.Background = BtnAgv2.Background = BtnAgv3.Background = BtnAgv4.Background = BtnAgv5.Background = Brushes.White;
                BtnAgv1.Foreground = BtnAgv2.Foreground = BtnAgv3.Foreground = BtnAgv4.Foreground = BtnAgv5.Foreground = Brushes.Black;
                b.Background = Brushes.Black;
                b.Foreground = Brushes.White;

                this.Focus();
            }
        }

        public void BtnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = _csvFilePath, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"File lưu tại:\n{_csvFilePath}\nLỗi: {ex.Message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void SwitchTab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            string tab = btn.Tag?.ToString() ?? "scada";

            TabBtnScada.Background = TabBtnAi.Background = TabBtnWms.Background = TabBtnSecurity.Background = TabBtnLogistics.Background = Brushes.White;
            TabBtnScada.Foreground = TabBtnAi.Foreground = TabBtnWms.Foreground = TabBtnSecurity.Foreground = TabBtnLogistics.Foreground = new SolidColorBrush(Color.FromRgb(71, 85, 105));
            TabBtnScada.BorderBrush = TabBtnAi.BorderBrush = TabBtnWms.BorderBrush = TabBtnSecurity.BorderBrush = TabBtnLogistics.BorderBrush = Brushes.Transparent;
            TabBtnScada.Margin = TabBtnAi.Margin = TabBtnWms.Margin = TabBtnSecurity.Margin = TabBtnLogistics.Margin = new Thickness(0, 0, 4, 0);

            btn.Background = new SolidColorBrush(Color.FromRgb(241, 245, 249));
            btn.Foreground = Brushes.Black;
            btn.BorderBrush = Brushes.Black;
            btn.Margin = new Thickness(0, 0, 4, -2);

            ViewScada.Visibility = tab == "scada" ? Visibility.Visible : Visibility.Collapsed;
            ViewAi.Visibility = tab == "ai" ? Visibility.Visible : Visibility.Collapsed;
            ViewWms.Visibility = tab == "wms" ? Visibility.Visible : Visibility.Collapsed;
            ViewSecurity.Visibility = tab == "security" ? Visibility.Visible : Visibility.Collapsed;
            ViewLogistics.Visibility = tab == "logistics" ? Visibility.Visible : Visibility.Collapsed;

            if (tab == "security") UpdateChartByFilter();
        }

        public void FilterSelectionChanged(object sender, SelectionChangedEventArgs e) { UpdateChartByFilter(); }
        public void DatePicker_SelectedDateChanged(object? sender, SelectionChangedEventArgs e) { UpdateChartByFilter(); }
        public void BtnSetToday_Click(object sender, RoutedEventArgs e)
        {
            DpFromDate.SelectedDate = DateTime.Today;
            DpToDate.SelectedDate = DateTime.Today;
            CboFilterHour.SelectedIndex = 0;
            UpdateChartByFilter();
        }
        public void BtnReloadCsv_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(LoadCsvToMemoryAsync);
            AddLog("Đã nạp lại dữ liệu CSV.");
        }

        private void ChartCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateChartByFilter();
        }

        private void InitDatasetFile()
        {
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo? dirInfo = new DirectoryInfo(currentDir);
            while (dirInfo != null && !File.Exists(System.IO.Path.Combine(dirInfo.FullName, "AgvHmiApp.csproj")))
            {
                dirInfo = dirInfo.Parent;
            }
            string projectRoot = dirInfo != null ? dirInfo.FullName : currentDir;
            _csvFilePath = System.IO.Path.Combine(projectRoot, "RUNTIME_TRAINING_DATA.csv");

            lock (_csvLock)
            {
                if (!File.Exists(_csvFilePath))
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("timestamp,rack_id,part_name,occupied,total_slots,occupancy_rate,lstm_prob,xgb_prob,max_prob,winner,risk_label");

                    var startDate = new DateTime(2026, 9, 1, 8, 0, 0);
                    var endDate = DateTime.Now;
                    var rand = new Random(42);

                    for (var dt = startDate; dt <= endDate; dt = dt.AddHours(6))
                    {
                        string timeStr = dt.ToString("yyyy-MM-dd HH:mm:ss");
                        foreach (var rack in _rackCards)
                        {
                            int occ = rand.Next(3, 20);
                            double rate = (occ * 100.0) / 20.0;
                            double lstm = Math.Min(98.5, Math.Max(15.0, 30.0 + (occ % 7) * 9.5 + rand.NextDouble() * 8));
                            double xgb = Math.Min(99.0, Math.Max(12.0, 28.0 + (occ % 6) * 10.2 + rand.NextDouble() * 7));
                            double maxProb = Math.Max(lstm, xgb);
                            string win = lstm >= xgb ? "LSTM" : "XGBoost";
                            string risk = occ >= 16 ? "OVERLOAD_RISK" : (occ <= 5 ? "DEPLETION_RISK" : "SAFE");

                            sb.AppendLine($"{timeStr},{rack.Id},{rack.PartName},{occ},20,{rate:F1}%,{lstm:F1}%,{xgb:F1}%,{maxProb:F1}%,{win},{risk}");
                        }
                    }

                    File.WriteAllText(_csvFilePath, sb.ToString(), Encoding.UTF8);
                }
            }

            Task.Run(LoadCsvToMemoryAsync);
        }

        private async Task LoadCsvToMemoryAsync()
        {
            if (!File.Exists(_csvFilePath)) return;

            var list = new List<CsvRecordModel>();
            try
            {
                string[] lines;
                lock (_csvLock) { lines = File.ReadAllLines(_csvFilePath); }

                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] cols = line.Split(',');
                    if (cols.Length < 11) continue;

                    DateTime dt;
                    if (!DateTime.TryParseExact(cols[0], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    {
                        if (!DateTime.TryParse(cols[0], out dt)) dt = DateTime.Now;
                    }

                    list.Add(new CsvRecordModel
                    {
                        Timestamp = cols[0],
                        ParsedTime = dt,
                        RackId = cols[1],
                        PartName = cols[2],
                        Occupied = int.TryParse(cols[3], out int occ) ? occ : 0,
                        TotalSlots = 20,
                        OccupancyRate = cols[5],
                        LstmProb = cols[6],
                        XgbProb = cols[7],
                        MaxProb = cols[8],
                        Winner = cols[9],
                        RiskLabel = cols[10]
                    });
                }

                await Dispatcher.InvokeAsync(() =>
                {
                    _recordsCache.Clear();
                    _recordsCache.AddRange(list);

                    _displayRecords.Clear();
                    foreach (var item in _recordsCache.TakeLast(300).Reverse())
                    {
                        _displayRecords.Add(item);
                    }

                    TxtRecordCount.Text = $"{_recordsCache.Count} Bản ghi";
                    UpdateChartByFilter();
                });
            }
            catch { }
        }

        private void UpdateChartByFilter()
        {
            if (!_isFilterInitialized) return;

            string targetRack = CboFilterRack.SelectedItem?.ToString() ?? "RACK-01";
            string hourFilter = (CboFilterHour.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cả ngày (00h - 24h)";

            DateTime fromDate = DpFromDate.SelectedDate?.Date ?? new DateTime(2026, 9, 1);
            DateTime toDate = (DpToDate.SelectedDate?.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);
            DateTime now = DateTime.Now;

            var query = _recordsCache.Where(r => r.RackId == targetRack && r.ParsedTime >= fromDate && r.ParsedTime <= toDate);

            if (hourFilter.Contains("Ca Sáng")) query = query.Where(r => r.ParsedTime.Hour >= 6 && r.ParsedTime.Hour < 14);
            else if (hourFilter.Contains("Ca Chiều")) query = query.Where(r => r.ParsedTime.Hour >= 14 && r.ParsedTime.Hour < 22);
            else if (hourFilter.Contains("Ca Đêm")) query = query.Where(r => r.ParsedTime.Hour >= 22 || r.ParsedTime.Hour < 6);
            else if (hourFilter.Contains("1 Giờ")) query = query.Where(r => r.ParsedTime >= now.AddHours(-1));
            else if (hourFilter.Contains("4 Giờ")) query = query.Where(r => r.ParsedTime >= now.AddHours(-4));

            var rackRecords = query.OrderBy(r => r.ParsedTime).ToList();

            string fromStr = fromDate.ToString("dd/MM/yyyy");
            string toStr = (DpToDate.SelectedDate ?? DateTime.Today).ToString("dd/MM/yyyy");
            TxtSlotFilterSummary.Text = $"{targetRack} | {fromStr} ➔ {toStr}";
            TxtChartTitle.Text = $"📈 BIỂU ĐỒ {targetRack}: THỰC TẾ vs DỰ ĐOÁN ENSEMBLE ({rackRecords.Count} Mốc)";

            var actualPoints = new List<double>();
            var ensemblePoints = new List<double>();
            var timeLabels = new List<string>();

            var displayList = rackRecords.TakeLast(30).ToList();
            foreach (var r in displayList)
            {
                if (double.TryParse(r.OccupancyRate.Replace("%", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out double actVal))
                    actualPoints.Add(actVal);
                else
                    actualPoints.Add(0);

                if (double.TryParse(r.MaxProb.Replace("%", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out double ensVal))
                    ensemblePoints.Add(ensVal);
                else
                    ensemblePoints.Add(0);

                timeLabels.Add(r.ParsedTime.ToString("dd/MM HH:mm"));
            }

            DrawLargeDualLineChart(actualPoints, ensemblePoints, timeLabels);
        }

        private void DrawLargeDualLineChart(List<double> actualList, List<double> ensembleList, List<string> timeLabels)
        {
            ChartCanvas.Children.Clear();
            if (actualList.Count < 2) return;

            double canvasW = ChartCanvas.ActualWidth > 0 ? ChartCanvas.ActualWidth : 850;
            double canvasH = ChartCanvas.ActualHeight > 0 ? ChartCanvas.ActualHeight : 250;
            double leftMargin = 45.0;
            double rightMargin = 20.0;
            double bottomMargin = 30.0;
            double topMargin = 20.0;

            double plotW = canvasW - leftMargin - rightMargin;
            double plotH = canvasH - topMargin - bottomMargin;

            for (int p = 0; p <= 100; p += 20)
            {
                double y = topMargin + plotH - (p / 100.0 * plotH);

                var gridLine = new Line
                {
                    X1 = leftMargin,
                    Y1 = y,
                    X2 = leftMargin + plotW,
                    Y2 = y,
                    Stroke = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 2, 2 }
                };
                ChartCanvas.Children.Add(gridLine);

                var txtY = new TextBlock
                {
                    Text = $"{p}%",
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255))
                };
                Canvas.SetLeft(txtY, 8);
                Canvas.SetTop(txtY, y - 8);
                ChartCanvas.Children.Add(txtY);
            }

            double stepX = plotW / (actualList.Count - 1);

            var actualPoly = new Polyline
            {
                Stroke = new SolidColorBrush(Color.FromRgb(34, 197, 94)),
                StrokeThickness = 3.0
            };

            var ensemblePoly = new Polyline
            {
                Stroke = new SolidColorBrush(Color.FromRgb(168, 85, 247)),
                StrokeThickness = 3.0
            };

            for (int i = 0; i < actualList.Count; i++)
            {
                double x = leftMargin + i * stepX;
                double yActual = topMargin + plotH - (Math.Clamp(actualList[i], 0, 100) / 100.0 * plotH);
                double yEnsemble = topMargin + plotH - (Math.Clamp(ensembleList[i], 0, 100) / 100.0 * plotH);

                actualPoly.Points.Add(new Point(x, yActual));
                ensemblePoly.Points.Add(new Point(x, yEnsemble));

                var dotAct = new Ellipse
                {
                    Width = 6, Height = 6,
                    Fill = Brushes.LimeGreen,
                    Stroke = Brushes.White,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(dotAct, x - 3);
                Canvas.SetTop(dotAct, yActual - 3);
                ChartCanvas.Children.Add(dotAct);

                var dotEns = new Ellipse
                {
                    Width = 6, Height = 6,
                    Fill = Brushes.MediumPurple,
                    Stroke = Brushes.White,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(dotEns, x - 3);
                Canvas.SetTop(dotEns, yEnsemble - 3);
                ChartCanvas.Children.Add(dotEns);

                if (i % Math.Max(1, actualList.Count / 6) == 0 && i < timeLabels.Count)
                {
                    var txtTime = new TextBlock
                    {
                        Text = timeLabels[i],
                        FontSize = 9.0,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush(Color.FromArgb(160, 255, 255, 255))
                    };
                    Canvas.SetLeft(txtTime, Math.Max(leftMargin, x - 25));
                    Canvas.SetTop(txtTime, canvasH - bottomMargin + 8);
                    ChartCanvas.Children.Add(txtTime);
                }
            }

            ChartCanvas.Children.Add(actualPoly);
            ChartCanvas.Children.Add(ensemblePoly);
        }

        private void RecalculateAiPrediction(string rackId, int newOccupied)
        {
            var card = _rackCards.FirstOrDefault(c => c.Id == rackId);
            var aiRow = _aiMatrixRows.FirstOrDefault(r => r.Id == rackId);
            if (card == null || aiRow == null) return;

            card.Occupied = newOccupied;
            card.Name = $"Kệ {rackId.Replace("RACK-", "")}: {card.PartName} ({newOccupied}/20)";

            double occRate = (newOccupied * 100.0) / 20.0;
            double lstmProb, xgbProb;
            string winner, riskLabel;

            if (newOccupied >= 16)
            {
                xgbProb = Math.Min(99.4, 85.0 + (newOccupied - 16) * 3.6);
                lstmProb = Math.Min(95.0, 78.0 + (newOccupied - 16) * 4.2);
                winner = "XGBoost";
                riskLabel = "OVERLOAD_RISK";
                card.StatusText = $"🔴 QUÁ TẢI ({xgbProb:F1}%)";
                card.StatusColor = Brushes.Crimson;
                card.TargetRestSeconds = 6.0;
                card.RestSecondsRemaining = 3.0;
            }
            else if (newOccupied <= 5)
            {
                lstmProb = Math.Min(98.8, 80.0 + (5 - newOccupied) * 3.7);
                xgbProb = Math.Min(91.0, 74.0 + (5 - newOccupied) * 3.4);
                winner = "LSTM";
                riskLabel = "DEPLETION_RISK";
                card.StatusText = $"🟡 CẠN KHAY ({lstmProb:F1}%)";
                card.StatusColor = Brushes.Goldenrod;
                card.TargetRestSeconds = 6.0;
                card.RestSecondsRemaining = 3.0;
            }
            else
            {
                lstmProb = Math.Round(20.0 + (newOccupied % 5) * 2.5, 1);
                xgbProb = Math.Round(18.0 + (newOccupied % 4) * 2.8, 1);
                winner = lstmProb >= xgbProb ? "LSTM" : "XGBoost";
                riskLabel = "SAFE";
                card.StatusText = $"🟢 AN TOÀN ({Math.Max(lstmProb, xgbProb):F1}%)";
                card.StatusColor = Brushes.ForestGreen;
                card.TargetRestSeconds = 10.0;
                card.RestSecondsRemaining = 4.0;
            }

            double maxProb = Math.Max(lstmProb, xgbProb);

            aiRow.SlotDisplay = $"{newOccupied} / 20";
            aiRow.OccupancyRate = $"{occRate:F0}%";
            aiRow.LstmProb = $"{lstmProb:F1}%";
            aiRow.XgbProb = $"{xgbProb:F1}%";
            aiRow.MaxProb = $"{maxProb:F1}%";
            aiRow.Winner = winner;
            aiRow.StatusText = newOccupied >= 16 ? "QUÁ TẢI (RỦI RO)" : (newOccupied <= 5 ? "CẠN KHAY (CẢNH BÁO)" : "AN TOÀN");

            TxtAiOverload.Text = $"{_rackCards.Count(r => r.Occupied >= 16)} Kệ";
            TxtAiDeplete.Text = $"{_rackCards.Count(r => r.Occupied <= 5)} Kệ";
            TxtAiSafe.Text = $"{_rackCards.Count(r => r.Occupied > 5 && r.Occupied < 16)} Kệ";

            var now = DateTime.Now;
            card.LastServicedTime = now;

            var newRecord = new CsvRecordModel
            {
                Timestamp = now.ToString("yyyy-MM-dd HH:mm:ss"),
                ParsedTime = now,
                RackId = rackId,
                PartName = card.PartName,
                Occupied = newOccupied,
                TotalSlots = 20,
                OccupancyRate = $"{occRate:F1}%",
                LstmProb = $"{lstmProb:F1}%",
                XgbProb = $"{xgbProb:F1}%",
                MaxProb = $"{maxProb:F1}%",
                Winner = winner,
                RiskLabel = riskLabel
            };

            _recordsCache.Add(newRecord);
            _displayRecords.Insert(0, newRecord);
            TxtRecordCount.Text = $"{_recordsCache.Count} Bản ghi";

            Task.Run(() =>
            {
                try
                {
                    string line = $"{newRecord.Timestamp},{rackId},{card.PartName},{newOccupied},20,{occRate:F1}%,{lstmProb:F1}%,{xgbProb:F1}%,{maxProb:F1}%,{winner},{riskLabel}";
                    lock (_csvLock)
                    {
                        File.AppendAllText(_csvFilePath, line + Environment.NewLine, Encoding.UTF8);
                    }
                }
                catch { }
            });
        }

        private void TabBtnAi_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
