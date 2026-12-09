using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace HackseekLauncher
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool auto = false, noStart = false, uiTest = false;
            if (args != null)
            {
                foreach (var a in args)
                {
                    if (string.Equals(a, "--auto", StringComparison.OrdinalIgnoreCase)) auto = true;
                    if (string.Equals(a, "--no-start", StringComparison.OrdinalIgnoreCase)) noStart = true;
                    if (string.Equals(a, "--ui-test", StringComparison.OrdinalIgnoreCase)) uiTest = true;
                }
            }
            if (uiTest)
            {
                string log = Path.Combine(Path.GetTempPath(), "hackseek-launcher-uitest.log");
                try
                {
                    var app2 = new Application();
                    var w = new MainWindow();
                    Lang.Current = "en";
                    var m = typeof(MainWindow).GetMethod("ApplyLang", BindingFlags.NonPublic | BindingFlags.Instance);
                    m.Invoke(w, null);
                    var f = typeof(MainWindow).GetField("_heroTitle", BindingFlags.NonPublic | BindingFlags.Instance);
                    var tb = (TextBlock)f.GetValue(w);
                    File.WriteAllText(log, "hero=" + tb.Text + "\nlang=" + Lang.Current);
                    w.Close();
                    Environment.Exit(tb.Text == "Local offensive workbench" ? 0 : 1);
                }
                catch (Exception ex)
                {
                    try { File.WriteAllText(log, ex.ToString()); } catch { }
                    Environment.Exit(1);
                }
                return;
            }

            if (auto)
            {
                Environment.Exit(AutoRunner.Run(noStart));
                return;
            }
            var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
            app.DispatcherUnhandledException += (s2, e) => { try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "hackseek-launcher-error.log"), e.Exception.ToString()); } catch { } };
            try { app.Run(new MainWindow()); } catch (Exception ex) { try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "hackseek-launcher-error.log"), ex.ToString()); } catch { } }
        }
    }

    internal static class Lang
    {
        public static string Current = "zh";
        private static readonly Dictionary<string, string[]> M = new Dictionary<string, string[]>
        {
            { "app.title", new[] { "HACKSEEK 启动器", "HACKSEEK Launcher" } },
            { "hero.title", new[] { "本机攻防工作台", "Local offensive workbench" } },
            { "hero.sub", new[] { "部署技能、同步配置、启动并检测就绪", "Deploy skills, sync config, launch and verify" } },
            { "start", new[] { "启动 HACKSEEK", "Launch HACKSEEK" } },
            { "starting", new[] { "启动中…", "Starting…" } },
            { "restart", new[] { "重新启动", "Restart" } },
            { "stop", new[] { "停止 DSH", "Stop DSH" } },
            { "check", new[] { "检查环境", "Check setup" } },
            { "logs", new[] { "打开日志", "Open logs" } },
            { "data", new[] { "数据目录", "Data folder" } },
            { "github", new[] { "GitHub", "GitHub" } },
            { "docs", new[] { "说明文档", "Documentation" } },
            { "exit", new[] { "退出", "Exit" } },
            { "steps.title", new[] { "启动流程", "Startup pipeline" } },
            { "step0", new[] { "部署 / 升级技能与作战层", "Deploy / upgrade skills and ops layer" } },
            { "step1", new[] { "同步皮肤、破甲与上下文配置", "Sync skin, persona and context config" } },
            { "step2", new[] { "优化技能目录", "Slim the skill catalog" } },
            { "step3", new[] { "启动并检测 Harness 就绪", "Launch and verify Harness readiness" } },
            { "wait", new[] { "等待", "Waiting" } },
            { "run", new[] { "进行中", "Running" } },
            { "done", new[] { "完成", "Done" } },
            { "error", new[] { "失败", "Failed" } },
            { "ready", new[] { "就绪", "Ready" } },
            { "running", new[] { "启动中", "Starting" } },
            { "launched", new[] { "已启动", "Launched" } },
            { "failed", new[] { "启动失败", "Failed" } },
            { "info.title", new[] { "运行环境", "Environment" } },
            { "info.skills", new[] { "技能库", "Skills" } },
            { "info.core", new[] { "模型目录", "Model catalog" } },
            { "info.kb", new[] { "漏洞知识", "Knowledge" } },
            { "info.theme", new[] { "界面主题", "Theme" } },
            { "info.version", new[] { "版本", "Version" } },
            { "hint", new[] { "首次启动约 1 分钟；失败会自动清理并重试 3 次。", "First launch takes ~1 min; failures are cleaned up and retried 3 times." } },
            { "log.title", new[] { "运行日志", "Runtime log" } },
            { "open.repo", new[] { "打开仓库", "Open repository" } },
            { "need.manual", new[] { "点击「启动 HACKSEEK」开始。", "Click Launch HACKSEEK to begin." } }
        };

        public static string T(string key)
        {
            string[] v;
            if (M.TryGetValue(key, out v)) return Current == "en" ? v[1] : v[0];
            return key;
        }
    }

    internal sealed class AutoRunner
    {
        public static int Run(bool noStart)
        {
            var logPath = Path.Combine(Path.GetTempPath(), "hackseek-launcher-auto.log");
            var core = new LauncherCore(
                msg => { try { File.AppendAllText(logPath, msg + Environment.NewLine, Encoding.UTF8); } catch { } },
                (step, state) => { }
            );
            try
            {
                core.RunAsync(noStart).GetAwaiter().GetResult();
                return core.Failed ? 1 : 0;
            }
            catch { return 1; }
        }
    }

    internal sealed class LauncherCore
    {
        public const string Version = "1.3.9";
        private readonly Action<string> _log;
        private readonly Action<int, string> _step;
        public bool Failed { get; private set; }

        private readonly string _root;
        private readonly string _appExe;
        private readonly string _srcHarness;
        private readonly string _dshHome;
        private readonly string _harness;
        private readonly string _logPath;
        private readonly string _marker;
        private readonly string _flagsMarker;
        private readonly string _patchScript;

        public LauncherCore(Action<string> log, Action<int, string> step)
        {
            _log = log ?? (_ => { });
            _step = step ?? ((i, s) => { });
            _root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
            _appExe = Path.Combine(_root, "app", "DSH Desktop.exe");
            _srcHarness = Path.Combine(_root, "data", "harness");
            _dshHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "dsh-desktop");
            _harness = Path.Combine(_dshHome, "harness");
            _logPath = Path.Combine(_dshHome, "logs", "harness.log");
            _marker = Path.Combine(_harness, ".hackseek-pack-version");
            _flagsMarker = Path.Combine(_harness, ".skill-flags-v2");
            _patchScript = Path.Combine(_root, "tools", "patch-skills.ps1");
            if (!File.Exists(_patchScript)) _patchScript = Path.Combine(_root, "patch-skills.ps1");
        }

        public static bool EnvironmentOk(out string detail)
        {
            string root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
            string exe = Path.Combine(root, "app", "DSH Desktop.exe");
            string data = Path.Combine(root, "data", "harness");
            bool ok = File.Exists(exe) && Directory.Exists(data);
            detail = "app=" + (File.Exists(exe) ? "OK" : "MISSING") + "  data=" + (Directory.Exists(data) ? "OK" : "MISSING");
            return ok;
        }

        public void StopDsh()
        {
            Log("停止 DSH Desktop...");
            KillAll();
            Log("已停止。");
        }

        public async Task RunAsync(bool noStart)
        {
            Failed = false;
            try
            {
                Log("HACKSEEK Launcher v" + Version);
                Directory.CreateDirectory(_dshHome);
                Directory.CreateDirectory(_harness);

                if (!File.Exists(_appExe)) { Log("[错误] 缺少 app\\DSH Desktop.exe"); Failed = true; return; }
                if (!Directory.Exists(_srcHarness)) { Log("[错误] 缺少 data\\harness"); Failed = true; return; }

                _step(0, "running");
                string oldVer = File.Exists(_marker) ? File.ReadAllText(_marker).Trim() : "";
                bool needData = !string.Equals(oldVer, Version, StringComparison.OrdinalIgnoreCase);
                if (needData)
                {
                    Log("首次部署 / 升级：同步技能与作战层（约 1 分钟）...");
                    string profiles = Path.Combine(_harness, "profiles");
                    string args = "/E /NFL /NDL /NJH /NJS /R:1 /W:1";
                    if (Directory.Exists(profiles)) args += " /XD \"" + profiles + "\"";
                    Run("robocopy", "\"" + _srcHarness + "\" \"" + _harness + "\" " + args, 600000);
                }
                else
                {
                    Log("技能库已就绪，执行增量检查...");
                    Run("robocopy", "\"" + Path.Combine(_srcHarness, "skills") + "\" \"" + Path.Combine(_harness, "skills") + "\" /E /XO /NFL /NDL /NJH /NJS /R:1 /W:1", 600000);
                }
                _step(0, "done");

                _step(1, "running");
                string srcPlugins = Path.Combine(_srcHarness, "local-plugins");
                string dstPlugins = Path.Combine(_harness, "local-plugins");
                Run("robocopy", "\"" + Path.Combine(srcPlugins, "hackseek-skin") + "\" \"" + Path.Combine(dstPlugins, "hackseek-skin") + "\" /E /IS /IT /NFL /NDL /NJH /NJS /R:1 /W:1", 120000);
                Run("robocopy", "\"" + Path.Combine(srcPlugins, "dsh-prompt-custom") + "\" \"" + Path.Combine(dstPlugins, "dsh-prompt-custom") + "\" /E /IS /IT /NFL /NDL /NJH /NJS /R:1 /W:1", 120000);
                string profile = Path.Combine(_harness, "profiles", "desktop", "cordis.patch.yml");
                if (!File.Exists(profile))
                    Run("robocopy", "\"" + Path.Combine(_srcHarness, "profiles") + "\" \"" + Path.Combine(_harness, "profiles") + "\" /E /NFL /NDL /NJH /NJS /R:1 /W:1", 120000);
                CopyFile("AGENTS.md");
                CopyFile("CLAUDE.md");
                CopyFile("prompt-custom.json");
                CopyFile("skills-index.txt");
                CopyFile("skills-index-lite.txt");
                CopyFile("desktop-product.patch.yml");
                File.WriteAllText(_marker, Version);
                _step(1, "done");

                _step(2, "running");
                if (!File.Exists(_flagsMarker) && File.Exists(_patchScript))
                {
                    Log("优化技能目录（降低上下文占用，约 5 秒）...");
                    Run("powershell", "-NoProfile -ExecutionPolicy Bypass -File \"" + _patchScript + "\" -Skills \"" + Path.Combine(_harness, "skills") + "\" -Marker \"" + _flagsMarker + "\"", 300000);
                }
                else Log("技能目录已优化。");
                _step(2, "done");

                if (noStart) { Log("检查模式：跳过启动。"); _step(3, "done"); return; }

                _step(3, "running");
                if (File.Exists(Path.Combine(_harness, "fatal-report.json")))
                    TryDelete(Path.Combine(_harness, "fatal-report.json"));

                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    Log("清理旧实例...");
                    KillAll();
                    ClearStaleLocks();
                    long offset = FileSize(_logPath);
                    Log("启动 DSH Desktop（第 " + attempt + "/3 次）...");
                    StartApp(_appExe);
                    if (await WaitReady(offset, 25000))
                    {
                        Log("Harness 已就绪，启动完成。");
                        _step(3, "done");
                        return;
                    }
                    Log("未检测到就绪，准备重试...");
                }

                string dest = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "DSH Desktop");
                string destExe = Path.Combine(dest, "DSH Desktop.exe");
                if (!File.Exists(destExe))
                {
                    Log("便携启动失败，部署到本机目录...");
                    Run("robocopy", "\"" + Path.Combine(_root, "app") + "\" \"" + dest + "\" /E /NFL /NDL /NJH /NJS /R:1 /W:1", 900000);
                }
                KillAll();
                ClearStaleLocks();
                long off2 = FileSize(_logPath);
                StartApp(destExe);
                if (await WaitReady(off2, 30000))
                {
                    Log("已通过本机安装启动。");
                    _step(3, "done");
                    return;
                }

                Log("[失败] 未能启动，请查看日志：" + _logPath);
                Failed = true;
            }
            catch (Exception ex)
            {
                Log("[异常] " + ex.Message);
                Failed = true;
            }
        }

        private void CopyFile(string name)
        {
            try
            {
                string src = Path.Combine(_srcHarness, name);
                if (File.Exists(src)) File.Copy(src, Path.Combine(_harness, name), true);
            }
            catch (Exception ex) { Log("复制 " + name + " 失败：" + ex.Message); }
        }

        private void StartApp(string exe)
        {
            try
            {
                var psi = new ProcessStartInfo(exe);
                psi.WorkingDirectory = Path.GetDirectoryName(exe);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex) { Log("启动失败：" + ex.Message); }
        }

        private async Task<bool> WaitReady(long offset, int timeoutMs)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                await Task.Delay(700);
                string text = ReadFrom(_logPath, offset);
                if (text != null && text.IndexOf("Harness is ready", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private static string ReadFrom(string path, long offset)
        {
            try
            {
                if (!File.Exists(path)) return null;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    long start = Math.Min(offset, fs.Length);
                    fs.Seek(start, SeekOrigin.Begin);
                    using (var sr = new StreamReader(fs, Encoding.UTF8)) return sr.ReadToEnd();
                }
            }
            catch { return null; }
        }

        private static long FileSize(string path)
        {
            try { return File.Exists(path) ? new FileInfo(path).Length : 0; }
            catch { return 0; }
        }

        private void KillAll()
        {
            try
            {
                Run("taskkill", "/IM \"DSH Desktop.exe\" /T /F", 20000);
                for (int i = 0; i < 24; i++)
                {
                    if (Process.GetProcessesByName("DSH Desktop").Length == 0) break;
                    Thread.Sleep(500);
                }
                Thread.Sleep(1500);
            }
            catch { }
        }

        private void ClearStaleLocks()
        {
            try
            {
                if (Process.GetProcessesByName("DSH Desktop").Length > 0) return;
                string lockPath = Path.Combine(_harness, ".credentials.yaml.lock");
                if (File.Exists(lockPath))
                {
                    TryDelete(lockPath);
                    Log("清理残留锁：.credentials.yaml.lock");
                }
            }
            catch { }
        }

        private static void TryDelete(string path)
        {
            try { File.Delete(path); } catch { }
        }

        private int Run(string file, string args, int timeoutMs)
        {
            try
            {
                var psi = new ProcessStartInfo(file, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (var p = Process.Start(psi))
                {
                    var so = p.StandardOutput.ReadToEndAsync();
                    var se = p.StandardError.ReadToEndAsync();
                    if (!p.WaitForExit(timeoutMs))
                    {
                        try { p.Kill(); } catch { }
                        Log("命令超时：" + file);
                        return -1;
                    }
                    string output = (so.Result + se.Result).Trim();
                    if (output.Length > 0 && output.Length < 1200) Log(output);
                    return p.ExitCode;
                }
            }
            catch (Exception ex)
            {
                Log("命令失败：" + file + " " + ex.Message);
                return -1;
            }
        }

        private void Log(string message)
        {
            _log(DateTime.Now.ToString("HH:mm:ss") + "  " + message);
        }
    }

    internal sealed class MainWindow : Window
    {
        private readonly LauncherCore _core;
        private readonly TextBlock[] _stepLabel = new TextBlock[4];
        private readonly TextBlock[] _stepState = new TextBlock[4];
        private readonly System.Windows.Shapes.Ellipse[] _stepDot = new System.Windows.Shapes.Ellipse[4];
        private readonly string[] _state = new string[4];
        private readonly TextBox _logBox;
        private readonly Border _startBorder;
        private readonly TextBlock _startText;
        private readonly TextBlock _heroTitle;
        private readonly TextBlock _heroSub;
        private readonly TextBlock _stepsTitle;
        private readonly TextBlock _logTitle;
        private readonly TextBlock _infoTitle;
        private readonly TextBlock _hint;
        private readonly TextBlock _pillText;
        private readonly Border _pill;
        private readonly TextBlock _footer;
        private readonly List<Tuple<TextBlock, string>> _i18n = new List<Tuple<TextBlock, string>>();
        private readonly Dictionary<string, TextBlock> _buttons = new Dictionary<string, TextBlock>();
        private readonly TextBlock _langZh;
        private readonly TextBlock _langEn;
        private bool _running;

        private static readonly Brush Bg = Hex("#000000");
        private static readonly Brush Surface = Hex("#0a0a0a");
        private static readonly Brush Line = Hex("#1c1c1c");
        private static readonly Brush Line2 = Hex("#2a2a2a");
        private static readonly Brush Text = Hex("#ffffff");
        private static readonly Brush Text2 = Hex("#d4d4d8");
        private static readonly Brush Text3 = Hex("#a1a1aa");
        private static readonly Brush Text4 = Hex("#71717a");

        public MainWindow()
        {
            Title = "HACKSEEK Launcher";
            Width = 1000;
            Height = 680;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            FontFamily = new FontFamily("Segoe UI, Microsoft YaHei UI, sans-serif");
            SnapsToDevicePixels = true;
            UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

            LoadLang();

            var shell = new Border
            {
                CornerRadius = new CornerRadius(18),
                Background = Bg,
                BorderBrush = Line2,
                BorderThickness = new Thickness(1),
                Effect = new DropShadowEffect { BlurRadius = 32, ShadowDepth = 8, Opacity = .55, Color = Colors.Black }
            };
            Content = shell;

            var root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
            shell.Child = root;

            _langZh = Tb("中文", 11, Text3, false);
            _langEn = Tb("EN", 11, Text4, false);

            root.Children.Add(BuildTitleBar());

            var body = new Grid { Margin = new Thickness(26, 18, 26, 10) };
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });
            Grid.SetRow(body, 1);
            root.Children.Add(body);

            // 左列
            var left = new Grid();
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            body.Children.Add(left);

            var head = new StackPanel();
            _heroTitle = Tb("", 30, Text, true);
            _heroSub = Tb("", 12, Text3, false);
            _heroSub.Margin = new Thickness(0, 4, 0, 0);
            head.Children.Add(_heroTitle);
            head.Children.Add(_heroSub);
            _i18n.Add(Tuple.Create(_heroTitle, "hero.title"));
            _i18n.Add(Tuple.Create(_heroSub, "hero.sub"));
            left.Children.Add(head);

            var stepsCard = new Border
            {
                Margin = new Thickness(0, 18, 0, 0),
                Background = Surface,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16, 14, 16, 10)
            };
            var stepsStack = new StackPanel();
            _stepsTitle = Tb("", 10, Text4, false);
            _stepsTitle.FontFamily = new FontFamily("Consolas");
            stepsStack.Children.Add(_stepsTitle);
            _i18n.Add(Tuple.Create(_stepsTitle, "steps.title"));
            for (int i = 0; i < 4; i++)
                stepsStack.Children.Add(BuildStep(i, "step" + i));
            stepsCard.Child = stepsStack;
            Grid.SetRow(stepsCard, 1);
            left.Children.Add(stepsCard);

            var logCard = new Border
            {
                Margin = new Thickness(0, 14, 0, 0),
                Background = Surface,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14)
            };
            var logGrid = new Grid();
            logGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            logGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _logTitle = Tb("", 10, Text4, false);
            _logTitle.FontFamily = new FontFamily("Consolas");
            _logTitle.Margin = new Thickness(0, 0, 0, 10);
            _i18n.Add(Tuple.Create(_logTitle, "log.title"));
            logGrid.Children.Add(_logTitle);
            _logBox = new TextBox
            {
                Background = Hex("#050505"),
                Foreground = Text3,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                FontFamily = new FontFamily("Consolas, Microsoft YaHei UI"),
                FontSize = 12,
                IsReadOnly = true,
                Focusable = false,
                IsTabStop = false,
                FocusVisualStyle = null,
                Cursor = Cursors.Arrow,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                TextWrapping = TextWrapping.Wrap,
                Padding = new Thickness(10)
            };
            Grid.SetRow(_logBox, 1);
            logGrid.Children.Add(_logBox);
            logCard.Child = logGrid;
            Grid.SetRow(logCard, 2);
            left.Children.Add(logCard);

            // 右列
            var right = new StackPanel();
            var rightScroll = new ScrollViewer
            {
                Content = right,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(0, 0, 4, 0)
            };
            Grid.SetColumn(rightScroll, 2);
            body.Children.Add(rightScroll);

            var statusRow = new StackPanel { Orientation = Orientation.Horizontal };
            _pill = new Border
            {
                CornerRadius = new CornerRadius(999),
                BorderBrush = Line2,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 4, 10, 4),
                Background = Hex("#0f0f0f")
            };
            _pillText = Tb("", 11, Text3, false);
            _pill.Child = _pillText;
            statusRow.Children.Add(_pill);
            right.Children.Add(statusRow);

            _startText = Tb("", 15, Hex("#0a0a0a"), true);
            _startText.HorizontalAlignment = HorizontalAlignment.Center;
            _startText.VerticalAlignment = VerticalAlignment.Center;
            _startBorder = new Border
            {
                Height = 56,
                Margin = new Thickness(0, 18, 0, 14),
                CornerRadius = new CornerRadius(12),
                Background = Text,
                Cursor = Cursors.Hand,
                Child = _startText
            };
            _startBorder.MouseLeftButtonUp += async (s, e) => await StartPipeline();
            _startBorder.MouseEnter += (s, e) => _startBorder.Background = Hex("#e5e5e5");
            _startBorder.MouseLeave += (s, e) => _startBorder.Background = Text;
            right.Children.Add(_startBorder);
            _i18n.Add(Tuple.Create(_startText, "start"));

            var actions = new System.Windows.Controls.Primitives.UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 0) };
            AddGhost(actions, "stop", () => { _core.StopDsh(); });
            AddGhost(actions, "check", ShowEnvironment);
            AddGhost(actions, "logs", () => OpenPath(Path.Combine(Home(), "logs", "harness.log")));
            AddGhost(actions, "data", () => OpenPath(Home()));
            AddGhost(actions, "github", () => OpenUrl("https://github.com/your-name/hackseek-dsh"));
            AddGhost(actions, "docs", OpenDocs);
            AddGhost(actions, "exit", Close);
            right.Children.Add(actions);

            var info = new Border
            {
                Margin = new Thickness(0, 18, 0, 0),
                Background = Surface,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16, 14, 16, 6)
            };
            var infoStack = new StackPanel();
            _infoTitle = Tb("", 10, Text4, false);
            _infoTitle.FontFamily = new FontFamily("Consolas");
            _i18n.Add(Tuple.Create(_infoTitle, "info.title"));
            infoStack.Children.Add(_infoTitle);
            infoStack.Children.Add(BuildInfoTable());
            info.Child = infoStack;
            right.Children.Add(info);

            _hint = Tb("", 11, Text4, false);
            _hint.TextWrapping = TextWrapping.Wrap;
            _hint.Margin = new Thickness(0, 16, 0, 0);
            _i18n.Add(Tuple.Create(_hint, "hint"));
            right.Children.Add(_hint);

            _footer = Tb("", 11, Text4, false);
            _footer.Margin = new Thickness(26, 0, 26, 0);
            _footer.VerticalAlignment = VerticalAlignment.Center;
            var footerBorder = new Border { BorderBrush = Line, BorderThickness = new Thickness(0, 1, 0, 0), Child = _footer };
            Grid.SetRow(footerBorder, 2);
            root.Children.Add(footerBorder);


            _core = new LauncherCore(
                msg => Dispatcher.BeginInvoke(new Action(() =>
                {
                    _logBox.AppendText(msg + Environment.NewLine);
                    _logBox.ScrollToEnd();
                    _footer.Text = msg;
                })),
                (step, state) => Dispatcher.BeginInvoke(new Action(() => SetStep(step, state)))
            );

            ApplyLang();
            SetStatus("ready");
            AppendLog(Lang.T("need.manual"));
        }

        private static string Home()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "dsh-desktop");
        }

        private static void LoadLang()
        {
            try
            {
                string p = Path.Combine(Home(), "launcher-lang.txt");
                if (File.Exists(p))
                {
                    string v = File.ReadAllText(p).Trim().ToLowerInvariant();
                    Lang.Current = v == "en" ? "en" : "zh";
                }
            }
            catch { }
        }

        private static void SaveLang()
        {
            try
            {
                string dir = Home();
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, "launcher-lang.txt"), Lang.Current);
            }
            catch { }
        }

        private Border BuildTitleBar()
        {
            var bar = new Border { Background = Bg, BorderBrush = Line, BorderThickness = new Thickness(0, 0, 0, 1), CornerRadius = new CornerRadius(18, 18, 0, 0) };
            bar.MouseLeftButtonDown += (s, e) => { if (IsInteractive(e.OriginalSource as DependencyObject)) return; try { DragMove(); } catch { } };
            var grid = new Grid { Margin = new Thickness(22, 0, 12, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            brand.Children.Add(Tb("HACKSEEK", 13, Text, true));
            var tag = Tb("  LAUNCHER", 10, Text4, false);
            tag.FontFamily = new FontFamily("Consolas");
            brand.Children.Add(tag);
            grid.Children.Add(brand);

            var right = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };

            var langBox = new Border
            {
                CornerRadius = new CornerRadius(999),
                BorderBrush = Line2,
                BorderThickness = new Thickness(1),
                Height = 26,
                Margin = new Thickness(0, 0, 10, 0)
            };
            var langGrid = new Grid();
            langGrid.ColumnDefinitions.Add(new ColumnDefinition());
            langGrid.ColumnDefinitions.Add(new ColumnDefinition());
            var zhBorder = LangButton(_langZh);
            var enBorder = LangButton(_langEn);
            zhBorder.MouseLeftButtonUp += (s, e) => { Lang.Current = "zh"; SaveLang(); ApplyLang(); };
            enBorder.MouseLeftButtonUp += (s, e) => { Lang.Current = "en"; SaveLang(); ApplyLang(); };
            langGrid.Children.Add(zhBorder);
            Grid.SetColumn(enBorder, 1);
            langGrid.Children.Add(enBorder);
            langBox.Child = langGrid;
            right.Children.Add(langBox);

            right.Children.Add(WindowButton("–", () => WindowState = WindowState.Minimized));
            right.Children.Add(WindowButton("×", Close));
            Grid.SetColumn(right, 2);
            grid.Children.Add(right);
            bar.Child = grid;
            return bar;
        }


        private static bool IsInteractive(DependencyObject src)
        {
            while (src != null)
            {
                var fe = src as FrameworkElement;
                if (fe != null && fe.Cursor == Cursors.Hand) return true;
                src = VisualTreeHelper.GetParent(src);
            }
            return false;
        }

        private Border LangButton(TextBlock text)
        {
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.VerticalAlignment = VerticalAlignment.Center;
            return new Border
            {
                Child = text,
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent,
                Padding = new Thickness(12, 0, 12, 0)
            };
        }

        private UIElement WindowButton(string text, Action action)
        {
            var t = new TextBlock
            {
                Text = text,
                Foreground = Text3,
                FontSize = 15,
                Width = 34,
                Height = 28,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var b = new Border { Child = t, Cursor = Cursors.Hand, Background = Brushes.Transparent, CornerRadius = new CornerRadius(7) };
            b.MouseLeftButtonUp += (s, e) => action();
            b.MouseEnter += (s, e) => { t.Foreground = Text; b.Background = Hex("#141414"); };
            b.MouseLeave += (s, e) => { t.Foreground = Text3; b.Background = Brushes.Transparent; };
            return b;
        }

        private UIElement BuildStep(int index, string key)
        {
            var grid = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var dot = new System.Windows.Shapes.Ellipse { Width = 8, Height = 8, Fill = Hex("#2a2a2a"), VerticalAlignment = VerticalAlignment.Center };
            _stepDot[index] = dot;
            grid.Children.Add(new Border { Width = 14, Height = 14, Child = dot, VerticalAlignment = VerticalAlignment.Center });

            var name = Tb("", 13, Text2, false);
            _stepLabel[index] = name;
            Grid.SetColumn(name, 1);
            grid.Children.Add(name);
            _i18n.Add(Tuple.Create(name, key));

            var st = Tb("", 10, Text4, false);
            _stepState[index] = st;
            Grid.SetColumn(st, 2);
            grid.Children.Add(st);
            _state[index] = "wait";
            return grid;
        }

        private void SetStep(int index, string state)
        {
            if (index < 0 || index >= 4) return;
            _state[index] = state;
            if (state == "running")
            {
                _stepDot[index].Fill = Text;
                var anim = new DoubleAnimation(0.25, 1, TimeSpan.FromMilliseconds(700)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever };
                _stepDot[index].BeginAnimation(UIElement.OpacityProperty, anim);
            }
            else
            {
                _stepDot[index].BeginAnimation(UIElement.OpacityProperty, null);
                _stepDot[index].Opacity = 1;
                _stepDot[index].Fill = state == "done" ? Text : Hex("#2a2a2a");
            }
            RenderStates();
        }

        private void RenderStates()
        {
            for (int i = 0; i < 4; i++)
            {
                string s = _state[i];
                _stepState[i].Text = Lang.T(s == "running" ? "run" : s == "done" ? "done" : s == "error" ? "error" : "wait");
                _stepState[i].Foreground = s == "running" ? Text2 : s == "error" ? Text : Text4;
            }
        }

        private void SetStatus(string key)
        {
            _pillText.Text = Lang.T(key);
            _pillText.Foreground = key == "failed" ? Text : key == "launched" ? Text : Text3;
            _pill.BorderBrush = key == "launched" ? Text3 : Line2;
        }

        private async Task StartPipeline()
        {
            if (_running) return;
            string detail;
            if (!LauncherCore.EnvironmentOk(out detail))
            {
                AppendLog("[环境检查] " + detail);
                SetStatus("failed");
                return;
            }
            _running = true;
            _logBox.Clear();
            for (int i = 0; i < 4; i++) SetStep(i, "wait");
            SetStatus("running");
            _startText.Text = Lang.T("starting");
            _startBorder.IsEnabled = false;
            try
            {
                await Task.Run(() => _core.RunAsync(false));
                SetStatus(_core.Failed ? "failed" : "launched");
            }
            finally
            {
                _running = false;
                _startText.Text = Lang.T("restart");
                _startBorder.IsEnabled = true;
                _startBorder.Background = Text;
            }
        }

        private void ShowEnvironment()
        {
            string d;
            bool ok = LauncherCore.EnvironmentOk(out d);
            AppendLog((ok ? "[环境正常] " : "[环境异常] ") + d);
            SetStatus(ok ? "ready" : "failed");
        }

        private void AppendLog(string text)
        {
            _logBox.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + text + Environment.NewLine);
            _logBox.ScrollToEnd();
        }

        private void OpenDocs()
        {
            try
            {
                string root = AppDomain.CurrentDomain.BaseDirectory;
                string p1 = Path.Combine(root, "docs", "docs.html");
                string p2 = Path.Combine(root, "docs.html");
                string target = File.Exists(p1) ? p1 : (File.Exists(p2) ? p2 : null);
                if (target == null)
                {
                    AppendLog("[docs] docs.html not found");
                    return;
                }
                Process.Start(target);
            }
            catch (Exception ex)
            {
                AppendLog("[docs] " + ex.Message);
            }
        }

        private void OpenPath(string path)
        {
            try { Process.Start("explorer.exe", "\"" + path + "\""); } catch { }
        }

        private void OpenUrl(string url)
        {
            try { Process.Start(url); } catch { }
        }

        private void ApplyLang()
        {
            Title = Lang.T("app.title");
            foreach (var pair in _i18n) pair.Item1.Text = Lang.T(pair.Item2);
            _startText.Text = Lang.T(_running ? "starting" : "start");
            _footer.Text = Lang.T("need.manual");
            _langZh.Foreground = Lang.Current == "zh" ? Hex("#0a0a0a") : Text3;
            _langEn.Foreground = Lang.Current == "en" ? Hex("#0a0a0a") : Text3;
            var zhBorder = (Border)_langZh.Parent;
            var enBorder = (Border)_langEn.Parent;
            if (zhBorder != null) zhBorder.Background = Lang.Current == "zh" ? Text : Brushes.Transparent;
            if (enBorder != null) enBorder.Background = Lang.Current == "en" ? Text : Brushes.Transparent;
            RenderStates();
            SetStatus(_running ? "running" : _core != null && _core.Failed ? "failed" : "ready");
        }

        private void AddGhost(Panel panel, string key, Action action)
        {
            var label = Tb("", 12, Text3, false);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            _i18n.Add(Tuple.Create(label, key));
            var border = new Border
            {
                Height = 34,
                Margin = new Thickness(0, 0, 0, 8),
                Padding = new Thickness(12, 0, 12, 0),
                CornerRadius = new CornerRadius(9),
                BorderBrush = Line2,
                BorderThickness = new Thickness(1),
                Background = Brushes.Transparent,
                Cursor = Cursors.Hand,
                Child = label
            };
            border.MouseLeftButtonUp += (s, e) => action();
            border.MouseEnter += (s, e) => { border.Background = Hex("#141414"); label.Foreground = Text2; };
            border.MouseLeave += (s, e) => { border.Background = Brushes.Transparent; label.Foreground = Text3; };
            panel.Children.Add(border);
        }

        private UIElement BuildInfoTable()
        {
            var items = new[]
            {
                Tuple.Create("info.skills", "12,686"),
                Tuple.Create("info.core", "406"),
                Tuple.Create("info.kb", "1,195"),
                Tuple.Create("info.theme", "Obsidian Mono"),
                Tuple.Create("info.version", LauncherCore.Version)
            };
            var grid = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            for (int i = 0; i < items.Length; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });
                var k = Tb("", 12.5, Text4, false);
                k.VerticalAlignment = VerticalAlignment.Center;
                k.TextTrimming = TextTrimming.CharacterEllipsis;
                _i18n.Add(Tuple.Create(k, items[i].Item1));
                Grid.SetRow(k, i);
                grid.Children.Add(k);

                var v = Tb(items[i].Item2, 12.5, Text2, false);
                v.FontFamily = new FontFamily("Consolas, Microsoft YaHei UI");
                v.TextAlignment = TextAlignment.Right;
                v.HorizontalAlignment = HorizontalAlignment.Right;
                v.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(v, i);
                Grid.SetColumn(v, 1);
                grid.Children.Add(v);

                var line = new Border
                {
                    BorderBrush = Line,
                    BorderThickness = new Thickness(0, 0, 0, 1),
                    Height = 1,
                    VerticalAlignment = VerticalAlignment.Bottom
                };
                Grid.SetRow(line, i);
                Grid.SetColumnSpan(line, 2);
                grid.Children.Add(line);
            }
            return grid;
        }

        private static TextBlock Tb(string text, double size, Brush brush, bool semibold)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = size,
                Foreground = brush,
                FontWeight = semibold ? FontWeights.SemiBold : FontWeights.Normal,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private static SolidColorBrush Hex(string hex)
        {
            return (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
        }
    }
}
