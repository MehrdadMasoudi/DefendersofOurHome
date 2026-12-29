using NUnit.Framework;
using UnityEditor;

public class CombatTests
{
    [TestCase(DamageType.Blast, EnemyKind.Swarm, 1.4f)]
    [TestCase(DamageType.Blast, EnemyKind.Tank, 0.85f)]
    [TestCase(DamageType.Pierce, EnemyKind.Tank, 0.8f)]
    [TestCase(DamageType.Magic, EnemyKind.Tank, 1.25f)]
    [TestCase(DamageType.Pierce, EnemyKind.Flyer, 1.2f)]
    [TestCase(DamageType.Magic, EnemyKind.Boss, 1.15f)]
    [TestCase(DamageType.Pierce, EnemyKind.Grunt, 1f)]
    public void RulesAssetGivesExpectedMultiplier(DamageType type, EnemyKind kind, float expected)
    {
        CounterRules rules = AssetDatabase.LoadAssetAtPath<CounterRules>("Assets/Scripts/Rules.asset");

        Assert.AreEqual(expected, rules.Build().Multiplier(type, kind), 0.001f);
    }

    [TestCase(true, false, false)]
    [TestCase(true, true, true)]
    [TestCase(false, false, true)]
    public void SplashRespectsAirTargeting(bool flying, bool hitsAir, bool expected)
    {
        Assert.AreEqual(expected, SplashMath.CanHit(flying, hitsAir));
    }

    [Test]
    public void ArmorReducesDamageButNeverBelowOne()
    {
        Assert.AreEqual(4f, WaveScaling.DamageAfterArmor(10f, 6f));
        Assert.AreEqual(1f, WaveScaling.DamageAfterArmor(3f, 6f));
    }

    [Test]
    public void SlowIsCappedAndExpires()
    {
        SlowEffect slow = new SlowEffect();
        slow.Apply(0.9f, 1f);

        Assert.AreEqual(0.5f, slow.Multiplier, 0.001f);

        slow.Tick(1f);

        Assert.AreEqual(1f, slow.Multiplier);
    }

    [Test]
    public void TargetingSkipsFlyersForGroundTowers()
    {
        TargetCandidate[] candidates =
        {
            new TargetCandidate(0f, 0f, 0.9f, true),
            new TargetCandidate(0f, 0f, 0.1f, false)
        };

        Assert.AreEqual(1, TargetSelector.SelectFirst(0f, 0f, 2f, false, candidates));
    }
}
