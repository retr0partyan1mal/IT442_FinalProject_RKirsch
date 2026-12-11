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
    public class BatchTests
    {
        #pragma warning disable CS8618 // Non-nullable field
        MMABooksContext dbContext;
        #pragma warning restore CS8603
        Batch? b;

        //List<Batch>? batches;

        [SetUp]
        public void Setup()
        {
            dbContext = new MMABooksContext();
            dbContext.Database.ExecuteSqlRaw("call usp_testingResetBatchData()");
        }

        [Test]
        public void CreateTest()
        {
            b = new Batch();
            b.RecipeId = 1;
            b.EquipmentId = 1;
            b.Volume = 5;
            b.ScheduledStartDate = DateTime.Today;
            //b.StartDate = null;
            b.EstimatedFinishDate = DateTime.Today.AddDays(5);
            //b.FinishDate = null;
            //b.UnitCost = 20.00m;
            b.Notes = "Volume is in gallons.";
            /*b.TasteNotes = null;
            b.TasteRating = null;
            b.Og = null;
            b.Fg = null;
            b.Carbonation = null;
            b.PrimaryAge = null;
            b.PrimaryTemp = null;
            b.SecondaryAge = null;
            b.SecondaryTemp = null;
            b.TertiaryAge = null;
            b.Age = null;
            b.Temp = null;
            b.Ibu = null;
            b.IbuMethod = null;
            b.Abv = null;
            b.ActualEfficiency = null;
            b.Calories = null;
            b.CarbonationUsed = null;
            b.ForcedCarbonation = null;
            b.KegPrimingFactor = null;
            b.CarbonationTemp = null;*/
            dbContext.Batches.Add(b);
            dbContext.SaveChanges();
            Assert.IsNotNull(dbContext.Batches.Find(b.BatchId));
        }

        [Test]
        public void GetByPrimaryKeyTest()
        {
            b = dbContext.Batches.Find(1);
            Assert.IsNotNull(b);
            Assert.AreEqual("Volume is in gallons.", b.Notes);
        }

        [Test]
        public void UpdateTest()
        {
            b = dbContext.Batches.Find(1);
            b.Notes = "Volume is in liters.";
            dbContext.Batches.Update(b);
            dbContext.SaveChanges();
            b = dbContext.Batches.Find(1);
            Assert.AreEqual("Volume is in liters.", b.Notes);
        }
    }
}