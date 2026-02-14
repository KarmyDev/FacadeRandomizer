using System.Diagnostics;
using System.Drawing.Imaging;
using Microsoft.VisualBasic.FileIO;

namespace FacadeRandomizer;

public static class Program
{
	private static Form1? designer;
	// private static (int left, int top) pointer = (0, 0);
	private static (int width, int height) spacing = (5, 5);
	
	public static void PushRight(Control ctrl, (int left, int top) shift = default)
	{
		ctrl.Top = spacing.height + shift.top;
		ctrl.Left = spacing.width + shift.left;
		
		if (designer?.Controls.Count > 0)
		{
			Control prev = designer.Controls[designer.Controls.Count - 1];
			ctrl.Top = prev.Top + shift.top;
			ctrl.Left = prev.Left + spacing.width + prev.Width + shift.left;
		}
		
		designer?.Controls.Add(ctrl);
	}
	
	public static void PushBelow(Control ctrl, (int left, int top) shift = default, bool reset = true)
	{
		ctrl.Top = spacing.height + shift.top;
		ctrl.Left = spacing.width + shift.left;
		
		if (designer?.Controls.Count > 0)
		{
			Control prev = designer.Controls[designer.Controls.Count - 1];
			ctrl.Top = prev.Top + spacing.height + prev.Height + shift.top;
			if (!reset) { ctrl.Left = prev.Left + shift.left; }
			else { ctrl.Left = spacing.width + shift.left; }
		}
		
		designer?.Controls.Add(ctrl);
	}

	static Button CreateButton(string name) => new() { Text = name, Height = 30, Width = 10 + (10 * name.Length) };
	static Label CreateLabel(string name) => new() { Text = name, Height = 20, Width = 10 + (10 * name.Length) };
	
	public static string RootDir = "";
	public static string GetPathTo(string dirname) => Path.Combine(RootDir, "FacadeRandomizerFiles", dirname);
	
	public static RandomizeOptions rndOptions = new();
	
	private static List<(Control, bool previousState)> prevControls = [];
	private static bool IsAllDIsabled = false;
	public static void SetAllButtonsDisable(bool disable = false)
	{
		if (designer == null) { return; }
		if (IsAllDIsabled && disable) { return; }
		IsAllDIsabled = disable;
		
		for (int i = 0; i < prevControls.Count; i++)
		{	
			if (prevControls[i].Item1 == Console) { return; }
			
			if (!disable)
			{
				prevControls[i].Item1.Enabled = prevControls[i].previousState;	
			}
			else
			{
				prevControls[i] = (prevControls[i].Item1, prevControls[i].Item1.Enabled);
				prevControls[i].Item1.Enabled = false;
			}
		}
	}
	
	public static TextBox? Console;
	
	public static void Print(object message, bool newline = true)
	{
		if (Console != null)
		{
			Console.AppendText(message.ToString());
			if (newline) { Console.AppendText(Environment.NewLine); }
		}
	}
	
	public static void CreateFolderIfNeeded(string path) { if (!Directory.Exists(path)) { Directory.CreateDirectory(path); } }
	
