using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using System.Threading.Tasks;
using System.Windows.Forms;
using static MabiChatSpeech.Program;

namespace MabiChatSpeech
{
    public partial class Setting : Form
    {
        private const string DefaultDriveParentUrl =
            "https://drive.google.com/drive/folders/1oY8_ncqM1cCSOLAN_hVCiwKW5V7jdGA_?usp=drive_link";
        private bool _driveFoldersLoaded;
        private bool _loadingDriveFolders;

        public Setting()
        {
            InitializeComponent();
        }
        public Color ChatFColor = Program.Color16List[Program.__ChatFColor];
        public Color ChatBColor = Program.Color16List[Program.__ChatBColor];
        private void CMB_FF_DrawItem(object sender, System.Windows.Forms.DrawItemEventArgs e)
        {
            var cmb = (System.Windows.Forms.ComboBox)sender;
            if (e.Index == -1)
            {
                return;
            }
            float size = cmb.Font.Size;
            System.Drawing.Font myFont;
            myFont = (Font)cmb.Items[e.Index];

            System.Drawing.Color animalColor = ChatBColor;

            // Draw the background of the item.
            e.DrawBackground();

            // Create a square filled with the animals color. Vary the size
            // of the rectangle based on the length of the animals name.
            Rectangle rectangle = new Rectangle(2, e.Bounds.Top + 2,
                    e.Bounds.Height, e.Bounds.Height - 4);
            e.Graphics.FillRectangle(new SolidBrush(animalColor), rectangle);

            // Draw each string in the array, using a different size, color,
            // and font for each item.
            var color = new System.Drawing.SolidBrush(ChatFColor);

            e.Graphics.DrawString(myFont.Name, myFont, color, new RectangleF(e.Bounds.X + rectangle.Width, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height));

            // Draw the focus rectangle if the mouse hovers over an item.
            e.DrawFocusRectangle();
        }

