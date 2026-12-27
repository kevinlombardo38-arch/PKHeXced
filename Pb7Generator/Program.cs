using PKHeX.Core;

if (args.Length < 3)
{
    Console.Error.WriteLine("Usage: Pb7Generator <species> <level> <output.pb7>");
    return 1;
}

if (!ushort.TryParse(args[0], out var species) || !byte.TryParse(args[1], out var level))
{
    Console.Error.WriteLine("Espèce ou niveau invalide.");
    return 1;
}

level = Math.Clamp(level, (byte)1, (byte)100);
var outputPath = args[2];

var pk = new PK7
{
    Species = species,
    CurrentLevel = level,
    MetLevel = level,
    Language = (int)LanguageID.French,
    Version = GameVersion.SN,
    Ball = (int)Ball.Poke,
};

var personal = PersonalTable.USUM.GetFormEntry(species, 0);
pk.Form = 0;
pk.Gender = personal.RandomGender();
pk.Nature = (int)Nature.Hardy;
pk.Ability = personal.GetAbilityAtIndex(0);

var learn = LearnSource7GG.Instance;
var moves = new ushort[4];
pk.SetMoves(moves);
pk.RefreshChecksum();

var la = new LegalityAnalysis(pk);
Console.WriteLine($"Species: {species} | Level: {level} | Valid: {la.Valid}");

var dir = Path.GetDirectoryName(outputPath);
if (!string.IsNullOrEmpty(dir))
    Directory.CreateDirectory(dir);

byte[] bytes = pk.Data.ToArray();
File.WriteAllBytes(outputPath, bytes);
Console.WriteLine($"Écrit : {outputPath} ({bytes.Length} octets)");
return 0;
