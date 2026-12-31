#region using
using Crystallography;
using Crystallography.Controls;
using CsvHelper;
// using CsvHelper.Configuration.Attributes; // (261106Ch) CsvHelper 34 attributes are in CsvHelper.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
//using System.Net; // 261111Cl コメントアウト: 未使用
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static IronPython.Modules._ast; // 261111Cl コメントアウト: 未使用 (IDE の自動補完の残骸)
#endregion

namespace CSManager;

public partial class FormMain : Form
{
    #region フィールド、プロパティ
    public static string UserAppDataPath => new DirectoryInfo(Application.UserAppDataPath).Parent.FullName + @"\";
    public static string ExecutingPath => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"\";


    Lock lockObj = new();
    private Stopwatch stopwatch { get; set; } = new Stopwatch();
    bool skipProgressEvent { get; set; } = false;

    private Crystallography.Controls.CommonDialog initialDialog;

    private IProgress<(long, long, long, string)> ip;//IReport
    // 260625Cl 変更: 非en→Japanese だと de/fr 等の新言語が日本語側へ落ちるため、ja のみ Japanese・他は英語フォールバックへ。
    //public static Languages CurrentLanguage => Thread.CurrentThread.CurrentUICulture.Name == "en" ? Languages.English : Languages.Japanese;
    public static Languages CurrentLanguage => Thread.CurrentThread.CurrentUICulture.Name == "ja" ? Languages.Japanese : Languages.English;

    #endregion

    #region 起動、終了

    public FormMain()
    {
        ip = new Progress<(long, long, long, string)>(o => reportProgress(o));//IReport
        // 260625Cl 変更: カルチャ復元は Program.Main へ前出しした (SetDefaultFont(GetUIFont()) が言語別フォントを
        //   正しく選ぶため、フォーム生成前に CurrentUICulture を確定させる必要がある)。Resolve で N 言語対応。
        // 旧: ここで en/ja 二値に丸めていた。
        //var regKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Crystallography\\CSManager");
        //try
        //{
        //    var culture = (string)regKey.GetValue("Culture", Thread.CurrentThread.CurrentUICulture.Name);
        //    Thread.CurrentThread.CurrentUICulture = culture.ToLower().StartsWith("ja") ? new CultureInfo("ja") : new CultureInfo("en");
        //}
        //catch { }

        InitializeComponent();

        recalculateDensityFormulaAndDvaluesToolStripMenuItem.Click += RecalculateDensityFormulaAndDvaluesToolStripMenuItem_Click;

        ReadMeGenerator.WriteReadMeFile(
         "CSManager   " + Version.VersionAndDate,
         Version.Introduction,
         Version.Manual,
         Version.CopyRight,
         Version.Condition,
         Version.Exemption,
         Version.Address, //260407Cl Adress -> Address
         Version.Acknowledge,
         Version.History);

        searchCrystalControl.CrystalDatabaseControl = crystalDatabaseControl;

        workerAllImport.ProgressChanged += WorkerAllImport_ProgressChanged;
        workerAllImport.DoWork += WorkerAllImport_DoWork;
        workerAllImport.RunWorkerCompleted += WorkerAllImport_RunWorkerCompleted;
    }


    private void FormMain_Load(object sender, EventArgs e)
    {
        // 260625Cl 追加: Portable-Zip版は実行フォルダに README-PORTABLE.txt を同梱する (MSI版には無い)。
        //   この場合インストーラ(MSI)による更新が成立しないため、Update メニューを非表示にする (PDIndexer 同方式)。
        if (File.Exists(Path.Combine(AppContext.BaseDirectory, "README-PORTABLE.txt")))
            programUpdatesToolStripMenuItem.Visible = false;

        //#if !DEBUG
        //           Ngen.Compile(new string[] { "Crystallography.dll", "Crystallography.Control.dll", "CSManager.exe" });
        //#endif

        //ユーザーパスにxmlファイルをコピー
        var appPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + @"\";
        // if (File.Exists(appPath + "AMCSD.cdb3")) // 261201Cl 変更前 (2 行)
        //     File.Copy(appPath + "AMCSD.cdb3", UserAppDataPath + "AMCSD.cdb3", true);
        if (File.Exists(appPath + "AMCSD.cdb4")) // 261201Cl 変更 (cdb4)
            // File.Copy(appPath + "AMCSD.cdb4", UserAppDataPath + "AMCSD.cdb4", true); // 261202Cl 変更前
            try { File.Copy(appPath + "AMCSD.cdb4", UserAppDataPath + "AMCSD.cdb4", true); } // 261202Cl 変更 (作者の決定): 別の CSManager が読んでいる間 (同時の起動) は写せない。起動は続け、手元の写しを使う
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }

        //UserAppDataPathに空フォルダがあったら削除
        // foreach (var dir in Directory.GetDirectories(UserAppDataPath)) // 261202Cl 変更前 (3 行): 2 つ同時に起動すると、もう一方が消したフォルダーを調べて例外になり、起動が途中で止まった
        //     if (!Directory.EnumerateFileSystemEntries(dir).Any())
        //         Directory.Delete(dir);
        foreach (var dir in Directory.GetDirectories(UserAppDataPath))
            try
            {
                if (!Directory.EnumerateFileSystemEntries(dir).Any())
                    Directory.Delete(dir);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } // 261202Cl 追加 (作者の決定): 消せなくても起動は続ける

        initialDialog = new Crystallography.Controls.CommonDialog
        {
            Owner = this,
            DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.Initialize,
            Software = Version.Software,
            VersionAndDate = Version.VersionAndDate,
            History = Version.History,
            Hint = Version.Hint,
        };

        // 260625Cl 変更: English/Japanese 固定2項目のチェック設定から、SupportedCultures 駆動の動的メニュー生成へ。
        //   言語を増やすときは SupportedCultures.cs で Released=true にするだけ (Designer 編集不要)。
        //englishToolStripMenuItem.Checked = Thread.CurrentThread.CurrentUICulture.Name != "ja";
        //japaneseToolStripMenuItem.Checked = !englishToolStripMenuItem.Checked;
        PopulateLanguageMenu();
        UpdateLanguageMenuChecks(Crystallography.SupportedCultures.Current.Name);

        initialDialog.Show();
        Application.DoEvents();
        initialDialog.progressBar.Value = (int)(initialDialog.progressBar.Maximum * 0.1);

        initialDialog.progressBar.Value = (int)(initialDialog.progressBar.Maximum * 0.4);

        this.Text = "CSManager   " + Version.VersionAndDate;

        initialDialog.progressBar.Value = (int)(initialDialog.progressBar.Maximum * 0.7);