        private void CMB_Color_DrawItem(object sender, System.Windows.Forms.DrawItemEventArgs e)
        {
            var cmb = (System.Windows.Forms.ComboBox)sender;
            if (e.Index == -1)
            {
                return;
            }
            float size = cmb.Font.Size;
            System.Drawing.Font myFont;
            FontFamily family = (FontFamily)cmb.Font.FontFamily;

            System.Drawing.Color animalColor = (Color)cmb.Items[e.Index];

            // Draw the background of the item.
            e.DrawBackground();

            // Create a square filled with the animals color. Vary the size
            // of the rectangle based on the length of the animals name.
            Rectangle rectangle = new Rectangle(2, e.Bounds.Top + 2,
                    e.Bounds.Height, e.Bounds.Height - 4);
            e.Graphics.FillRectangle(new SolidBrush(animalColor), rectangle);

            // Draw each string in the array, using a different size, color,
            // and font for each item.
            myFont = new Font(family, size, FontStyle.Regular);
            e.Graphics.DrawString(animalColor.Name, myFont, System.Drawing.Brushes.Black, new RectangleF(e.Bounds.X + rectangle.Width, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height));

            // Draw the focus rectangle if the mouse hovers over an item.
            e.DrawFocusRectangle();
        }
        private async void Setting_Shown(object sender, EventArgs e)
        {
            timer1.Start();
            // データセット
            Txt_CapProgram.Text = Program.__CapureProgram;
            Txt_CapPort.Text = $"{Program.__CapturePort}";

            Cmb_SaveMode.SelectedIndex = Program.__SaveMode;
            Txt_SavePath.Text = Program.__SavePath;

            CMB_FColor.SelectedIndex = Program.__ChatFColor;
            ChatFColor = Program.Color16List[CMB_FColor.SelectedIndex];

            CMB_BColor.SelectedIndex = Program.__ChatBColor;
            ChatBColor = Program.Color16List[CMB_BColor.SelectedIndex];


            Control[] cs = Program.Frm_Main.Controls.Find("Txt_Chat", true);
            CMB_FF.Font = cs[0].Font;
            CMB_FF.ForeColor = Program.Color16List[Program.__ChatFColor];
            CMB_FF.BackColor = Program.Color16List[Program.__ChatBColor];
            int idx = 0;
            foreach (Font f in CMB_FF.Items)
            {
                if (f.Name == CMB_FF.Font.Name)
                {
                    CMB_FF.SelectedIndex = idx;
                    break;
                }
                idx++;
            }

            CMB_FontSize.Text = $"{Program.__ChatFontSize}";

            Chk_PET.Checked = Program.__ChatPet_Mute;

            Cmb_TTS1Name.Text = Program.__TTS1Name;
            Nud_TTS1Volume.Value = Program.__TTS1Volume;
            Nud_TTS1Speed.Value = Program.__TTS1Speed;
            Chk_TTSNameCall.Checked = Program.__TTS_NameCall;

            CHK_AutoAdd.Checked = Program.__CharaList_AutoAdd;

            checkBox1.Checked = Program.__ChatView_No;
            checkBox2.Checked = Program.__ChatView_Time;
            checkBox3.Checked = Program.__ChatView_Type;
            checkBox4.Checked = Program.__ChatView_Name;

            Chk_Echa.Checked = Program.__Echa;
            Txt_VoiceVox_exe.Text = Program.__VoiceVox;
            Cmb_VoiceVox_Opt.Text = Program.__VoiceVox_Opt;
            Txt_VoiceVox_Host.Text = Program.__VoiceVox_Host;
            if (Txt_VoiceVox_exe.Text == "")
            {
                Chk_VoiceVox_Auto.Enabled = false;
                Cmb_VoiceVox_Opt.Enabled = false;
            }
            Chk_VoiceVox_Auto.Checked = Program.__VoiceVox_Auto;

            Txt_AivisSpeech_exe.Text = Program.__AivisSpeech;
            Cmb_AivisSpeech_Opt.Text = Program.__AivisSpeech_Opt;
            Txt_AivisSpeech_Host.Text = Program.__AivisSpeech_Host;
            if (Txt_AivisSpeech_exe.Text == "")
            {
                Chk_Aivis_Auto.Enabled = false;
                Cmb_AivisSpeech_Opt.Enabled = false;
            }
            Chk_Aivis_Auto.Checked = Program.__Aivis_Auto;

            Txt_Regex.Text = Program.__Chat_Regex;
            Chk_NPC_Mute.Checked = Program.__ChatNPC_Mute;
            Chk_Doll_Mute.Checked = Program.__ChatDoll_Mute;
            Nud_API_WDT.Value = Program.__API_WDT;

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = Path.Combine(Program.__SavePath, "ShareSetting", "UsrDic_VoiceVox.json");
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.Text = Path.Combine(Program.__SavePath, "ShareSetting", "UsrDic_AivisSpeech.json");
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                textBox3.Text = Path.Combine(Program.__SavePath, "ShareSetting", "CharacterNameList_save_.txt");
            }
            await RefreshDriveFolderChoicesAsync(showError: false);


        }

