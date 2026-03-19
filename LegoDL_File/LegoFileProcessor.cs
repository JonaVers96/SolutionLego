using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using LegoBL.Exceptions;
using LegoBL.Interfaces;
namespace LegoDL_File
{
    public class LegoFileProcessor : ILegoFileProcessor {


        public List<LegoTheme> LeesBestand(string bestandspad) {
            var geldigeLegoThemesDict = new Dictionary<string, LegoTheme>();
            var geldigeLegoSets = new List<LegoSet>();

            string foutenLogPad = "C:\\data\\foutenlog.txt";

            if (File.Exists(foutenLogPad)) {
                File.Delete(foutenLogPad);
            }

            if (!File.Exists(bestandspad)) {
                Console.WriteLine($"Fout: Kan het bestand {bestandspad} niet vinden.");
                return new List<LegoTheme>();
            }

            string[] alleLijnen = File.ReadAllLines(bestandspad);
            int lijnNummer = 0;

            using (StreamWriter foutenWriter = new StreamWriter(foutenLogPad, true)) {
                foreach (string lijn in alleLijnen) {
                    lijnNummer++;

                    if (string.IsNullOrWhiteSpace(lijn)) continue;

                    string[] data = lijn.Split('|');

                    if (data.Length != 14) {
                        foutenWriter.WriteLine($"Lijn {lijnNummer} overgeslagen: Foutief aantal kolommen ({data.Length} in plaats van 14).");
                        continue;
                    }

                    try {


                        string set_id = data[0];
                        string set_name = data[1];
                        int year = int.Parse(data[2]);
                        int pieces = int.Parse(data[7]);
                        int minifigs = int.Parse(data[8]);
                        int minage = int.Parse(data[9]);
                        float retailprice = float.Parse(data[10]);
                        string imageURL = data[13];

                        string theme_name = data[3];


                        LegoSet nieuwLegoSet = new LegoSet(
                            set_id, set_name, year, pieces, minifigs, minage, imageURL, retailprice
                        );

                        LegoTheme huidigLegoTheme;

                        if (!geldigeLegoThemesDict.ContainsKey(theme_name)) {
                            huidigLegoTheme = new LegoTheme(theme_name);
                            geldigeLegoThemesDict.Add(theme_name, huidigLegoTheme);
                        } else {
                            huidigLegoTheme = geldigeLegoThemesDict[theme_name];
                        }

                        huidigLegoTheme.LegoSets.Add(nieuwLegoSet);
                        geldigeLegoSets.Add(nieuwLegoSet);

                    }
                    catch (LegoException ex) {
                        foutenWriter.WriteLine($"Fout in data op lijn {lijnNummer}: {ex.Message} -> Lijninhoud: {lijn}");
                    }
                    catch (FormatException) {
                        foutenWriter.WriteLine($"Dataformaat fout op lijn {lijnNummer}: Kan een getal of datum niet correct omzetten. -> Lijninhoud: {lijn}");
                    }
                    catch (Exception ex) {
                        foutenWriter.WriteLine($"Onverwachte fout op lijn {lijnNummer}: {ex.Message}");
                    }
                }
            }

            Console.WriteLine($"Inlezen voltooid. {geldigeLegoThemesDict.Count} unieke LegoThemes en {geldigeLegoSets.Count} LegoSets succesvol gevalideerd.");
            Console.WriteLine($"Bekijk het bestand {foutenLogPad} voor eventuele fouten.");

            return new List<LegoTheme>(geldigeLegoThemesDict.Values);
        }

    }
}