	/// <summary>
	///  The main entry point for the application.
	/// </summary>
	[STAThread]
	static void Main()
	{
		ApplicationConfiguration.Initialize();
		string? rootDir = System.IO.Path.GetDirectoryName(Application.ExecutablePath);
		bool isRanFromFileArchive = rootDir?.StartsWith(SpecialDirectories.Temp) ?? false;
		
		if (isRanFromFileArchive)
		{
			MessageBox.Show("The following program requires to be unpacked before use.\nThis is because in order to operate, the program creates subfolders.\nPlease unpack the archive to suitable folder before running.\n\nI will close now.", "Tried to run program from file archive", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}
		
		if (rootDir == null)
		{
			MessageBox.Show("Couldn't find current directory", "Failed to run program", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}
		
		RootDir = rootDir;

		
		CreateFolderIfNeeded(GetPathTo("backup"));
		CreateFolderIfNeeded(GetPathTo("images"));
		CreateFolderIfNeeded(GetPathTo("letters"));
		// CreateFolderIfNeeded(GetPathTo("sounds"));
		
		string helpFile = GetPathTo("How to use this.txt");
		if (!File.Exists(helpFile)) { File.WriteAllText(helpFile, ProgramData.HelpFileTxt); }
		
		FacadeUtils.TryFindFacade();
		
		// MessageBox.Show("FacadePath:\n" + FacadeUtils.FacadePath);
		// MessageBox.Show("FacadeShortcutPath:\n" + FacadeUtils.FacadeShortcutPath);
		// MessageBox.Show("FacadeSourcePath:\n" + FacadeUtils.FacadeSourcePath);
		
		Form1 f = new()
		{
			FormBorderStyle = FormBorderStyle.FixedSingle,
			MaximizeBox = false,
			MinimizeBox = false,
		};
		designer = f;
		
		Label test = new() { Text = "Facade not found", Width = 400 };
		if (!string.IsNullOrWhiteSpace(FacadeUtils.FacadePath))
		{
			test.Text = "Facade was automatically found";
		}
		PushBelow(test);
		
		TextBox tb = new () { Width = 400, ReadOnly = true };
		if (!string.IsNullOrWhiteSpace(FacadeUtils.FacadePath))
		{
			tb.Text = FacadeUtils.FacadePath;
		}
		PushBelow(tb);


		{
			var btn = CreateButton("Browse.."); // new () { Height = 25, Width = 100, Text = "Test"};
			btn.Click += (@event, value) =>
			{
				FolderBrowserDialog dialog = new();
				if (dialog.ShowDialog() == DialogResult.OK)
				{
					FacadeUtils.UpdateFacadePaths(dialog.SelectedPath);
					tb.Text = FacadeUtils.FacadePath;
					if (Directory.Exists(FacadeUtils.FacadeSourcePath))
					{
						test.Text = "Selected facade path";
					}
					else
					{
						FacadeUtils.FacadePath = "";
						test.Text = "Facade not found";
					}
				}
				
				// tb.Text = Random.Shared.Next().ToString();
				// f.Controls[0].Text = "Clicked!";
			};
			PushRight(btn);	
		}
		{ var btn = CreateButton("Make backup"); btn.Click += (@event, value) => { Functions.MakeBackup(); }; PushRight(btn, shift: (20, 0)); }
		
		{ var btn = CreateButton("Open custom content folder"); btn.Click += (@event, value) => { Process.Start("explorer.exe", GetPathTo("")); }; PushBelow(btn); }
		{ var label = CreateLabel("Skip intro: "); label.Width = 80; PushRight(label, shift: (10, 0)); }
		{ 
			bool allowSkip = File.Exists(Path.Combine(RootDir, "classes.zip"));
			var btn = CreateButton("Disabled"); btn.Enabled = allowSkip;  btn.Click += (@event, value) => { Functions.SwitchSkipIntro(); btn.Text = ProgramData.SkipIntro ? "Enabled" : "Disabled"; }; PushRight(btn); 
		}
		
		{var c = new LinkLabel() { Text = "About this program..", Width = 180 }; c.LinkClicked += (_, _) =>
		{
			var aboutForm = new AboutForm();
			aboutForm.ShowDialog();
			aboutForm.Dispose();
		};  PushRight(c, shift: (10,5));}
		
		int TopBaseLabel = 0;
		{	var label = CreateLabel("Randomize/Restore:"); PushBelow(label, shift: (0, 10));
			TopBaseLabel = label.Top;
		}
		
		{var c = new CheckBox() { Text = "Textures, chance ", Width = 140 }; c.Click += (@event, value) => { rndOptions.Textures = c.Checked; }; PushBelow(c, shift: (10,0));}
		{var inp = new TextBox() { Text = "100", Width = 40 }; inp.TextChanged += (_, _) =>
		{
			if (int.TryParse(inp.Text, out int value))
			{
				rndOptions.TextureChance = Math.Max(Math.Min(value, 100), 0);
			}
			if (string.IsNullOrWhiteSpace(inp.Text)) { rndOptions.TextureChance = 0; }
			else { inp.Text = rndOptions.TextureChance.ToString(); }
		}; PushRight(inp);}
		{var lb = CreateLabel("%"); PushRight(lb);}
		
		{var c = new CheckBox() { Enabled = false, Text = "Sounds, chance ", Width = 140 }; c.Click += (@event, value) => { rndOptions.Sounds = c.Checked; }; PushBelow(c, shift: (10,0));}
		{var inp = new TextBox() { Enabled = false, Text = "100", Width = 40 }; inp.TextChanged += (_, _) =>
		{
			if (int.TryParse(inp.Text, out int value))
			{
				rndOptions.SoundsChance = Math.Max(Math.Min(value, 100), 0);
			}
			if (string.IsNullOrWhiteSpace(inp.Text)) { rndOptions.SoundsChance = 0; }
			else { inp.Text = rndOptions.SoundsChance.ToString(); }
		}; PushRight(inp);}
		{var lb = CreateLabel("%"); PushRight(lb);}
		
		{var c = new CheckBox() { Text = "Letters (atlas)", Width = 140 }; c.Click += (@event, value) => { rndOptions.Letters = c.Checked; }; PushBelow(c, shift: (10,0));}
		
		{var c = new CheckBox() { Text = "Only use letters from letters folder", Width = 280 }; c.Click += (@event, value) => { rndOptions.OnlyUseLettersFolder = c.Checked; }; PushBelow(c, shift: (10,0));}
		
		{ var btn = CreateButton("Randomize"); btn.Click += (@event, value) => 
		{
			Print("Randomizing...");
			Functions.RunRanomizer();
						
		}; PushBelow(btn);}
		{ var btn = CreateButton("Restore"); btn.Click += (@event, value) => { Functions.Restore(); }; PushRight(btn); }
		{var c = new CheckBox() { Text = "Include files from ", Width = 150, Checked = true }; c.Click += (@event, value) => { rndOptions.IncludeGameFiles = c.Checked; }; PushRight(c, shift: (15,0));}
		{var c = new ComboBox() { DataSource = new string[2]{"backup", "game files"}, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList }; c.SelectedIndexChanged += (@event, value) => { rndOptions.UseBackupFiles = c.SelectedIndex == 0; }; PushRight(c, shift: (0,0));}
		
		
		{ Console = new TextBox() { Width = 700, Height = 180, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.LightGray }; PushBelow(Console); }
		{ var btn = CreateButton("Run Facade"); btn.Click += (@event, value) => { if (!string.IsNullOrWhiteSpace(FacadeUtils.FacadeShortcutPath)) { Print("Starting up Facade..."); Process.Start(new ProcessStartInfo(FacadeUtils.FacadeShortcutPath) { UseShellExecute = true }); } }; PushBelow(btn); }
		
		// CREATIVE TAB:
		
		{
			var label = new Label()
			{
				Text = "Creative:",
				Width = 80,	Height = 20,
				Top = TopBaseLabel,
				Left = 300
			};
			designer.Controls.Add(label); 
		}
		
		int ReturnLeft = 0;
		
		{var c = new CheckBox() { Text = "Change hue, chance ", Width = 170 }; c.Click += (@event, value) => { rndOptions.Creative.ChangeHue = c.Checked; }; PushBelow(c, shift: (10,0), reset: false);
		ReturnLeft = c.Left;}
		
		
		
		{var inp = new TextBox() { Text = "50", Width = 40 }; inp.TextChanged += (_, _) =>
		{
			if (int.TryParse(inp.Text, out int value))
			{
				rndOptions.Creative.HueChance = Math.Max(Math.Min(value, 100), 0);
			}
			if (string.IsNullOrWhiteSpace(inp.Text)) { rndOptions.Creative.HueChance = 0; }
			else { inp.Text = rndOptions.Creative.HueChance.ToString(); }
		}; PushRight(inp);}
		{var lb = CreateLabel("%"); PushRight(lb);}
		
		{var c = new CheckBox() { Text = "Tile images, chance ", Width = 170 }; c.Click += (@event, value) => { rndOptions.Creative.TileImage = c.Checked; }; PushBelow(c, shift: (0,0), reset: false);
		c.Left = ReturnLeft;}
		{var inp = new TextBox() { Text = "50", Width = 40 }; inp.TextChanged += (_, _) =>
		{
			if (int.TryParse(inp.Text, out int value))
			{
				rndOptions.Creative.TileChance = Math.Max(Math.Min(value, 100), 0);
			}
			if (string.IsNullOrWhiteSpace(inp.Text)) { rndOptions.Creative.TileChance = 0; }
			else { inp.Text = rndOptions.Creative.TileChance.ToString(); }
		}; PushRight(inp);}
		{var lb = CreateLabel("%"); PushRight(lb);}
		
		// unimplemented:
		{var c = new CheckBox() { Enabled=false, Text = "Flip images (unavailable) ", Width = 200 }; c.Click += (@event, value) => { rndOptions.Textures = c.Checked; }; PushBelow(c, shift: (0,0), reset: false);
		c.Left = ReturnLeft;}
		{var c = new CheckBox() { Enabled=false, Text = "Componse collage (unavailable) ", Width = 250 }; c.Click += (@event, value) => { rndOptions.Textures = c.Checked; }; PushBelow(c, shift: (0,0), reset: false);}
		
		
		Print("FacadeRandomizer by KarmyDev, Make sure to make backup before using!");
		foreach (Control v in designer.Controls) { prevControls.Add((v, v.Enabled)); }
		
		// DEBUG: Draw color rect of last placed control
		// designer.Controls[designer.Controls.Count - 1].BackColor = Color.Yellow;

		// MessageBox.Show(FacadeData.CuratedTextureNames.Count.ToString(), "Facade files count:");
		
		Application.Run(f);
	}    
}