using Microsoft.EntityFrameworkCore;
using IT442_FinalProject_ClassLibrary.Models;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace IT442_FinalProject_Tests
{
    [TestFixture]
    public class RecipeTests
    {
        #pragma warning disable CS8618 // Non-nullable field
        MMABooksContext dbContext;
        #pragma warning restore CS8603
        Recipe? r;

        List<Recipe>? recipes;

        [SetUp]
        public void Setup()
        {
            dbContext = new MMABooksContext();
            dbContext.Database.ExecuteSqlRaw("call usp_testingResetRecipeData()");
        }

        [Test]
        public void CreateTest()
        {
            r = new Recipe();
            r.Name = "Boneyard Beer";
            r.Volume = 5;
            r.Brewer = "Marty & Kip";
            r.EquipmentId = 1;
            r.StyleId = 97;
            dbContext.Recipes.Add(r);
            dbContext.SaveChanges();
            Assert.IsNotNull(dbContext.Recipes.Find(r.RecipeId));
        }

        [Test]
        public void GetByPrimaryKeyTest()
        {
            r = dbContext.Recipes.Find(2);
            Assert.IsNotNull(r);
            Assert.AreEqual("Krampus' Special Sauce", r.Name);
        }

        [Test]
        public void GetAllTest()
        {
            recipes = dbContext.Recipes.OrderBy(s => s.Name).ToList();
            Assert.AreEqual(4, recipes.Count);
            Assert.AreEqual("Cascade Orange Pale Ale", recipes[0].Name);
            PrintAll(recipes);
        }

        public void PrintAll(List<Recipe> recipes)
        {
            foreach (Recipe r in recipes)
            {
                Console.WriteLine(r);
            }
        }
    }
}