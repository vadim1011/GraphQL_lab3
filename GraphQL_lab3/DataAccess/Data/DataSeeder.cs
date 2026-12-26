using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // Авторы
            if (!context.Author.Any())
            {
                context.Author.AddRange(
                    new Author
                    {
                        FullName = "Иванов Иван Иванович",
                        Email = "ivanov@example.com",
                        Phone = "+7-900-111-22-33",
                        Bio = "Доктор технических наук, профессор."
                    },
                    new Author
                    {
                        FullName = "Петрова Анна Сергеевна",
                        Email = "petrova@example.com",
                        Phone = "+7-900-444-55-66",
                        Bio = "Кандидат экономических наук, доцент."
                    },
                    new Author
                    {
                        FullName = "Сидоров Алексей Михайлович",
                        Email = "sidorov@example.com",
                        Phone = "+7-900-777-88-99",
                        Bio = "Научный сотрудник, специалист по базам данных."
                    }
                );
                context.SaveChanges();
            }

            // Рубрики
            if (!context.Rubric.Any())
            {
                context.Rubric.AddRange(
                    new Rubric
                    {
                        Name = "Информационные технологии",
                        Description = "Статьи по IT и программированию"
                    },
                    new Rubric
                    {
                        Name = "Экономика",
                        Description = "Экономические исследования"
                    },
                    new Rubric
                    {
                        Name = "Наука и образование",
                        Description = "Педагогика и научные методы"
                    }
                );
                context.SaveChanges();
            }

            // Номера журналов
            if (!context.Issue.Any())
            {
                context.Issue.AddRange(
                    new Issue
                    {
                        JournalTitle = "Научный журнал",
                        Number = 1,
                        ReleaseDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                    },
                    new Issue
                    {
                        JournalTitle = "Научный журнал",
                        Number = 2,
                        ReleaseDate = new DateTime(2025, 3, 20, 0, 0, 0, DateTimeKind.Utc)
                    },
                    new Issue
                    {
                        JournalTitle = "Вестник науки",
                        Number = 1,
                        ReleaseDate = new DateTime(2025, 6, 10, 0, 0, 0, DateTimeKind.Utc)
                    }
                );
                context.SaveChanges();
            }

            // Статьи
            if (!context.Article.Any())
            {
                var authors = context.Author.OrderBy(a => a.AuthorId).ToList();
                var rubrics = context.Rubric.OrderBy(r => r.RubricId).ToList();
                var issues = context.Issue.OrderBy(i => i.IssueId).ToList();

                context.Article.AddRange(
                    new Article
                    {
                        Title = "Основы GraphQL и построение API",
                        Honorarium = 15000m,
                        Author = authors[0],
                        Rubric = rubrics[0],
                        Issue = issues[0]
                    },
                    new Article
                    {
                        Title = "Применение Entity Framework Core",
                        Honorarium = 12500m,
                        Author = authors[2],
                        Rubric = rubrics[0],
                        Issue = issues[0]
                    },
                    new Article
                    {
                        Title = "Анализ цифровой экономики",
                        Honorarium = 18000m,
                        Author = authors[1],
                        Rubric = rubrics[1],
                        Issue = issues[0]
                    },
                    new Article
                    {
                        Title = "Микросервисные архитектуры",
                        Honorarium = 20000m,
                        Author = authors[0],
                        Rubric = rubrics[0],
                        Issue = issues[1]
                    },
                    new Article
                    {
                        Title = "Методы преподавания программирования",
                        Honorarium = 14000m,
                        Author = authors[2],
                        Rubric = rubrics[2],
                        Issue = issues[1]
                    },
                    new Article
                    {
                        Title = "Бюджетирование научных проектов",
                        Honorarium = 16500m,
                        Author = authors[1],
                        Rubric = rubrics[1],
                        Issue = issues[2]
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
