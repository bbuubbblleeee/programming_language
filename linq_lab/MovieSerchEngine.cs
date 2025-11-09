using System;
using System.Collections.Generic;
using System.Linq;

public class MovieSearchEngine
{
    private readonly List<MovieCredit> _data;

    public MovieSearchEngine(List<MovieCredit> data)
    {
        _data = data ?? throw new ArgumentNullException(nameof(data));
    }



    //Задание 1: Найти все фильмы, снятые режиссером "Steven Spielberg"
    public List<MovieCredit> FindMoviesByDirector(string directorName)
    {
        if (string.IsNullOrWhiteSpace(directorName))
        {
            return new List<MovieCredit>();
        }

        string normalizedName = directorName.Trim();

        return _data
            .Where(movie => movie.Crew.Any(crewMember =>
                crewMember.Job.Equals("Director", StringComparison.OrdinalIgnoreCase) &&
                crewMember.Name.IndexOf(normalizedName, StringComparison.OrdinalIgnoreCase) >= 0))
            .ToList();
    }



    //Задание 2: Получить список всех персонажей, которых сыграл актер "Tom Hanks"
    public List<string> FindCharactersByActor(string actorName)
    {
        if (string.IsNullOrWhiteSpace(actorName))
        {
            return new List<string>();
        }

        string normalizedName = actorName.Trim();

        return _data
            .SelectMany(movie => movie.Cast)
            .Where(castMember =>
                castMember.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase))
            .Select(castMember => castMember.Character)
            .Distinct()
            .ToList();
    }



    //Задание 3: Найти 5 фильмов с самым большим количеством актеров в составе
    public List<MovieCredit> FindTop5MoviesByCastCount()
    {
        return _data
            .OrderByDescending(movie => movie.Cast.Count)
            .Take(5)
            .ToList();
    }



    //Задание 4: Найти топ-10 самых востребованных актеров (по количеству фильмов).
    public List<KeyValuePair<string, int>> FindTop10ActorsByMovieCount()
    {
        return _data
            .SelectMany(movie => movie.Cast)
            .GroupBy(castMember => castMember.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                ActorName = group.Key,
                MovieCount = group.Count()
            })
            .OrderByDescending(x => x.MovieCount)
            .Take(10)
            .Select(x => new KeyValuePair<string, int>(x.ActorName, x.MovieCount))
            .ToList();
    }






    //Задание 5: Получить список всех уникальных департаментов (department) съемочной группы.
    public List<string> FindAllUniqueDepartments()
    {
        return _data
            .SelectMany(movie => movie.Crew)
            .Select(crewMember => crewMember.Department)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }






    //Задание 6: Найти все фильмы, где указанный человек был композитором.
    public List<MovieCredit> FindMoviesByComposer(string composerName, string jobTitle = "Original Music Composer")
    {
        if (string.IsNullOrWhiteSpace(composerName))
        {
            return new List<MovieCredit>();
        }

        string normalizedName = composerName.Trim();
        string normalizedJob = jobTitle.Trim();

        return _data
            .Where(movie => movie.Crew.Any(crewMember =>
                crewMember.Job.Equals(normalizedJob, StringComparison.OrdinalIgnoreCase) &&
                crewMember.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }







    //Задание 7: Создать словарь (Dictionary<MovieId, DirectorName>).
    public Dictionary<int, string> CreateMovieDirectorDictionary()
    {
        return _data
            .Where(movie => movie.Crew.Any(crewMember =>
                crewMember.Job.Equals("Director", StringComparison.OrdinalIgnoreCase)))
            .ToDictionary(
                movie => movie.MovieId,
                movie => movie.Crew
                            .First(crewMember =>
                                crewMember.Job.Equals("Director", StringComparison.OrdinalIgnoreCase))
                            .Name
            );
    }






    //Задание 8: Найти фильмы, где в актерском составе есть и Brad Pitt, и George Clooney.
    public List<MovieCredit> FindMoviesWithBothActors(string actor1Name, string actor2Name)
    {
        if (string.IsNullOrWhiteSpace(actor1Name) || string.IsNullOrWhiteSpace(actor2Name))
        {
            return new List<MovieCredit>();
        }

        string normalizedActor1 = actor1Name.Trim();
        string normalizedActor2 = actor2Name.Trim();

        return _data
            .Where(movie =>
                movie.Cast.Any(castMember =>
                    castMember.Name.Equals(normalizedActor1, StringComparison.OrdinalIgnoreCase))
                &&
                movie.Cast.Any(castMember =>
                    castMember.Name.Equals(normalizedActor2, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }





    //Задание 9: Посчитать, сколько всего человек работает в указанном департаменте.
    public int CountCrewMembersByDepartment(string departmentName)
    {
        if (string.IsNullOrWhiteSpace(departmentName))
        {
            return 0;
        }

        string normalizedDepartment = departmentName.Trim();

        return _data
            .SelectMany(movie => movie.Crew)
            .Where(crewMember =>
                crewMember.Department.Equals(normalizedDepartment, StringComparison.OrdinalIgnoreCase))
            .Count();
    }




    //Задание 10: Найти всех людей, которые в фильме одновременно были и актерами, и членами съемочной группы.
    public List<string> FindDualRolePersonnelForMovie(string movieTitle)
    {
        MovieCredit movie = _data
            .FirstOrDefault(m => m.Title.Equals(movieTitle, StringComparison.OrdinalIgnoreCase));

        if (movie == null)
        {
            return new List<string>();
        }

        HashSet<string> castNames = new HashSet<string>(
            movie.Cast.Select(c => c.Name.Trim()),
            StringComparer.OrdinalIgnoreCase
        );

        return movie.Crew
            .Select(c => c.Name.Trim())
            .Where(crewName => castNames.Contains(crewName))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }







    //Задание 11: Найти топ-5 членов съемочной группы (не актеров), 
    // которые работали с указанным режиссером над наибольшим количеством фильмов.
    public List<KeyValuePair<string, int>> FindTopCrewCollaborators(string directorName, int topCount = 5)
    {
        string normalizedDirector = directorName.Trim();

        var directorMovies = _data
            .Where(movie => movie.Crew.Any(crewMember =>
                crewMember.Job.Equals("Director", StringComparison.OrdinalIgnoreCase) &&
                crewMember.Name.Equals(normalizedDirector, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (directorMovies.Count == 0)
        {
            return new List<KeyValuePair<string, int>>();
        }

        return directorMovies
            .SelectMany(movie => movie.Crew)
            .Where(crewMember => !crewMember.Name.Equals(normalizedDirector, StringComparison.OrdinalIgnoreCase))
            .GroupBy(crewMember => crewMember.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                CollaboratorName = group.Key,
                MovieCount = group.Count()
            })
            .OrderByDescending(x => x.MovieCount)
            .Take(topCount)
            .Select(x => new KeyValuePair<string, int>(x.CollaboratorName, x.MovieCount))
            .ToList();
    }





    //Задание 12: Найти 10 пар актеров, которые чаще всего снимались вместе.

    private IEnumerable<string> GenerateActorDuos(List<CastMember> cast)
    {
        var uniqueNames = cast
            .Select(c => c.Name.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        for (int i = 0; i < uniqueNames.Count; i++)
        {
            for (int j = i + 1; j < uniqueNames.Count; j++)
            {
                string name1 = uniqueNames[i];
                string name2 = uniqueNames[j];

                var sortedNames = new[] { name1, name2 }.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
                yield return $"{sortedNames[0]} / {sortedNames[1]}";
            }
        }
    }


    
    public List<KeyValuePair<string, int>> FindTop10ActorDuos(int topCount = 10)
    {
        var allDuos = _data
            .SelectMany(movie => GenerateActorDuos(movie.Cast));

        var duosWithCount = allDuos
            .GroupBy(duo => duo, StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                Duo = group.Key,
                Count = group.Count()
            });

        return duosWithCount
            .OrderByDescending(x => x.Count)
            .Take(topCount)
            .Select(x => new KeyValuePair<string, int>(x.Duo, x.Count))
            .ToList();
    }








    //Задание 13: Найти топ-5 членов съемочной группы, работавших в наибольшем количестве различных департаментов.
    public List<KeyValuePair<string, int>> FindTop5DiverseCrewMembers(int topCount = 5)
    {
        return _data
            .SelectMany(movie => movie.Crew)
            .GroupBy(crewMember => crewMember.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                CrewName = group.Key,
                DiversityIndex = group
                                    .Select(c => c.Department)
                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                    .Count()
            })
            .OrderByDescending(x => x.DiversityIndex)
            .Take(topCount)
            .Select(x => new KeyValuePair<string, int>(x.CrewName, x.DiversityIndex))
            .ToList();
    }







    //Задание 14: Найти фильмы, где один человек был режиссером, сценаристом и продюсером.
    public List<MovieCredit> FindMoviesWithTripleThreats()
    {
        var requiredJobs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Director",
            "Writer",
            "Producer"
        };

        return _data
            .Where(movie => movie.Crew
                .GroupBy(c => c.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .Any(personGroup =>
                {
                    var personJobs = personGroup
                        .Select(c => c.Job)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    return personJobs.IsSupersetOf(requiredJobs);
                }
                )
            )
            .ToList();
    }






    //Задание 15: Найти всех актеров, которые находятся на расстоянии 2 от заданного актера.
    public List<string> FindActorsTwoStepsFrom(string targetActorName)
    {
        string normalizedTarget = targetActorName.Trim();

        var targetActorMovies = _data
            .Where(movie => movie.Cast.Any(castMember =>
                castMember.Name.Equals(normalizedTarget, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        HashSet<string> actorsOneStepAway = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var movie in targetActorMovies)
        {
            foreach (var castMember in movie.Cast)
            {
                if (!castMember.Name.Equals(normalizedTarget, StringComparison.OrdinalIgnoreCase))
                {
                    actorsOneStepAway.Add(castMember.Name.Trim());
                }
            }
        }

        if (actorsOneStepAway.Count == 0)
        {
            return new List<string>();
        }

        HashSet<string> actorsTwoStepsAway = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var movie in _data)
        {
            bool hasActorOneStepAway = movie.Cast
                .Any(castMember => actorsOneStepAway.Contains(castMember.Name.Trim()));

            if (hasActorOneStepAway)
            {
                foreach (var castMember in movie.Cast)
                {
                    string currentActorName = castMember.Name.Trim();

                    if (!currentActorName.Equals(normalizedTarget, StringComparison.OrdinalIgnoreCase) &&
                        !actorsOneStepAway.Contains(currentActorName))
                    {
                        actorsTwoStepsAway.Add(currentActorName);
                    }
                }
            }
        }

        return actorsTwoStepsAway.OrderBy(n => n).ToList();
    }






    //Задание 16: Сгруппировать фильмы по режиссеру и найти средние размеры Cast и Crew.
    public List<DirectorTeamStats> AnalyzeDirectorTeamwork()
    {
        var directorGroups = _data
            .SelectMany(movie => movie.Crew
                .Where(c => c.Job.Equals("Director", StringComparison.OrdinalIgnoreCase))
                .Select(c => new { Movie = movie, DirectorName = c.Name.Trim() }))
            .GroupBy(x => x.DirectorName, StringComparer.OrdinalIgnoreCase);

        return directorGroups
            .Select(group => new DirectorTeamStats
            {
                DirectorName = group.Key,
                MovieCount = group.Count(),     

                AverageCastSize = group
                    .Average(x => x.Movie.Cast.Count),

                AverageCrewSize = group
                    .Average(x => x.Movie.Crew.Count)
            })
            .OrderByDescending(stats => stats.MovieCount)
            .ToList();
    }








     //Задание 17: Для каждого универсала (актер + член группы) найти его самый частый департамент.
    public List<KeyValuePair<string, string>> FindDualRoleCareerPath()
    {
        var allCastNames = _data
            .SelectMany(movie => movie.Cast)
            .Select(c => c.Name.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var allCrewNames = _data
            .SelectMany(movie => movie.Crew)
            .Select(c => c.Name.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var dualRoleNames = allCastNames
            .Intersect(allCrewNames, StringComparer.OrdinalIgnoreCase)
            .ToList();


        var allCrewRecords = _data.SelectMany(movie => movie.Crew);

        var dualRoleCrewGroups = allCrewRecords
            .Where(c => dualRoleNames.Contains(c.Name.Trim()))
            .GroupBy(c => c.Name.Trim(), StringComparer.OrdinalIgnoreCase);

        return dualRoleCrewGroups
            .Select(group =>
            {
                var mostFrequentDepartment = group
                    .GroupBy(c => c.Department.Trim(), StringComparer.OrdinalIgnoreCase)
                    .OrderByDescending(deptGroup => deptGroup.Count())
                    .Select(deptGroup => deptGroup.Key)
                    .FirstOrDefault();     

                return new KeyValuePair<string, string>(group.Key, mostFrequentDepartment ?? "N/A");
            })
            .OrderBy(kvp => kvp.Key)      
            .ToList();
    }






    //Задание 18: Найти людей, работавших и с Martin Scorsese, и с Christopher Nolan.

    private HashSet<string> GetCollaboratorsForDirector(string directorName)
    {
        string normalizedDirector = directorName.Trim();
        var collaborators = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var directorMovies = _data
            .Where(movie => movie.Crew.Any(crewMember =>
                crewMember.Job != null && "Director".Equals(crewMember.Job, StringComparison.OrdinalIgnoreCase) &&
                crewMember.Name != null && crewMember.Name.Equals(normalizedDirector, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        foreach (var movie in directorMovies)
        {
            foreach (var castMember in movie.Cast)
            {
                collaborators.Add(castMember.Name.Trim());
            }

            foreach (var crewMember in movie.Crew)
            {
                collaborators.Add(crewMember.Name.Trim());
            }
        }

        collaborators.Remove(normalizedDirector);

        return collaborators;
    }


    
    public List<string> FindCollaboratorsOfBothDirectors(string director1Name, string director2Name)
    {
        HashSet<string> collaborators1 = GetCollaboratorsForDirector(director1Name);

        HashSet<string> collaborators2 = GetCollaboratorsForDirector(director2Name);

        return collaborators1
            .Intersect(collaborators2, StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name)
            .ToList();
    }







    //Задание 19: Ранжировать департаменты по среднему размеру Cast в фильмах, над которыми они работали.
    public List<DepartmentInfluenceStats> AnalyzeDepartmentInfluenceOnCast()
    {
        var departmentMoviePairs = _data
            .SelectMany(movie => movie.Crew
                .Where(crewMember => !string.IsNullOrWhiteSpace(crewMember.Department))
                .Select(crewMember => crewMember.Department.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(deptName => new { DepartmentName = deptName, Movie = movie }));

        var groupedByDepartment = departmentMoviePairs
            .GroupBy(x => x.DepartmentName, StringComparer.OrdinalIgnoreCase);

        return groupedByDepartment
            .Select(group => new DepartmentInfluenceStats
            {
                DepartmentName = group.Key,
                MovieCount = group.Count(),      

                AverageCastSize = group
                    .Average(x => x.Movie.Cast.Count)
            })
            .OrderByDescending(stats => stats.AverageCastSize)
            .ToList();
    }







    //Задание 20: Анализ "архетипов" персонажей по первому слову в имени.
    public List<KeyValuePair<string, int>> AnalyzeCharacterArchetypes(string actorName)
    {
        string normalizedActor = actorName.Trim();

        var actorRoles = _data
            .SelectMany(movie => movie.Cast)
            .Where(castMember => castMember.Name.Equals(normalizedActor, StringComparison.OrdinalIgnoreCase))
            .Where(castMember => !string.IsNullOrWhiteSpace(castMember.Character))
            .Select(castMember => castMember.Character.Trim())
            .ToList();

        var characterArchetypes = actorRoles
            .Select(characterName =>
            {
                int firstSpace = characterName.IndexOf(' ');

                string archetype = (firstSpace > 0)
                    ? characterName.Substring(0, firstSpace)
                    : characterName;

                return archetype;
            })
            .Where(arch => !string.IsNullOrWhiteSpace(arch) && arch.Length > 1)
            .ToList();

        return characterArchetypes
            .GroupBy(archetype => archetype, StringComparer.OrdinalIgnoreCase)
            .Select(group => new KeyValuePair<string, int>(group.Key, group.Count()))
            .OrderByDescending(kvp => kvp.Value)
            .ToList();
    }

}
