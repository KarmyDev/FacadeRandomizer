namespace FacadeRandomizer;

public class RandomizeOptions
{
	public bool Textures = false;
	public int TextureChance = 100;
	public bool Sounds = false;
	public int SoundsChance = 100;
	public bool Letters = false;
	public int LettersChance = 100;
	public bool OnlyUseLettersFolder = false;
	
	public bool IncludeGameFiles = true;
	public bool UseBackupFiles = true;
	
	public CreativeOptions Creative = new();
}

public class CreativeOptions
{
	public bool ChangeHue = false;
	public int HueChance = 50;
	
	public bool TileImage = false;
	public int TileChance = 50;
}