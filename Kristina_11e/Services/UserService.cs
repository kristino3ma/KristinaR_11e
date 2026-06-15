using Kristina_11e.Data;
using Kristina_11e.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kristina_11e.Services
{
    public class UserService
    {

        public void Add(User user)
        {
            using var db = new RecipesDbContext();
            db.Users.Add(user);
            db.SaveChanges();
        }

        public List<User> GetAll()
        {
            using var db = new RecipesDbContext();
            return db.Users.ToList();
        }

        public User GetById(int id)
        {
            using var db = new RecipesDbContext();
            return db.Users.FirstOrDefault(x => x.Id == id);
        }

        public void Update(int id, string firstName, string lastName, int age)
        {
            using var db = new RecipesDbContext();

            var user = db.Users.FirstOrDefault(x => x.Id == id);

            if (user != null)
            {
                user.Id = id;
                user.FirstName = firstName;
                user.LastName = lastName;
                user.Age = age;

                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using var db = new RecipesDbContext();

            var user = db.Users.FirstOrDefault(x => x.Id == id);

            if (user != null)
            {
                db.Users.Remove(user);
                db.SaveChanges();
            }
        }
    }
}


