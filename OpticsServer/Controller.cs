using Newtonsoft.Json;
using OpticsServer.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace OpticsServer
{
    public static class Controller
    {
        public static string GetAllRecords()
        {
            using (var db = new OpticsDbContext())
            {
                var list = db.Optics.ToList();
                return JsonConvert.SerializeObject(list);
            }
        }

        public static string ReplaceAllRecords(string jsonData)
        {
            try
            {
                var newList = JsonConvert.DeserializeObject<List<Optics>>(jsonData);
                using (var db = new OpticsDbContext())
                {
                    db.Database.ExecuteSqlCommand("DELETE FROM Optics");

                    db.Optics.AddRange(newList);
                    db.SaveChanges();
                }
                return "Данные успешно обновлены.";
            }
            catch (Exception ex)
            {
                return "Ошибка при обновлении: " + ex.Message;
            }
        }
    }
}