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
    Met_Level = level,
    Language = (int)LanguageID.French,
    Version = (int)GameVersion.SN,
    Ball = (int)Ball.Poke,
};

var personal = PersonalTable.USUM.GetFormEntry(species, 0);
pk.Form = 0;
pk.Gender = personal.RandomGender();
pk.Nature = (int)Nature.Hardy;
pk.Ability = personal.GetAbilityAtIndex(0);
pk.SetMoveset(personal.Moves);
pk.RefreshChecksum();

var la = new LegalityAnalysis(pk);
Console.WriteLine($"Species: {species} | Level: {level} | Valid: {la.Valid}");

var dir = Path.GetDirectoryName(outputPath);
if (!string.IsNullOrEmpty(dir))
    Directory.CreateDirectory(dir);

File.WriteAllBytes(outputPath, pk.DecryptedPartyData);
Console.WriteLine($"Écrit : {outputPath} ({pk.DecryptedPartyData.Length} octets)");
return 0;
