using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace PracticeWork_8
{
    public class AppDbContext : DbContext
    {
        public DbSet<Plant> Plants { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Отримуємо шлях до безпечної локальної папки Windows для цієї програми
            string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            // Створюємо повний шлях до нашого файлу бази даних
            string dbPath = Path.Combine(folderPath, "plantsapp.db");

            // Використовуємо цей шлях
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}