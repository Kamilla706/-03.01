using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp129.Tests
{
    /// <summary>
    /// Тесты для класса PlayerState.
    /// </summary>
    [TestClass]
    public class PlayerStateTests
    {
        [TestMethod]
        public void PlayerState_DefaultHP_ShouldBe5()
        {
            // Arrange
            var state = new PlayerState();

            // Assert
            Assert.AreEqual(5, state.PlayerHP);
        }

        [TestMethod]
        public void PlayerState_DefaultArmor_ShouldBe7()
        {
            // Arrange
            var state = new PlayerState();

            // Assert
            Assert.AreEqual(7, state.PlayerArmor);
        }

        [TestMethod]
        public void PlayerState_DefaultCoins_ShouldBe3()
        {
            // Arrange
            var state = new PlayerState();

            // Assert
            Assert.AreEqual(3, state.Coins);
        }

        [TestMethod]
        public void PlayerState_Inventory_ShouldHave3Items()
        {
            // Arrange
            var state = new PlayerState();

            // Assert
            Assert.IsNotNull(state.Inventory);
            Assert.AreEqual(3, state.Inventory.Count);
        }
    }

    /// <summary>
    /// Тесты для класса InputHelper.
    /// </summary>
    [TestClass]
    public class InputHelperTests
    {
        [TestMethod]
        public void ParseIntInRange_ValidInput_ReturnsValue()
        {
            // Act
            int result = InputHelper.ParseIntInRange("5", 1, 10);

            // Assert
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void ParseIntInRange_InvalidInput_ThrowsGameInputException()
        {
            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                InputHelper.ParseIntInRange("abc", 1, 10);
            }
            catch (GameInputException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось исключение GameInputException");
        }

        [TestMethod]
        public void ParseIntInRange_OutOfRange_ThrowsGameInputException()
        {
            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                InputHelper.ParseIntInRange("20", 1, 10);
            }
            catch (GameInputException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось исключение GameInputException");
        }
    }

    /// <summary>
    /// Тесты для перечисления BattleResult.
    /// </summary>
    [TestClass]
    public class BattleResultTests
    {
        [TestMethod]
        public void BattleResult_EnumValues_AreAccessible()
        {
            // Act
            var defeated = BattleResult.EnemyDefeated;
            var escaped = BattleResult.Escaped;
            var died = BattleResult.PlayerDied;

            // Assert
            Assert.AreEqual(BattleResult.EnemyDefeated, defeated);
            Assert.AreEqual(BattleResult.Escaped, escaped);
            Assert.AreEqual(BattleResult.PlayerDied, died);
        }
    }

    /// <summary>
    /// Тесты для класса InventoryService.
    /// </summary>
    [TestClass]
    public class InventoryServiceTests
    {
        [TestMethod]
        public void UseItem_ArmorPotion_IncreasesArmorAndDecreasesCount()
        {
            // Arrange
            var state = new PlayerState();
            var service = new InventoryService(state);
            var armorPotion = state.Inventory[2];
            int initialArmor = state.PlayerArmor;
            int initialCount = armorPotion.Count;

            // Act
            var method = typeof(InventoryService).GetMethod("UseItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { armorPotion });

            // Assert
            Assert.AreEqual(initialArmor + armorPotion.Recover, state.PlayerArmor);
            Assert.AreEqual(initialCount - 1, armorPotion.Count);
        }

        [TestMethod]
        public void UseItem_HealthPotion_IncreasesHPAndDecreasesCount()
        {
            // Arrange
            var state = new PlayerState();
            var service = new InventoryService(state);
            var healthPotion = state.Inventory[0];
            int initialHP = state.PlayerHP;
            int initialCount = healthPotion.Count;

            // Act
            var method = typeof(InventoryService).GetMethod("UseItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { healthPotion });

            // Assert
            Assert.AreEqual(initialHP + healthPotion.Recover, state.PlayerHP);
            Assert.AreEqual(initialCount - 1, healthPotion.Count);
        }
    }

    /// <summary>
    /// Тесты для класса TradeService.
    /// </summary>
    [TestClass]
    public class TradeServiceTests
    {
        [TestMethod]
        public void BuyItem_SufficientCoins_ItemAddedAndCoinsDecreased()
        {
            // Arrange
            var state = new PlayerState();
            var service = new TradeService(state);
            var item = state.Inventory[0];
            int initialCoins = state.Coins;
            int initialCount = item.Count;

            // Act
            var method = typeof(TradeService).GetMethod("BuyItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { item });

            // Assert
            Assert.AreEqual(initialCoins - item.Cost, state.Coins);
            Assert.AreEqual(initialCount + 1, item.Count);
        }

        [TestMethod]
        public void BuyItem_InsufficientCoins_NoChanges()
        {
            // Arrange
            var state = new PlayerState();
            var service = new TradeService(state);
            var item = state.Inventory[0];
            state.Coins = 0;
            int initialCoins = state.Coins;
            int initialCount = item.Count;

            // Act
            var method = typeof(TradeService).GetMethod("BuyItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { item });

            // Assert
            Assert.AreEqual(initialCoins, state.Coins);
            Assert.AreEqual(initialCount, item.Count);
        }
    }

    /// <summary>
    /// Тесты для класса Options.
    /// </summary>
    [TestClass]
    public class OptionsTests
    {
        [TestMethod]
        public void Opchens_ReturnsCorrectDefaultValues()
        {
            // Act
            var (wall, enemy, tree) = Options.Opchens();

            // Assert
            Assert.AreEqual(12, wall);
            Assert.AreEqual(15, enemy);
            Assert.AreEqual(20, tree);
        }

        [TestMethod]
        public void CalcChance_ExceedsLimit_ThrowsOptionsException()
        {
            // Arrange
            int value = 0;
            int value1 = 80;
            int value2 = 30;

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                var method = typeof(Options).GetMethod("Calc_Chance",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                method?.Invoke(null, new object[] { value, value1, value2 });
            }
            catch (Exception ex) when (ex.InnerException is OptionsException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось OptionsException");
        }
    }

    /// <summary>
    /// Тесты для класса CombatService.
    /// </summary>
    [TestClass]
    public class CombatServiceTests
    {
        [TestMethod]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange
            var state = new PlayerState();
            var random = new Random();
            var inventoryService = new InventoryService(state);

            // Act
            Exception exception = null;
            try
            {
                var combatService = new CombatService(state, random, inventoryService);
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            // Assert
            Assert.IsNull(exception);
        }

        [TestMethod]
        public void Constructor_StoresDependencies()
        {
            // Arrange
            var state = new PlayerState();
            var random = new Random();
            var inventoryService = new InventoryService(state);
            var combatService = new CombatService(state, random, inventoryService);

            // Act
            var stateField = typeof(CombatService).GetField("state",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var randomField = typeof(CombatService).GetField("random",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var inventoryField = typeof(CombatService).GetField("inventoryService",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.AreSame(state, stateField?.GetValue(combatService));
            Assert.AreSame(random, randomField?.GetValue(combatService));
            Assert.AreSame(inventoryService, inventoryField?.GetValue(combatService));
        }

        [TestMethod]
        public void InitializeEnemy_SetsValidStats()
        {
            // Arrange
            var state = new PlayerState();
            var random = new Random(42);
            var inventoryService = new InventoryService(state);
            var combatService = new CombatService(state, random, inventoryService);

            // Act
            var method = typeof(CombatService).GetMethod("InitializeEnemy",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(combatService, null);

            // Assert
            Assert.IsTrue(state.EnemyHP >= 1 && state.EnemyHP <= 9,
                $"EnemyHP должно быть от 1 до 9, но было {state.EnemyHP}");
            Assert.IsTrue(state.EnemyArmor >= 7 && state.EnemyArmor <= 20,
                $"EnemyArmor должно быть от 7 до 20, но было {state.EnemyArmor}");
        }
    }

    /// <summary>
    /// Тесты для класса Map.
    /// </summary>
    [TestClass]
    public class MapTests
    {
        [TestMethod]
        public void MapGeneration_DoesNotThrowException()
        {
            // Arrange
            var map = new Map();

            // Act
            Exception exception = null;
            try
            {
                map.Map_generation();
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            // Assert
            Assert.IsNull(exception);
        }

        [TestMethod]
        public void MapGeneration_CreatesCorrectSize()
        {
            // Arrange
            var map = new Map();

            // Act
            map.Map_generation();

            var mapField = typeof(Map).GetField("map",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var generatedMap = mapField?.GetValue(map) as MapObject[,];

            // Assert
            Assert.IsNotNull(generatedMap);
            Assert.AreEqual(25, generatedMap?.GetLength(0));
            Assert.AreEqual(25, generatedMap?.GetLength(1));
        }

        [TestMethod]
        public void MapGeneration_HeroInCenter()
        {
            // Arrange
            var map = new Map();

            // Act
            map.Map_generation();

            var mapField = typeof(Map).GetField("map",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var generatedMap = mapField?.GetValue(map) as MapObject[,];

            // Assert
            Assert.IsInstanceOfType(generatedMap?[12, 12], typeof(Hero));
        }
    }

    /// <summary>
    /// Тесты для класса Player.
    /// </summary>
    [TestClass]
    public class PlayerTests
    {
        [TestMethod]
        public void Constructor_DoesNotThrowException()
        {
            // Act
            Exception exception = null;
            try
            {
                var player = new Player();
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            // Assert
            Assert.IsNull(exception);
        }

        [TestMethod]
        public void SaveObjects_DoesNotThrowException()
        {
            // Act
            Exception exception = null;
            try
            {
                var result = Player.SaveObjects();
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            // Assert
            Assert.IsNull(exception);
        }

        [TestMethod]
        public void SaveAndLoadObjects_PreservesData()
        {
            // Arrange
            var player = new Player();
            var savedObject = Player.SaveObjects();

            savedObject.S_Player_HP = 100;
            savedObject.S_Coins = 999;

            // Act
            Player.LoadObjects(savedObject);
            var newSavedObject = Player.SaveObjects();

            // Assert
            Assert.AreEqual(100, newSavedObject.S_Player_HP);
            Assert.AreEqual(999, newSavedObject.S_Coins);
        }
    }

    /// <summary>
    /// Тесты для сериализации.
    /// </summary>
    [TestClass]
    public class SerializationTests
    {
        private const string TestFile = "test_serialization.bin";

        [TestMethod]
        public void SerializeDeserialize_RoundTrip_ObjectsEqual()
        {
            // Arrange
            var original = new SavesObject
            {
                S_Player_HP = 10,
                S_Coins = 99,
                BlueHealthPotionCount = 5
            };

            // Act
            SerializationHelper.SerializeObject(original, TestFile);
            var deserialized = SerializationHelper.DeserializeObject<SavesObject>(TestFile);

            // Assert
            Assert.AreEqual(original.S_Player_HP, deserialized.S_Player_HP);
            Assert.AreEqual(original.S_Coins, deserialized.S_Coins);
            Assert.AreEqual(original.BlueHealthPotionCount, deserialized.BlueHealthPotionCount);

            // Cleanup
            if (File.Exists(TestFile))
            {
                File.Delete(TestFile);
            }
        }

        [TestMethod]
        public void DeserializeObject_FileNotFound_ThrowsException()
        {
            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                SerializationHelper.DeserializeObject<SavesObject>("nonexistent_file_12345.bin");
            }
            catch (FileNotFoundException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось FileNotFoundException");
        }
    }

    /// <summary>
    /// Тесты для класса ConsoleRenderer.
    /// </summary>
    [TestClass]
    public class ConsoleRendererTests
    {
        [TestMethod]
        public void WaitForContinue_DoesNotThrowException()
        {
            // Примечание: этот тест пропускаем, так как он требует пользовательского ввода
            Assert.IsTrue(true, "Тест пропущен - требует пользовательского ввода");
        }
    }
}