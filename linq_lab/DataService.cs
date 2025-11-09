using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

public class DataService
{
    private string SanitizeJsonString(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return "[]";       
        }

        string cleaned = json.Replace("\"\"", "\"");

        int lastBracketIndex = cleaned.LastIndexOf(']');

        if (lastBracketIndex != -1)
        {
            return cleaned.Substring(0, lastBracketIndex + 1);
        }

        return "[]";
    }

    public List<MovieCredit> LoadData(string filePath)
    {
        Console.WriteLine($"Загрузка данных из: {filePath}...");
        var movieCredits = new List<MovieCredit>();

        var options = new JsonSerializerOptions
        {
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        try
        {
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    try
                    {
                        int movieId = csv.GetField<int>("movie_id");
                        string title = csv.GetField("title");

                        string castJson = SanitizeJsonString(csv.GetField("cast"));
                        string crewJson = SanitizeJsonString(csv.GetField("crew"));

                        var cast = JsonSerializer.Deserialize<List<CastMember>>(castJson, options);
                        var crew = JsonSerializer.Deserialize<List<CrewMember>>(crewJson, options);

                        movieCredits.Add(new MovieCredit
                        {
                            MovieId = movieId,
                            Title = title,
                            Cast = cast,
                            Crew = crew
                        });
                    }
                    catch (JsonException jsonEx)
                    {
                        int badMovieId = -1;
                        try { badMovieId = csv.GetField<int>("movie_id"); }
                        catch {    }

                        continue;
                    }
                }
            }
            Console.WriteLine($"Загружено {movieCredits.Count} записей.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nКРИТИЧЕСКАЯ ОШИБКА ЗАГРУЗКИ (CSV/Файл): {ex.Message}");
            return new List<MovieCredit>();
        }

        return movieCredits;
    }
}