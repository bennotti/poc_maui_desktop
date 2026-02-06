using CommunityToolkit.Mvvm.Input;
using H.NotifyIcon;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace PocMauiApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private bool IsWindowVisible { get; set; } = true;
        //private WindowBehavior? _windowBehavior;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            hybridWebView.SetInvokeJavaScriptTarget(this);
            //Loaded += OnPageLoaded;
        }

        public void DoSyncWork()
        {
            Debug.WriteLine("DoSyncWork");
        }

        public void DoSyncWorkParams(int i, string s)
        {
            Debug.WriteLine($"DoSyncWorkParams: {i}, {s}");
        }

        public string DoSyncWorkReturn()
        {
            Debug.WriteLine("DoSyncWorkReturn");
            return "Hello from C#!";
        }

        public SyncReturn DoSyncWorkParamsReturn(int i, string s)
        {
            Debug.WriteLine($"DoSyncWorkParamReturn: {i}, {s}");
            return new SyncReturn
            {
                Message = "Hello from C#!" + s,
                Value = i
            };
        }

        public async Task DoAsyncWork()
        {
            Debug.WriteLine("DoAsyncWork");
            await Task.Delay(1000);
        }

        public async Task DoAsyncWorkParams(int i, string s)
        {
            Debug.WriteLine($"DoAsyncWorkParams: {i}, {s}");
            await Task.Delay(1000);
        }

        public async Task<String> DoAsyncWorkReturn()
        {
            Debug.WriteLine("DoAsyncWorkReturn");
            await Task.Delay(1000);
            return "Hello from C#!";
        }

        public async Task<SyncReturn> DoAsyncWorkParamsReturn(int i, string s)
        {
            Debug.WriteLine($"DoAsyncWorkParamsReturn: {i}, {s}");
            await Task.Delay(1000);
            return new SyncReturn
            {
                Message = "Hello from C#!" + s,
                Value = i
            };
        }
        private void hybridWebView_RawMessageReceived(object sender, HybridWebViewRawMessageReceivedEventArgs e)
        {
            Dispatcher.Dispatch(() => editor.Text += Environment.NewLine + e.Message);
        }
        private void OnSendMessageButtonClicked(object sender, EventArgs e)
        {
            hybridWebView.SendRawMessage($"Hello from C#! #{count++}");
        }

        private async void OnInvokeJSMethodButtonClicked(object sender, EventArgs e)
        {
            string statusResult = string.Empty;
            double x = 123d;
            double y = 321d;

            ComputationResult? result = await hybridWebView.InvokeJavaScriptAsync<ComputationResult>(
                "AddNumbers", // JavaScript method name
                HybridSampleJSContext.Default.ComputationResult, // JSON serialization info for return type
                [x, y], // Parameter values
                [HybridSampleJSContext.Default.Double, HybridSampleJSContext.Default.Double]); // JSON serialization info for each parameter

            if (result is null)
                statusResult += Environment.NewLine + $"Received no result for operation with {x} and {y}.";
            else
                statusResult += Environment.NewLine + $"Called operation {result.operationName} with {x} and {y} to receive {result.result}.";

            Dispatcher.Dispatch(() => editor.Text += statusResult);
        }

        private async void OnInvokeAsyncJSMethodButtonClicked(object sender, EventArgs e)
        {
            string statusResult = string.Empty;

            Dictionary<string, string>? asyncResult = await hybridWebView.InvokeJavaScriptAsync<Dictionary<string, string>>(
                "EvaluateMeWithParamsAndAsyncReturn", // JavaScript method name
                HybridSampleJSContext.Default.DictionaryStringString, // JSON serialization info for return type
                ["new_key", "new_value"], // Parameter values
                [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.String]); // JSON serialization info for each parameter

            if (asyncResult is null)
                statusResult += Environment.NewLine + $"Received no result for operation.";
            else
                statusResult += Environment.NewLine + $"Received result from JavaScript method: {string.Join(",", asyncResult)}";

            Dispatcher.Dispatch(() => editor.Text += statusResult);
        }

        private void OnPageLoaded(object? sender, EventArgs e)
        {
            //_windowBehavior = WindowBehavior;
        }
        private void OnMinimizeToTrayClicked(object sender, EventArgs e)
        {
            //_windowBehavior?.MinimizeToTray();
        }

        private void OnShowNotificationClicked(object sender, EventArgs e)
        {
            // Para notificações, você precisaria de uma referência ao TrayService
            // Isso pode ser feito via injeção de dependência ou ServiceLocator
            DisplayAlert("Notificação",
                "Notificação enviada para systray!", "OK");
        }

        private async void OnExitClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Sair",
                "Deseja realmente sair do aplicativo?", "Sim", "Não");

            if (answer)
            {
                Application.Current?.Quit();
            }
        }

        protected override void OnHandlerChanged()
        {
            //base.OnHandlerChanged();
#if WINDOWS
            Microsoft.UI.Xaml.Window window = (Microsoft.UI.Xaml.Window)App.Current.Windows.First<Window>().Handler.PlatformView;
            IntPtr windowHandle = WinRT.Interop.WindowNative.GetWindowHandle(window);
            Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(windowHandle);
            Microsoft.UI.Windowing.AppWindow appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            appWindow.Closing += (o, e) => { e.Cancel = true; ShowHideWindow(); };
            //            window.Closed += (o, e) =>
            //            {
            //                e.Handled = true;
            //                // this line will cancel the closed event
            //                (appWindow.Presenter as Microsoft.UI.Windowing.OverlappedPresenter).Minimize();
            //                // this line will minimize the window
            //            };
#endif
        }

        //private void OnCounterClicked(object? sender, EventArgs e)
        //{
        //    count++;

        //    if (count == 1)
        //        CounterBtn.Text = $"Clicked {count} time";
        //    else
        //        CounterBtn.Text = $"Clicked {count} times";

        //    SemanticScreenReader.Announce(CounterBtn.Text);
        //}
        [RelayCommand]
        private void ShowHideWindow()
        {
            var window = Application.Current?.Windows[0];
            if (window == null)
            {
                return;
            }

            if (IsWindowVisible)
            {
                window.Hide();
            }
            else
            {
                window.Show();
            }
            IsWindowVisible = !IsWindowVisible;
        }
        [RelayCommand]
        private void ExitApplication()
        {
            Application.Current?.Quit();
        }
    }
    public class SyncReturn
    {
        public string? Message { get; set; }
        public int Value { get; set; }
    }
    public class ComputationResult
    {
        public double result { get; set; }
        public string? operationName { get; set; }
    }

    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(ComputationResult))]
    [JsonSerializable(typeof(double))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(Dictionary<string, string>))]
    internal partial class HybridSampleJSContext : JsonSerializerContext
    {
        // This type's attributes specify JSON serialization info to preserve type structure
        // for trimmed builds.    
    }
}