        //AMCSDデータベースを読み込む
        if (readDefaultDatabaseOnNextBootToolStripMenuItem.Checked)
            toolStripMenuItemReadDefault1_Click(new object(), new EventArgs());

        initialDialog.progressBar.Value = (int)(initialDialog.progressBar.Maximum * 1.0);

        if (initialDialog.AutomaticallyClose)
            initialDialog.Visible = false;

        readRegistry();

        toolStripMenuItemReadDefault1.Text = toolStripMenuItemReadDefault1.Text.Replace("###", Version.AMCSD.ToString("N0"));
        toolStripMenuItemReadDefault2.Text = toolStripMenuItemReadDefault2.Text.Replace("###", Version.COD.ToString("N0"));

        //if (!File.Exists(UserAppDataPath + "CSManagerSetup.msi"))
        //    File.Delete(UserAppDataPath + "CSManagerSetup.msi");
        // 261111Cl バグ修正: 条件が反転していた (存在しないときだけ削除 = 何もしない。残ったインストーラが消えなかった)。PDIndexer の 260712Cl と同じ修正
        if (File.Exists(UserAppDataPath + "CSManagerSetup.msi"))
            try { File.Delete(UserAppDataPath + "CSManagerSetup.msi"); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } // 261111Cl 使用中などで消せなければ次回の起動に任せる (起動を止めない)
        //Directory.Delete(Application.UserAppDataPath, true); // 261111Cl 削除 (作者の判断): 起動のたびに消すのをやめる。
        //  Application.UserAppDataPath (…\<会社名>\CSManager\<版>\) は、参照しただけで WinForms が作る空のフォルダ。CSManager のデータはその親 (UserAppDataPath) に置く。
        //  この空の版フォルダを残さないための行と思われるが (2019 年の最初のコミットからあり、意図の記録は無い)、
        //  (1) 上の「UserAppDataPath に空フォルダがあったら削除」で既に消えている (2) この後 UserAppDataPath を参照するたびに作り直される (データベースの読み込み・更新の確認など)
        //  (3) 中身ごと消す (recursive) うえ、エクスプローラーで開いているなどで消せないと、FormMain_Load の例外になって起動が止まる。

