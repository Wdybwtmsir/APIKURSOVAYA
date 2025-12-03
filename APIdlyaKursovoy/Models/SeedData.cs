using APIdlyaKursovoy.Models;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIdlyaKursovoy.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(NormalnayaKursovayaContext context)
        {
           // context.Database.Migrate();
            if (context.Persons.Count() == 0)
            {
                Person user = new Person { Email = "admin@mail.ru", Password = "1234" };
                user.Password = AuthOptions.GetHash(user.Password);
                context.Persons.Add(user);
                context.SaveChanges();
            }
        }
    }
}