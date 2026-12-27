using System.IO;
using LionRockLegends.Core;
using NUnit.Framework;
using UnityEngine;

namespace LionRockLegends.Tests.EditMode
{
    public class LocationDataTests
    {
        [Test]
        public void ParseJson_ReturnsThreeLocationsWithExpectedValues()
        {
            string path = Path.Combine(Application.streamingAssetsPath, "locations.json");
            Assert.IsTrue(File.Exists(path), $"Expected locations.json at {path}");

            string json = File.ReadAllText(path);
            LocationData data = LocationData.ParseJson(json);

            LocationEntry sigiriya = data.GetLocation("sigiriya");
            Assert.IsNotNull(sigiriya);
            Assert.AreEqual("Sigiriya Lion Rock", sigiriya.name);
            Assert.AreEqual(4, sigiriya.enemy_count);
            Assert.AreEqual("Sigiriya Fresco Fragment", sigiriya.reward);

            LocationEntry sriPada = data.GetLocation("sri_pada");
            Assert.IsNotNull(sriPada);
            Assert.AreEqual("Sri Pada (Adam's Peak)", sriPada.name);
            Assert.AreEqual(3, sriPada.enemy_count);
            Assert.AreEqual("Sunrise Relic", sriPada.reward);

            LocationEntry ritigala = data.GetLocation("ritigala");
            Assert.IsNotNull(ritigala);
            Assert.AreEqual("Ritigala Forest Monastery", ritigala.name);
            Assert.AreEqual(5, ritigala.enemy_count);
            Assert.AreEqual("Ancient Bronze Seal", ritigala.reward);

            Assert.IsNull(data.GetLocation("unknown_location"));
        }
    }
}