        crystalControl.atomControl.AppearanceTabVisible = true;
    }

    // 260704Cl 追加: GuiCapture (--capture) 実行時は設定を保存しない (キャプチャ用のカルチャ・ウィンドウ状態でユーザー設定を汚染しないため)
    internal bool SuppressRegistrySave = false;

    // 260704Cl 追加: GuiCapture 用ヘルパー (crystalDatabaseControl は private のため internal で公開)
    internal void LoadDefaultDatabaseForCapture() => crystalDatabaseControl.AMCSD_Checked = true;
    // AMCSD 読み込みは非同期に進むため、行数だけでは早撮りになる。GuiCapture 側で
    // 「Enabled かつ 行数 > 0 かつ 行数が増えなくなった」ことを確認して撮影する。
    internal bool DatabaseEnabledForCapture => crystalDatabaseControl.Enabled;
    internal int DatabaseRowCountForCapture => crystalDatabaseControl.Table.Rows.Count;

    private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!SuppressRegistrySave)// 260704Cl 追加
            saveRegistry();
        e.Cancel = false;
    }
    private void readRegistry()
    {
        var regKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Crystallography\\CSManager");
        if (regKey == null) return;
        if ((int)regKey.GetValue("MainLocationY", this.Location.Y) > 0)
        {
            this.Width = (int)regKey.GetValue("MainWidth", this.Width);
            this.Height = (int)regKey.GetValue("MainHeight", this.Height);
            this.Location = new Point((int)regKey.GetValue("MainLocationX", this.Location.X),
                (int)regKey.GetValue("MainLocationY", this.Location.Y));
        }
        if (initialDialog != null)
        {
            initialDialog.Location = new Point(Location.X + Width / 2 - initialDialog.Width / 2, Location.Y + Height / 2 - initialDialog.Height / 2);
            initialDialog.AutomaticallyClose = (string)regKey.GetValue("initialDialog.AutomaricallyClose", "False") == "True";
        }
        readDefaultDatabaseOnNextBootToolStripMenuItem.Checked = (string)regKey.GetValue("readDefaultDatabaseOnNextBootToolStripMenuItem.Checked", "False") == "True";
        regKey.Close();
    }
    private void saveRegistry()
    {
        var regKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Crystallography\\CSManager");
        if (regKey == null) return;

        regKey.SetValue("Culture", Thread.CurrentThread.CurrentUICulture.Name);
        regKey.SetValue("MainWidth", this.Width);
        regKey.SetValue("MainHeight", this.Height);
        regKey.SetValue("MainLocationX", this.Location.X);
        regKey.SetValue("MainLocationY", this.Location.Y);
        regKey.SetValue("readDefaultDatabaseOnNextBootToolStripMenuItem.Checked", readDefaultDatabaseOnNextBootToolStripMenuItem.Checked);
        regKey.SetValue("initialDialog.AutomaricallyClose", initialDialog.AutomaticallyClose);
        regKey.Close();
    }

    #endregion

    #region 進捗状況報告
    private void reportProgress((long current, long total, long elapsedMilliseconds, string message) o)
       => reportProgress(o.current, o.total, o.elapsedMilliseconds, o.message);

    /// <summary>
    /// 進捗状況を更新
    /// </summary>
    /// <param name="current"></param>
    /// <param name="total"></param>
    /// <param name="elapsedMilliseconds">経過時間</param>
    /// <param name="message">メッセージ</param>
    /// <param name="interval">何回に一回更新するか</param>
    /// <param name="sleep"></param>
    /// <param name="showPercentage"></param>
    /// <param name="showEllapsedTime"></param>
    /// <param name="showRemainTime"></param>
    /// <param name="digit"></param>
    private void reportProgress(long current, long total, long elapsedMilliseconds, string message,
        int sleep = 0, bool showPercentage = true, bool showEllapsedTime = true, bool showRemainTime = true, int digit = 1)
    {
        if (skipProgressEvent || current > total)
            return;

        try
        {
            skipProgressEvent = true;
            toolStripProgressBar.Maximum = 100000;
            var ratio = (double)current / total;
            toolStripProgressBar.Value = (int)(ratio * 100000);
            var ellapsedSec = elapsedMilliseconds / 1E3;
            var format = $"f{digit}";

            if (showPercentage) message += $" Completed: {(ratio * 100).ToString(format)} %.";
            if (showEllapsedTime) message += $" Elapsed time: {ellapsedSec.ToString(format)} sec.";
            if (showRemainTime) message += $" Remaining time: {(ellapsedSec / current * (total - current)).ToString(format)} sec.";

            toolStripStatusLabel.Text = message;

            //Application.DoEvents(); // 261111Cl コメントアウト: reportProgress は ip (コンストラクタで生成した Progress<T>) 経由でしか呼ばれず、UI スレッドへ非同期に Post 済み

            if (sleep != 0) Thread.Sleep(sleep);
        }
        catch (Exception e)
        {
#if DEBUG
            MessageBox.Show(e.ToString());
#else
            _ = e; // 261105Cl 追加: Release で e 未使用 (CS0168) になるのを抑制。挙動は不変
#endif
        }
        finally { skipProgressEvent = false; }
    }

    /// <summary>
    /// crystalDatabaseControlからの進捗イベント
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="progress"></param>
    /// <param name="message"></param>
    private void crystalDatabaseControl_ProgressChanged(object sender, double progress, string message)
    {
        if (message.StartsWith("Total loading time", StringComparison.Ordinal)) // 261202Cl 追加: 読み込みの終わり
            ShowSelectedCrystal();
        if (skipProgressEvent) return;
        try
        {
            skipProgressEvent = true;
            toolStripProgressBar.Value = (int)(progress * toolStripProgressBar.Maximum);
            toolStripStatusLabel.Text = message;
            //Application.DoEvents(); // 261111Cl コメントアウト: 発生元は BackgroundWorker の ProgressChanged / RunWorkerCompleted (UI スレッド) と、自分で DoEvents する同期ループ (RecalculateDensityAndFormula・検索) だけ
        }
        catch { }
        finally { skipProgressEvent = false; }
    }

    private void SearchCrystalControl_ProgressChanged(object sender, double progress, string message)
    {
        if (message.StartsWith("Completion of search", StringComparison.Ordinal) || message.StartsWith("Search failed", StringComparison.Ordinal)) // 261202Cl 追加: 検索の終わり
            ShowSelectedCrystal();
        if (skipProgressEvent) return;
        try
        {
            skipProgressEvent = true;
            toolStripProgressBar.Value = (int)(progress * toolStripProgressBar.Maximum);
            toolStripStatusLabel.Text = message;
            //Application.DoEvents(); // 261111Cl コメントアウト: 発生元は BackgroundWorker の ProgressChanged / RunWorkerCompleted (UI スレッド) と、自分で DoEvents する同期ループ (RecalculateDensityAndFormula・検索) だけ
        }
        catch { }
        finally { skipProgressEvent = false; }
    }

    #endregion

    #region データベース読み込み/書き込み関連

    /// <summary>
    /// データベース読み込み
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    //private void readDatabaseToolStripMenuItem_Click(object sender, EventArgs e) // 261111Cl 変更前
    private async void readDatabaseToolStripMenuItem_Click(object sender, EventArgs e) // 261111Cl 変更: async void (複数のファイルを順に読む)
    {
        var dialog = new OpenFileDialog
        {
            //Filter = "Database File[*.cdb;*.cdb2;*.cdb2]|*.cdb;*.cdb2;*.cdb3",
            Filter = "Database File[*.cdb4]|*.cdb4", // 261201Cl 変更 (cdb4) // 261111Cl 変更: ReadDatabase が読めるのは .cdb3 だけ (.cdb / .cdb2 は選べても読み込まれなかった)
            Multiselect = true
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            //for (int i = 0; i < dialog.FileNames.Length; i++) // 261111Cl 変更前: ReadDatabase は読み込みを始めてすぐ戻り、読み込み中の呼び出しは黙って捨てるので、2 件目以降が読まれていなかった
            //    crystalDatabaseControl.ReadDatabase(dialog.FileNames[i]);
            try
            {
                foreach (var fileName in dialog.FileNames) // 261111Cl: 1 件ずつ、読み込みの完了を待ってから次を読む (失敗したファイルはダイアログで知らせて次へ進む)
                    await crystalDatabaseControl.ReadDatabaseAsync(fileName);
            }
            catch (Exception ex) { MessageBox.Show($"{ex}\r\nFailed to load database. Sorry."); } // 261111Cl 追加: 進捗の表示などで起きた例外 (読み込みの失敗は ReadDatabaseAsync が知らせる)
    }

    /// <summary>
    /// データベース書き込み
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void saveDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var dlg = new SaveFileDialog() { Filter = "Database File[*.cdb4]|*.cdb4" }; // 261201Cl 変更 (cdb4)
        if (dlg.ShowDialog() == DialogResult.OK)
            crystalDatabaseControl.SaveDatabase(dlg.FileName);
    }

    /// <summary>
    /// AMCSDデータベース読み込み
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void toolStripMenuItemReadDefault1_Click(object sender, EventArgs e)
    {
        crystalDatabaseControl.AMCSD_Checked = true;
        //if (File.Exists(UserAppDataPath + "AMCSD.cdb3"))
        //    //readDatabase(UserAppDataPath + "AMCSD.cdb3");
        //    crystalDatabaseControl.ReadDatabase(UserAppDataPath + "AMCSD.cdb3");
    }
    #endregion

    #region CODデータベースのダウンロードや読み込み. 

    /// <summary>
    /// CODデータベースのダウンロードや読み込み. 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void toolStripMenuItemReadDefault2_Click(object sender, EventArgs e)
    {
        crystalDatabaseControl.COD_Checked = true;
        //crystalDatabaseControl.ReadCOD();


        //var (Valid, DataNum, FileNum, FileSizes, CheckSums) = crystalDatabaseControl.CheckDatabaseFiles(UserAppDataPath + "COD.cdb3", true);
        //string urlHeader = "https://github.com/seto77/CSManager/raw/master/COD/";
        //if (Valid)
        //{//適切にダウンロードされている場合
        //    try//web上に新しいデータがあるかどうかをチェック
        //    {
        //        if (new WebClient().DownloadData(new Uri(urlHeader + "COD.cdb3")).SequenceEqual(File.ReadAllBytes(UserAppDataPath + "COD.cdb3")))
        //        {//ローカルのCODが最新版の場合
        //            crystalDatabaseControl.ReadDatabase(UserAppDataPath + "COD.cdb3");
        //            return;
        //        }
        //        else
        //        {//更新版が存在する場合
        //            var result = MessageBox.Show("Now, new database is available.\r\n  Download and load the new database: YES\r\n" +
        //                "  Use the current database: No\r\n  Cancel database loading: Cancel", "  New database is available", MessageBoxButtons.YesNoCancel);

        //            if (result == DialogResult.No) //Noの場合 (更新せずに現状を読み込む場合)
        //                crystalDatabaseControl.ReadDatabase(UserAppDataPath + "COD.cdb3");

        //            if (result == DialogResult.No || result == DialogResult.Cancel)//NoかCancelの場合
        //                return;
        //        }

        //    }
        //    catch //WEBが落ちている場合は、現状のCODを読み込む 
        //    {
        //        crystalDatabaseControl.ReadDatabase(UserAppDataPath + "COD.cdb3");
        //        return;
        //    }
        //}
        //else//CODデータが存在しないか、適切でない場合
        //{
        //    if (MessageBox.Show("Local COD database is missing.\r\n  Do you download the new database now ?", "Local COD database is missing.",
        //        MessageBoxButtons.YesNo) == DialogResult.No)
        //        return;
        //}

        ////ここからCODをダウンロード
        //try
        //{
        //    stopwatch.Restart();
        //    new WebClient().DownloadFile(new Uri(urlHeader + "COD.cdb3"), UserAppDataPath + "COD.cdb3");

        //    Directory.CreateDirectory(UserAppDataPath + "COD");

        //    (_, DataNum, FileNum, FileSizes, CheckSums) = crystalDatabaseControl.CheckDatabaseFiles(UserAppDataPath + "COD.cdb3", false);

        //    var wc = new MyWebClient[FileNum];
        //    var total = FileSizes.Sum();
        //    var current = new long[FileNum];
        //    var completedCount = 0;
        //    long n = 1;
        //    for (int i = 0; i < wc.Length; i++)
        //    {
        //        wc[i] = new MyWebClient();
        //        var _i = i;//このインスタンスで作成する必要あり
        //        wc[i].DownloadProgressChanged += (s, ev) =>
        //        {
        //            current[_i] = ev.BytesReceived;
        //            if (n++ % 100 == 0)
        //                ip.Report((current.Sum(), total, stopwatch.ElapsedMilliseconds,
        //               $"Dowonloading database.  {current.Sum() / 1E6:f0} MB / {total / 1E6:f0} MB.  "));
        //        };
        //        wc[i].DownloadFileCompleted += (s, ev) =>
        //        {
        //            if (!ev.Cancelled)
        //                completedCount++;
        //            if (completedCount == FileNum)
        //                crystalDatabaseControl.ReadDatabase(UserAppDataPath + "COD.cdb3");//読み込む
        //        };
        //    }

        //    for (int i = 0; i < wc.Length; i++)
        //        wc[i].DownloadFileAsync(new Uri($"{urlHeader}COD/COD.{i:000}"), $"{UserAppDataPath}COD\\COD.{i:000}");
        //}
        //catch
        //{
        //    MessageBox.Show("Failed to download new COD database. Sorry.", "Error", MessageBoxButtons.OK);
        //}
    }

    // 261105Cl 削除: 呼び出し側 (COD ダウンロード処理) はコメントアウト済みで未使用。WebClient は SYSLIB0014 (obsolete) のためクラスごとコメントアウト。
    //   復活させる場合は HttpClient (Timeout = 600 秒) で書き直すこと。
    //private class MyWebClient : WebClient
    //{
    //    protected override WebRequest GetWebRequest(Uri uri)
    //    {
    //        WebRequest w = base.GetWebRequest(uri);
    //        w.Timeout = 600 * 1000;
    //        return w;
    //    }
    //}
    #endregion

    #region 新しいAMCSDのデータベース (csv形式) の読み込み
    private void importAMCSDCSVToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "AMCSD CSV file | *.csv", };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        stopwatch.Restart();

        // using var reader = new StreamReader(dlg.FileName);
        // using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        // (261106Ch) Parse UTF-8 directly with SIMD; CsvHelper retains UTF-16/UTF-32 BOM detection.
        // Preserve the comma delimiter and errors for missing fields / malformed quotes from CsvHelper 33.
        using var csv = CsvReader.FromFile(dlg.FileName, new CsvReaderOptions
        {
            Separator = ',',
            MissingField = CsvMissingFieldHandling.Throw,
            MalformedData = CsvMalformedDataHandling.Throw
        });
        // (261106Ch) CsvHelper 34 also accepts case-insensitive / trimmed header aliases; keep 33's exact names.
        var headers = csv.Headers;
        if (headers.Count != 0)
        {
            ReadOnlySpan<string> requiredColumns =
            [
                "database_code_amcsd", "Mineral Name", "Ideal IMA Formula", "AMC File Contents", "Volume",
                "Pressure", "Temperature", "Chemistry", "AMC File", "CIF File", "DIF File", "File", "Reference ID"
            ];
            foreach (var column in requiredColumns)
                if (!headers.Contains(column, StringComparer.Ordinal))
                    throw new InvalidDataException($"Required AMCSD CSV column '{column}' is missing.");
        }
        // var records = csv.GetRecords<Amcsd>().ToArray();
        // (261106Ch) CsvHelper 33 returned no records for an empty file; 34's mapper otherwise rejects its absent header.
        Amcsd[] records = headers.Count == 0 ? [] : csv.GetRecords<Amcsd>().ToArray();

        c2Array = new Crystal2[records.Length];

        var failedFile = new List<(int Index, string code)>();

        Parallel.For(0, records.Length, i =>//foreach (var record in records)
        {
            try
            {
                var lines = records[i].AMC_File_Contents.Split(["\r\n", "\n"], StringSplitOptions.None);
                c2Array[i] = ConvertCrystalData.ConvertFromAmc(lines);
                if (c2Array[i] != null)
                {
                    (c2Array[i].lineD, c2Array[i].lineI, c2Array[i].formula, c2Array[i].density) = GetLinesFormulaDensity(c2Array[i]); // 261201Cl 変更 (cdb4)
                    c2Array[i].datatype = (byte)Crystal2.DataType.AMCSD;
                }
                else
                    throw new Exception("Failed to convert AMC data to Crystal2 object.");
            }
            // catch { lock (lockObj) failedFile.Add((i, records[i].database_code_amcsd)); } // 261201Cl 変更前
            catch { c2Array[i] = null; lock (lockObj) failedFile.Add((i, records[i].database_code_amcsd)); } // 261201Cl 変更: 途中まで変換した結晶を表に入れない
        });

        //失敗ファイルを書き込む
        using var writer = new StreamWriter(Path.GetDirectoryName(dlg.FileName) + "\\_failed.txt");
        failedFile.ForEach(e => writer.WriteLine($"{e.Index}: {e.code}"));

        #region デバッグコード
        if (AssemblyState.IsDebug)
            foreach (var i in failedFile.Select(e => e.Index))
            {
                try
                {
                    var lines = records[i].AMC_File_Contents.Split(["\r\n", "\n"], StringSplitOptions.None);
                    // c2Array[i] = ConvertCrystalData.ConvertFromAmc(lines); // 261202Cl 変更前
                    _ = ConvertCrystalData.ConvertFromAmc(lines); // 261202Cl 変更: 失敗を追うためだけに変換する (表には入れない)

                }
                catch { }
            }
        #endregion

        crystalDatabaseControl.AddCrystals(c2Array);
        toolStripStatusLabel.Text = $"Completed! {stopwatch.ElapsedMilliseconds / 1000.0:f1} sec elapsed. ({records.Length} total, {100.0 * failedFile.Count / records.Length:f2} % failed)...";
    }
    #region AMCSDデータを読み込むためのテンポラリなクラス
    /* (261106Ch) Previous reflection-based CsvHelper 33 mapping:
    class Amcsd // 261105Cl 変更: CS8981 (小文字のみの型名) 回避のため amcsd → Amcsd。CsvHelper の列対応は [Name] 属性なので影響なし
    {
        [Name("database_code_amcsd")] public string database_code_amcsd { get; set; }
        [Name("Mineral Name")] public string Mineral_Name { get; set; }
        [Name("Ideal IMA Formula")] public string Ideal_IMA_Formula { get; set; }
        [Name("AMC File Contents")] public string AMC_File_Contents { get; set; }
        [Name("Volume")] public string Volume { get; set; }
        [Name("Pressure")] public string Pressure { get; set; }
        [Name("Temperature")] public string Temperature { get; set; }
        [Name("Chemistry")] public string Chemistry { get; set; }
        [Name("AMC File")] public string AMC_File { get; set; }
        [Name("CIF File")] public string CIF_File { get; set; }
        [Name("DIF File")] public string DIF_File { get; set; }
        [Name("File")] public string File { get; set; }
        [Name("Reference ID")] public string Reference_ID { get; set; }
    }
    */
    [CsvRecord]
    internal partial class Amcsd // (261106Ch) CsvHelper 34 requires assembly visibility for its generated mapper.
    {
        [CsvColumn("database_code_amcsd")] public string database_code_amcsd { get; set; }
        [CsvColumn("Mineral Name")] public string Mineral_Name { get; set; }
        [CsvColumn("Ideal IMA Formula")] public string Ideal_IMA_Formula { get; set; }
        [CsvColumn("AMC File Contents")] public string AMC_File_Contents { get; set; }
        [CsvColumn("Volume")] public string Volume { get; set; }
        [CsvColumn("Pressure")] public string Pressure { get; set; }
        [CsvColumn("Temperature")] public string Temperature { get; set; }
        [CsvColumn("Chemistry")] public string Chemistry { get; set; }
        [CsvColumn("AMC File")] public string AMC_File { get; set; }
        [CsvColumn("CIF File")] public string CIF_File { get; set; }
        [CsvColumn("DIF File")] public string DIF_File { get; set; }
        [CsvColumn("File")] public string File { get; set; }
        [CsvColumn("Reference ID")] public string Reference_ID { get; set; }
    }
    #endregion
    #endregion

    /// <summary>
    /// Crystal2から粉末回折線, formula, densityを取得する
    /// </summary>
    /// <param name="c2"></param>
    /// <returns></returns>
    // 261201Cl 変更前 (cdb4): private static (float[] Dspacings, string Formula, float Density) GetPlanesFormulaDensity(Crystal2 c2) … (c.GetDspacingList(0.154, 200), …)
    private static (ushort[] LineD, byte[] LineI, string Formula, float Density) GetLinesFormulaDensity(Crystal2 c2)
    {
        if (c2.atoms.Count != 0)
        {
            var c = c2.ToCrystal();
            var (d, i) = c.GetPowderLines();
            return (d, i, c.ChemicalFormulaSum, (float)c.Density);
        }
        else
            return (null, null, "", 0);
    }

    #region ImportAll フォルダ内に存在する全てのCIF,AMCファイルを取得し、データベースに書き込む


    private void importAllCrystalsMenuItem_Click(object sender, EventArgs e) => GetAllImport();

    private BackgroundWorker workerAllImport = new() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
    private Crystal2[] c2Array = [];
    /// <summary>
    /// フォルダ内に存在する全てのCIF,AMCファイルを取得し、データベースに書き込む
    /// </summary>
    private void GetAllImport()
    {
        var dlg = new FolderBrowserDialog() { SelectedPath = "Y:" };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var current = new DirectoryInfo(dlg.SelectedPath);
        var fn = new List<string>();
        var dr = MessageBox.Show("Also search subdirectory?", "Serch option", MessageBoxButtons.YesNoCancel);
        if (dr == DialogResult.Cancel)
            return;
        foreach (var file in current.GetFiles("*", dr == DialogResult.Yes ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))  // ファイルの一覧表示
            if (file.FullName.EndsWith("amc") || file.FullName.EndsWith("cif"))
                fn.Add(file.FullName);

        fn.Reverse();
        c2Array = new Crystal2[fn.Count];
        stopwatch.Restart();
        workerAllImport.RunWorkerAsync((fn, dlg.SelectedPath));
    }


    private void WorkerAllImport_DoWork(object sender, DoWorkEventArgs e)
    {
        var failedFile = new List<string>();
        var (fn, selectedPath) = ((List<string>, string))e.Argument;
        int count = 0;
        //Parallel.For(0, fn.Count, new ParallelOptions { MaxDegreeOfParallelism = 1 }, j =>
        //{
        //    try
        //    {
        //        c2Array[j] = ConvertCrystalData.ConvertToCrystal2(fn[j]);
        //        if (c2Array[j] != null)
        //        {
        //            (c2Array[j].d, c2Array[j].formula, c2Array[j].density) = GetPlanesFormulaDensity(c2Array[j]);
        //            if (fn[j].EndsWith("cif"))
        //                c2Array[j].datatype = (byte)Crystal2.DataType.COD;
        //            else if(fn[j].EndsWith("amc"))
        //                c2Array[j].datatype = (byte)Crystal2.DataType.AMCSD;
        //        }
        //    }
        //    catch { c2Array[j] = null; }
        //
        //    if (c2Array[j] == null)
        //        lock (lockObj)
        //            failedFile.Add(Path.GetFileNameWithoutExtension(fn[j]));
        //
        //    if (Interlocked.Increment(ref count) % 200 == 0)
        //        workerAllImport.ReportProgress(0, (count, failedFile.Count, fn.Count));
        //}
        //);
        // 261111Cl 変更: MaxDegreeOfParallelism = 1 の Parallel.For は実質逐次なので、素の for にする (並列化はしない。順序も同じ昇順)
        for (int j = 0; j < fn.Count; j++)
        {
            try
            {
                c2Array[j] = ConvertCrystalData.ConvertToCrystal2(fn[j]);
                if (c2Array[j] != null)
                {
                    (c2Array[j].lineD, c2Array[j].lineI, c2Array[j].formula, c2Array[j].density) = GetLinesFormulaDensity(c2Array[j]); // 261201Cl 変更 (cdb4)
                    if (fn[j].EndsWith("cif"))
                        c2Array[j].datatype = (byte)Crystal2.DataType.COD;
                    else if(fn[j].EndsWith("amc"))
                        c2Array[j].datatype = (byte)Crystal2.DataType.AMCSD;
                }
            }
            catch { c2Array[j] = null; }

            if (c2Array[j] == null)
                failedFile.Add(Path.GetFileNameWithoutExtension(fn[j]));

            if (++count % 200 == 0)
                workerAllImport.ReportProgress(0, (count, failedFile.Count, fn.Count));
        }
        workerAllImport.ReportProgress(0, (fn.Count, failedFile.Count, fn.Count));

        //失敗ファイルを書き込む
        using var writer = new StreamWriter(selectedPath + "_failed.txt");
        foreach (var s in failedFile)
            writer.WriteLine(s);
    }

    private void WorkerAllImport_ProgressChanged(object sender, ProgressChangedEventArgs e)
    {
        var (i, fails, total) = ((int, int, int))e.UserState;
        if (i != total)
            ip.Report((i, total, stopwatch.ElapsedMilliseconds, $"Converting ({i}/{total}, {100.0 * fails / i:f2} % failed)..."));
        else
            ip.Report((i, total, stopwatch.ElapsedMilliseconds, $"Completed!  ({total} total, {100.0 * fails / i:f2} % failed)..."));
        //Application.DoEvents(); // 261111Cl コメントアウト: BackgroundWorker の ProgressChanged は UI スレッドで動き、ip.Report も UI スレッドへ Post するだけ
    }

    private void WorkerAllImport_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        crystalDatabaseControl.AddCrystals(c2Array);
    }
    #endregion

    #region その他のインポート系
    private void toolStripMenuItemImport_Click(object sender, EventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "*.cif, *.amc file | *.amc;*.cif" };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                // Crystal2 c = ConvertCrystalData.ConvertToCrystal(dlg.FileName).ToCrystal2(); // 261231Cl 変更前: 読めないと例外を黙って捨てていた
                // if (c != null)
                //     crystalDatabaseControl.AddCrystal(c);
                if (CrystalControl.ReadCrystalFile(dlg.FileName, showError: true) is Crystal c) // 261231Cl 変更 (作者の決定): 読めなかった理由と、読めたときの注意を出す
                    crystalDatabaseControl.AddCrystal(c.ToCrystal2());
            }
            //catch { } // 261231Cl 変更前
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } // 261231Cl 変更: 一覧に加えられなかったときも知らせる
        }
    }

    private void toolStripMenuItemImportPDI_Click(object sender, EventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "PDIndexer Crystal data *.xml | *.xml" };
        if (dlg.ShowDialog() == DialogResult.OK)
            readXml(dlg.FileName);
    }

    private void readXml(string filename)
    {
        var serializer = new System.Xml.Serialization.XmlSerializer(typeof(Crystal[]));
        //var fs = new System.IO.FileStream(filename, System.IO.FileMode.Open);
        //var cry = (Crystal[])serializer.Deserialize(fs);
        //fs.Close();
        Crystal[] cry;
        using (var fs = new System.IO.FileStream(filename, System.IO.FileMode.Open)) // 261111Cl 変更: 読み込み失敗の例外でもファイルを閉じる (閉じる時機は従来どおり読み込み直後)
            cry = (Crystal[])serializer.Deserialize(fs);
        for (int i = 0; i < cry.Length; i++)
        {
            cry[i].SetAxis();
            // crystalDatabaseControl.AddCrystal(Crystal2.FromCrystal(cry[i])); // 261201Cl 変更前
        }
        crystalDatabaseControl.AddCrystals(cry.Select(Crystal2.FromCrystal)); // 261201Cl 変更 (cdb4): まとめて足す (線を並列に作る)
    }
    #endregion

    #region crystalDatabaseControlからの結晶変更イベント
    /// <summary>261202Cl 追加: 編集欄を、データベースの選択行に合わせる。読み込みの終わりと、検索のやり直しの終わりに呼ぶ。
    /// 共有ライブラリ (Controls 59ad376) が、その間は CrystalChanged を出さなくなったので、合わせないと編集欄が前の結晶のまま残り、「入れ替え」が別の行を上書きする。
    /// 利用者が選んだのではないので、クリップボードへは送らない</summary>
    private void ShowSelectedCrystal()
    {
        if (crystalDatabaseControl.Crystal is { } c)
            crystalControl.Crystal = c;
    }

    private void crystalDatabaseControl_CrystalChanged(object sender, EventArgs e)
    {
        var c = crystalDatabaseControl.Crystal;
        if (c != null)
        {
            crystalControl.Crystal = crystalDatabaseControl.Crystal;
            Clipboard.SetDataObject(MemoryPackEx.Serialize(Crystal2.ID, crystalDatabaseControl.Crystal2));
        }
    }
    #endregion

    #region 

    //重複ファイルを削除
    private void checkDuplicatedFileToolStripMenuItem_Click(object sender, EventArgs e)
    {
        /*  //重複があるかどうかチェック
          List<Crystal2> list = new List<Crystal2>();
          for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
              list.Add((Crystal2)((DataRowView)(bindingSourceMain.List[i])).Row[0]);
          for (int i = 0; i < list.Count; i++)
          {
              Crystal2 src = list[i];//(Crystal2)((DataRowView)(bindingSourceMain.List[i])).Row[0];
              for (int k = i + 1; k < list.Count; k++)
              {
                  Crystal2 target = list[k];// (Crystal2)((DataRowView)(bindingSourceMain.List[k])).Row[0];
                  bool flag = false;
                  if (src.name == target.name && src.a == target.a && src.atoms.Count == target.atoms.Count)
                  {
                      flag = true;
                      if (src.b != target.b || src.c != target.c || src.alpha != target.alpha || src.beta != target.beta || src.gamma != target.gamma ||
                          src.sym != target.sym || src.atoms.Count != target.atoms.Count)
                          flag = false;
                      else
                          for (int l = 0; l < src.atoms.Count; l++)
                              if (src.atoms[l].Position[0] != target.atoms[l].Position[0] || src.atoms[l].Position[1] != target.atoms[l].Position[1] || src.atoms[l].Position[2] != target.atoms[l].Position[2])
                                  flag = false;
                  }
                  if (flag)
                  {
                      list.RemoveAt(k);
                      //bindingSourceMain.RemoveAt(k);
                      k--;
                  }
              }
          }

          dataSet.Tables[0].Clear();


          bindingNavigator1.Visible = dataGridViewMain.Visible = false;
          foreach (Crystal2 crystal in list)
          {
              dataSet.DataTable.Add(crystal);
              Application.DoEvents();
          }
          bindingNavigator1.Visible = dataGridViewMain.Visible = true;
        */
    }


    #endregion

    #region ドラッグドロップ
    private void FormMain_DragDrop(object sender, DragEventArgs e)
    {
        string[] fileName = (string[])e.Data.GetData(DataFormats.FileDrop, false);
        try
        {
            if (fileName.Length == 1)
            {
                //if (fileName[0].EndsWith("cdb"))
                if (fileName[0].EndsWith(".cdb4", StringComparison.OrdinalIgnoreCase)) // 261201Cl 変更 (cdb4) // 261111Cl バグ修正: "cdb" で終わるかだけを見ていたので .cdb3 を落としても何も起きなかった (ReadDatabase が読めるのは .cdb3 だけ)
                    crystalDatabaseControl.ReadDatabase(fileName[0]);
                if (fileName[0].EndsWith("xml"))
                    readXml(fileName[0]);
            }
        }
        catch { return; }
    }


    private void FormMain_DragEnter(object sender, DragEventArgs e)
        => e.Effect = (e.Data.GetData(DataFormats.FileDrop) != null) ? DragDropEffects.Copy : DragDropEffects.None;

    #endregion 

    #region データベースへの追加/削除など

    private void clearDatabaseToolStripMenuItem_Click(object sender, EventArgs e) => crystalDatabaseControl.ClearAll();
    private void buttonAddCrystal_Click(object sender, EventArgs e)
    {
        crystalControl.GenerateFromInterface();
        if (crystalControl.Crystal != null)
        {
            Crystal2 crystal2 = Crystal2.FromCrystal(crystalControl.Crystal);
            crystalDatabaseControl.AddCrystal(crystal2);
        }
    }

    private void buttonChangeCrystal_Click(object sender, EventArgs e)
    {
        crystalControl.GenerateFromInterface();
        Crystal2 crystal2;
        if (crystalControl.Crystal != null)
        {

            crystal2 = Crystal2.FromCrystal(crystalControl.Crystal);
            crystalDatabaseControl.ChangeCrystal(crystal2);
        }
    }

    private void buttonDeleteCrystal_Click(object sender, EventArgs e) => crystalDatabaseControl.DeleteCurrentCrystal();

    private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        => crystalDatabaseControl.DeleteCurrentCrystal();

    #endregion

    #region プログラムアップデート
    private async void programUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var sw = new Stopwatch();
        // 260625Cl 変更: arm64 ビルドは arm64 用インストーラ名を更新チェックに渡す (WiX移行 D-CS-4)。x64(エミュ実行含む)は CSManager-setup.msi。
        //   旧名 CSManagerSetup.msi は旧クライアント (既定 {software}Setup.msi) の自動更新互換のため release に同一バイトコピーを併置する。
        //旧: (var Title, var Message, var NeedUpdate, var URL, var Path) = ProgramUpdates.Check(Version.Software, Version.VersionAndDate);
        var installerAsset = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture == System.Runtime.InteropServices.Architecture.Arm64
            ? "CSManager-setup_arm64.msi" : "CSManager-setup.msi";
        (var Title, var Message, var NeedUpdate, var URL, var Path) = ProgramUpdates.Check(Version.Software, Version.VersionAndDate, installerAsset);

        if (!NeedUpdate)
            MessageBox.Show(Message, Title, MessageBoxButtons.OK);
        else if (MessageBox.Show(Message, Title, MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            sw.Restart();
            try
            {
                var progress = new Progress<(long Current, long Total, long ElapsedMilliseconds, string Message)>(p => ip.Report(p));
                await ProgramUpdates.DownloadFileWithProgressAsync(URL, Path, progress, sw);
                if (ProgramUpdates.Execute(Path))
                    Close();
                else
                    MessageBox.Show($"Failed to download {Path}. \r\nSorry!", "Error!");
            }
            catch
            {
                MessageBox.Show($"Failed update check. \r\nServer may be down. \r\nAccess https://github.com/seto77/{Version.Software}/releases/latest", "Error");
            }
        }
    }
    #endregion

    #region その他ファイルメニュー
    private void RecalculateDensityFormulaAndDvaluesToolStripMenuItem_Click(object sender, EventArgs e)
        => crystalDatabaseControl.RecalculateDensityAndFormula();
    private void closeToolStripMenuItem_Click(object sender, EventArgs e) => this.Close();
    //旧: => toolTip.Active = crystalControl.toolTip.Active = toolTipToolStripMenuItem.Checked;
    private void toolTipToolStripMenuItem_Click(object sender, EventArgs e)//260531Cl 検索/一覧パネルのToolTipも一括制御するよう拡張
            => toolTip.Active = crystalControl.toolTip.Active = searchCrystalControl.toolTip.Active = crystalDatabaseControl.toolTip.Active = toolTipToolStripMenuItem.Checked;
    private void helpwebToolStripMenuItem_Click(object sender, EventArgs e)
    {
        // 260625Cl 変更: 同梱 PDF を FormPDF で開く方式を廃止し、オンラインマニュアル (GitHub Pages) を既定ブラウザで開く (PDIndexer 同方式)。
        //   旧 doc\CSManager(*).pdf は docs\ (MkDocs) のオンラインマニュアルへ移行済みのため。
        //   旧:
        //     var fn = "\\doc\\CSManager(" + (Crystallography.SupportedCultures.Current.HelpCulture == "ja" ? "ja" : "en") + ").pdf";
        //     var appPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        //     var f = new FormPDF(appPath + fn) { Text = "CSManager manual" };
        //     f.Show();
        try
        {
            // 260625Cl 変更: ja/en 二分岐から SupportedCultures.HelpCulture 駆動の各言語ルーティングへ拡張。
            //   GitHub Pages マニュアルを全 11 言語 (en/ja/de/fr/es/pt/it/ru/zh-Hans/zh-Hant/ko) 化したため、
            //   各言語ユーザーを自言語ディレクトリ (例 /CSManager/de/) へ誘導する。en は site ルート。
            //   HelpCulture はマニュアル未整備言語では "en" を返す設計なので、未整備時は自動で英語ルートへフォールバックする。
            //   旧:
            //     var url = Crystallography.SupportedCultures.Current.HelpCulture == "ja"
            //         ? "https://seto77.github.io/CSManager/ja/"
            //         : "https://seto77.github.io/CSManager/";
            var hc = Crystallography.SupportedCultures.Current.HelpCulture;
            var url = hc == "en"
                ? "https://seto77.github.io/CSManager/"
                : $"https://seto77.github.io/CSManager/{hc}/";
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch { }
    }

    private void toolStripMenuItemGithubPage_Click(object sender, EventArgs e)
    => Process.Start(new ProcessStartInfo("https://github.com/seto77/CSManager") { UseShellExecute = true });

    private void repportBugsToolStripMenuItem_Click(object sender, EventArgs e)
        => Process.Start(new ProcessStartInfo("https://github.com/seto77/CSManager/issues") { UseShellExecute = true });

    private void hintToolStripMenuItem_Click(object sender, EventArgs e)
    {
        initialDialog.DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.Hint;
        initialDialog.Visible = true;
    }
    // 260625Cl 変更: english/japanese 二択固定・ライブ再適用 (Language.Change) から、SupportedCultures 駆動
    //   (項目 Tag = CultureInfo 名) + 自動再起動方式へ。ReciPro 準拠。ライブ再適用は Application.SetDefaultFont で
    //   設定した言語別フォントを再適用できず CJK 等で不整合になるため採らない。
    // 旧:
    //   englishToolStripMenuItem.Checked = ((ToolStripMenuItem)sender).Name.Contains("english");
    //   japaneseToolStripMenuItem.Checked = !englishToolStripMenuItem.Checked;
    //   Thread.CurrentThread.CurrentUICulture = englishToolStripMenuItem.Checked ? new System.Globalization.CultureInfo("en") : new System.Globalization.CultureInfo("ja");
    //   Language.Change(this);
    private void languageToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var culture = Crystallography.SupportedCultures.Resolve(LanguageMenuItemCulture((ToolStripMenuItem)sender));

        // 既に現在の言語を選んだだけなら何もしない (再クリックでの無用な再起動を防ぐ)。
        if (culture.Name == Crystallography.SupportedCultures.Current.Name)
        {
            UpdateLanguageMenuChecks(culture.Name);
            return;
        }

        // 切替には再起動が要る (作業中の状態は失われる) ことを、まだ切り替わっていない現在の言語で確認する。
        var msg = Crystallography.Localization.Loc(
            en: $"Switching the display language to \"{culture.NativeName}\" requires restarting CSManager.\nUnsaved work will be lost. Restart now?",
            ja: $"表示言語を「{culture.NativeName}」に切り替えるには CSManager の再起動が必要です。\n保存していない作業は失われます。今すぐ再起動しますか？");
        if (MessageBox.Show(this, msg, Crystallography.Localization.Loc(en: "Change language", ja: "言語の変更"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            // キャンセル: メニューのチェックを現在の言語へ戻す (新言語に先走ってチェックされたままにしない)。
            UpdateLanguageMenuChecks(Crystallography.SupportedCultures.Current.Name);
            return;
        }

        Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(culture.Name);
        UpdateLanguageMenuChecks(culture.Name);
        RestartApplicationForLanguageChange();
    }

    // 260625Cl 追加: 言語切替の自動再起動。FormClosing を待たず先に言語値を保存し、新インスタンスを起動してから自身を閉じる。
    private void RestartApplicationForLanguageChange()
    {
        saveRegistry();// ここで CurrentUICulture は新言語へ切替済み → 新プロセスが起動直後に新言語を読める

        var startInfo = new ProcessStartInfo
        {
            FileName = !string.IsNullOrEmpty(Application.ExecutablePath) ? Application.ExecutablePath : Environment.ProcessPath,
            WorkingDirectory = Environment.CurrentDirectory,
            UseShellExecute = true,
        };

        try
        {
            if (Process.Start(startInfo) == null)
                throw new InvalidOperationException("Process.Start returned null.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                Crystallography.Localization.Loc(
                    en: $"Failed to restart CSManager.\n{ex.Message}",
                    ja: $"CSManager の再起動に失敗しました。\n{ex.Message}"),
                Crystallography.Localization.Loc(en: "Change language", ja: "言語の変更"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Close();
    }

    // 260625Cl 追加: 言語メニュー各項目のチェックを現在カルチャに合わせて更新する (Load 時と切替時で共用)。
    private void UpdateLanguageMenuChecks(string currentName)
    {
        foreach (ToolStripItem it in languageToolStripMenuItem.DropDownItems)
            if (it is ToolStripMenuItem mi)
                mi.Checked = LanguageMenuItemCulture(mi) == currentName;
    }

    // 260625Cl 追加: 言語メニュー項目を中央 allow-list (SupportedCultures) から動的生成する。
    //   Released=true の言語だけを各々の自言語表記 (NativeName) で並べ、Tag に CultureInfo 名を入れて
    //   Tag 駆動の切替 (languageToolStripMenuItem_Click) / チェック更新 (UpdateLanguageMenuChecks) に乗せる。
    //   → 言語を増やすときは SupportedCultures.cs で Released=true にするだけでメニューに出る (Designer 編集不要)。
    private void PopulateLanguageMenu()
    {
        languageToolStripMenuItem.DropDownItems.Clear();
        foreach (var c in Crystallography.SupportedCultures.All)
        {
            if (!c.Released)
                continue;
            var item = new ToolStripMenuItem(c.NativeName) { Tag = c.Name, Name = c.Name + "ToolStripMenuItem" };
            item.Click += languageToolStripMenuItem_Click;
            languageToolStripMenuItem.DropDownItems.Add(item);
        }
    }

    // 260625Cl 追加: 言語メニュー項目が表すカルチャ名。PopulateLanguageMenu が生成する項目は Tag (CultureInfo 名) を必ず持つ。
    private static string LanguageMenuItemCulture(ToolStripMenuItem item)
        => (item.Tag as string) ?? (item.Name.Contains("english") ? "en" : item.Name.Contains("japanese") ? "ja" : null);

    private void versionHistoryToolStripMenuItem_Click(object sender, EventArgs e)
    {
        initialDialog.DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.History;
        initialDialog.Visible = true;
    }

    private void licenseToolStripMenuItem_Click(object sender, EventArgs e)
    {
        initialDialog.DialogMode = Crystallography.Controls.CommonDialog.DialogModeEnum.License;
        initialDialog.Visible = true;
    }

    private void increaseToolStripMenuItem_Click(object sender, EventArgs e) => crystalDatabaseControl.FontSize *= 1.1f;

    private void decreaseToolStripMenuItem_Click(object sender, EventArgs e) => crystalDatabaseControl.FontSize *= 0.9f;

    private void toolStripMenuItemShowFileName_Click(object sender, EventArgs e)
    {
        MessageBox.Show(crystalDatabaseControl.Crystal2.fileName);
    }
    #endregion

    private void FormMain_ResizeBegin(object sender, EventArgs e)
    {
        //SuspendLayout();
    }

    private void FormMain_ResizeEnd(object sender, EventArgs e)
    {
        // ResumeLayout();
    }

    private void testToolStripMenuItem_Click(object sender, EventArgs e)
    {
        
    }
}