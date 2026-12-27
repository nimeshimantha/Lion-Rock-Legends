using LionRockLegends.Core;
using NUnit.Framework;
using UnityEngine;

namespace LionRockLegends.Tests.EditMode
{
    public class PlayerProgressDtoTests
    {
        private GameObject _stateObject;
        private GameState _gameState;

        [SetUp]
        public void SetUp()
        {
            _stateObject = new GameObject("TestGameState");
            _gameState = _stateObject.AddComponent<GameState>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_stateObject != null)
            {
                Object.DestroyImmediate(_stateObject);
            }
        }

        [Test]
        public void ToJson_UsesExpectedSnakeCaseKeysAndExcludesPlayerId()
        {
            PlayerProgressDto dto = new PlayerProgressDto
            {
                player_name = "Kassapa",
                health = 85,
                current_location = "sigiriya",
                completed_quests = new[] { "sigiriya_clear" },
                inventory = new[] { "Sigiriya Fresco Fragment" }
            };

            string json = JsonUtility.ToJson(dto);

            StringAssert.Contains("\"player_name\":\"Kassapa\"", json);
            StringAssert.Contains("\"health\":85", json);
            StringAssert.Contains("\"current_location\":\"sigiriya\"", json);
            StringAssert.Contains("\"completed_quests\":[\"sigiriya_clear\"]", json);
            StringAssert.Contains("\"inventory\":[\"Sigiriya Fresco Fragment\"]", json);
            StringAssert.DoesNotContain("player_id", json);
            StringAssert.DoesNotContain("updated_at", json);
        }

        [Test]
        public void CompleteQuest_DoesNotAddDuplicates()
        {
            _gameState.CompleteQuest("sigiriya_clear");
            _gameState.CompleteQuest("sigiriya_clear");

            Assert.AreEqual(1, _gameState.CompletedQuests.Count);
            Assert.AreEqual("sigiriya_clear", _gameState.CompletedQuests[0]);
        }

        [Test]
        public void Damage_NeverDropsHealthBelowZero()
        {
            _gameState.Damage(250);
            Assert.AreEqual(0, _gameState.Health);
        }
    }
}
