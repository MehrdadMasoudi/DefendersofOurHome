using System;
using NUnit.Framework;

public class ProgressionTests
{
    [Test]
    public void EconomyRejectsOverspendingAndReportsDefeatOnce()
    {
        Economy economy = new Economy(100, 2);
        int defeats = 0;
        economy.LivesDepleted += () => defeats++;

        Assert.IsFalse(economy.TrySpend(101));
        economy.LoseLives(5);
        economy.LoseLives(1);

        Assert.AreEqual(100, economy.Gold);
        Assert.AreEqual(1, defeats);
    }

    [Test]
    public void UpgradeAndSellValuesFollowFormulas()
    {
        Assert.AreEqual(80, TowerStats.UpgradeCost(50, 1));
        Assert.AreEqual(12.5f, TowerStats.Damage(10f, 2), 0.001f);
        Assert.AreEqual(70, TowerStats.SellRefund(100));
    }

    [Test]
    public void GeneratedWavesMatchTheirEnemyCount()
    {
        for (int wave = 1; wave <= 50; wave++)
            Assert.AreEqual(WaveGenerator.EnemyCount(wave), WaveGenerator.Create(wave, new Random(1)).Count);
    }

    [Test]
    public void MapEdgeTilesAreRepeatedOutsideTheMap()
    {
        Assert.AreEqual(-17, EdgeClamp.Cell(-25, -17, 34));
        Assert.AreEqual(16, EdgeClamp.Cell(25, -17, 34));
        Assert.AreEqual(3, EdgeClamp.Cell(3, -17, 34));
    }
}
