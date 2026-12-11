using System;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.Threading.Tasks;
using System.ComponentModel;

namespace LSDRevampedPS4Wizard
{
    public class WizardForm : Form
    {
        private ComboBox cmbOption;
        private TextBox txtPakSource;
        private TextBox txtSprxSource;
        private TextBox txtPkgSource;
        private TextBox txtPs4Ip;
        private TextBox txtPs4Port;
        private TextBox txtDestination;
        private Button btnBrowsePak;
        private Button btnBrowseSprx;
        private Button btnBrowsePkg;
        private Button btnBrowseDestination;
        private Button btnInstall;
        private ProgressBar progressBar;
        private TextBox txtLog;
        private Label lblOption;
        private Label lblPakSource;
        private Label lblSprxSource;
        private Label lblPkgSource;
        private Label lblPs4Ip;
        private Label lblPs4Port;
        private Label lblDestination;
        private Panel panelOptionA;
        private Panel panelOptionB;
        private Panel panelSources;

        private string autoPayloadPath;
        private bool autoDetected = false;

        public WizardForm()
        {
            InitializeComponent();
            DetectAutoPayload();
            UpdateUIForOption();
        }

        private void InitializeComponent()
        {
            this.Text = "LSD: Revamped PS4 Installer Wizard";
            this.Size = new Size(700, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            // Option selection
            lblOption = new Label
            {
                Text = "Modo de Instalacao:",
                Location = new Point(20, 20),
                Size = new Size(150, 25),
                ForeColor = Color.White
            };

            cmbOption = new ComboBox
            {
                Location = new Point(180, 18),
                Size = new Size(480, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbOption.Items.Add("Opcao A - Preparar pasta organizada no PC / Pendrive");
            cmbOption.Items.Add("Opcao B - Enviar direto para o PS4 via FTP (GoldHEN)");
            cmbOption.SelectedIndex = 0;
            cmbOption.SelectedIndexChanged += (s, e) => UpdateUIForOption();

            // Sources panel (common)
            panelSources = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(640, 130),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPakSource = new Label { Text = "Pasta dos .pak:", Location = new Point(10, 10), Size = new Size(120, 20), ForeColor = Color.White };
            txtPakSource = new TextBox { Location = new Point(140, 8), Size = new Size(380, 23), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            btnBrowsePak = new Button { Text = "Procurar", Location = new Point(530, 7), Size = new Size(90, 25), BackColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBrowsePak.Click += (s, e) => BrowseFolder(txtPakSource);

            lblSprxSource = new Label { Text = "Pasta dos .sprx:", Location = new Point(10, 45), Size = new Size(120, 20), ForeColor = Color.White };
            txtSprxSource = new TextBox { Location = new Point(140, 43), Size = new Size(380, 23), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            btnBrowseSprx = new Button { Text = "Procurar", Location = new Point(530, 42), Size = new Size(90, 25), BackColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBrowseSprx.Click += (s, e) => BrowseFolder(txtSprxSource);

            lblPkgSource = new Label { Text = "Arquivo .pkg:", Location = new Point(10, 80), Size = new Size(120, 20), ForeColor = Color.White };
            txtPkgSource = new TextBox { Location = new Point(140, 78), Size = new Size(380, 23), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            btnBrowsePkg = new Button { Text = "Procurar", Location = new Point(530, 77), Size = new Size(90, 25), BackColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBrowsePkg.Click += (s, e) => BrowseFile(txtPkgSource, "PKG Files|*.pkg");

            panelSources.Controls.AddRange(new Control[] { lblPakSource, txtPakSource, btnBrowsePak, lblSprxSource, txtSprxSource, btnBrowseSprx, lblPkgSource, txtPkgSource, btnBrowsePkg });

            // Option A panel
            panelOptionA = new Panel
            {
                Location = new Point(20, 210),
                Size = new Size(640, 80),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblDestination = new Label { Text = "Pasta de destino:", Location = new Point(10, 20), Size = new Size(120, 20), ForeColor = Color.White };
            txtDestination = new TextBox { Location = new Point(140, 18), Size = new Size(380, 23), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtDestination.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LSDRevamped_PS4");
            btnBrowseDestination = new Button { Text = "Procurar", Location = new Point(530, 17), Size = new Size(90, 25), BackColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBrowseDestination.Click += (s, e) => BrowseFolder(txtDestination);

            panelOptionA.Controls.AddRange(new Control[] { lblDestination, txtDestination, btnBrowseDestination });

            // Option B panel
            panelOptionB = new Panel
            {
                Location = new Point(20, 210),
                Size = new Size(640, 80),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            lblPs4Ip = new Label { Text = "IP do PS4:", Location = new Point(10, 15), Size = new Size(120, 20), ForeColor = Color.White };
            txtPs4Ip = new TextBox { Location = new Point(140, 13), Size = new Size(200, 23), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtPs4Ip.Text = "192.168.1.XXX";

            lblPs4Port = new Label { Text = "Porta FTP:", Location = new Point(360, 15), Size = new Size(80, 20), ForeColor = Color.White };
            txtPs4Port = new TextBox { Location = new Point(440, 13), Size = new Size(80, 23), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtPs4Port.Text = "2121";

            panelOptionB.Controls.AddRange(new Control[] { lblPs4Ip, txtPs4Ip, lblPs4Port, txtPs4Port });

            // Progress bar
            progressBar = new ProgressBar
            {
                Location = new Point(20, 310),
                Size = new Size(640, 25),
                Style = ProgressBarStyle.Continuous
            };

            // Log textbox
            Label lblLog = new Label { Text = "Log:", Location = new Point(20, 350), Size = new Size(60, 20), ForeColor = Color.White };
            txtLog = new TextBox
            {
                Location = new Point(20, 375),
                Size = new Size(640, 130),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(20, 20, 20),
                ForeColor = Color.FromArgb(0, 255, 128),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9)
            };

            // Install button
            btnInstall = new Button
            {
                Text = "INSTALAR",
                Location = new Point(280, 520),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(0, 180, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnInstall.FlatAppearance.BorderSize = 0;
            btnInstall.Click += BtnInstall_Click;

            this.Controls.AddRange(new Control[] {
                lblOption, cmbOption, panelSources, panelOptionA, panelOptionB,
                progressBar, lblLog, txtLog, btnInstall
            });
        }

        private void DetectAutoPayload()
        {
            string exeDir = Path.GetDirectoryName(Application.ExecutablePath);
            string payloadPath = Path.Combine(exeDir, "payload");

            if (Directory.Exists(payloadPath))
            {
                string pkgPath = Path.Combine(payloadPath, "pkg");
                string paksPath = Path.Combine(payloadPath, "paks");
                string sprxPath = Path.Combine(payloadPath, "sprx");

                if (Directory.Exists(pkgPath) && Directory.Exists(paksPath) && Directory.Exists(sprxPath))
                {
                    // Check if there are files
                    string[] pkgFiles = Directory.GetFiles(pkgPath, "*.pkg");
                    string[] pakFiles = Directory.GetFiles(paksPath, "*.pak");
                    string[] sprxFiles = Directory.GetFiles(sprxPath, "*.sprx");

                    if (pkgFiles.Length > 0 && pakFiles.Length > 0 && sprxFiles.Length > 0)
                    {
                        autoPayloadPath = payloadPath;
                        autoDetected = true;
                        txtPakSource.Text = paksPath;
                        txtSprxSource.Text = sprxPath;
                        txtPkgSource.Text = pkgFiles[0];
                        Log(string.Format("[AUTO] Payload detectado automaticamente em: {0}", payloadPath));
                        return;
                    }
                }
            }
            Log("[INFO] Payload nao encontrado ao lado do executavel. Selecione as pastas manualmente.");
        }

        private void UpdateUIForOption()
        {
            bool isOptionA = cmbOption.SelectedIndex == 0;
            panelOptionA.Visible = isOptionA;
            panelOptionB.Visible = !isOptionA;
        }

        private void BrowseFolder(TextBox target)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Selecione a pasta";
                dialog.ShowNewFolderButton = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    target.Text = dialog.SelectedPath;
                }
            }
        }

        private void BrowseFile(TextBox target, string filter)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = filter;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    target.Text = dialog.FileName;
                }
            }
        }

        private void Log(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action<string>(Log), message);
                return;
            }
            txtLog.AppendText(string.Format("[{0:HH:mm:ss}] {1}\r\n", DateTime.Now, message));
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private void SetProgress(int value)
        {
            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(new Action<int>(SetProgress), value);
                return;
            }
            progressBar.Value = Math.Min(100, Math.Max(0, value));
        }

        private async void BtnInstall_Click(object sender, EventArgs e)
        {
            btnInstall.Enabled = false;
            progressBar.Value = 0;
            txtLog.Clear();

            try
            {
                if (cmbOption.SelectedIndex == 0)
                {
                    await RunOptionA();
                }
                else
                {
                    await RunOptionB();
                }
                Log("[SUCESSO] Instalacao concluida!");
                MessageBox.Show("Instalacao concluida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log(string.Format("[ERRO] {0}", ex.Message));
                MessageBox.Show(string.Format("Erro: {0}", ex.Message), "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnInstall.Enabled = true;
                progressBar.Value = 100;
            }
        }

        private async Task RunOptionA()
        {
            string pakSource = txtPakSource.Text.Trim();
            string sprxSource = txtSprxSource.Text.Trim();
            string pkgSource = txtPkgSource.Text.Trim();
            string destination = txtDestination.Text.Trim();

            if (!Directory.Exists(pakSource)) throw new Exception("Pasta dos .pak nao encontrada.");
            if (!Directory.Exists(sprxSource)) throw new Exception("Pasta dos .sprx nao encontrada.");
            if (!File.Exists(pkgSource)) throw new Exception("Arquivo .pkg nao encontrado.");

            string destPak = Path.Combine(destination, "data", "lsdr");
            string destSprx = Path.Combine(destination, "data", "self", "system", "common", "lib");
            string destPkg = Path.Combine(destination, Path.GetFileName(pkgSource));

            Directory.CreateDirectory(destPak);
            Directory.CreateDirectory(destSprx);

            Log("[Opcao A] Copiando arquivos...");

            // Copy .pak files
            string[] pakFiles = Directory.GetFiles(pakSource, "*.pak");
            Log(string.Format("[Opcao A] Encontrados {0} arquivos .pak", pakFiles.Length));
            for (int i = 0; i < pakFiles.Length; i++)
            {
                string destFile = Path.Combine(destPak, Path.GetFileName(pakFiles[i]));
                File.Copy(pakFiles[i], destFile, true);
                Log(string.Format("[Opcao A] Copiado: {0}", Path.GetFileName(pakFiles[i])));
                SetProgress(10 + (i * 60 / Math.Max(1, pakFiles.Length)));
            }

            // Copy .sprx files
            string[] sprxFiles = Directory.GetFiles(sprxSource, "*.sprx");
            Log(string.Format("[Opcao A] Encontrados {0} arquivos .sprx", sprxFiles.Length));
            for (int i = 0; i < sprxFiles.Length; i++)
            {
                string destFile = Path.Combine(destSprx, Path.GetFileName(sprxFiles[i]));
                File.Copy(sprxFiles[i], destFile, true);
                Log(string.Format("[Opcao A] Copiado: {0}", Path.GetFileName(sprxFiles[i])));
                SetProgress(70 + (i * 20 / Math.Max(1, sprxFiles.Length)));
            }

            // Copy .pkg
            File.Copy(pkgSource, destPkg, true);
            Log(string.Format("[Opcao A] PKG copiado para: {0}", destPkg));
            SetProgress(100);

            Log(string.Format("[Opcao A] Pasta pronta em: {0}", destination));
        }

        private async Task RunOptionB()
        {
            string pakSource = txtPakSource.Text.Trim();
            string sprxSource = txtSprxSource.Text.Trim();
            string pkgSource = txtPkgSource.Text.Trim();
            string ps4Ip = txtPs4Ip.Text.Trim();
            string ps4PortStr = txtPs4Port.Text.Trim();

            if (!Directory.Exists(pakSource)) throw new Exception("Pasta dos .pak nao encontrada.");
            if (!Directory.Exists(sprxSource)) throw new Exception("Pasta dos .sprx nao encontrada.");
            if (!File.Exists(pkgSource)) throw new Exception("Arquivo .pkg nao encontrado.");
            if (string.IsNullOrEmpty(ps4Ip)) throw new Exception("IP do PS4 nao informado.");
            int ps4Port;
            if (!int.TryParse(ps4PortStr, out ps4Port)) throw new Exception("Porta invalida.");

            Log(string.Format("[Opcao B] Conectando ao PS4 em {0}:{1}...", ps4Ip, ps4Port));

            // Create directories on PS4
            await FtpCreateDirectory(string.Format("ftp://{0}:{1}/data/lsdr", ps4Ip, ps4PortStr));
            await FtpCreateDirectory(string.Format("ftp://{0}:{1}/data/self/system/common/lib", ps4Ip, ps4PortStr));

            // Upload .pak files
            string[] pakFiles = Directory.GetFiles(pakSource, "*.pak");
            Log(string.Format("[Opcao B] Enviando {0} arquivos .pak...", pakFiles.Length));
            for (int i = 0; i < pakFiles.Length; i++)
            {
                string remotePath = string.Format("/data/lsdr/{0}", Path.GetFileName(pakFiles[i]));
                await FtpUploadFile(pakFiles[i], string.Format("ftp://{0}:{1}{2}", ps4Ip, ps4PortStr, remotePath));
                Log(string.Format("[Opcao B] Enviado: {0}", Path.GetFileName(pakFiles[i])));
                SetProgress(10 + (i * 60 / Math.Max(1, pakFiles.Length)));
            }

            // Upload .sprx files
            string[] sprxFiles = Directory.GetFiles(sprxSource, "*.sprx");
            Log(string.Format("[Opcao B] Enviando {0} arquivos .sprx...", sprxFiles.Length));
            for (int i = 0; i < sprxFiles.Length; i++)
            {
                string remotePath = string.Format("/data/self/system/common/lib/{0}", Path.GetFileName(sprxFiles[i]));
                await FtpUploadFile(sprxFiles[i], string.Format("ftp://{0}:{1}{2}", ps4Ip, ps4PortStr, remotePath));
                Log(string.Format("[Opcao B] Enviado: {0}", Path.GetFileName(sprxFiles[i])));
                SetProgress(70 + (i * 20 / Math.Max(1, sprxFiles.Length)));
            }

            // Save .pkg to Desktop
            string desktopPkg = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), Path.GetFileName(pkgSource));
            File.Copy(pkgSource, desktopPkg, true);
            Log(string.Format("[Opcao B] PKG salvo no Desktop: {0}", desktopPkg));
            SetProgress(100);

            Log("[Opcao B] Upload concluido!");
        }

        private async Task FtpCreateDirectory(string path)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(path);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.UseBinary = true;
                request.Credentials = new NetworkCredential("anonymous", "anonymous");
                request.Timeout = 10000;
                using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync()) { }
            }
            catch (WebException ex)
            {
                // Directory might already exist - ignore 550 errors
                FtpWebResponse response = ex.Response as FtpWebResponse;
                if (response != null && response.StatusCode != FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    // Directory already exists is OK
                }
            }
        }

        private async Task FtpUploadFile(string localFile, string remoteUrl)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(remoteUrl);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.UseBinary = true;
            request.Credentials = new NetworkCredential("anonymous", "anonymous");
            request.Timeout = 60000;
            request.ReadWriteTimeout = 120000;

            byte[] fileData = File.ReadAllBytes(localFile);
            request.ContentLength = fileData.Length;

            using (Stream requestStream = await request.GetRequestStreamAsync())
            {
                await requestStream.WriteAsync(fileData, 0, fileData.Length);
            }

            using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync()) { }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new WizardForm());
        }
    }
}