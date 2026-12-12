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
    public class RecipeIngredientTests
    {
        #pragma warning disable CS8618 // Non-nullable field
        MMABooksContext dbContext;
        #pragma warning restore CS8603
        RecipeIngredient? r;

        List<RecipeIngredient>? recipeIngredients;

        [SetUp]
        public void Setup()
        {
            dbContext = new MMABooksContext();
            dbContext.Database.ExecuteSqlRaw("call usp_testingResetRecipeIngredientData()");
        }

        [Test]
        public void CreateTest()
        {
            r = new RecipeIngredient();
            r.RecipeId = 2;
            r.IngredientId = 555;
            r.Quantity = 5;
            dbContext.RecipeIngredients.Add(r);
            dbContext.SaveChanges();
            Assert.IsNotNull(dbContext.RecipeIngredients.Find(r.RecipeIngredientId));
        }

        [Test]
        public void GetByPrimaryKeyTest()
        {
            r = dbContext.RecipeIngredients.Find(3);
            Assert.IsNotNull(r);
            Assert.AreEqual(1036, r.IngredientId);
        }

        [Test]
        public void GetAllTest()
        {
            recipeIngredients = dbContext.RecipeIngredients.OrderBy(s => s.RecipeIngredientId).ToList();
            Assert.AreEqual(57, recipeIngredients.Count);
            Assert.AreEqual(1, recipeIngredients[0].RecipeIngredientId);
            PrintAll(recipeIngredients);
        }

        [Test]
        public void GetUsingWhere()
        {
            recipeIngredients = dbContext.RecipeIngredients.Where(s => s.RecipeId == 1).OrderBy(s => s.RecipeIngredientId).ToList();
            Assert.AreEqual(13, recipeIngredients.Count);
            Assert.AreEqual(1084, recipeIngredients[0].IngredientId);
            PrintAll(recipeIngredients);
        }

        public void PrintAll(List<RecipeIngredient> recipeIngredients)
        {
            foreach (RecipeIngredient r in recipeIngredients)
            {
                Console.WriteLine(r);
            }
        }
    }
}
