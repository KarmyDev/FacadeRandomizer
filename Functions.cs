using System.Drawing.Imaging;
using System.IO.Compression;

namespace FacadeRandomizer;

public static class Functions
{
	public static void SwitchSkipIntro()
	{
		string targetDir = Path.Combine(FacadeUtils.FacadePath, "util", "classes", "facade",
			"characters", "trip", "java");
		
		if (!Directory.Exists(targetDir))
		{
			Program.Print($"Attempted to {(!ProgramData.SkipIntro ? "enable": "disable")} intro... But couldn't find game 'classes' files.");
			return;
		}
		string targetFile = Path.Combine(targetDir, "Trip_Preconditions.class");
		
		ProgramData.SkipIntro = !ProgramData.SkipIntro;
		string source = ProgramData.SkipIntro ? "skip_intro" : "original_intro";
		string zipPath = Path.Combine(Program.RootDir, "classes.zip");
		try 
		{	
			using (var zip = ZipFile.OpenRead(zipPath))
			{
				var entry = zip.GetEntry(source);
				if (entry == null) { Program.Print("Error while patching. File in 'classes.zip' not found."); return; }
				
				entry.ExtractToFile(targetFile, true);
				Program.Print("Applied patch: " + (ProgramData.SkipIntro ? "Intro will be skipped." : "Intro sequence restored."));
			}
		}
		catch(Exception e)
		{
			Program.Print("Error while applying patch."); 
			Program.Print(e.Message);
			if (!FacadeUtils.IsRunAsAdmin())
			{
				Program.Print("Try closing this program, and running it as administrator.");
			}
			ProgramData.SkipIntro = !ProgramData.SkipIntro;
		}
	}
	
	public static void MakeBackup()
	{
		Program.Print("Making backup...");
		Program.SetAllButtonsDisable(true);
		
		Program.Print("Backing up Textures...", newline: false);
		FacadeUtils.CopyDirectory(FacadeUtils.GetTexturesFolder, Path.Combine(Program.GetPathTo("backup"), "textures"), true);
		Program.Print("Done.");
		
		// Program.Print("Backing up Sounds...", newline: false);
		// FacadeUtils.CopyDirectory(FacadeUtils.GetSoundsFolder, Path.Combine(Program.GetPathTo("backup"), "sounds"), true);
		// Program.Print("Done.");
		
		// Program.Print("Backing up Animations...", newline: false);
		// FacadeUtils.CopyDirectory(FacadeUtils.GetAnimationsFolder, Path.Combine(Program.GetPathTo("backup"), "animations"), true);
		// Program.Print("Done.");
		
		Program.SetAllButtonsDisable(false);
		Program.Print("Backup done.");
	}
	
	public static void Restore()
	{
		if (!Program.rndOptions.Textures
		&& !Program.rndOptions.Sounds
		&& !Program.rndOptions.Letters)
		{
			Program.Print("Nothing to restore.");
			return;
		}
		
		Program.Print("Restoring Facade from backup...");
		Program.SetAllButtonsDisable(true);
		
		try 
		{
			if (Program.rndOptions.Textures)
			{
				Program.Print("Restoring all Textures... ", newline: false);
				FacadeUtils.CopyDirectory(Path.Combine(Program.GetPathTo("backup"), "textures"), FacadeUtils.GetTexturesFolder, true);
				Program.Print("Done.");
			}
			
			if (Program.rndOptions.Sounds)
			{
				Program.Print("Resotring Sounds... ", newline: false);
				FacadeUtils.CopyDirectory(Path.Combine(Program.GetPathTo("backup"), "sounds"), FacadeUtils.GetSoundsFolder, true);
				Program.Print("Done.");
			}
			
			if (!Program.rndOptions.Textures
			&& Program.rndOptions.Letters)
			{
				Program.Print("Restoring all Letters... ", newline: false);
				File.Copy(Path.Combine(Program.GetPathTo("backup"), "textures", "yellowfont.bmp"), Path.Combine(FacadeUtils.GetTexturesFolder, "yellowfont.bmp"), true);
				File.Copy(Path.Combine(Program.GetPathTo("backup"), "textures", "yellowfont2.bmp"), Path.Combine(FacadeUtils.GetTexturesFolder, "yellowfont2.bmp"), true);
				Program.Print("Done.");
			}
			
			// if (Program.rndOptions.Letters)
			// {
				// Program.Print("Restoring Animations...", newline: false);
				// FacadeUtils.CopyDirectory(Path.Combine(Program.GetPathTo("backup"), "animations"), FacadeUtils.GetAnimationsFolder, true);
				// Program.Print("Done.");
			// }
			Program.Print("Restored backup.");
		}
		catch (Exception e)
		{
			Program.Print("Couldn't restore. " + e.Message);
			if (!FacadeUtils.IsRunAsAdmin())
			{
				Program.Print("Try closing this program, and running it as administrator.");
			}
		}
		Program.SetAllButtonsDisable(false);
	}
	
