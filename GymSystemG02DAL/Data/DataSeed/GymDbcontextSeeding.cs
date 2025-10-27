using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Data.DataSeed
{
    public class GymDbcontextSeeding
    {
        public static bool seedData(GymuUserDbcontext dbcontext)
        {
            try
            {
                var HasPlans=dbcontext.Plans.Any();
                var HasCategories=dbcontext.Categories.Any();
                if (HasPlans && HasCategories) return false;
                if (!HasPlans)
                {
                    var plans = LadDataFromFiles<Plan>("plans.json");
                    if (plans.Any())
                        dbcontext.Plans.AddRange(plans);

                }
                if (!HasCategories)
                {
                    var categories = LadDataFromFiles<Category>("categories.json");
                    if (categories.Any())
                        dbcontext.Categories.AddRange(categories);


                }
                return dbcontext.SaveChanges()> 0;

            }
            catch (Exception ex)
            {
                return false;
            }

        }
        private static List<T> LadDataFromFiles<T>(string FileName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Files", FileName);
            if (!File.Exists(FilePath)) throw new FileNotFoundException();
            var Data = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true

            };
            return JsonSerializer.Deserialize<List<T>>(Data,options) ?? new List<T>();
           

        }
    }
}
