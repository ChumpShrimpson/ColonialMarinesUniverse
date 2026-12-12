using Content.IntegrationTests.Fixtures;
using Content.Shared._RMC14.Smoke;
using Content.Shared._RMC14.Xenonids.Neurotoxin;
using Content.Shared.Trigger.Components.Effects;

namespace Content.IntegrationTests.CMU14.Weapons;

public sealed class CMURDG17PoisonSmokeTest : GameTest
{
    [Test]
    public async Task PoisonSmokeGrenadeSpreadsCloudWithFifteenPoisonDamage()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var grenade = SSpawnAtPosition("AU14GrenadeSmokePoisonUPP", map.GridCoords);
            Assert.That(SComp<SpawnOnTriggerComponent>(grenade).Proto.ToString(), Is.EqualTo("CMUSmokePoisonGrenade"));

            var smoke = SSpawnAtPosition("CMUSmokePoisonGrenade", map.GridCoords);
            Assert.That(SComp<EvenSmokeComponent>(smoke).Spawn.ToString(), Is.EqualTo("CMUSmokePoisonGrenade"));
            Assert.That(
                SComp<NeurotoxinInjectorComponent>(smoke).ToxinDamage.DamageDict.GetValueOrDefault("Poison").Float(),
                Is.EqualTo(15));
        });
    }
}