	public static void RunRanomizer()
	{
		// Check prerequisites
		
		// Set copy-from path:
		string copyVanillaFrom = Program.rndOptions.UseBackupFiles  ?  Program.GetPathTo("backup") : FacadeUtils.FacadeSourcePath;
		if (Program.rndOptions.IncludeGameFiles) { if (!Directory.Exists(copyVanillaFrom)) { Program.Print($"Cannot find directory '{copyVanillaFrom}'."); return; }}
		Program.SetAllButtonsDisable(true);
		
		try
		{
			if (Program.rndOptions.Textures
			|| Program.rndOptions.Letters) 
			{
				RandomizeTextures(copyVanillaFrom);
			}
			// if (Program.rndOptions.Sounds) { RandomizeSounds(); }
			Program.Print("Randomized files!");
		}
		catch(Exception e)
		{
			Program.Print("Couldn't randomize.");
			Program.Print(e.Message);
			if (!FacadeUtils.IsRunAsAdmin())
			{
				Program.Print("Try closing this program, and running it as administrator.");
			}
		}
		Program.SetAllButtonsDisable(false);
		
	}
	
	static char[] dices = [.. "⚀⚁⚂⚃⚄⚅"];
	
	public static void RandomizeTextures(string vanillaPath)
	{
		// enumerate total files:
		List<string> filePaths = [];
		int vanillaCount = 0;
		if (Program.rndOptions.IncludeGameFiles)
		{
			Program.Print("Searching for game textures...", false);
			vanillaCount = EnumerateFilesMatching(ref filePaths, Path.Combine(vanillaPath, "textures"), "*.bmp");
			Program.Print($" Found {vanillaCount} images.");
		}
		
		// enumerate files from custom folder:
		Program.Print("Searching for user images...", false);
		int customCount = 0;
		customCount += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("images"), "*.png");
		customCount += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("images"), "*.jpg");
		customCount += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("images"), "*.jpeg");
		customCount += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("images"), "*.bmp");
		Program.Print($" Found {customCount} images.");
		
		Program.Print($"Rolling the dice.. " + dices[(Random.Shared.Next() % 6)]);
		
		string tempTextureDir = Path.Combine(Program.GetPathTo("temp"), "textures");
		
		// Remove older textures to not have issues
		if (Directory.Exists(tempTextureDir)) { Directory.Delete(tempTextureDir, true); }
		Directory.CreateDirectory(tempTextureDir);
		
		var rng = new Random(Guid.NewGuid().GetHashCode());
		
		// take flat-const amount of random files that will be in game
		int total = customCount + vanillaCount;
		
		
		// Because could be just letters
		if (Program.rndOptions.Textures)
		{
			List<string> selectedFiles = [];
			
			for (int i = 0; i < FacadeData.CuratedTextureNames.Count; i++)
			{
				int rngIndex = rng.Next(0, total);
				if (rngIndex < 0 || rngIndex > filePaths.Count) { Program.Print("Warn: RNG did something it shouldn't do."); continue; }
				string file = filePaths[rngIndex];
				selectedFiles.Add(file);
			}
			Program.Print($"Selected {FacadeData.CuratedTextureNames.Count} random files out of {total} total files.");
			
			int ptr = 0;
			// go over every file to be replaced or not
			foreach (var filename in FacadeData.CuratedTextureNames)
			{
				// here, run a chance whenether the file should be actually replaced or not:
				bool replace = rng.Next(0, 100) < Program.rndOptions.TextureChance;
				string src = (!replace) ? Path.Combine(vanillaPath, "textures", filename) : selectedFiles[ptr];
				
				string tempFile = Path.Combine(tempTextureDir, filename);
				
				PerformRandomOnAFile(src, tempFile, rng);
				
				// remove readonly flag if exists:
				{ var fi = new FileInfo(tempFile); if ((fi.Attributes & FileAttributes.ReadOnly) > 0) { fi.Attributes &= ~FileAttributes.ReadOnly; }}
				
				ptr++;
			}
			
			Program.Print("Generated random textures. Replacing... ", false);
			// no recursion needed for flat directory
			FacadeUtils.CopyDirectory(tempTextureDir, Path.Combine(FacadeUtils.FacadeSourcePath, "textures"), false);
			Program.Print("Done!");
		}
		
		// ========[LETTERS]===========
		
		
		// end of simple texture replace,
		// now handle letters replace here:
		if (!Program.rndOptions.Letters) { return; }
		Program.Print("Randomizing letters.. ");
		
		// clear the filepaths
		if (Program.rndOptions.OnlyUseLettersFolder)
		{
			filePaths.Clear();
		}
		
		
		int foundLetters = 0;
		
		Program.Print("Searching for user letter images...", false);
		foundLetters += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("letters"), "*.png");
		foundLetters += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("letters"), "*.jpg");
		foundLetters += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("letters"), "*.jpeg");
		foundLetters += EnumerateFilesMatching(ref filePaths, Program.GetPathTo("letters"), "*.bmp");
		Program.Print($" Found {customCount} letter images.");
		
		// generate letter files
		
		// tbh ignore chances, just pick letters from original files
		
		// generate uppercase:
		string uppercaseFile = Path.Combine(tempTextureDir, "yellowfont2.bmp");
		GenerateRandomFont(ref filePaths, ref FacadeData.UpperCaseLetters, uppercaseFile, rng);
		
		// generate lowercase:
		string lowercaseFile = Path.Combine(tempTextureDir, "yellowfont.bmp");
		GenerateRandomFont(ref filePaths, ref FacadeData.LowerCaseLetters, lowercaseFile, rng);
		
		Program.Print("Generated random fonts.");
		Program.Print("Replacing font in facade... ", false);
		File.Copy(lowercaseFile, Path.Combine(FacadeUtils.FacadeSourcePath, "textures", "yellowfont.bmp"), true);
		File.Copy(uppercaseFile, Path.Combine(FacadeUtils.FacadeSourcePath, "textures", "yellowfont2.bmp"), true);
		// Remove read-only flags from copied files
		{
			var f = new FileInfo(Path.Combine(FacadeUtils.FacadeSourcePath, "textures", "yellowfont.bmp"));
			f.Attributes &= ~FileAttributes.ReadOnly;
		}
		{
			var f = new FileInfo(Path.Combine(FacadeUtils.FacadeSourcePath, "textures", "yellowfont2.bmp"));
			f.Attributes &= ~FileAttributes.ReadOnly;
		}
		Program.Print("Done.");
		
	}
	
	public static void GenerateRandomFont(ref List<string> letters, ref List<(int x, int y, int w, int h)> letterPos, string filePath, Random rng)
	{
		var font = new Bitmap(512, 512, format: PixelFormat.Format24bppRgb); // using game default values
		using (var gfx = Graphics.FromImage(font))
		{
			gfx.Clear(Color.White);
			
			foreach (var l in letterPos)
			{
				int index = rng.Next(0, letters.Count);
				var source = new Bitmap(letters[index]);
				
				// gfx.DrawImage(source, l.x, l.y, l.w, l.h);
				var imgAttr = new ImageAttributes();
				float tile = 1.0f; // no tiling
				
				var rect = new Rectangle(l.x, l.y, l.w, l.h);
			
				// Handle hue random
				if (Program.rndOptions.Creative.ChangeHue)
				{
					bool changeHue = rng.Next(0, 100) < Program.rndOptions.Creative.HueChance;
					if (changeHue)
					{
						float N() => rng.NextSingle();
					
						var randomMatrix = new float[][]
						{
							[N(),  N(),  N(),  N(),  N()],
							[N(),  N(),  N(),  N(),  N()],
							[N(),  N(),  N(),  N(),  N()],
							[N(),  N(),  N(),  N(),  N()],
							[-N(), -N(), -N(),  N(),  N()]
						};
					
						imgAttr.SetColorMatrix(new(randomMatrix));
					}
				}
				
				// Change tiling:
				if (Program.rndOptions.Creative.TileImage)
				{
					bool tileImage = rng.Next(0, 100) < Program.rndOptions.Creative.TileChance;
					if (tileImage)
					{
						tile = (rng.NextSingle() * 2f) + 1.0f;
						
						// Random which tile method to useg
						switch (rng.Next(0, 4))
						{
							case 0:
							imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY); break;
							case 1:
							imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipX); break;
							case 2:
							imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.Tile); break;
							case 3:
							imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipY); break;
						}
					}
				}
				
				// Finally put the image on canvas
				gfx.DrawImage(source, rect, 
				0, 0, source.Width*tile, source.Height*tile,
				GraphicsUnit.Pixel, imgAttr);
			}
			
			gfx.Flush();
			
			font.Save(filePath, ImageFormat.Bmp);
		}
		font.Dispose();
	}
	
	public static void PerformRandomOnAFile(string fileSource, string target, Random rng)
	{
		var source = new Bitmap(fileSource);
		var bmp = new Bitmap(source.Width, source.Height, format: PixelFormat.Format24bppRgb);
		using (var gfx = Graphics.FromImage(bmp))
		{
			var imgAttr = new ImageAttributes();
			float tile = 1.0f; // no tiling
			
			// Handle hue random
			if (Program.rndOptions.Creative.ChangeHue)
			{
				bool changeHue = rng.Next(0, 100) < Program.rndOptions.Creative.HueChance;
				if (changeHue)
				{
					float N() => rng.NextSingle();
				
					var randomMatrix = new float[][]
					{
						[N(),  N(),  N(),  N(),  N()],
						[N(),  N(),  N(),  N(),  N()],
						[N(),  N(),  N(),  N(),  N()],
						[N(),  N(),  N(),  N(),  N()],
						[-N(), -N(), -N(),  N(),  N()]
					};
				
					imgAttr.SetColorMatrix(new(randomMatrix));
				}
			}
			
			// Change tiling:
			if (Program.rndOptions.Creative.TileImage)
			{
				bool tileImage = rng.Next(0, 100) < Program.rndOptions.Creative.TileChance;
				if (tileImage)
				{
					tile = (rng.NextSingle() * 2f) + 1.0f;
					
					// Random which tile method to useg
					switch (rng.Next(0, 4))
					{
						case 0:
						imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY); break;
						case 1:
						imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipX); break;
						case 2:
						imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.Tile); break;
						case 3:
						imgAttr.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipY); break;
					}
				}
			}
			
			// Finally put the image on canvas
			var emptyRect = new Rectangle(Point.Empty, source.Size);
			gfx.DrawImage(source, emptyRect, 
			0, 0, source.Width*tile, source.Height*tile,
			GraphicsUnit.Pixel, imgAttr);
			
			gfx.Flush();
			
			// Save the image:
			bmp.Save(target, ImageFormat.Bmp);
		}
		bmp.Dispose();
		source.Dispose();
	}
	
	public static int EnumerateFilesMatching(ref List<string> list, string path, string pattern)
	{
		var files = Directory.EnumerateFiles(path, pattern, enumerationOptions: new() {RecurseSubdirectories = true, MaxRecursionDepth = 100});
		list.AddRange(files);
		return files.Count();
	}
}