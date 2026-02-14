using System;
using System.IO;
using System.Security.Principal;

namespace FacadeRandomizer;

public static class FacadeUtils
{
	public static string FacadePath = "";
	public static string FacadeShortcutPath = "";
	public static string FacadeSourcePath = "";

	public static string GetTexturesFolder => string.IsNullOrWhiteSpace(FacadeSourcePath) ? "" : Path.Combine(FacadeSourcePath, "textures");
	// public static string GetAnimationsFolder => string.IsNullOrWhiteSpace(FacadeSourcePath) ? "" : Path.Combine(FacadeSourcePath, "animation");
	public static string GetSoundsFolder => string.IsNullOrWhiteSpace(FacadeSourcePath) ? "" : Path.Combine(FacadeSourcePath, "Sounds");

	public static void TryFindFacade()
	{
		var common1 = Path.Combine(ProgramFilesx86(), "Facade");
		// MessageBox.Show("Checking...:\n" + common1);
		if (Directory.Exists(common1))
		{
			FacadePath = common1;
			UpdateFacadePaths();
		}
	}

	public static void UpdateFacadePaths(string? path = null)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			FacadePath = path;
		}
	
		if (!Directory.Exists(FacadePath)) { return; }
		string shortcut1 = Path.Combine(FacadePath, "Façade.lnk");
		if (File.Exists(shortcut1))
		{
			FacadeShortcutPath = shortcut1;
		}
		else { FacadeShortcutPath = ""; }
	
		string common2 = Path.Combine(FacadePath, "util", "sources", "facade");
		if (Directory.Exists(common2))
		{
			FacadeSourcePath = common2;
		}
		else { FacadeSourcePath = ""; }
	}

	// A little helper function:
	static string ProgramFilesx86()
	{
		return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
	}

	public static bool IsRunAsAdmin()
	{
		using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
		{
			WindowsPrincipal principal = new(identity);
			return principal.IsInRole(WindowsBuiltInRole.Administrator);
		}
	}

	public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
	{
		var dir = new DirectoryInfo(sourceDir);
		if (!dir.Exists) { throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}"); }

		DirectoryInfo[] dirs = dir.GetDirectories();
		Directory.CreateDirectory(destinationDir);

		// Get the files in the source directory and copy to the destination directory
		foreach (FileInfo file in dir.GetFiles())
		{
			string targetFilePath = Path.Combine(destinationDir, file.Name);
		
			if (File.Exists(targetFilePath))
			{
				var f = new FileInfo(targetFilePath);
				f.Attributes &= ~FileAttributes.ReadOnly;
			}
		
			file.CopyTo(targetFilePath, true);
		
			// Remove read-only flag from copied file
			if (File.Exists(targetFilePath))
			{
				var f = new FileInfo(targetFilePath);
				f.Attributes &= ~FileAttributes.ReadOnly;
			}
		
		}

		// If recursive and copying subdirectories, recursively call this method
		if (recursive)
		{
			foreach (DirectoryInfo subDir in dirs)
			{
				string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
				CopyDirectory(subDir.FullName, newDestinationDir, true);
			}
		}
	}
}