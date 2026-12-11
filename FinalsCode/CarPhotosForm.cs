using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FinalsCode
{
    public static class CarPhotoLibrary
    {
        public static string? GetCarsFolder()
        {
            string? copiedOutputFolder = null;
            string current = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 8; i++)
            {
                string carsDir = Path.Combine(current, "Assets", "Cars");
                if (Directory.Exists(carsDir))
                {
                    bool insideBuildOutput = carsDir.Contains(
                        Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar,
                        StringComparison.OrdinalIgnoreCase);
                    if (!insideBuildOutput)
                    {
                        return carsDir;
                    }

                    copiedOutputFolder ??= carsDir;
                }

                DirectoryInfo? parent = Directory.GetParent(current);
                if (parent == null) break;
                current = parent.FullName;
            }

            return copiedOutputFolder;
        }

        public static string GetOrCreateCarsFolder()
        {
            string? existing = GetCarsFolder();
            if (existing != null) return existing;

            string created = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Cars");
            Directory.CreateDirectory(created);
            return created;
        }

        public static string SaveIntoCarsFolder(string sourcePath)
        {
            string folder = GetOrCreateCarsFolder();
            string fileName = Path.GetFileName(sourcePath);
            string destination = Path.Combine(folder, fileName);
            if (!string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destination), StringComparison.OrdinalIgnoreCase))
            {
                if (File.Exists(destination))
                {
                    string name = Path.GetFileNameWithoutExtension(fileName);
                    string ext = Path.GetExtension(fileName);
                    int copy = 2;
                    do
                    {
                        fileName = name + " (" + copy + ")" + ext;
                        destination = Path.Combine(folder, fileName);
                        copy++;
                    }
                    while (File.Exists(destination));
                }

                File.Copy(sourcePath, destination);
            }

            return fileName;
        }

        public static string? ResolvePhotoFile(string storedName)
        {
            if (string.IsNullOrWhiteSpace(storedName)) return null;
            if (Path.IsPathRooted(storedName) && File.Exists(storedName)) return storedName;

            string? folder = GetCarsFolder();
            if (folder == null) return null;
            string path = Path.Combine(folder, Path.GetFileName(storedName));
            return File.Exists(path) ? path : null;
        }

        public static void FindPhotos(Car car, out string? exteriorPath, out string? interiorPath)
        {
            exteriorPath = ResolvePhotoFile(car.ExteriorPhoto);
            interiorPath = ResolvePhotoFile(car.InteriorPhoto);
            if (exteriorPath != null && interiorPath != null) return;

            string? folder = GetCarsFolder();
            if (folder == null) return;

            HashSet<string> carTokens = TokenSet(Normalize(car.Brand + " " + car.Model));
            if (carTokens.Count == 0) return;

            var exterior = new List<string>();
            var interior = new List<string>();
            var unmarked = new List<string>();

            foreach (string file in Directory.GetFiles(folder))
            {
                string ext = Path.GetExtension(file).ToLowerInvariant();
                if (ext is not ".jfif" and not ".jpg" and not ".jpeg" and not ".png" and not ".webp")
                {
                    continue;
                }

                string rawName = Path.GetFileNameWithoutExtension(file);
                string normalized = Normalize(rawName);
                string[] tokens = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length == 0) continue;

                string kind = "unmarked";
                if (tokens[^1] == "in")
                {
                    kind = "interior";
                    tokens = tokens[..^1];
                }
                else if (tokens[^1] == "ex")
                {
                    kind = "exterior";
                    tokens = tokens[..^1];
                }
                else if (rawName.Contains("(2)", StringComparison.OrdinalIgnoreCase))
                {
                    kind = "interior";
                    if (tokens.Length > 0 && tokens[^1] == "2")
                    {
                        tokens = tokens[..^1];
                    }
                }

                if (!carTokens.IsSubsetOf(tokens)) continue;

                if (kind == "exterior") exterior.Add(file);
                else if (kind == "interior") interior.Add(file);
                else unmarked.Add(file);
            }

            unmarked.Sort((a, b) => Path.GetFileName(a).Length.CompareTo(Path.GetFileName(b).Length));

            if (exteriorPath == null)
            {
                exteriorPath = exterior.FirstOrDefault() ?? unmarked.FirstOrDefault();
                if (exteriorPath != null && exterior.Count == 0)
                {
                    unmarked.Remove(exteriorPath);
                }
            }

            if (interiorPath == null)
            {
                interiorPath = interior.FirstOrDefault() ?? unmarked.FirstOrDefault();
            }
        }

        private static string Normalize(string text)
        {
            text = text.ToLowerInvariant().Replace("mercedez", "mercedes");
            char[] buffer = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                buffer[i] = char.IsLetterOrDigit(c) ? c : ' ';
            }

            return string.Join(' ', new string(buffer).Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        private static HashSet<string> TokenSet(string normalized)
        {
            return new HashSet<string>(normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    }

    public class CarPhotosForm : Form
    {
        private readonly string? _exteriorPath;
        private readonly string? _interiorPath;
        private readonly PictureBox _picture;
        private readonly Label _caption;
        private readonly Button _btnExterior;
        private readonly Button _btnInterior;

        public CarPhotosForm(Car car)
        {
            CarPhotoLibrary.FindPhotos(car, out _exteriorPath, out _interiorPath);

            Text = car.Brand + " " + car.Model;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(860, 620);
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            Label title = new Label
            {
                Text = "🚘  " + car.Brand + " " + car.Model,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 12)
            };

            Label subtitle = new Label
            {
                Text = car.Category + "  ·  " + car.Seaters + "-Seater  ·  " + car.PlateNumber + "  ·  ₱" + car.DailyRate.ToString("F2") + "/day",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(186, 230, 253),
                AutoSize = true,
                Location = new Point(22, 42)
            };
            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White
            };

            _btnExterior = CreateToggleButton("Exterior", new Point(20, 14));
            _btnInterior = CreateToggleButton("Interior", new Point(168, 14));
            _btnExterior.Click += (s, e) => ShowPhoto(false);
            _btnInterior.Click += (s, e) => ShowPhoto(true);

            _caption = new Label
            {
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoEllipsis = true,
                Location = new Point(320, 22),
                Size = new Size(360, 22)
            };

            Button btnClose = new Button
            {
                Text = "Close",
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Size = new Size(110, 36),
                Location = new Point(730, 14),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            footer.Controls.Add(_btnExterior);
            footer.Controls.Add(_btnInterior);
            footer.Controls.Add(_caption);
            footer.Controls.Add(btnClose);

            _picture = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                Margin = new Padding(16)
            };

            Panel photoFrame = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 16, 16, 8),
                BackColor = Color.FromArgb(241, 245, 249)
            };
            photoFrame.Controls.Add(_picture);

            Controls.Add(photoFrame);
            Controls.Add(footer);
            Controls.Add(header);

            ShowPhoto(false);
        }

        private static Button CreateToggleButton(string text, Point location)
        {
            Button button = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Size = new Size(136, 36),
                Location = location,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void ShowPhoto(bool interior)
        {
            string? path = interior ? _interiorPath : _exteriorPath;
            string label = interior ? "Interior" : "Exterior";

            SetToggle(_btnExterior, !interior);
            SetToggle(_btnInterior, interior);

            Image? previous = _picture.Image;
            _picture.Image = null;
            previous?.Dispose();

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    using MemoryStream ms = new MemoryStream(bytes);
                    using Image img = Image.FromStream(ms);
                    _picture.Image = new Bitmap(img);
                    _caption.ForeColor = Color.FromArgb(71, 85, 105);
                    _caption.Text = label + "  ·  " + Path.GetFileName(path);
                }
                catch
                {
                    _caption.ForeColor = Color.OrangeRed;
                    _caption.Text = "Could not load the " + label.ToLowerInvariant() + " photo.";
                }
            }
            else
            {
                _caption.ForeColor = Color.OrangeRed;
                _caption.Text = "No " + label.ToLowerInvariant() + " photo in Assets\\Cars for this vehicle.";
            }
        }

        private static void SetToggle(Button button, bool active)
        {
            button.BackColor = active ? Color.FromArgb(5, 150, 105) : Color.FromArgb(241, 245, 249);
            button.ForeColor = active ? Color.White : Color.FromArgb(51, 65, 85);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Image? image = _picture.Image;
            _picture.Image = null;
            image?.Dispose();
            base.OnFormClosed(e);
        }
    }

    public class CarPhotoPickerForm : Form
    {
        private readonly FlowLayoutPanel _gallery;
        private readonly List<Image> _loadedImages = new List<Image>();
        private Panel? _selectedCard;

        public string SelectedFileName { get; private set; } = "";

        public CarPhotoPickerForm(string title)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(760, 540);
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9F);

            Label header = new Label
            {
                Text = "Choose a photo from Assets\\Cars, or browse for a new one.",
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(16, 10, 0, 0),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            _gallery = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(12),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.White
            };

            Button btnBrowse = CreateFooterButton("Browse...", new Point(16, 12), Color.FromArgb(241, 245, 249), Color.FromArgb(30, 41, 59));
            btnBrowse.Click += BrowseForPhoto;

            Button btnNone = CreateFooterButton("No Photo", new Point(150, 12), Color.FromArgb(241, 245, 249), Color.FromArgb(30, 41, 59));
            btnNone.Click += (s, e) =>
            {
                SelectedFileName = "";
                DialogResult = DialogResult.OK;
                Close();
            };

            Button btnUse = CreateFooterButton("Use Selected", new Point(500, 12), Color.FromArgb(5, 150, 105), Color.White);
            btnUse.Click += (s, e) =>
            {
                if (_selectedCard?.Tag is not string fileName || string.IsNullOrWhiteSpace(fileName))
                {
                    MessageBox.Show("Select a photo first.", "Photo Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SelectedFileName = fileName;
                DialogResult = DialogResult.OK;
                Close();
            };

            Button btnCancel = CreateFooterButton("Cancel", new Point(634, 12), Color.FromArgb(226, 232, 240), Color.FromArgb(30, 41, 59));
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            footer.Controls.Add(btnBrowse);
            footer.Controls.Add(btnNone);
            footer.Controls.Add(btnUse);
            footer.Controls.Add(btnCancel);

            Controls.Add(_gallery);
            Controls.Add(footer);
            Controls.Add(header);

            LoadGallery();
        }

        private void LoadGallery()
        {
            _gallery.Controls.Clear();
            foreach (Image image in _loadedImages)
            {
                image.Dispose();
            }
            _loadedImages.Clear();
            _selectedCard = null;

            string? folder = CarPhotoLibrary.GetCarsFolder();
            if (folder == null || !Directory.Exists(folder))
            {
                _gallery.Controls.Add(new Label
                {
                    Text = "No photos found in Assets\\Cars yet.",
                    AutoSize = true,
                    Padding = new Padding(8),
                    ForeColor = Color.FromArgb(100, 116, 139)
                });
                return;
            }

            string[] files = Directory.GetFiles(folder)
                .Where(file => IsImage(file))
                .OrderBy(file => Path.GetFileName(file))
                .ToArray();

            if (files.Length == 0)
            {
                _gallery.Controls.Add(new Label
                {
                    Text = "No photos found in Assets\\Cars yet.",
                    AutoSize = true,
                    Padding = new Padding(8),
                    ForeColor = Color.FromArgb(100, 116, 139)
                });
                return;
            }

            foreach (string file in files)
            {
                _gallery.Controls.Add(CreateCard(file));
            }
        }

        private Panel CreateCard(string filePath)
        {
            Panel card = new Panel
            {
                Width = 168,
                Height = 156,
                Margin = new Padding(6),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = Path.GetFileName(filePath)
            };

            PictureBox picture = new PictureBox
            {
                Location = new Point(8, 8),
                Size = new Size(152, 104),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                Cursor = Cursors.Hand
            };

            try
            {
                byte[] bytes = File.ReadAllBytes(filePath);
                using MemoryStream ms = new MemoryStream(bytes);
                using Image img = Image.FromStream(ms);
                Bitmap thumb = new Bitmap(img);
                _loadedImages.Add(thumb);
                picture.Image = thumb;
            }
            catch
            {
                picture.BackColor = Color.FromArgb(226, 232, 240);
            }

            Label name = new Label
            {
                Text = Path.GetFileName(filePath),
                Location = new Point(8, 116),
                Size = new Size(152, 32),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand
            };

            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Click += (s, e) => SelectCard(card);
            picture.Click += (s, e) => SelectCard(card);
            name.Click += (s, e) => SelectCard(card);
            picture.DoubleClick += (s, e) => ConfirmCard(card);
            name.DoubleClick += (s, e) => ConfirmCard(card);
            card.DoubleClick += (s, e) => ConfirmCard(card);
            return card;
        }

        private void SelectCard(Panel card)
        {
            if (_selectedCard != null)
            {
                _selectedCard.BackColor = Color.White;
            }

            _selectedCard = card;
            card.BackColor = Color.FromArgb(209, 250, 229);
        }

        private void ConfirmCard(Panel card)
        {
            SelectCard(card);
            SelectedFileName = card.Tag as string ?? "";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BrowseForPhoto(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select a car photo",
                Filter = "Image files|*.jfif;*.jpg;*.jpeg;*.png;*.webp",
                InitialDirectory = CarPhotoLibrary.GetCarsFolder() ?? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                SelectedFileName = CarPhotoLibrary.SaveIntoCarsFolder(dialog.FileName);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save that photo into Assets\\Cars:\n" + ex.Message,
                    "Photo Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static bool IsImage(string file)
        {
            string ext = Path.GetExtension(file).ToLowerInvariant();
            return ext is ".jfif" or ".jpg" or ".jpeg" or ".png" or ".webp";
        }

        private static Button CreateFooterButton(string text, Point location, Color backColor, Color foreColor)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(118, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (Image image in _loadedImages)
            {
                image.Dispose();
            }
            _loadedImages.Clear();
            base.OnFormClosed(e);
        }
    }
}
