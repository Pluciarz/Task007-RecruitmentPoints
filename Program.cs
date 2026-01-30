using Spectre.Console;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Punkty_rekrutacyjne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var uczniowie = new List<Uczen>();
            var zadanie1 = new List<Uczen>();
            var punktyUczniow = new Dictionary<int, double>();
            var egzaminyUczniow = new Dictionary<int, List<int>>();
            var zestawienieOcen = new Dictionary<string, List<int>>();
            int zadanie5 = 0;

            int i = 0;
            var path = "../../../punkty_rekrutacyjne.txt";
            if (!File.Exists(path))
            {
                AnsiConsole.MarkupLine("[red]Plik punkty_rekrutacyjne.txt nie został znaleziony pod ścieżką:[/] " + path);
                return;
            }

            using (var streamReader = new StreamReader(new FileStream(path, FileMode.Open)))
            {
                var headerLine = streamReader.ReadLine();

                while (!streamReader.EndOfStream)
                {
                    var line = streamReader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var values = line.Split(';');
                    if (values.Length < 13) continue;

                    var uczen = new Uczen
                    {
                        Nazwisko = values[0],
                        Imie = values[1],
                        Osiagniecia = int.Parse(values[2]),
                        Zachowanie = int.Parse(values[3])
                    };
                    uczen.Przedmioty["JP"] = int.Parse(values[4]);
                    uczen.Przedmioty["Mat"] = int.Parse(values[5]);
                    uczen.Przedmioty["Biol"] = int.Parse(values[6]);
                    uczen.Przedmioty["Geog"] = int.Parse(values[7]);
                    uczen.Egzaminy["GHP"] = int.Parse(values[8]);
                    uczen.Egzaminy["GHH"] = int.Parse(values[9]);
                    uczen.Egzaminy["GMM"] = int.Parse(values[10]);
                    uczen.Egzaminy["GMP"] = int.Parse(values[11]);
                    uczen.Egzaminy["GJP"] = int.Parse(values[12]);

                    uczniowie.Add(uczen);

                    double srednia = (uczen.Przedmioty["JP"] + uczen.Przedmioty["Mat"] + uczen.Przedmioty["Biol"] + uczen.Przedmioty["Geog"]) / 4.0;
                    if (uczen.Osiagniecia == 0 && uczen.Zachowanie >= 5 && srednia > 4)
                        zadanie1.Add(uczen);

                    punktyUczniow.Add(i, Math.Round(uczen.ObliczPunkty(), 2));

                    egzaminyUczniow.Add(i, new List<int>());
                    foreach (var egzamin in uczen.Egzaminy)
                    {
                        if (egzamin.Value == 100)
                            egzaminyUczniow[i].Add(1);
                    }

                    foreach (var przedmiot in uczen.Przedmioty)
                    {
                        if (!zestawienieOcen.TryGetValue(przedmiot.Key, out var lista))
                        {
                            lista = new List<int> { 0, 0, 0, 0, 0 };
                            zestawienieOcen[przedmiot.Key] = lista;
                        }

                        switch (przedmiot.Value)
                        {
                            case 2: lista[0] += 1; break;
                            case 3: lista[1] += 1; break;
                            case 4: lista[2] += 1; break;
                            case 5: lista[3] += 1; break;
                            case 6: lista[4] += 1; break;
                        }
                    }

                    if (uczen.ObliczPunktyZaSwiadectwoIOsiagniecia() > uczen.ObliczPunktyZaEgzamin())
                        zadanie5++;

                    i++;
                }
            }

            AnsiConsole.Write(Align.Center(new Panel("[bold yellow]Punkty rekrutacyjne - zestawienie[/]")));

            AnsiConsole.Write(new Align(new Markup("\n[underline]Zadanie 1[/]"), HorizontalAlignment.Center));
            var tabela1 = new Table().AddColumn("Imię").AddColumn("Nazwisko").AddColumn("Średnia z przedmiotów");
            var pierwsze5 = zadanie1.OrderBy(u => u.Nazwisko).Take(5);
            foreach (var u in pierwsze5)
                tabela1.AddRow(u.Imie, u.Nazwisko, ((u.Przedmioty["JP"] + u.Przedmioty["Mat"] + u.Przedmioty["Biol"] + u.Przedmioty["Geog"]) / 4.0).ToString("0.00"));
            AnsiConsole.Write(Align.Center(tabela1));

            AnsiConsole.Write(new Align(new Markup("\n[underline]Zadanie 2[/]"), HorizontalAlignment.Center));
            var najczestsza = punktyUczniow.Values
                .GroupBy(v => v)
                .OrderByDescending(g => g.Count())
                .First().Key;
            AnsiConsole.Write(new Align(new Markup($"Najczęstsza liczba punktów: [green]{najczestsza}[/]"), HorizontalAlignment.Center));
            var tabela2 = new Table().AddColumn("Imię").AddColumn("Nazwisko").AddColumn("Punkty");
            foreach (var p in punktyUczniow.Where(kv => kv.Value == najczestsza))
                tabela2.AddRow(uczniowie[p.Key].Imie, uczniowie[p.Key].Nazwisko, p.Value.ToString("0.##"));
            AnsiConsole.Write(Align.Center(tabela2));

            AnsiConsole.Write(new Align(new Markup("\n[underline]Zadanie 3[/]"), HorizontalAlignment.Center));
            var tabela3 = new Table().AddColumn("Imię").AddColumn("Nazwisko").AddColumn("100% zakresów");
            foreach (var egz in egzaminyUczniow.Where(kv => kv.Value.Count >= 3))
                tabela3.AddRow(uczniowie[egz.Key].Imie, uczniowie[egz.Key].Nazwisko, egz.Value.Count.ToString());
            AnsiConsole.Write(Align.Center(tabela3));

            AnsiConsole.Write(new Align(new Markup("\n[underline]Liczba ocen z przedmiotów punktowanych[/]"), HorizontalAlignment.Center));
            var nazwyOcen = new[] { "dopuszczających", "dostatecznych", "dobrych", "bardzo dobrych", "celujących" };
            var kolejnoscPrzedmiotow = new[] { "JP", "Mat", "Biol", "Geog" };
            var nazwyPrzedmiotow = new Dictionary<string, string> { { "JP", "Polski" }, { "Mat", "Matematyka" }, { "Biol", "Biologia" }, { "Geog", "Geografia" } };
            var kolorMap = new Dictionary<string, string> { { "JP", "blue" }, { "Mat", "purple" }, { "Biol", "green" }, { "Geog", "gold3" } };

            var tabela4 = new Table().AddColumn("Ocena");
            foreach (var s in kolejnoscPrzedmiotow) tabela4.AddColumn(nazwyPrzedmiotow[s]);
            for (int j = 0; j < 5; j++)
            {
                tabela4.AddRow(nazwyOcen[j],
                    zestawienieOcen["JP"][j].ToString(),
                    zestawienieOcen["Mat"][j].ToString(),
                    zestawienieOcen["Biol"][j].ToString(),
                    zestawienieOcen["Geog"][j].ToString());
            }
            AnsiConsole.Write(Align.Center(tabela4));

            AnsiConsole.Write(new Align(new Markup("\n[bold]Wykres skumulowany (procentowy)[/]"), HorizontalAlignment.Center));
            foreach (var j in Enumerable.Range(0, 5))
            {
                var licznik = kolejnoscPrzedmiotow.ToDictionary(s => s, s => zestawienieOcen[s][j]);
                RenderSkumulowanyPasek(nazwyOcen[j], licznik, nazwyPrzedmiotow, kolorMap);
            }

            AnsiConsole.Write(new Align(new Markup("\n[underline]Zadanie 5[/]"), HorizontalAlignment.Center));
            AnsiConsole.Write(new Align(new Markup($"Liczba uczniów, którzy otrzymali więcej punktów z przedmiotów + osiągnięć niż z egzaminu: [green]{zadanie5}[/]"), HorizontalAlignment.Center));
        }

        static void RenderSkumulowanyPasek(string etykieta, Dictionary<string, int> licznik, Dictionary<string, string> nazwyPrzedmiotow, Dictionary<string, string> kolorMap)
        {
            int szerokosc = 100;
            int lacznie = licznik.Values.Sum();
            if (lacznie == 0)
            {
                AnsiConsole.Write(new Align(new Markup($"[grey]{etykieta.PadRight(18)}[/] [grey]<brak danych>[/]"), HorizontalAlignment.Center));
                return;
            }

            var segmenty = new List<string>();
            foreach (var kv in licznik)
            {
                double fragment = (double)kv.Value / lacznie;
                int segLen = (int)Math.Round(fragment * szerokosc);
                if (segLen <= 0) continue;
                var blok = new string('█', segLen);
                var kolor = kolorMap[kv.Key];
                segmenty.Add($"[{kolor}]{blok}[/]");
            }

            var line = string.Join("", segmenty);
            var legenda = licznik.Select(kv => $"[{kolorMap[kv.Key]}]■[/] {nazwyPrzedmiotow[kv.Key]} {kv.Value}").ToArray();
            AnsiConsole.Write(new Align(new Markup($"[grey]{etykieta.PadRight(18)}[/] \n{line}   \n{string.Join("       ", legenda)}"), HorizontalAlignment.Center));
        }
    }
}
