using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Playnite.SDK;
using Playnite.SDK.Controls;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;

[assembly: System.Reflection.AssemblyVersion("1.3.0.0")]
namespace TsukishioCast
{
    public sealed class CastPlugin : GenericPlugin
    {
        public override Guid Id
        {
            get
            {
                return new Guid("9c712633-8cfd-4a26-9aed-2b50c1fbc117");
            }
        }

        private Choices options;
        public CastPlugin(IPlayniteAPI api) : base(api)
        {
            AddCustomElementSupport(new AddCustomElementSupportArgs { SourceName = "TsukishioCast", ElementList = new List<string> { "Shelf", "Navigator" } });
        }

        public override Control GetGameViewControl(GetGameViewControlArgs a)
        {
            if (a.Mode != ApplicationMode.Desktop)
                return null;
            if (a.Name != "Shelf" && a.Name != "Navigator")
                return null;
            if (options == null)
                options = new Choices(GetPluginUserDataPath(), PlayniteApi.Paths.ExtensionsDataPath);
            if (a.Name == "Navigator")
                return new Navigator(options);
            return new Shelf(options);
        }
    }

    public sealed class Click : ICommand
    {
        private readonly Action<object> action;
        public Click(Action<object> a)
        {
            action = a;
        }

        public bool CanExecute(object obj)
        {
            return true;
        }

        public void Execute(object obj)
        {
            action(obj);
        }

        public event EventHandler CanExecuteChanged
        {
            add
            {
            }

            remove
            {
            }
        }
    }

