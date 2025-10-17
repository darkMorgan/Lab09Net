using lab9.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace lab9.Controllers
{
    public class PeopleController : Controller
    {
        // 🔹 Lista estática de ejemplo (simula una base de datos)
        private static List<PersonModel> people = new List<PersonModel>
        {
            new PersonModel { PersonId = 1, Name = "Juan", LastName = "Pérez", City = "Lima", Age = 25 },
            new PersonModel { PersonId = 2, Name = "María", LastName = "Gómez", City = "Arequipa", Age = 30 },
            new PersonModel { PersonId = 3, Name = "Carlos", LastName = "Ruiz", City = "Cusco", Age = 22 }
        };

        // GET: People
        public ActionResult Index()
        {
            return View(people); // 🔹 Enviamos la lista a la vista
        }

        // GET: People/Details/5
        public ActionResult Details(int id)
        {
            var person = people.FirstOrDefault(p => p.PersonId == id);
            return View(person);
        }

        // GET: People/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: People/Create
        [HttpPost]
        public ActionResult Create(PersonModel collection)
        {
            try
            {
                // 🔹 Generar un nuevo ID automáticamente
                collection.PersonId = people.Max(p => p.PersonId) + 1;
                people.Add(collection);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Edit/5
        public ActionResult Edit(int id)
        {
            var person = people.FirstOrDefault(p => p.PersonId == id);
            return View(person);
        }

        // POST: People/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PersonModel collection)
        {
            try
            {
                var person = people.FirstOrDefault(p => p.PersonId == id);
                if (person != null)
                {
                    person.Name = collection.Name;
                    person.LastName = collection.LastName;
                    person.City = collection.City;
                    person.Age = collection.Age;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Delete/5
        public ActionResult Delete(int id)
        {
            var person = people.FirstOrDefault(p => p.PersonId == id);
            return View(person);
        }

        // POST: People/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                var person = people.FirstOrDefault(p => p.PersonId == id);
                if (person != null)
                    people.Remove(person);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
