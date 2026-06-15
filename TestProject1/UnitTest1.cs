using Kristina_11e.Data.Models;
using Kristina_11e.Services;

namespace TestProject1
{
    public class UserServiceTests

    {

        private UserService service;


        [SetUp]

        public void Setup()

        {

            service = new UserService();

        }


        [Test]

        public void CreateUserTest()

        {

            var user = new User

            {

                FirstName = "Kristina",

                LastName = "Raykova",

                Age = 19,

                Username = "kiki",

                Password = "123456789",

                Email = "kiki@mail.com"

            };


            Assert.That(user.FirstName, Is.EqualTo("Kristina"));
            Assert.That(user.LastName, Is.EqualTo("Raykova"));
            Assert.That(user.Age, Is.EqualTo(19));
            Assert.That(user.Username, Is.EqualTo("kiki"));
            Assert.That(user.Password, Is.EqualTo("123456789"));
            Assert.That(user.Email, Is.EqualTo("kiki@mail.com"));


        
        }

    }
}



