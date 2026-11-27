using Enherya.Maui.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.Services
{
    public class SettingService
    {
        static SQLiteAsyncConnection db;
        public async static Task Init()
        {
            // Get an absolute path to the database file
            if (db != null) return;
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "MyData.db");
            db = new SQLiteAsyncConnection(databasePath);

            await db.CreateTableAsync<Setting>();
        }

        public static async Task<Setting> GetSetting()
        {
            await Init();
            /*var query = db.Table<Coffee>().Where(s => s.Id == id);
            var result = await query.ToListAsync();
            */
            var result = await db.Table<Setting>().FirstOrDefaultAsync();
            if (result == null)
            {
                result = new Setting();
                await AddSetting(result);
            }
            return result;


        }

        public static async Task AddSetting(Setting obj)
        {
            await Init();
            var setting = new Setting
            {
                AppLocation = obj.AppLocation
            };

            await db.InsertAsync(setting);
            
        }

        public static async Task UpdateSetting(Setting obj)
        {
            try
            {
                await Init();

                if (obj.Id == 0)
                {
                    await AddSetting(obj);
                }
                else
                {
                    await db.UpdateAsync(obj);                    
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
            
            
            
        }



    }
}
