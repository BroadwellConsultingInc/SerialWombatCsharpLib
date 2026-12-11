using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WombatPanelWindowsForms
{
    public sealed class FirmwareSelectionForm : Form
    {
        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        private readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        private readonly FlowLayoutPanel images = CreateList();
        private readonly FlowLayoutPanel modes = CreateList();
        private readonly Button install = new Button { Text = "Download and install", AutoSize = true, Enabled = false };
        private readonly Button reload = new Button { Text = "Reload catalog", AutoSize = true };
        private readonly Button clear = new Button { Text = "Clear all pin modes", AutoSize = true, Enabled = false };
        private readonly Button local = new Button { Text = "Use local HEX file...", AutoSize = true };
        private readonly Label status = new Label { AutoSize = true, Dock = DockStyle.Fill };
        private readonly LinkLabel customBuild = new LinkLabel
        {
            AutoSize = true, Text = "Create a custom firmware image (YouTube tutorial)", Visible = false
        };
        private readonly Dictionary<FirmwareImage, RadioButton> imageButtons = new Dictionary<FirmwareImage, RadioButton>();
        private readonly Dictionary<int, CheckBox> modeBoxes = new Dictionary<int, CheckBox>();
        private readonly FirmwareTarget target;
        private readonly FirmwareCatalogClient client;
        private FirmwareSelection selection;
        private bool updating;
        private bool busy;
        private bool resourcesDisposed;

        public byte[] FirmwareBytes { get; private set; }
        public string LocalFilename { get; private set; }
        public string ImageName { get; private set; }

        public FirmwareSelectionForm(FirmwareTarget firmwareTarget)
        {
            target = firmwareTarget ?? throw new ArgumentNullException(nameof(firmwareTarget));
            client = new FirmwareCatalogClient(http, target);
            Text = target.DisplayName + " Firmware";
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(940, 660);
            MinimumSize = new Size(780, 560);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 5 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label
            {
                Text = "Choose an image to see its pin modes, or clear the checkboxes and check the modes you need to find matching images.",
                AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 10)
            }, 0, 0);

            var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));
            var imageGroup = new GroupBox { Text = "Available firmware images", Dock = DockStyle.Fill, Padding = new Padding(10) };
            var modeGroup = new GroupBox { Text = "Pin modes", Dock = DockStyle.Fill, Padding = new Padding(10) };
            imageGroup.Controls.Add(images);
            modeGroup.Controls.Add(modes);
            columns.Controls.Add(imageGroup, 0, 0);
            columns.Controls.Add(modeGroup, 1, 0);
            layout.Controls.Add(columns, 0, 1);
            layout.Controls.Add(status, 0, 2);
            layout.Controls.Add(customBuild, 0, 3);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 10, 0, 0) };
            var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            actions.Controls.AddRange(new Control[] { install, clear, reload, local, cancel });
            layout.Controls.Add(actions, 0, 4);
            Controls.Add(layout);
            CancelButton = cancel;

            Shown += async (sender, args) => await LoadCatalogAsync();
            reload.Click += async (sender, args) => await LoadCatalogAsync();
            install.Click += async (sender, args) => await DownloadAsync();
            clear.Click += (sender, args) => { selection.RequireModes(Array.Empty<int>()); UpdateSelection(); };
            local.Click += (sender, args) => ChooseLocalFile();
            customBuild.LinkClicked += (sender, args) => OpenTutorial();
            FormClosed += (sender, args) => lifetime.Cancel();
        }

        private static FlowLayoutPanel CreateList() => new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true
        };

        private async Task LoadCatalogAsync()
        {
            SetBusy(true);
            status.Text = "Loading the latest firmware catalog from GitHub...";
            customBuild.Visible = false;
            try
            {
                var catalog = await client.LoadAsync(lifetime.Token);
                if (lifetime.IsCancellationRequested) return;
                selection = new FirmwareSelection(catalog);
                updating = true;
                foreach (Control control in images.Controls.Cast<Control>().ToArray()) control.Dispose();
                foreach (Control control in modes.Controls.Cast<Control>().ToArray()) control.Dispose();
                imageButtons.Clear();
                modeBoxes.Clear();
                foreach (var image in catalog.Images)
                {
                    var button = new RadioButton { AutoSize = true, Text = $"{image.Name}  (v{image.Version})" };
                    button.CheckedChanged += (sender, args) =>
                    {
                        if (updating || !button.Checked) return;
                        selection.SelectImage(image);
                        UpdateSelection();
                    };
                    imageButtons.Add(image, button);
                    images.Controls.Add(button);
                }
                foreach (var mode in catalog.PinModes.OrderBy(p => p.Name))
                {
                    var box = new CheckBox { AutoSize = true, Text = mode.Name };
                    box.CheckedChanged += (sender, args) =>
                    {
                        if (updating) return;
                        selection.RequireModes(modeBoxes.Where(p => p.Value.Checked).Select(p => p.Key));
                        UpdateSelection();
                    };
                    modeBoxes.Add(mode.Id, box);
                    modes.Controls.Add(box);
                }
                updating = false;
                UpdateSelection();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                ex is System.Text.Json.JsonException || ex is InvalidDataException)
            {
                if (!lifetime.IsCancellationRequested)
                    status.Text = $"Could not load the {target.Chip} firmware catalog. Reload to retry, or use a local HEX file. " + ex.Message;
            }
            finally
            {
                updating = false;
                if (!lifetime.IsCancellationRequested) SetBusy(false);
            }
        }

        private void UpdateSelection()
        {
            updating = true;
            foreach (var pair in imageButtons)
            {
                pair.Value.Checked = selection.SelectedImage == pair.Key;
                pair.Value.Enabled = selection.IsAvailable(pair.Key);
            }
            foreach (var pair in modeBoxes) pair.Value.Checked = selection.CheckedModes.Contains(pair.Key);
            updating = false;
            install.Enabled = !busy && selection.SelectedImage != null;
            customBuild.Visible = selection.Catalog.Images.Count > 0 && !selection.HasMatches;
            if (selection.Catalog.Images.Count == 0)
                status.Text = $"No prebuilt {target.Chip} application images have been published yet. Use a local HEX file, or reload after an image is published.";
            else if (!selection.HasMatches)
                status.Text = "No prebuilt image supports all the selected pin modes. A custom build can be created; it must fit in the chip's flash memory.";
            else if (selection.SelectedImage != null)
                status.Text = $"{selection.SelectedImage.Name} selected. Checked pin modes are included in this image.";
            else
                status.Text = $"{selection.Catalog.Images.Count(selection.IsAvailable)} matching images. Select an image to download and install.";
        }

        private void SetBusy(bool value)
        {
            busy = value;
            images.Enabled = modes.Enabled = reload.Enabled = !value;
            clear.Enabled = !value && selection != null;
            // Local files remain available during catalog loading, including when offline.
            local.Enabled = true;
            install.Enabled = !value && selection?.SelectedImage != null;
        }

        private async Task DownloadAsync()
        {
            var image = selection.SelectedImage;
            if (image == null) return;
            SetBusy(true);
            local.Enabled = false;
            status.Text = $"Downloading {image.Name} v{image.Version}...";
            try
            {
                var bytes = await client.DownloadAsync(image, lifetime.Token);
                if (lifetime.IsCancellationRequested) return;
                FirmwareBytes = bytes;
                ImageName = $"{image.Name} v{image.Version}";
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is InvalidDataException)
            {
                if (!lifetime.IsCancellationRequested)
                    status.Text = "Firmware was not installed. " + ex.Message;
            }
            finally
            {
                if (!lifetime.IsCancellationRequested) SetBusy(false);
            }
        }

        private void ChooseLocalFile()
        {
            using var dialog = new OpenFileDialog { Filter = "Intel HEX firmware (*.hex)|*.hex|All files (*.*)|*.*" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            LocalFilename = dialog.FileName;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OpenTutorial()
        {
            try { Process.Start(new ProcessStartInfo(selection.Catalog.CustomBuildUrl) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(this, "Could not open the tutorial: " + ex.Message); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !resourcesDisposed)
            {
                resourcesDisposed = true;
                lifetime.Cancel();
                http.Dispose();
                lifetime.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