        private void Btn_Ok_Click(object sender, EventArgs e)
        {
            // データセット
            Program.__CapureProgram = Txt_CapProgram.Text;
            Program.__CapturePort = uint.Parse(Txt_CapPort.Text);

            Program.__SaveMode = Cmb_SaveMode.SelectedIndex;
            Program.__SavePath = Txt_SavePath.Text;
            Program.__ChatPet_Mute = Chk_PET.Checked;

            Program.__TTS1Name = Cmb_TTS1Name.Text;
            Program.__TTS1Volume = (int)(Nud_TTS1Volume.Value);
            Program.__TTS1Speed = (int)Nud_TTS1Speed.Value;
            Program.__TTS_NameCall = Chk_TTSNameCall.Checked;
            Program.__ChatFColor = CMB_FColor.SelectedIndex;
            Program.__ChatBColor = CMB_BColor.SelectedIndex;
            Program.__ChatFontSize = float.Parse(CMB_FontSize.Text);

            Program.__ChatView_No = checkBox1.Checked;
            Program.__ChatView_Time = checkBox2.Checked;
            Program.__ChatView_Type = checkBox3.Checked;
            Program.__ChatView_Name = checkBox4.Checked;

            Font myFont = (Font)CMB_FF.SelectedItem;
            float size = Program.__ChatFontSize;
            Font f = new Font(myFont.FontFamily, size, FontStyle.Regular);

            Control[] cs = Program.Frm_Main.Controls.Find("Txt_Chat", true);
            cs[0].Font = f;
            cs[0].ForeColor = ChatFColor;
            cs[0].BackColor = ChatBColor;


            Program.__ChatFontName = myFont.Name;
            Program.__ChatFontSize = size;
            Program.__CharaList_AutoAdd = CHK_AutoAdd.Checked;
            Program.__Echa = Chk_Echa.Checked;

            Program.__VoiceVox = Txt_VoiceVox_exe.Text;
            Program.__VoiceVox_Auto = Chk_VoiceVox_Auto.Checked;
            Program.__VoiceVox_Opt = Cmb_VoiceVox_Opt.Text;
            Program.__VoiceVox_Host = Txt_VoiceVox_Host.Text;

            Program.__AivisSpeech = Txt_AivisSpeech_exe.Text;
            Program.__Aivis_Auto = Chk_Aivis_Auto.Checked;
            Program.__AivisSpeech_Opt = Cmb_AivisSpeech_Opt.Text;
            Program.__AivisSpeech_Host = Txt_AivisSpeech_Host.Text;

            Program.__Chat_Regex = Txt_Regex.Text;
            Program.__ChatNPC_Mute = Chk_NPC_Mute.Checked;
            Program.__ChatDoll_Mute = Chk_Doll_Mute.Checked;
            Program.__API_WDT = (int)Nud_API_WDT.Value;

            Properties.Settings.Default.Save();
            this.Close();
            Program.Frm_Main.settingLoad();
        }
        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Txt_SavePath_Click(object sender, EventArgs e)
        {

            FolderBrowserDialog fbd = new FolderBrowserDialog();

            fbd.RootFolder = Environment.SpecialFolder.MyComputer;
            fbd.Description = Txt_SavePath.Text;
            fbd.ShowNewFolderButton = true;
            fbd.SelectedPath = Txt_SavePath.Text;

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                Txt_SavePath.Text = fbd.SelectedPath;
            }
        }

        private void Setting_Load(object sender, EventArgs e)
        {
            // TTS
            Cmb_TTS1Name.Items.Clear();
            foreach (var s in Program.TTS_NameList)
            {
                Cmb_TTS1Name.Items.Add(s);
            }
            //Font
            CMB_FColor.Items.Clear();
            foreach (Color c in Program.Color16List)
            {
                CMB_FColor.Items.Add(c);
            }
            this.CMB_FColor.DrawItem += new DrawItemEventHandler(CMB_Color_DrawItem);

            CMB_BColor.Items.Clear();
            foreach (Color c in Program.Color16List)
            {
                CMB_BColor.Items.Add(c);
            }
            this.CMB_BColor.DrawItem += new DrawItemEventHandler(CMB_Color_DrawItem);

            CMB_FF.Items.Clear();
            foreach (Font ff in Program.FontItemList)
            {
                CMB_FF.Items.Add(ff);
            }
            this.CMB_FF.DrawItem += new DrawItemEventHandler(CMB_FF_DrawItem);
        }

        private void CMB_BColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            CMB_FF.BackColor = Program.Color16List[CMB_BColor.SelectedIndex];
            ChatBColor = Program.Color16List[CMB_BColor.SelectedIndex];
        }

        private void CMB_FColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            CMB_FF.ForeColor = Program.Color16List[CMB_FColor.SelectedIndex];
            ChatFColor = Program.Color16List[CMB_FColor.SelectedIndex];
        }

        private void Txt_VoiceVox_exe_Leave(object sender, EventArgs e)
        {
            Txt_VoiceVox_exe.Text = Txt_VoiceVox_exe.Text.Trim('"');
            if (Txt_VoiceVox_exe.Text.Length == 0)
            {
                Chk_VoiceVox_Auto.Checked = false;
                Chk_VoiceVox_Auto.Enabled = false;
                Cmb_VoiceVox_Opt.Enabled = false;
                return;
            }

            //--load_all_models
            if (File.Exists(Txt_VoiceVox_exe.Text))
            {
                Chk_VoiceVox_Auto.Enabled = true;
                Cmb_VoiceVox_Opt.Enabled = true;
                return;
            }
            else
            {

                var res = MessageBox.Show("VoiceVoxのエンジンが見当たりません.",
                    "エラー",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Error
                    );
                if (res == DialogResult.OK)
                {
                    Txt_VoiceVox_exe.Focus();
                }
                else
                {
                    Txt_VoiceVox_exe.Text = "";
                    Chk_VoiceVox_Auto.Checked = false;
                    Chk_VoiceVox_Auto.Enabled = false;
                    Cmb_VoiceVox_Opt.Enabled = false;
                }
            }
        }

        private void Txt_AivisSpeech_exe_Leave(object sender, EventArgs e)
        {
            Txt_AivisSpeech_exe.Text = Txt_AivisSpeech_exe.Text.Trim('"');
            if (Txt_AivisSpeech_exe.Text.Length == 0)
            {
                Chk_Aivis_Auto.Checked = false;
                Chk_Aivis_Auto.Enabled = false;
                Cmb_AivisSpeech_Opt.Enabled = false;
                return;
            }

            if (File.Exists(Txt_AivisSpeech_exe.Text))
            {
                Chk_Aivis_Auto.Enabled = true;
                Cmb_AivisSpeech_Opt.Enabled = true;
                return;
            }
            else
            {

                var res = MessageBox.Show("AivisSpeechのエンジンが見当たりません.",
                    "エラー",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Error
                    );
                if (res == DialogResult.OK)
                {
                    Txt_AivisSpeech_exe.Focus();
                }
                else
                {
                    Txt_AivisSpeech_exe.Text = "";
                    Chk_Aivis_Auto.Checked = false;
                    Chk_Aivis_Auto.Enabled = true;
                    Cmb_AivisSpeech_Opt.Enabled = true;
                }
            }
        }

        private void Txt_Regex_Leave(object sender, EventArgs e)
        {
            Regex? speechRegex = null;
            string regexPattern = Txt_Regex.Text;
            if (!string.IsNullOrWhiteSpace(regexPattern))
            {
                try
                {
                    speechRegex = new Regex(regexPattern);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"正規表現が正しくありません。\n{ex.Message}", "正規表現");
                    return;
                }
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // タイミングでPortListが更新されるのでCopy
            List<st_MabiPort> Ports = new List<st_MabiPort>(Program.packets.PortList);
            Txt_ServerInfo.Text = "";
            foreach (var pl in Ports)
            {
                Txt_ServerInfo.AppendText($"{pl.RemotePort}:{pl.RemoteAddr} -> {pl.LocalAddr}:{pl.LocalPort}" + Environment.NewLine);
            }

        }

        private void Setting_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer1.Stop();

        }

        private void Txt_SavePath_TextChanged(object sender, EventArgs e)
        {

        }

        private async Task ExportSettingAsync(ChatVoiceEngine engine)
        {
            string filePath = GetUserDictionaryFilePath(engine);
            if (Main._chatVoice == null)
            {
                throw new InvalidOperationException("音声合成エンジンが起動していません。");
            }

            var usrDic = await Main._chatVoice.GetUserDictionaryAsync(engine);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await using FileStream createStream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(createStream, usrDic, options);
        }

        private async Task ExportSettingWithMessageAsync(ChatVoiceEngine engine)
        {
            try
            {
                await ExportSettingAsync(engine);
                MessageBox.Show($"{engine}のユーザー辞書を書き出しました。", "設定", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{engine}のユーザー辞書の書き出しに失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Btn_Export_Click(object sender, EventArgs e) =>
            await ExportSettingWithMessageAsync(ChatVoiceEngine.VoiceVox);

        private async void Btn_Export_AivisSpeech_Click(object sender, EventArgs e) =>
            await ExportSettingWithMessageAsync(ChatVoiceEngine.AivisSpeech);

        private async Task ImportSettingAsync(ChatVoiceEngine engine, string? sourceFilePath = null)
        {
            string filePath = sourceFilePath ?? GetUserDictionaryFilePath(engine);
            if (Main._chatVoice == null)
            {
                throw new InvalidOperationException("音声合成エンジンが起動していません。");
            }
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("指定したユーザー辞書ファイルが見つかりません。", filePath);
            }

            await using FileStream openStream = File.OpenRead(filePath);
            var loadedConfigs = await JsonSerializer.DeserializeAsync<
                Dictionary<string, ChatVoiceUserDictionaryWord>>(openStream);
            if (loadedConfigs == null)
            {
                throw new InvalidDataException("ユーザー辞書ファイルの内容が空か、正しいJSONではありません。");
            }

            bool hasEngineMetadata = loadedConfigs.Count == 0 ||
                loadedConfigs.Values.All(word => word.AdditionalProperties?.Count > 0);
            if (hasEngineMetadata)
            {
                await Main._chatVoice.ImportUserDictionaryAsync(
                    engine, loadedConfigs, overrideExisting: true);
                return;
            }

            // 旧版の書き出しファイルは単語の基本5項目だけだったため、
            // 既存語は更新し、新しい語はAPI経由で登録してエンジン側の情報を補完する。
            var existingWords = await Main._chatVoice.GetUserDictionaryAsync(engine);
            foreach (var entry in loadedConfigs)
            {
                if (existingWords.ContainsKey(entry.Key))
                {
                    await Main._chatVoice.UpdateUserDictionaryWordAsync(
                        engine, entry.Key, entry.Value);
                }
                else
                {
                    await Main._chatVoice.AddUserDictionaryWordAsync(
                        engine, entry.Value);
                }
            }
        }

        private async Task ImportSettingWithMessageAsync(ChatVoiceEngine engine)
        {
            try
            {
                await ImportSettingAsync(engine);
                MessageBox.Show($"{engine}のユーザー辞書を読み込みました。", "設定", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{engine}のユーザー辞書の読み込みに失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Btn_Import_VoiceVox_Click(object sender, EventArgs e) =>
            await ImportSettingWithMessageAsync(ChatVoiceEngine.VoiceVox);

        private async void Btn_Import_AivisSpeech_Click(object sender, EventArgs e) =>
            await ImportSettingWithMessageAsync(ChatVoiceEngine.AivisSpeech);

        private string GetUserDictionaryFilePath(ChatVoiceEngine engine)
        {
            string filePath = (engine == ChatVoiceEngine.VoiceVox ? textBox1.Text : textBox2.Text).Trim();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new InvalidOperationException("ユーザー辞書ファイルのパスを指定してください。");
            }
            return filePath;
        }

        private void Btn_CharaList_Write_Click(object sender, EventArgs e)
        {
            Main.SaveCharaList(textBox3.Text);
        }

        private void Btn_CharaList_Read_Click(object sender, EventArgs e)
        {
            Main.LoadCharaList(textBox3.Text);
        }

        private ShareSettingData share_setting()
        {
            return new ShareSettingData
            {
                CharaListAutoAdd = Program.__CharaList_AutoAdd,
                ChatMode = Program.__ChatMode,
                ChatRegex = Program.__Chat_Regex,
                TtsNameCall = Program.__TTS_NameCall,
                ChatNpcMute = Program.__ChatNPC_Mute,
                ChatPetMute = Program.__ChatPet_Mute,
                ChatDollMute = Program.__ChatDoll_Mute
            };
        }

        private void SaveShareSetting(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };
            File.WriteAllText(filePath, JsonSerializer.Serialize(share_setting(), options), Encoding.UTF8);
        }

        private void LoadShareSetting(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("共有設定ファイルが見つかりません。", filePath);
            }

            ShareSettingData data = JsonSerializer.Deserialize<ShareSettingData>(File.ReadAllText(filePath, Encoding.UTF8))
                ?? throw new InvalidDataException("共有設定ファイルの内容が空か、正しいJSONではありません。");

            Program.__CharaList_AutoAdd = data.CharaListAutoAdd;
            Program.__ChatMode = data.ChatMode;
            Program.__Chat_Regex = data.ChatRegex ?? string.Empty;
            Program.__TTS_NameCall = data.TtsNameCall;
            Program.__ChatNPC_Mute = data.ChatNpcMute;
            Program.__ChatPet_Mute = data.ChatPetMute;
            Program.__ChatDoll_Mute = data.ChatDollMute;

            // このフォームを開いたまま読み込んだ場合も、OK時に古い表示値で上書きしないよう同期する。
            CHK_AutoAdd.Checked = Program.__CharaList_AutoAdd;
            Txt_Regex.Text = Program.__Chat_Regex;
            Chk_TTSNameCall.Checked = Program.__TTS_NameCall;
            Chk_NPC_Mute.Checked = Program.__ChatNPC_Mute;
            Chk_PET.Checked = Program.__ChatPet_Mute;
            Chk_Doll_Mute.Checked = Program.__ChatDoll_Mute;

            Properties.Settings.Default.Save();
            Program.Frm_Main.settingLoad();
        }

        private string ShareSettingFilePath =>
            Path.Combine(Program.__SavePath, "ShareSetting", "ShareSetting.json");

        private void Btn_ShareSetting_Write_Click(object sender, EventArgs e)
        {
            try
            {
                SaveShareSetting(ShareSettingFilePath);
                MessageBox.Show($"共有設定を書き出しました。\n{ShareSettingFilePath}", "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"共有設定の書き出しに失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_ShareSetting_Read_Click(object sender, EventArgs e)
        {
            try
            {
                LoadShareSetting(ShareSettingFilePath);
                MessageBox.Show("共有設定を読み込みました。", "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"共有設定の読み込みに失敗しました。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task RunShareBatchAsync(bool save, string? sourceDirectory = null)
        {
            var errors = new List<string>();

            async Task RunAsync(string name, Func<Task> operation)
            {
                try
                {
                    await operation();
                }
                catch (Exception ex)
                {
                    errors.Add($"{name}: {ex.Message}");
                }
            }

            void Run(string name, Action operation)
            {
                try
                {
                    operation();
                }
                catch (Exception ex)
                {
                    errors.Add($"{name}: {ex.Message}");
                }
            }

            if (save)
            {
                await RunAsync("VoiceVoxユーザー辞書", () => ExportSettingAsync(ChatVoiceEngine.VoiceVox));
                await RunAsync("AivisSpeechユーザー辞書", () => ExportSettingAsync(ChatVoiceEngine.AivisSpeech));
                Run("共有キャラリスト", () => Main.SaveCharaList(textBox3.Text));
                Run("共有設定", () => SaveShareSetting(ShareSettingFilePath));
            }
            else
            {
                string shareSettingPath = sourceDirectory == null
                    ? ShareSettingFilePath
                    : Path.Combine(sourceDirectory, "ShareSetting.json");
                string characterListPath = sourceDirectory == null
                    ? textBox3.Text
                    : Path.Combine(sourceDirectory, "CharacterNameList_save_.txt");
                Run("共有設定", () => LoadShareSetting(shareSettingPath));
                Run("共有キャラリスト", () =>
                {
                    if (!File.Exists(characterListPath))
                        throw new FileNotFoundException("共有キャラリストが見つかりません。", characterListPath);
                    Main.LoadCharaList(characterListPath);
                });
                string? voiceVoxPath = sourceDirectory == null ? null : Path.Combine(sourceDirectory, "UsrDic_VoiceVox.json");
                string? aivisSpeechPath = sourceDirectory == null ? null : Path.Combine(sourceDirectory, "UsrDic_AivisSpeech.json");
                await RunAsync("VoiceVoxユーザー辞書", () => ImportSettingAsync(ChatVoiceEngine.VoiceVox, voiceVoxPath));
                await RunAsync("AivisSpeechユーザー辞書", () => ImportSettingAsync(ChatVoiceEngine.AivisSpeech, aivisSpeechPath));
            }

            string action = save ? "書き出し" : "読み込み";
            if (errors.Count == 0)
            {
                MessageBox.Show($"共有データを一括{action}しました。", "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"共有データの一括{action}は完了しましたが、一部で失敗しました。\n\n{string.Join("\n", errors)}",
                    "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void Btn_ShareBatch_Write_Click(object sender, EventArgs e) =>
            await RunShareBatchAsync(save: true);

        private async void Btn_ShareBatch_Read_Click(object sender, EventArgs e) =>
            await RunShareBatchAsync(save: false);

        private static HttpClient CreateDriveHttpClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/125.0 Safari/537.36");
            return client;
        }

        private static async Task<List<DriveFolderEntry>> GetDriveFolderEntriesAsync(
            HttpClient httpClient, string folderUrl)
        {
            if (!Uri.TryCreate(folderUrl, UriKind.Absolute, out Uri? parsedUrl) ||
                !parsedUrl.Host.Equals("drive.google.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Google Driveの共有フォルダURLを入力してください。", nameof(folderUrl));
            }

            Match folderIdMatch = Regex.Match(parsedUrl.PathAndQuery,
                @"/folders/(?<id>[A-Za-z0-9_-]+)|[?&]id=(?<id>[A-Za-z0-9_-]+)", RegexOptions.IgnoreCase);
            if (!folderIdMatch.Success)
            {
                throw new ArgumentException("共有フォルダURLからフォルダIDを取得できません。", nameof(folderUrl));
            }

            string folderId = folderIdMatch.Groups["id"].Value;
            string? parentResourceKey = GetDriveResourceKey(parsedUrl);
            string listingUrl = $"https://drive.google.com/embeddedfolderview?id={Uri.EscapeDataString(folderId)}";
            if (parentResourceKey != null)
                listingUrl += "&resourcekey=" + Uri.EscapeDataString(parentResourceKey);
            listingUrl += "#list";
            string listingHtml = await httpClient.GetStringAsync(listingUrl);

            // 公開フォルダ一覧ページに含まれるフォルダとファイルのリンクを読む。
            const string entryPattern = "<a href=\\\"(?<url>https://drive\\.google\\.com/.*?)\\\".*?<div class=\\\"flip-entry-title\\\">(?<name>.*?)</div>.*?<div class=\\\"flip-entry-last-modified\\\"><div>.*?</div>";
            MatchCollection entries = Regex.Matches(listingHtml, entryPattern,
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            var result = new List<DriveFolderEntry>();
            foreach (Match entry in entries)
            {
                string name = WebUtility.HtmlDecode(Regex.Replace(entry.Groups["name"].Value, "<.*?>", string.Empty)).Trim();
                string link = WebUtility.HtmlDecode(entry.Groups["url"].Value);
                Match folderMatch = Regex.Match(link, @"/folders/(?<id>[A-Za-z0-9_-]+)", RegexOptions.IgnoreCase);
                Match fileMatch = Regex.Match(link, @"/file/d/(?<id>[A-Za-z0-9_-]+)|[?&]id=(?<id>[A-Za-z0-9_-]+)", RegexOptions.IgnoreCase);
                Match idMatch = folderMatch.Success ? folderMatch : fileMatch;
                if (!idMatch.Success)
                    continue;

                string? resourceKey = Uri.TryCreate(link, UriKind.Absolute, out Uri? entryUri)
                    ? GetDriveResourceKey(entryUri) : null;
                result.Add(new DriveFolderEntry(name, idMatch.Groups["id"].Value, resourceKey, folderMatch.Success));
            }
            return result;
        }

        private static string? GetDriveResourceKey(Uri uri)
        {
            Match match = Regex.Match(uri.Query, @"[?&]resourcekey=(?<key>[^&]+)", RegexOptions.IgnoreCase);
            return match.Success ? Uri.UnescapeDataString(match.Groups["key"].Value) : null;
        }

        private async Task<string> DownloadGoogleDriveShareFolderAsync(string folderUrl)
        {
            using var httpClient = CreateDriveHttpClient();
            List<DriveFolderEntry> entries = await GetDriveFolderEntriesAsync(httpClient, folderUrl);
            var requiredNames = new[]
            {
                "UsrDic_VoiceVox.json",
                "UsrDic_AivisSpeech.json",
                "CharacterNameList_save_.txt",
                "ShareSetting.json"
            };
            var filesByName = entries.Where(entry => !entry.IsFolder)
                .GroupBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            // 以前の共有フォルダでVoiceVox用辞書名が共通だった場合も読み込める。
            if (!filesByName.ContainsKey("UsrDic_VoiceVox.json") && filesByName.TryGetValue("UsrDic.json", out DriveFolderEntry? legacyVoiceVox))
            {
                filesByName["UsrDic_VoiceVox.json"] = legacyVoiceVox;
            }

            string[] missingFiles = requiredNames.Where(name => !filesByName.ContainsKey(name)).ToArray();
            if (missingFiles.Length > 0)
            {
                throw new InvalidDataException(
                    "共有フォルダに必要なファイルがありません: " + string.Join(", ", missingFiles));
            }

            string tempDirectory = Path.Combine(Path.GetTempPath(), "MabiChatSpeech-Drive-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);
            try
            {
                foreach (string name in requiredNames)
                {
                    DriveFolderEntry file = filesByName[name];
                    string downloadUrl = $"https://drive.usercontent.google.com/download?id={Uri.EscapeDataString(file.Id)}&export=download&authuser=0";
                    if (!string.IsNullOrWhiteSpace(file.ResourceKey))
                    {
                        downloadUrl += "&resourcekey=" + Uri.EscapeDataString(file.ResourceKey);
                    }

                    byte[] contents = await httpClient.GetByteArrayAsync(downloadUrl);
                    string textStart = Encoding.UTF8.GetString(contents, 0, Math.Min(contents.Length, 256));
                    if (textStart.Contains("<html", StringComparison.OrdinalIgnoreCase) ||
                        textStart.Contains("ServiceLogin", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"Google Driveから {name} を取得できません。共有設定を「リンクを知っている全員が閲覧可能」にしてください。");
                    }
                    await File.WriteAllBytesAsync(Path.Combine(tempDirectory, name), contents);
                }
                return tempDirectory;
            }
            catch
            {
                try { Directory.Delete(tempDirectory, recursive: true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                throw;
            }
        }

        private sealed record DriveFolderEntry(string Name, string Id, string? ResourceKey, bool IsFolder)
        {
            public override string ToString() => Name;

            public string FolderUrl => "https://drive.google.com/drive/folders/" + Uri.EscapeDataString(Id) +
                (string.IsNullOrEmpty(ResourceKey) ? string.Empty : "?resourcekey=" + Uri.EscapeDataString(ResourceKey));
        }

        private async Task RefreshDriveFolderChoicesAsync(bool showError)
        {
            if (_loadingDriveFolders || _driveFoldersLoaded)
                return;

            _loadingDriveFolders = true;
            Cmb_UrlFolder.Items.Clear();
            button1.Enabled = false;
            try
            {
                using var httpClient = CreateDriveHttpClient();
                List<DriveFolderEntry> entries = await GetDriveFolderEntriesAsync(httpClient, DefaultDriveParentUrl);
                if (IsDisposed)
                    return;

                DriveFolderEntry[] folders = entries.Where(entry => entry.IsFolder)
                    .OrderBy(entry => entry.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
                Cmb_UrlFolder.Items.AddRange(folders);
                _driveFoldersLoaded = folders.Length > 0;

                string selectionPath = Path.Combine(Program.__SavePath, "ShareSetting", "GoogleDriveFolderSelection.txt");
                if (File.Exists(selectionPath))
                {
                    string selectedId = File.ReadAllText(selectionPath, Encoding.UTF8).Trim();
                    Cmb_UrlFolder.SelectedItem = folders.FirstOrDefault(folder => folder.Id == selectedId);
                }
                if (folders.Length == 0 && showError)
                    MessageBox.Show("共有フォルダ直下に選択できるフォルダがありません。", "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _driveFoldersLoaded = false;
                if (showError && !IsDisposed)
                    MessageBox.Show($"共有フォルダ一覧を取得できませんでした。\n{ex.Message}", "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loadingDriveFolders = false;
            }
        }

        private async void Cmb_UrlFolder_DropDown(object sender, EventArgs e) =>
            await RefreshDriveFolderChoicesAsync(showError: true);

        private void Cmb_UrlFolder_SelectedIndexChanged(object sender, EventArgs e) =>
            button1.Enabled = Cmb_UrlFolder.SelectedItem is DriveFolderEntry;

        private async void button1_Click(object sender, EventArgs e)
        {
            string? tempDirectory = null;
            try
            {
                if (Cmb_UrlFolder.SelectedItem is not DriveFolderEntry selectedFolder)
                    throw new InvalidOperationException("読込み先の共有フォルダを選択してください。");

                SaveGoogleDriveFolderSelection(selectedFolder.Id);
                tempDirectory = await DownloadGoogleDriveShareFolderAsync(selectedFolder.FolderUrl);
                await RunShareBatchAsync(save: false, sourceDirectory: tempDirectory);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Google Drive共有フォルダの読込みに失敗しました。\n{ex.Message}",
                    "共有設定", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (tempDirectory != null && Directory.Exists(tempDirectory))
                {
                    try { Directory.Delete(tempDirectory, recursive: true); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }

        private void SaveGoogleDriveFolderSelection(string selectedFolderId)
        {
            string directory = Path.Combine(Program.__SavePath, "ShareSetting");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "GoogleDriveFolderSelection.txt"), selectedFolderId, Encoding.UTF8);
        }

        private sealed class ShareSettingData
        {
            public bool CharaListAutoAdd { get; set; }
            public int ChatMode { get; set; }
            public string? ChatRegex { get; set; }
            public bool TtsNameCall { get; set; }
            public bool ChatNpcMute { get; set; }
            public bool ChatPetMute { get; set; }
            public bool ChatDollMute { get; set; }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