    public class Bindable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void Notify(string name)
        {
            var h = PropertyChanged;
            if (h != null)
                h(this, new PropertyChangedEventArgs(name));
        }
    }

    public sealed class Choices : Bindable
    {
        public readonly string Root, Cache;
        private readonly Dictionary<string, string[]> aliases = new Dictionary<string, string[]>();
        private readonly Dictionary<string, string[]> examples = new Dictionary<string, string[]>();
        private int language;
        private bool stage;
        private int coverPercent = 100;
        private int sidebarPercent = 100;
        private bool slideshow;
        private int slideSeconds = 10;
        public ICommand ResetSidebar { get; private set; }
        public ICommand ResetCover { get; private set; }
        public Choices(string dir, string plugins)
        {
            Root = dir;
            ResetCover = new Click(p => CoverScale = 1);
            ResetSidebar = new Click(p => SidebarScale = 1);
            Cache = Path.Combine(plugins, "39229206-1199-4fee-a014-e8478ea4cd77", "ImagesCache");
            string cfg = Path.Combine(Root, "display.txt");
            try
            {
                if (File.Exists(cfg))
                {
                    var p = File.ReadAllText(cfg).Trim().Split(':');
                    int n;
                    if (int.TryParse(p[0], out n) && n >= 0 && n < 4)
                        language = n;
                    stage = p.Length > 1 && p[1] == "1";
                    if (p.Length > 2 && int.TryParse(p[2], out n) && n >= 50 && n <= 160)
                        coverPercent = n;
                    if (p.Length > 3 && int.TryParse(p[3], out n) && n >= 50 && n <= 160)
                        sidebarPercent = n;
                    slideshow = p.Length > 4 && p[4] == "1";
                    if (p.Length > 5 && int.TryParse(p[5], out n) && n >= 3 && n <= 60)
                        slideSeconds = n;
                }

                var file = Path.Combine(Root, "names.tsv");
                if (File.Exists(file))
                    foreach (var line in File.ReadLines(file))
                    {
                        var a = line.Split('\t');
                        if (a.Length == 5 && Regex.IsMatch(a[0], @"^[cs][0-9]+$"))
                            aliases[a[0]] = a.Skip(1).ToArray();
                    }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }

            // Starter translations. User entries always take priority over these examples.
            Add("牧瀬紅莉栖", "牧濑红莉栖", "Kurisu Makise");
            Add("岡部倫太郎", "冈部伦太郎", "Rintaro Okabe");
            Add("比屋定真帆", "比屋定真帆", "Maho Hiyajo");
            Add("椎名まゆり", "椎名真由理", "Mayuri Shiina");
            Add("橋田至", "桥田至", "Itaru Hashida");
            Add("阿万音鈴羽", "阿万音铃羽", "Suzuha Amane");
            Add("今井麻美", "今井麻美", "Asami Imai");
            Add("宮野真守", "宫野真守", "Mamoru Miyano");
            Add("矢作紗友里", "矢作纱友里", "Sayuri Yahagi");
            Add("花澤香菜", "花泽香菜", "Kana Hanazawa");
            Add("関智一", "关智一", "Tomokazu Seki");
            Add("田村ゆかり", "田村由香里", "Yukari Tamura");
        }

        private void Add(string key, string zh, string en)
        {
            examples[key] = new[]
            {
                "",
                zh,
                "",
                en
            };
        }

        public string[] Labels
        {
            get
            {
                return Languages;
            }
        }

        public static readonly string[] Languages =
        {
            "日文原名",
            "中文名",
            "罗马音",
            "英文名"
        };
        public int NameMode
        {
            get
            {
                return language;
            }

            set
            {
                if (value >= 0 && value < 4 && value != language)
                {
                    language = value;
                    Save();
                    Notify("NameMode");
                }
            }
        }

        public bool Stage
        {
            get
            {
                return stage;
            }

            set
            {
                if (stage != value)
                {
                    stage = value;
                    Save();
                    Notify("Stage");
                }
            }
        }

        public double CoverScale
        {
            get { return coverPercent / 100d; }
            set
            {
                int percent = (int)Math.Round(value * 100);
                if (percent < 50 || percent > 160 || percent == coverPercent)
                    return;
                coverPercent = percent;
                Save();
                Notify("CoverScale");
            }
        }

        public double SidebarScale
        {
            get { return sidebarPercent / 100d; }
            set
            {
                int percent = (int)Math.Round(value * 100);
                if (percent < 50 || percent > 160 || percent == sidebarPercent)
                    return;
                sidebarPercent = percent;
                Save();
                Notify("SidebarScale");
            }
        }

        public bool Slideshow
        {
            get { return slideshow; }
            set
            {
                if (slideshow == value)
                    return;
                slideshow = value;
                Save();
                Notify("Slideshow");
            }
        }

        public int SlideSeconds
        {
            get { return slideSeconds; }
            set
            {
                if (value < 3 || value > 60 || slideSeconds == value)
                    return;
                slideSeconds = value;
                Save();
                Notify("SlideSeconds");
            }
        }

        private void Save()
        {
            try
            {
                File.WriteAllText(Path.Combine(Root, "display.txt"), language + ":" + (stage ? "1" : "0") + ":" + coverPercent + ":" + sidebarPercent + ":" + (slideshow ? "1" : "0") + ":" + slideSeconds);
            }
            catch (IOException)
            {
                Error();
            }
            catch (UnauthorizedAccessException)
            {
                Error();
            }
        }

        private void Error()
        {
            MessageBox.Show("无法写入月汐的个人设置目录：\n" + Root, "月汐");
        }

        public string[] Values(string id, string orig, string common)
        {
            string[] custom, known;
            aliases.TryGetValue(id, out custom);
            examples.TryGetValue(Regex.Replace(orig, @"\s+", ""), out known);
            var values = new[]
            {
                orig,
                "",
                common,
                ""
            };
            for (int i = 0; i < 4; i++)
            {
                if (known != null && known[i].Length > 0)
                    values[i] = known[i];
                if (custom != null && custom[i].Length > 0)
                    values[i] = custom[i];
            }

            return values;
        }

        public string Resolve(string[] names, out string suffix)
        {
            suffix = "";
            if (names[language].Length > 0)
                return names[language];
            if (names[0].Length > 0)
            {
                suffix = "原文回退";
                return names[0];
            }

            if (names[2].Length > 0)
            {
                suffix = "常用名回退";
                return names[2];
            }

            if (names[1].Length > 0 || names[3].Length > 0)
            {
                suffix = "别名回退";
                return names[1].Length > 0 ? names[1] : names[3];
            }

            return "—";
        }

        public void Edit(Member person)
        {
            if (person == null)
                return;
            var panel = new StackPanel
            {
                Margin = new Thickness(22)
            };
            var dialog = new Window
            {
                MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 40),
                Title = "月汐  ·  编辑本地名称",
                Width = 530,
                Content = new ScrollViewer
                {
                    Content = panel,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
                },
                SizeToContent = SizeToContent.Height,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.FromRgb(19, 31, 47)),
                Foreground = Brushes.White
            };
            var main = Application.Current.MainWindow;
            if (main != null && main.IsVisible)
                dialog.Owner = main;
            else
                dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            panel.Children.Add(new TextBlock { Text = "仅添加显示别名。留空使用原数据，不会修改 VNDB。", Foreground = Brushes.Wheat, Margin = new Thickness(0, 0, 0, 12) });
            var inputs = new Dictionary<string, List<TextBox>>();
            foreach (string key in new[]
            {
                person.Key,
                person.StaffKey
            }

            )
            {
                if (!Regex.IsMatch(key, "^[cs][0-9]+$"))
                    continue;
                panel.Children.Add(new TextBlock { Text = (key == person.Key ? "角色    " + person.Native : "声优    " + person.NativeVoice) + "    ·    " + key, Foreground = Brushes.White, Margin = new Thickness(0, 8, 0, 4) });
                var list = inputs[key] = new List<TextBox>();
                string[] saved;
                aliases.TryGetValue(key, out saved);
                for (int k = 0; k < 4; k++)
                {
                    var row = new DockPanel
                    {
                        Margin = new Thickness(0, 3, 0, 3)
                    };
                    row.Children.Add(new TextBlock { Text = Languages[k], Width = 94, VerticalAlignment = VerticalAlignment.Center, Foreground = Brushes.LightGray });
                    var original = key == person.Key ? person.Raw : person.Staff;
                    var box = new TextBox
                    {
                        ToolTip = k == 0 ? Source.Text(original, "Original") : k == 2 ? Source.Text(original, "Name") : "留空使用已有译名或原文",
                        Text = saved == null ? "" : saved[k],
                        MaxLength = 100,
                        MinHeight = 28,
                        VerticalContentAlignment = VerticalAlignment.Center
                    };
                    row.Children.Add(box);
                    list.Add(box);
                    panel.Children.Add(row);
                }
            }

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 14, 0, 0)
            };
            var ok = new Button
            {
                Content = "保存",
                Width = 96,
                Height = 35,
                IsDefault = true
            };
            ok.Click += (s, e) => dialog.DialogResult = true;
            buttons.Children.Add(ok);
            buttons.Children.Add(new Button { Content = "取消", IsCancel = true, Width = 96, Height = 35, Margin = new Thickness(10, 0, 0, 0) });
            panel.Children.Add(buttons);
            if (dialog.ShowDialog() != true)
                return;
            var next = new Dictionary<string, string[]>(aliases);
            foreach (var x in inputs)
            {
                var values = x.Value.Select(t => Regex.Replace(t.Text.Trim(), @"[\t\r\n]", " ")).ToArray();
                if (values.All(string.IsNullOrEmpty))
                    next.Remove(x.Key);
                else
                    next[x.Key] = values;
            }

            try
            {
                string path = Path.Combine(Root, "names.tsv"), tmp = path + ".new";
                File.WriteAllLines(tmp, next.Select(x => x.Key + "\t" + string.Join("\t", x.Value)), new UTF8Encoding(true));
                if (File.Exists(path))
                    File.Replace(tmp, path, null);
                else
                    File.Move(tmp, path);
            }
            catch (IOException)
            {
                Error();
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Error();
                return;
            }

            aliases.Clear();
            foreach (var pair in next)
                aliases[pair.Key] = pair.Value;
            Notify("NameMode");
        }
    }

    // The boundary is restricted to public properties exposed by Nexus. No second database connection.
    internal static class Source
    {
        public static object Read(object o, string key)
        {
            if (o == null)
                return null;
            var p = o.GetType().GetProperty(key);
            return p == null ? null : p.GetValue(o, null);
        }

        public static string Text(object o, string key)
        {
            return (Convert.ToString(Read(o, key)) ?? "").Trim();
        }

        public static IEnumerable<object> Many(object o, string key)
        {
            var items = Read(o, key) as IEnumerable;
            return items == null ? Enumerable.Empty<object>() : items.Cast<object>();
        }

        public static string Description(string value, bool hide)
        {
            if (hide)
            {
                var result = new StringBuilder();
                int depth = 0, pos = 0;
                foreach (Match tag in Regex.Matches(value, @"\[(/?)spoiler(?:[= ][^\]]*)?\]", RegexOptions.IgnoreCase))
                {
                    if (depth == 0)
                        result.Append(value, pos, tag.Index - pos);
                    if (tag.Groups[1].Value.Length == 0)
                    {
                        if (depth++ == 0)
                            result.Append("〔剧透已隐藏〕");
                    }
                    else if (depth > 0)
                        depth--;
                    pos = tag.Index + tag.Length;
                }

                if (depth == 0)
                    result.Append(value, pos, value.Length - pos);
                value = result.ToString();
            }

            return Regex.Replace(value, @"\[/?(?:url|quote|spoiler|b|i|u|s|code|raw|ruby|rt|lang|color)(?:=[^\]]*)?\]", "", RegexOptions.IgnoreCase).Trim();
        }

        public static BitmapSource Portrait(Choices opt, string id, object meta, bool full)
        {
            string img = Text(meta, "Id");
            var uri = Read(meta, "Url") as Uri;
            string cache = null;
            if (uri != null && uri.IsAbsoluteUri && uri.Host == "t.vndb.org" && Regex.IsMatch(uri.AbsolutePath, @"^/ch/[0-9]+/[0-9]+\.(jpg|png|webp)$"))
            {
                cache = Path.Combine(opt.Cache, uri.Host + uri.AbsolutePath.Replace('/', '_'));
                img = "ch" + Path.GetFileNameWithoutExtension(cache).Split('_').Last();
            }

            string path = null;
            foreach (var code in new[]
            {
                id,
                img
            }

            )
                if (Regex.IsMatch(code, @"^ch?[0-9]+$"))
                {
                    var f = Path.Combine(opt.Root, "Portraits", code + ".png");
                    if (File.Exists(f))
                    {
                        path = f;
                        break;
                    }
                }

            bool native = path != null;
            if (!native)
            {
                if (cache == null || !File.Exists(cache) || Text(meta, "SexualityLevel") != "Safe" || Text(meta, "ViolenceLevel") != "Tame")
                    return null;
                path = cache;
            }

            try
            {
                var bi = new BitmapImage();
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    bi.BeginInit();
                    bi.StreamSource = stream;
                    bi.CacheOption = BitmapCacheOption.OnLoad;
                    if (native)
                        bi.DecodePixelHeight = full ? 1080 : 340;
                    bi.EndInit();
                    bi.Freeze();
                }

                if (native || bi.PixelWidth > 640 || bi.PixelHeight > 800)
                    return bi;
                // Flood from the border only. Internal highlights and white clothing stay intact.
                var src = new FormatConvertedBitmap(bi, PixelFormats.Bgra32, null, 0);
                int w = src.PixelWidth, h = src.PixelHeight;
                var px = new byte[w * h * 4];
                src.CopyPixels(px, w * 4, 0);
                var seen = new bool[w * h];
                var q = new Queue<int>();
                for (int i = 0; i < w * h; i++)
                    if (i < w || i >= w * (h - 1) || i % w == 0 || i % w == w - 1)
                        q.Enqueue(i);
                int count = 0;
                while (q.Count > 0)
                {
                    int a = q.Dequeue();
                    if (seen[a])
                        continue;
                    seen[a] = true;
                    int j = a * 4;
                    int v = Math.Min(px[j], Math.Min(px[j + 1], px[j + 2]));
                    if (v < 221)
                        continue;
                    px[j + 3] = (byte)Math.Max(0, Math.Min(255, (252 - v) * 8));
                    count++;
                    if (v < 235)
                        continue;
                    if (a % w > 0)
                        q.Enqueue(a - 1);
                    if (a % w < w - 1)
                        q.Enqueue(a + 1);
                    if (a >= w)
                        q.Enqueue(a - w);
                    if (a < w * (h - 1))
                        q.Enqueue(a + w);
                }

                if (count < w * h / 30 || count > w * h * .83)
                    return bi;
                var result = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, px, 4 * w);
                result.Freeze();
                return result;
            }
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException)
                    throw;
                return null;
            }
        }
    }

    public sealed class Member : Bindable
    {
        internal readonly object Raw, Staff, ImageData;
        internal readonly Choices Options;
        public string Key { get; private set; }
        public string StaffKey { get; private set; }
        public string Title { get; private set; }
        public string Voice { get; private set; }
        public string Native { get; private set; }
        public string NativeVoice { get; private set; }
        public string Notice { get; private set; }
        public string Hint { get; private set; }
        public string Vertical { get; private set; }
        public string Subtitle { get; private set; }
        public string Number { get; private set; }
        public string Tint { get; private set; }
        public string Role { get; private set; }
        public string Traits { get; private set; }
        public string Bio { get; private set; }
        public string Details { get; private set; }
        public ICommand Pick { get; private set; }
        public bool Selected { get; private set; }

        public Rect AvatarCrop
        {
            get
            {
                var a = Art;
                return a != null && a.PixelWidth > a.PixelHeight * .93 ? new Rect(.30, .21, .59, .63) : new Rect(.17, 0, .66, .57);
            }
        }

        public string VoiceLabel
        {
            get
            {
                return "CV   " + Voice;
            }
        }

        private BitmapSource image;
        private bool checkedImage;
        public BitmapSource Art
        {
            get
            {
                if (!checkedImage)
                {
                    image = Source.Portrait(Options, Key, ImageData, false);
                    checkedImage = true;
                }

                return image;
            }
        }

        public void Mark(bool b)
        {
            Selected = b;
            Notify("Selected");
        }

        internal Member(Shelf owner, object wrapper, int n)
        {
            Options = owner.Options;
            Raw = Source.Read(wrapper, "Character");
            Staff = Source.Read(Source.Read(wrapper, "VoiceActor"), "Staff");
            ImageData = Source.Read(Raw, "Image");
            Key = Source.Text(Raw, "Id");
            StaffKey = Source.Text(Staff, "Id");
            Number = (n + 1).ToString("00");
            Tint = new[]
            {
                "#A1B5C3",
                "#DBC3C3",
                "#97BDB4",
                "#D1AA91",
                "#B2AFCA",
                "#D4C393"
            }[n % 6];
            var role = Source.Text(wrapper, "Role");
            Role = role == "Main" ? "主人公" : role == "Primary" ? "主要角色" : role == "Side" ? "配角" : "其他角色";
            var safe = new[]
            {
                "Hair",
                "Eyes",
                "Clothes",
                "Personality",
                "Role",
                "Items"
            };
            var traits = Source.Many(Raw, "Traits").Where(t => safe.Contains(Source.Text(t, "Group")) && Source.Text(t, "Lie") != "True" && (!owner.HideSpoilers || Source.Text(t, "SpoilerLevel") == "None")).Select(t => Source.Text(t, "Name")).Where(t => t.Length > 0).Distinct().Take(7);
            Traits = string.Join("   ·   ", traits);
            Bio = Source.Description(Source.Text(Raw, "Description"), owner.HideSpoilers);
            if (Bio.Length == 0)
                Bio = "VNDB 暂无角色简介。";
            var birth = Source.Read(Raw, "Birthday");
            var month = Source.Text(birth, "Month");
            var day = Source.Text(birth, "Day");
            string height = Source.Text(Raw, "Height");
            Details = Role + (month.Length == 0 || month == "0" ? "" : "    ·    " + month + " 月" + (day == "0" || day.Length == 0 ? "" : " " + day + " 日")) + (height.Length == 0 ? "" : "    ·    " + height + " cm");
            Pick = new Click(p => owner.Select(this));
            UpdateNames();
        }

        public void UpdateNames()
        {
            string a, v;
            var names = Options.Values(Key, Source.Text(Raw, "Original"), Source.Text(Raw, "Name"));
            var voices = Options.Values(StaffKey, Source.Text(Staff, "Original"), Source.Text(Staff, "Name"));
            Title = Options.Resolve(names, out a);
            Voice = Options.Resolve(voices, out v);
            Native = names[0].Length > 0 ? names[0] : names[2];
            NativeVoice = voices[0].Length > 0 ? voices[0] : voices[2];
            Notice = string.Join("    /    ", new[] { a == "" ? "" : "角色：" + a, v == "" ? "" : "声优：" + v }.Where(s => s != ""));
            Hint = "角色  " + Key + (a == "" ? "" : " · " + a) + (StaffKey.Length == 0 ? "" : "     /     CV  " + StaffKey + (v == "" ? "" : " · " + v));
            Subtitle = Title == Native ? names[2] : Native;
            if (Subtitle == Title)
                Subtitle = "";
            Vertical = Regex.IsMatch(Title, @"[\u3040-\u9fff]") && Title.Length <= 12 ? string.Join("\n", Regex.Replace(Title, @"\s+", "").Select(k => k.ToString())) : Title;
            Notify("");
        }
    }

    // Keep Nexus in charge of screenshot selection, image conversion and caching.
    // Only the dialog frame and its input gestures belong to the theme.
    internal sealed class GalleryWindow : Window
    {
        private readonly ICommand back, next;
        private int wheelDelta;
        private readonly Border frame;
        private readonly Thickness inset;

        public static bool TryOpen(object nexus, Window owner)
        {
            if (owner == null || !owner.IsVisible || nexus == null)
                return false;
            GalleryWindow window;
            try
            {
                var vn = Source.Read(nexus, "ActiveVisualNovel");
                var images = Source.Read(vn, "Screenshots");
                var type = nexus.GetType();
                var viewType = type.Assembly.GetType("VNDBNexus.Screenshots.ScreenshotsView");
                var modelType = type.Assembly.GetType("VNDBNexus.Screenshots.ScreenshotsViewModel");
                var field = type.GetField("_imageUriToBitmapImageConverter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (images == null || viewType == null || modelType == null || field == null)
                    return false;
                var load = modelType.GetMethod("LoadImages");
                var converter = field.GetValue(nexus);
                if (load == null || converter == null)
                    return false;
                var model = Activator.CreateInstance(modelType);
                load.Invoke(model, new[] { images });
                var back = Source.Read(model, "BackCommand") as ICommand;
                var next = Source.Read(model, "NextCommand") as ICommand;
                var view = Activator.CreateInstance(viewType, new[] { converter }) as FrameworkElement;
                if (view == null || back == null || next == null)
                    return false;
                window = new GalleryWindow(owner, view, model, Source.Text(vn, "Title"), back, next);
            }
            catch (Exception ex)
            {
                if (ex is OutOfMemoryException)
                    throw;
                // A different Nexus build may expose a different view API. Use its original dialog instead.
                return false;
            }
            window.ShowDialog();
            return true;
        }

        private GalleryWindow(Window owner, FrameworkElement view, object model, string title, ICommand previous, ICommand following)
        {
            back = previous;
            next = following;
            Owner = owner;
            Title = "游戏画廊 · " + title;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            ShowInTaskbar = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Width = owner.ActualWidth;
            Height = owner.ActualHeight;
            Background = Brushes.Transparent;
            DataContext = model;

            var shade = new Grid { Background = new SolidColorBrush(Color.FromArgb(178, 5, 12, 23)) };
            Content = shade;
            var x = Math.Max(18, Width * .07);
            var y = Math.Max(16, Height * .065);
            inset = new Thickness(x, y, x, y);
            frame = new Border
            {
                Margin = inset, Background = new SolidColorBrush(Color.FromRgb(15, 26, 40)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(66, 89, 108)), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8), Padding = new Thickness(8)
            };
            shade.Children.Add(frame);
            var layout = new DockPanel();
            frame.Child = layout;
            var header = new DockPanel { Margin = new Thickness(10, 0, 0, 7) };
            DockPanel.SetDock(header, Dock.Top);
            layout.Children.Add(header);
            var close = new Button { Content = "✕", ToolTip = "关闭画廊  ·  Esc", Width = 40, Height = 34, Cursor = Cursors.Hand };
            close.Click += delegate { Close(); };
            DockPanel.SetDock(close, Dock.Right);
            header.Children.Add(close);
            var expand = new Button { Content = "⤢", ToolTip = "放大 / 还原", Width = 40, Height = 34, Margin = new Thickness(0, 0, 6, 0), Cursor = Cursors.Hand };
            expand.Click += delegate { frame.Margin = frame.Margin == inset ? new Thickness(12) : inset; };
            DockPanel.SetDock(expand, Dock.Right);
            header.Children.Add(expand);
            if (Width > 800)
            {
                var hint = new TextBlock { Text = "滚轮切图   ·   点击外侧关闭", Margin = new Thickness(12, 0, 18, 0), VerticalAlignment = VerticalAlignment.Center, FontSize = 14, Foreground = new SolidColorBrush(Color.FromRgb(167, 183, 200)) };
                DockPanel.SetDock(hint, Dock.Right);
                header.Children.Add(hint);
            }
            header.Children.Add(new TextBlock { Text = Title, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(242, 209, 154)), FontSize = 17 });
            layout.Children.Add(view);
            shade.MouseLeftButtonDown += (sender, e) =>
            {
                if (e.OriginalSource != shade)
                    return;
                e.Handled = true;
                Close();
            };
            PreviewMouseWheel += OnWheel;
            PreviewKeyDown += (sender, e) =>
            {
                if (e.Key != Key.Escape && e.Key != Key.Left && e.Key != Key.Right)
                    return;
                e.Handled = true;
                if (e.Key == Key.Escape)
                    Close();
                else
                    Step(e.Key == Key.Right);
            };
        }

        private void OnWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;
            if (Math.Sign(wheelDelta) != Math.Sign(e.Delta))
                wheelDelta = 0;
            wheelDelta += e.Delta;
            while (Math.Abs(wheelDelta) >= Mouse.MouseWheelDeltaForOneLine)
            {
                Step(wheelDelta < 0);
                wheelDelta -= Math.Sign(wheelDelta) * Mouse.MouseWheelDeltaForOneLine;
            }
        }

        private void Step(bool forward)
        {
            var command = forward ? next : back;
            if (command.CanExecute(null))
                command.Execute(null);
        }
    }


    // Only the details template hosts this element. Its visibility controls the timer;
    // the hidden data shelf and the grid view must never start their own slideshow.
    public sealed class GallerySlides : Grid
    {
        private readonly Choices options;
        private readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background);
        private readonly Image previous = new Image { Stretch = Stretch.Uniform };
        private readonly List<string> paths = new List<string>();
        private Window owner;
        private object novel;
        private string maxSexuality, maxViolence;
        private int generation, index;
        public Image Front { get; private set; }

        internal GallerySlides(Choices choices)
        {
            options = choices;
            Front = new Image { Stretch = Stretch.Uniform };
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
            Children.Add(previous);
            Children.Add(Front);
            timer.Tick += delegate { Advance(); };
            IsVisibleChanged += delegate { Restart(); };
            Loaded += delegate
            {
                owner = Window.GetWindow(this);
                if (owner != null)
                    owner.StateChanged += WindowChanged;
                options.PropertyChanged += SettingsChanged;
                Restart();
            };
            Unloaded += delegate
            {
                options.PropertyChanged -= SettingsChanged;
                if (owner != null)
                    owner.StateChanged -= WindowChanged;
                owner = null;
                Stop();
            };
        }

        private void WindowChanged(object sender, EventArgs e)
        {
            if (owner.WindowState == WindowState.Minimized || paths.Count == 0)
                Restart();
        }

        private void SettingsChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Slideshow")
                Restart();
            else if (e.PropertyName == "SlideSeconds" && timer.IsEnabled)
                Schedule();
        }

        internal void SetGallery(object nexus, object vn)
        {
            string sex = Source.Text(nexus, "ScreenshotsMaxSexualityLevel");
            string violence = Source.Text(nexus, "ScreenshotsMaxViolenceLevel");
            if (ReferenceEquals(vn, novel) && sex == maxSexuality && violence == maxViolence)
                return;
            novel = vn;
            maxSexuality = sex;
            maxViolence = violence;
            Restart();
        }

        private static bool Allowed(string level, string limit, string low, string middle, string high)
        {
            return level == low || (level == middle && (limit == middle || limit == high)) || (level == high && limit == high);
        }

        private void Stop()
        {
            generation++;
            timer.Stop();
            paths.Clear();
            Front.BeginAnimation(OpacityProperty, null);
            previous.Source = Front.Source = null;
        }

        private void Restart()
        {
            Stop();
            if (!IsLoaded || !IsVisible || !options.Slideshow || novel == null ||
                (owner != null && owner.WindowState == WindowState.Minimized))
                return;

            foreach (var image in Source.Many(novel, "Screenshots"))
            {
                var uri = Source.Read(image, "Url") as Uri;
                if (uri == null || !uri.IsAbsoluteUri || uri.Scheme != Uri.UriSchemeHttps || uri.Host != "t.vndb.org" ||
                    !Regex.IsMatch(uri.AbsolutePath, @"^/sf/[0-9]+/[0-9]+\.(jpg|png|webp)$") ||
                    !Allowed(Source.Text(image, "SexualityLevel"), maxSexuality, "Safe", "Suggestive", "Explicit") ||
                    !Allowed(Source.Text(image, "ViolenceLevel"), maxViolence, "Tame", "Violent", "Brutal"))
                    continue;
                var path = Path.Combine(options.Cache, uri.Host + uri.AbsolutePath.Replace('/', '_'));
                if (!paths.Contains(path) && File.Exists(path))
                    paths.Add(path);
            }
            index = 0;
            if (paths.Count > 0)
                Advance();
        }

        private static BitmapImage Decode(string path)
        {
            try
            {
                using (var file = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.StreamSource = file;
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.EndInit();
                    image.Freeze();
                    return image;
                }
            }
            catch (Exception e)
            {
                if (e is OutOfMemoryException)
                    throw;
                return null;
            }
        }

        private void Advance()
        {
            timer.Stop();
            if (paths.Count == 0)
                return;
            int request = generation;
            string path = paths[index];
            // Never block navigation on a large JPEG, or apply a late frame to a different game.
            System.Threading.ThreadPool.QueueUserWorkItem(delegate
            {
                var bitmap = Decode(path);
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (request != generation)
                        return;
                    if (bitmap == null)
                    {
                        paths.RemoveAt(index);
                        if (index >= paths.Count)
                            index = 0;
                        if (paths.Count > 1 || Front.Source == null)
                            Advance();
                        return;
                    }
                    previous.Source = Front.Source;
                    Front.Source = bitmap;
                    if (previous.Source != null)
                    {
                        var fade = new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(320));
                        fade.FillBehavior = System.Windows.Media.Animation.FillBehavior.Stop;
                        fade.Completed += delegate { previous.Source = null; };
                        Front.BeginAnimation(OpacityProperty, fade);
                    }
                    index = (index + 1) % paths.Count;
                    if (paths.Count > 1)
                        Schedule();
                }));
            });
        }

        private void Schedule()
        {
            timer.Stop();
            timer.Interval = TimeSpan.FromSeconds(options.SlideSeconds);
            timer.Start();
        }
    }

    public sealed class Shelf : PluginUserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void Changed(params string[] names)
        {
            var h = PropertyChanged;
            if (h != null)
                foreach (string n in names)
                    h(this, new PropertyChangedEventArgs(n));
        }

        public Choices Options { get; private set; }

        private List<Member> cast = new List<Member>();
        private int offset;
        private bool hide = true;
        private bool pending;
        private bool hasRecords;
        public bool HideSpoilers
        {
            get
            {
                return hide;
            }

            set
            {
                if (value == hide)
                    return;
                hide = value;
                Rebuild();
                Changed("HideSpoilers");
            }
        }

        public Member Current { get; private set; }
        public BitmapSource StageImage { get; private set; }

        public Visibility HasCast
        {
            get
            {
                return hasRecords ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public Visibility ShowPeople
        {
            get
            {
                return cast.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public Visibility HasGallery { get; private set; }
        public GallerySlides Slides { get; private set; }

        public Visibility HasPages
        {
            get
            {
                return cast.Count > 6 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public List<Member> Page { get; private set; }

        public string Counter
        {
            get
            {
                return cast.Count == 0 ? "" : (offset / 6 + 1) + "   /   " + ((cast.Count + 5) / 6);
            }
        }

        public string CountLabel
        {
            get
            {
                return "登場人物    /    " + cast.Count;
            }
        }

        public ICommand Prev { get; private set; }
        public ICommand Next { get; private set; }
        public ICommand Edit { get; private set; }
        public ICommand Gallery { get; private set; }
        public ICommand Open { get; private set; }
        public ICommand OpenVoice { get; private set; }
        public ICommand ToTop { get; private set; }
        public ICommand OnStage { get; private set; }
        public string JapaneseTitle { get; private set; }

        public Shelf(Choices options)
        {
            Options = options;
            Slides = new GallerySlides(options);
            Page = new List<Member>();
            HasGallery = Visibility.Collapsed;
            DataContextChanged += (s, e) =>
            {
                var old = e.OldValue as INotifyPropertyChanged;
                var next = e.NewValue as INotifyPropertyChanged;
                if (old != null)
                    old.PropertyChanged -= Incoming;
                if (next != null)
                    next.PropertyChanged += Incoming;
                Queue();
            };
            PropertyChangedEventManager.AddHandler(options, OnChoice, "NameMode");
            Prev = new Click(p => Move(-1));
            Next = new Click(p => Move(1));
            Edit = new Click(p => Options.Edit(Current));
            Open = new Click(p =>
            {
                if (Current != null)
                    Run("OpenCharacterVndbPageCommand", Current.Raw);
            });
            OpenVoice = new Click(p =>
            {
                if (Current != null && Current.Staff != null)
                    Run("OpenStaffVndbPageCommand", Current.Staff);
            });
            Gallery = new Click(p =>
            {
                if (DataContext == null)
                    return;
                var origin = p as DependencyObject ?? this;
                if (GalleryWindow.TryOpen(DataContext, Window.GetWindow(origin)))
                    return;
                var m = DataContext.GetType().GetMethods().FirstOrDefault(x => x.Name == "OpenVisualNovelScreenshots" && x.GetParameters().Length == 1);
                try
                {
                    if (m != null)
                        m.Invoke(DataContext, new object[] { null });
                }
                catch (System.Reflection.TargetInvocationException)
                {
                    MessageBox.Show("请从 VNDB 详情的截图页打开画廊。", "月汐");
                }
            });
            ToTop = new Click(p =>
            {
                var scroll = p as ScrollViewer;
                if (scroll != null)
                    scroll.ScrollToTop();
            });
            OnStage = new Click(p =>
            {
                var tab = p as RadioButton;
                if (tab != null)
                {
                    Options.Stage = true;
                    tab.SetCurrentValue(RadioButton.IsCheckedProperty, true);
                    var sc = FindScroll(tab);
                    if (sc != null)
                        sc.ScrollToTop();
                }
            });
        }

        private static ScrollViewer FindScroll(DependencyObject obj)
        {
            while (obj != null && !(obj is ScrollViewer))
                obj = VisualTreeHelper.GetParent(obj);
            return obj as ScrollViewer;
        }

        private void Run(string key, object arg)
        {
            var cmd = Source.Read(DataContext, key) as ICommand;
            if (cmd != null && cmd.CanExecute(arg))
                cmd.Execute(arg);
        }

        private void OnChoice(object sender, PropertyChangedEventArgs e)
        {
            foreach (var item in cast)
                item.UpdateNames();
            Changed("Current");
        }

        public override void GameContextChanged(Game oldGame, Game newGame)
        {
            hide = true;
            Clear();
            Queue();
        }

        private void Incoming(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActiveVisualNovel" || e.PropertyName == "CharacterWrappers" || e.PropertyName == "CharactersTabVisibility" ||
                e.PropertyName == "ScreenshotsMaxSexualityLevel" || e.PropertyName == "ScreenshotsMaxViolenceLevel" || string.IsNullOrEmpty(e.PropertyName))
                Queue();
        }

        private void Queue()
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(Queue));
                return;
            }

            if (pending)
                return;
            pending = true;
            Dispatcher.BeginInvoke(DispatcherPriority.DataBind, new Action(() =>
            {
                pending = false;
                Rebuild();
            }));
        }

        private void Clear()
        {
            Slides.SetGallery(null, null);
            hasRecords = false;
            cast.Clear();
            Page = new List<Member>();
            Current = null;
            StageImage = null;
            offset = 0;
            JapaneseTitle = "";
            HasGallery = Visibility.Collapsed;
            Changed("HasCast", "ShowPeople", "HasPages", "HasGallery", "Page", "Current", "StageImage", "Counter", "CountLabel", "JapaneseTitle", "HideSpoilers");
        }

        private void Rebuild()
        {
            try
            {
                var nexus = DataContext as PluginUserControl;
                var vn = Source.Read(nexus, "ActiveVisualNovel");
                if (nexus == null || vn == null || GameContext == null || nexus.GameContext == null || nexus.GameContext.Id != GameContext.Id)
                {
                    Clear();
                    return;
                }

                var old = Current == null ? "" : Current.Key;
                var roles = new[]
                {
                    "Main",
                    "Primary",
                    "Side",
                    "Appears"
                };
                var all = Source.Many(nexus, "CharacterWrappers").Where(w => Source.Read(w, "Character") != null).ToList();
                hasRecords = all.Count != 0;
                var wrappers = all.Where(w => !hide || Source.Text(w, "SpoilerLevel") == "None").OrderBy(w => Array.IndexOf(roles, Source.Text(w, "Role")));
                cast = wrappers.Select((w, i) => new Member(this, w, i)).ToList();
                Slides.SetGallery(nexus, vn);
                HasGallery = Source.Many(vn, "Screenshots").Any() ? Visibility.Visible : Visibility.Collapsed;
                var ja = Source.Many(vn, "Titles").FirstOrDefault(t => Regex.IsMatch(Source.Text(t, "Language"), "^(ja|japanese)$", RegexOptions.IgnoreCase));
                JapaneseTitle = Source.Text(ja, "Title");
                if (JapaneseTitle == "")
                    JapaneseTitle = Source.Text(vn, "AlternativeTitle");
                if (JapaneseTitle == GameContext.Name || !Regex.IsMatch(JapaneseTitle, @"[\u3040-\u9fff]"))
                    JapaneseTitle = "";
                var target = cast.Find(x => x.Key == old) ?? cast.FirstOrDefault();
                offset = target == null ? 0 : cast.IndexOf(target) / 6 * 6;
                Page = cast.Skip(offset).Take(6).ToList();
                Select(target);
                Changed("HasCast", "ShowPeople", "HasPages", "HasGallery", "Page", "Counter", "CountLabel", "JapaneseTitle");
            }
            catch (Exception e)
            {
                if (e is OutOfMemoryException)
                    throw;
                Clear();
            }
        }

        private void Move(int direction)
        {
            if (cast.Count < 1)
                return;
            int count = (cast.Count + 5) / 6;
            offset = ((offset / 6 + count + direction) % count) * 6;
            Page = cast.Skip(offset).Take(6).ToList();
            Select(Page[0]);
            Changed("Page", "Counter");
        }

        public void Select(Member item)
        {
            if (Current != null)
                Current.Mark(false);
            Current = item;
            if (item != null)
                item.Mark(true);
            StageImage = item == null ? null : Source.Portrait(Options, item.Key, item.ImageData, true);
            Changed("Current", "StageImage");
        }
    }
}
