using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        const string CsvFilePath = @"PATH_TO_DB";

        DataService dataService = new DataService();
        List<MovieCredit> allMovies = dataService.LoadData(CsvFilePath);

        if (allMovies.Count == 0)
        {
            Console.WriteLine("Не удалось загрузить данные. Программа завершена.");
            return;
        }

        MovieSearchEngine searchEngine = new MovieSearchEngine(allMovies);





        //Выполнение задания 1:
        string directorToSearch = "Steven Spielberg";
        Console.WriteLine("Задание 1: Найти все фильмы, снятые режиссером Steven Spielberg");

        List<MovieCredit> results = searchEngine.FindMoviesByDirector(directorToSearch);

        if (results.Count > 0)
        {
            Console.WriteLine($"Найдено {results.Count} фильмов:");
            foreach (var movie in results)
            {
                Console.WriteLine($"- {movie.Title} (ID: {movie.MovieId})");
            }
        }
        else
        {
            Console.WriteLine($"Фильмы не найдены.");
        }




        //Выполнение задания 2:
        string actorToSearch = "Tom Hanks";
        Console.WriteLine($"Задание 2: Получить список всех персонажей, которых сыграл актер \"{actorToSearch}\"");

        List<string> characters = searchEngine.FindCharactersByActor(actorToSearch);

        if (characters.Count > 0)
        {
            Console.WriteLine($"Актер {actorToSearch} сыграл следующих персонажей (уникальные):");
            foreach (var character in characters.OrderBy(c => c))     
            {
                if (!string.IsNullOrWhiteSpace(character) &&
                    !character.Equals("Himself", StringComparison.OrdinalIgnoreCase) &&
                    !character.StartsWith("uncredited", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"- {character}");
                }
            }
        }
        else
        {
            Console.WriteLine($"Персонажи, сыгранные актером {actorToSearch}, не найдены.");
        }



        Console.WriteLine("Задание 3: Найти 5 фильмов с самым большим количеством актеров в составе");

        List<MovieCredit> top5Movies = searchEngine.FindTop5MoviesByCastCount();

        if (top5Movies.Count > 0)
        {
            Console.WriteLine("Топ-5 фильмов по количеству актеров:");

            int rank = 1;
            foreach (var movie in top5Movies)
            {
                Console.WriteLine($"{rank}. {movie.Title} (Актеров: {movie.Cast.Count})");
                rank++;
            }
        }
        else
        {
            Console.WriteLine("Фильмы не найдены.");
        }





        //Выполнение задания 4:
        Console.WriteLine("Задание 4: Найти топ-10 самых востребованных актеров (по количеству фильмов)");

        List<KeyValuePair<string, int>> top10Actors = searchEngine.FindTop10ActorsByMovieCount();

        if (top10Actors.Count > 0)
        {
            Console.WriteLine("Топ-10 самых востребованных актеров:");

            int rank = 1;
            foreach (var actor in top10Actors)
            {
                Console.WriteLine($"{rank}. {actor.Key} (Фильмов: {actor.Value})");
                rank++;
            }
        }
        else
        {
            Console.WriteLine("Актеры не найдены.");
        }






        //Выполнение задания 5:
        Console.WriteLine("Задание 5: Получить список всех уникальных департаментов съемочной группы");

        List<string> uniqueDepartments = searchEngine.FindAllUniqueDepartments();

        if (uniqueDepartments.Count > 0)
        {
            Console.WriteLine($"Найдено {uniqueDepartments.Count} уникальных департаментов:");

            foreach (var department in uniqueDepartments.OrderBy(d => d))
            {
                if (!string.IsNullOrWhiteSpace(department))
                {
                    Console.WriteLine($"- {department}");
                }
            }
        }
        else
        {
            Console.WriteLine("Департаменты не найдены.");
        }






        //Выполнение задания 6:
        string composerToSearch = "Hans Zimmer";
        string jobTitleToSearch = "Original Music Composer";
        Console.WriteLine($"Задание 6: Найти все фильмы, где \"{composerToSearch}\" был композитором ({jobTitleToSearch})");

        List<MovieCredit> zimmerMovies = searchEngine.FindMoviesByComposer(composerToSearch, jobTitleToSearch);

        if (zimmerMovies.Count > 0)
        {
            Console.WriteLine($"Найдено {zimmerMovies.Count} фильмов, для которых {composerToSearch} написал музыку:");

            foreach (var movie in zimmerMovies.OrderBy(m => m.Title))
            {
                Console.WriteLine($"- {movie.Title}");
            }
        }
        else
        {
            Console.WriteLine($"Фильмы с композитором {composerToSearch} не найдены.");
        }






        //Выполнение задания 7:
        Console.WriteLine("Задание 7: Создать словарь, где ключ — ID фильма, а значение — имя режиссера");

        Dictionary<int, string> directorMap = searchEngine.CreateMovieDirectorDictionary();

        if (directorMap.Count > 0)
        {
            Console.WriteLine($"Словарь создан и содержит {directorMap.Count} записей. Первые 10 записей:");

            int count = 0;
            foreach (var kvp in directorMap.Take(10))
            {
                Console.WriteLine($"  ID: {kvp.Key} -> Режиссер: {kvp.Value}");
                count++;
            }

            int knownMovieId = 19995;    
            if (directorMap.ContainsKey(knownMovieId))
            {
                Console.WriteLine($"\nПроверка (Аватар, ID {knownMovieId}): Режиссер - {directorMap[knownMovieId]}");
            }
        }
        else
        {
            Console.WriteLine("Словарь пуст, режиссеры не найдены.");
        }





        //Выполнение задания 8:
        string actor1 = "Brad Pitt";
        string actor2 = "George Clooney";
        Console.WriteLine($"Задание 8: Найти фильмы, где в актерском составе есть и \"{actor1}\", и \"{actor2}\"");

        List<MovieCredit> coStarMovies = searchEngine.FindMoviesWithBothActors(actor1, actor2);

        if (coStarMovies.Count > 0)
        {
            Console.WriteLine($"Найдено {coStarMovies.Count} фильмов, где снимались {actor1} и {actor2}:");

            foreach (var movie in coStarMovies.OrderBy(m => m.Title))
            {
                Console.WriteLine($"- {movie.Title}");
            }
        }
        else
        {
            Console.WriteLine($"Фильмы с участием {actor1} и {actor2} не найдены.");
        }




        //Выполнение задания 9:
        string departmentToCount = "Camera";
        Console.WriteLine($"Задание 9: Посчитать, сколько всего человек работает в департаменте \"{departmentToCount}\"");

        int cameraCrewCount = searchEngine.CountCrewMembersByDepartment(departmentToCount);

        if (cameraCrewCount > 0)
        {
            Console.WriteLine($"Общее количество записей в департаменте \"{departmentToCount}\" по всем фильмам: {cameraCrewCount}");
        }
        else
        {
            Console.WriteLine($"Записи в департаменте \"{departmentToCount}\" не найдены.");
        }





        //Выполнение задания 10:
        string movieToSearch = "Titanic";
        Console.WriteLine($"Задание 10: Найти всех людей, которые в фильме \"{movieToSearch}\" были одновременно и в съемочной группе, и в списке актеров.");

        List<string> dualRolePersonnel = searchEngine.FindDualRolePersonnelForMovie(movieToSearch);

        if (dualRolePersonnel.Count > 0)
        {
            Console.WriteLine($"Найдено {dualRolePersonnel.Count} человек, выполнявших двойную роль в фильме \"{movieToSearch}\":");

            foreach (var name in dualRolePersonnel.OrderBy(n => n))
            {
                Console.WriteLine($"- {name}");
            }
        }
        else
        {
            Console.WriteLine($"В фильме \"{movieToSearch}\" люди с двойной ролью (актер/член группы) не найдены.");
        }





        //Выполнение задания 11:
        string collaboratorDirector = "Quentin Tarantino";
        Console.WriteLine($"Задание 11: Найти топ-5 членов съемочной группы, работавших с режиссером \"{collaboratorDirector}\"");

        List<KeyValuePair<string, int>> topCollaborators = searchEngine.FindTopCrewCollaborators(collaboratorDirector);

        if (topCollaborators.Count > 0)
        {
            Console.WriteLine($"Топ-5 наиболее частых сотрудников \"{collaboratorDirector}\" (по количеству записей в Crew):");

            int rank = 1;
            foreach (var collaborator in topCollaborators)
            {
                Console.WriteLine($"{rank}. {collaborator.Key} (Встречается: {collaborator.Value} раз)");
                rank++;
            }
        }
        else
        {
            Console.WriteLine($"Фильмы режиссера \"{collaboratorDirector}\" не найдены или в них нет других членов съемочной группы.");
        }







        //Выполнение задания 12:
        Console.WriteLine("Задание 12: Определить экранные \"дуэты\": Найти 10 пар актеров, которые чаще всего снимались вместе.");

        List<KeyValuePair<string, int>> topDuos = searchEngine.FindTop10ActorDuos(10);

        if (topDuos.Count > 0)
        {
            Console.WriteLine("Топ-10 актерских дуэтов (по количеству совместных фильмов):");

            int rank = 1;
            foreach (var duo in topDuos)
            {
                Console.WriteLine($"{rank}. {duo.Key} (Фильмов: {duo.Value})");
                rank++;
            }
        }
        else
        {
            Console.WriteLine("Актерские дуэты не найдены.");
        }






        //Выполнение задания 13:
        Console.WriteLine("Задание 13: Найти 5 членов съемочной группы с самым высоким \"индексом разнообразия\" (по количеству департаментов)");

        List<KeyValuePair<string, int>> topDiverseCrew = searchEngine.FindTop5DiverseCrewMembers();

        if (topDiverseCrew.Count > 0)
        {
            Console.WriteLine("Топ-5 членов съемочной группы по разнообразию ролей (количество уникальных департаментов):");

            int rank = 1;
            foreach (var member in topDiverseCrew)
            {
                Console.WriteLine($"{rank}. {member.Key} (Департаментов: {member.Value})");
                rank++;
            }
        }
        else
        {
            Console.WriteLine("Члены съемочной группы не найдены.");
        }




        //Выполнение задания 14:
        Console.WriteLine("Задание 14: Найти \"творческие трио\": фильмы, где один человек был режиссером, сценаристом и продюсером.");

        List<MovieCredit> tripleThreatMovies = searchEngine.FindMoviesWithTripleThreats();

        if (tripleThreatMovies.Count > 0)
        {
            Console.WriteLine($"Найдено {tripleThreatMovies.Count} фильмов с \"творческими трио\". Первые 10 фильмов:");

            int count = 1;
            foreach (var movie in tripleThreatMovies.OrderBy(m => m.Title).Take(10))
            {
                var tripleThreat = movie.Crew
                    .GroupBy(c => c.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                    .First(g => g.Select(c => c.Job).Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase)
                        .IsSupersetOf(new[] { "Director", "Writer", "Producer" }));

                Console.WriteLine($"{count}. {movie.Title} (Человек: {tripleThreat.Key})");
                count++;
            }
        }
        else
        {
            Console.WriteLine("Фильмы с одним человеком, выполняющим роли режиссера, сценариста и продюсера, не найдены.");
        }





        //Выполнение задания 15:
        string target = "Kevin Bacon";
        Console.WriteLine($"Задание 15: Найти всех актеров, находящихся на расстоянии \"Два шага до {target}\"");

        List<string> actorsTwoStepsAway = searchEngine.FindActorsTwoStepsFrom(target);

        if (actorsTwoStepsAway.Count > 0)
        {
            Console.WriteLine($"Найдено {actorsTwoStepsAway.Count} уникальных актеров, находящихся на расстоянии 2 от {target}. Первые 20:");

            int count = 1;
            foreach (var actor in actorsTwoStepsAway.Take(20))
            {
                Console.WriteLine($"{count}. {actor}");
                count++;
            }
        }
        else
        {
            Console.WriteLine($"Актеры на расстоянии 2 от {target} не найдены (возможно, {target} не участвовал ни в одном фильме в датасете, или его со-актеры не снимались больше нигде).");
        }





        //Выполнение задания 16:
        Console.WriteLine("Задание 16: Анализ \"командной работы\" (средний размер Cast и Crew по режиссеру)");

        List<DirectorTeamStats> teamStats = searchEngine.AnalyzeDirectorTeamwork();

        if (teamStats.Count > 0)
        {
            Console.WriteLine($"Найдено {teamStats.Count} режиссеров. Топ-10 по количеству фильмов:");
            Console.WriteLine("{0,-30} | {1,-5} | {2,-10} | {3,-10}", "Режиссер", "Фил.", "Ср. Cast", "Ср. Crew");
            Console.WriteLine(new string('-', 60));

            foreach (var stats in teamStats.Take(10))
            {
                Console.WriteLine("{0,-30} | {1,-5} | {2,-10:F2} | {3,-10:F2}",
                    stats.DirectorName.Length > 28 ? stats.DirectorName.Substring(0, 25) + "..." : stats.DirectorName,
                    stats.MovieCount,
                    stats.AverageCastSize,
                    stats.AverageCrewSize);
            }
        }
        else
        {
            Console.WriteLine("Статистика режиссеров не может быть вычислена.");
        }






        //Выполнение задания 17:
        Console.WriteLine("Задание 17: Определить карьерный путь \"универсалов\" (самый частый департамент)");

        List<KeyValuePair<string, string>> dualRolePaths = searchEngine.FindDualRoleCareerPath();

        if (dualRolePaths.Count > 0)
        {
            Console.WriteLine($"Найдено {dualRolePaths.Count} универсалов. Первые 20 (имя -> самый частый департамент):");
            Console.WriteLine(new string('-', 50));

            int count = 1;
            foreach (var path in dualRolePaths.Take(20))
            {
                Console.WriteLine($"{count}. {path.Key,-25} -> {path.Value}");
                count++;
            }
        }
        else
        {
            Console.WriteLine("Универсалы (люди, которые были и актерами, и членами съемочной группы) не найдены.");
        }








        //Выполнение задания 18:
        string directorA = "Martin Scorsese";
        string directorB = "Christopher Nolan";
        Console.WriteLine($"Задание 18: Найти пересечение \"элитных клубов\" ({directorA} и {directorB})");

        List<string> jointCollaborators = searchEngine.FindCollaboratorsOfBothDirectors(directorA, directorB);

        if (jointCollaborators.Count > 0)
        {
            Console.WriteLine($"Найдено {jointCollaborators.Count} человек, работавших и с {directorA}, и с {directorB}. Первые 20:");
            Console.WriteLine(new string('-', 50));

            int count = 1;
            foreach (var name in jointCollaborators.Take(20))
            {
                Console.WriteLine($"{count}. {name}");
                count++;
            }
        }
        else
        {
            Console.WriteLine($"Общие коллабораторы для режиссеров {directorA} и {directorB} не найдены.");
        }






        //Выполнение задания 19:
        Console.WriteLine("Задание 19: Выявить \"скрытое влияние\" (средний размер Cast по департаменту)");

        List<DepartmentInfluenceStats> departmentInfluence = searchEngine.AnalyzeDepartmentInfluenceOnCast();

        if (departmentInfluence.Count > 0)
        {
            Console.WriteLine($"Найдено {departmentInfluence.Count} департаментов. Топ-15 по среднему размеру актерского состава:");
            Console.WriteLine("{0,-30} | {1,-5} | {2,-10}", "Департамент", "Фил.", "Ср. Cast");
            Console.WriteLine(new string('-', 50));

            int rank = 1;
            foreach (var stats in departmentInfluence.Take(15))
            {
                Console.WriteLine("{0,-30} | {1,-5} | {2,-10:F2}",
                    stats.DepartmentName.Length > 28 ? stats.DepartmentName.Substring(0, 25) + "..." : stats.DepartmentName,
                    stats.MovieCount,
                    stats.AverageCastSize);
                rank++;
            }
        }
        else
        {
            Console.WriteLine("Статистика по департаментам не может быть вычислена.");
        }






        //Выполнение задания 20:
        string targetActor = "Johnny Depp";
        Console.WriteLine($"Задание 20: Анализ \"архетипов\" персонажей для актера \"{targetActor}\"");

        List<KeyValuePair<string, int>> archetypes = searchEngine.AnalyzeCharacterArchetypes(targetActor);

        if (archetypes.Count > 0)
        {
            Console.WriteLine($"Топ-15 архетипов персонажей (по первому слову) для {targetActor}:");
            Console.WriteLine(new string('-', 50));

            int rank = 1;
            foreach (var archetype in archetypes.Take(15))
            {
                Console.WriteLine($"{rank}. {archetype.Key,-20} (Ролей: {archetype.Value})");
                rank++;
            }
        }
        else
        {
            Console.WriteLine($"Роли для актера {targetActor} не найдены.");
        }
    }

}