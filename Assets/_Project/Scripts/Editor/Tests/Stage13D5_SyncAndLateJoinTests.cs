using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Machines;
using Shiftworks.Multiplayer;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13D.5, "client görsel senkronizasyonu ve late join") Covers the two new
    /// pure/testable pieces this stage introduces: NetworkConveyorModuleSync.ShouldReplayReversal
    /// (the ReversalVersion parity fix — see that method's own doc for the two real bugs it
    /// closes, not just a late-join one) and NetworkConveyorBuildBridge.GatherNonSyncedWiring
    /// (the scene-state-derived half of the new late-join snapshot).
    ///
    /// Deliberately does NOT attempt to unit-test NetworkConveyorBuildBridge.SendLateJoinSnapshot/
    /// ApplyLateJoinSnapshotClientRpc/BuildWiringEntry/ApplyWiringEntry themselves here — they
    /// construct real NetworkObjectReference values and run as RPCs on a NetworkBehaviour, the
    /// same Instantiate/NetworkObject/RPC-heavy territory Stage 13D.3/13D.4's own test files
    /// already documented as Play-Mode-only; this file sticks to the two pieces that need no
    /// NetworkObject/NetworkManager at all.</summary>
    public class Stage13D5_SyncAndLateJoinTests
    {
        private List<Object> _spawned;

        [SetUp]
        public void SetUp() => _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in _spawned)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }

            _spawned.Clear();
        }

        private T Track<T>(T obj) where T : Object
        {
            _spawned.Add(obj);
            return obj;
        }

        // --- NetworkConveyorModuleSync.ShouldReplayReversal ---

        [TestCase(0, 0, false, TestName = "NoChange_NoReplay")]
        [TestCase(0, 1, true, TestName = "OneReversal_Replays")]
        [TestCase(0, 2, false, TestName = "TwoReversals_NetUnchanged_NoReplay")]
        [TestCase(0, 3, true, TestName = "ThreeReversals_OddNet_Replays")]
        [TestCase(5, 7, false, TestName = "EvenDelta_FromNonZeroBase_NoReplay")]
        [TestCase(5, 6, true, TestName = "OddDelta_FromNonZeroBase_Replays")]
        [TestCase(4, 4, false, TestName = "SameNonZeroVersion_NoReplay")]
        public void ShouldReplayReversal_MatchesParityOfVersionDelta(int lastApplied, int newVersion, bool expectedReplay)
        {
            bool actual = NetworkConveyorModuleSync.ShouldReplayReversal(lastApplied, newVersion);
            Assert.AreEqual(expectedReplay, actual);
        }

        [Test]
        public void ShouldReplayReversal_LateJoinJumpingDirectlyToEvenVersion_DoesNotIncorrectlyFlip()
        {
            // The exact bug this fix closes: a late-joining client starts at
            // _lastAppliedReversalVersion = 0 and applies whatever the CURRENT version already
            // is in one jump. If the real history was an even number of reversals (net
            // unchanged from the prefab's default orientation), the old "version != 0 implies
            // replay once" logic would have incorrectly flipped it anyway.
            bool shouldReplay = NetworkConveyorModuleSync.ShouldReplayReversal(0, 6);
            Assert.IsFalse(shouldReplay, "An even total of real reversals must result in the SAME orientation as never having reversed at all.");
        }

        // --- NetworkConveyorBuildBridge.GatherNonSyncedWiring ---

        private ConveyorSegment CreateSegment(string name, Vector3 start, Vector3 end, Object nextReceiver = null)
        {
            GameObject segmentGo = Track(new GameObject(name));
            GameObject startGo = new GameObject("StartPoint");
            startGo.transform.SetParent(segmentGo.transform);
            startGo.transform.position = start;
            GameObject endGo = new GameObject("EndPoint");
            endGo.transform.SetParent(segmentGo.transform);
            endGo.transform.position = end;

            ConveyorSegment segment = segmentGo.AddComponent<ConveyorSegment>();
            TestUtils.SetPrivateField(segment, "startPoint", startGo.transform);
            TestUtils.SetPrivateField(segment, "endPoint", endGo.transform);
            if (nextReceiver != null)
            {
                TestUtils.SetPrivateField(segment, "nextReceiverBehaviour", nextReceiver);
            }

            TestUtils.InvokeAwake(segment);
            return segment;
        }

        private RawMaterialFeeder CreateFeeder(string name, Vector3 spawnPosition, Object outputReceiver)
        {
            GameObject feederGo = Track(new GameObject(name));
            feederGo.AddComponent<BoxCollider>();
            GameObject spawnGo = new GameObject("SpawnPoint");
            spawnGo.transform.SetParent(feederGo.transform);
            spawnGo.transform.position = spawnPosition;

            RawMaterialFeeder feeder = feederGo.AddComponent<RawMaterialFeeder>();
            TestUtils.SetPrivateField(feeder, "spawnPoint", spawnGo.transform);
            TestUtils.SetPrivateField(feeder, "outputReceiverBehaviour", outputReceiver);
            return feeder;
        }

        private MachineController CreateMachineWithOutput(string name, Vector3 position, Object outputReceiver)
        {
            GameObject machineGo = Track(new GameObject(name));
            machineGo.AddComponent<BoxCollider>();
            GameObject outputGo = new GameObject("OutputSpawnPoint");
            outputGo.transform.SetParent(machineGo.transform);
            outputGo.transform.position = position;

            MachineController machine = machineGo.AddComponent<MachineController>();
            TestUtils.SetPrivateField(machine, "outputSpawnPoint", outputGo.transform);
            TestUtils.SetPrivateField(machine, "outputReceiverBehaviour", outputReceiver);
            return machine;
        }

        private static List<(MonoBehaviour owner, MonoBehaviour receiver)> Gather(params IConveyorConnectable[] connectables) =>
            NetworkConveyorBuildBridge.GatherNonSyncedWiring(connectables);

        private static object GetPrivateField(object target, string name) =>
            target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(target);

        [Test]
        public void GatherNonSyncedWiring_IncludesSceneBakedSegmentWiring()
        {
            ConveyorSegment downstream = CreateSegment("Downstream", Vector3.forward * 2f, Vector3.forward * 4f);
            ConveyorSegment sceneBakedUpstream = CreateSegment("SceneStarter", Vector3.zero, Vector3.forward * 2f, downstream);

            List<(MonoBehaviour owner, MonoBehaviour receiver)> result = Gather(sceneBakedUpstream, downstream);

            Assert.IsTrue(result.Exists(e => ReferenceEquals(e.owner, sceneBakedUpstream) && ReferenceEquals(e.receiver, downstream)),
                "A scene-baked (never player-placed) segment's current Output wiring must be included.");
        }

        [Test]
        public void GatherNonSyncedWiring_ExcludesPlayerPlacedSegment()
        {
            ConveyorSegment downstream = CreateSegment("Downstream", Vector3.forward * 2f, Vector3.forward * 4f);
            ConveyorSegment playerPlaced = CreateSegment("PlayerBuilt", Vector3.zero, Vector3.forward * 2f, downstream);
            playerPlaced.MarkAsPlayerPlaced("inst-1", "def-1", "line-1", 10f);

            List<(MonoBehaviour owner, MonoBehaviour receiver)> result = Gather(playerPlaced, downstream);

            Assert.IsFalse(result.Exists(e => ReferenceEquals(e.owner, playerPlaced)),
                "A player-placed segment's own NetworkConveyorModuleSync already replicates its NextReceiver — repeating it here would be redundant.");
        }

        [Test]
        public void GatherNonSyncedWiring_IncludesFeederWiring()
        {
            ConveyorSegment target = CreateSegment("Target", Vector3.zero, Vector3.forward * 2f);
            RawMaterialFeeder feeder = CreateFeeder("Feeder", Vector3.back * 1f, target);

            List<(MonoBehaviour owner, MonoBehaviour receiver)> result = Gather(feeder, target);

            Assert.IsTrue(result.Exists(e => ReferenceEquals(e.owner, feeder) && ReferenceEquals(e.receiver, target)),
                "A feeder's current Output wiring must be included — it has no NetworkConveyorModuleSync of its own.");
        }

        [Test]
        public void GatherNonSyncedWiring_IncludesMachineWiring()
        {
            ConveyorSegment target = CreateSegment("Target", Vector3.zero, Vector3.forward * 2f);
            MachineController machine = CreateMachineWithOutput("Machine", Vector3.back * 1f, target);

            List<(MonoBehaviour owner, MonoBehaviour receiver)> result = Gather(machine, target);

            Assert.IsTrue(result.Exists(e => ReferenceEquals(e.owner, machine) && ReferenceEquals(e.receiver, target)),
                "A machine's current Output wiring must be included — it has no NetworkConveyorModuleSync of its own.");
        }

        [Test]
        public void GatherNonSyncedWiring_IncludesNullReceiverWhenUnwired()
        {
            RawMaterialFeeder feeder = CreateFeeder("UnwiredFeeder", Vector3.back * 1f, null);

            List<(MonoBehaviour owner, MonoBehaviour receiver)> result = Gather(feeder);

            Assert.IsTrue(result.Exists(e => ReferenceEquals(e.owner, feeder) && e.receiver == null),
                "An owner with no current Output wiring must still appear (with a null receiver) so a late joiner's own local copy is correctly cleared, not left at its scene-file default.");
        }

        [Test]
        public void GatherNonSyncedWiring_OutputStorageNeverAppearsAsAnOwner()
        {
            // OutputStorage.GetConnectionPoints() never returns an Output point (it is always a
            // terminal sink) — confirming this holds for the actual production type, not just
            // asserting the doc comment's claim.
            GameObject storageGo = Track(new GameObject("Storage"));
            storageGo.AddComponent<BoxCollider>();
            OutputStorage storage = storageGo.AddComponent<OutputStorage>();

            List<(MonoBehaviour owner, MonoBehaviour receiver)> result = Gather(storage);

            Assert.IsFalse(result.Exists(e => ReferenceEquals(e.owner, storage)));
        }

        // --- NetworkConveyorBuildBridge.BuildWiringEntry / ApplyWiringEntry (scene-name path only
        // — the NetworkObjectReference path needs real spawned NetworkObjects, verified via MCP
        // Play Mode instead, same discipline as every other *Request struct in this file). ---

        private static object BuildWiringEntry(MonoBehaviour owner, MonoBehaviour receiver)
        {
            MethodInfo method = typeof(NetworkConveyorBuildBridge).GetMethod("BuildWiringEntry", BindingFlags.NonPublic | BindingFlags.Static);
            return method.Invoke(null, new object[] { owner, receiver });
        }

        private static void ApplyWiringEntry(object entry)
        {
            MethodInfo method = typeof(NetworkConveyorBuildBridge).GetMethod("ApplyWiringEntry", BindingFlags.NonPublic | BindingFlags.Static);
            method.Invoke(null, new[] { entry });
        }

        [Test]
        public void BuildAndApplyWiringEntry_SceneNameRoundTrip_RewiresTheCorrectOwner()
        {
            ConveyorSegment target = CreateSegment("RoundTripTarget", Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment sceneOwner = CreateSegment("RoundTripOwner", Vector3.back * 2f, Vector3.zero);
            TestUtils.SetPrivateField(sceneOwner, "nextReceiverBehaviour", null);

            object entry = BuildWiringEntry(sceneOwner, target);
            ApplyWiringEntry(entry);

            Assert.AreSame(target, GetPrivateField(sceneOwner, "nextReceiverBehaviour"),
                "Applying a scene-name-encoded wiring entry must resolve the same owner (by its unique scene GameObject name) and set its receiver.");
        }

        [Test]
        public void BuildAndApplyWiringEntry_SceneNameRoundTrip_NullReceiverClearsWiring()
        {
            ConveyorSegment target = CreateSegment("ClearTarget", Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment sceneOwner = CreateSegment("ClearOwner", Vector3.back * 2f, Vector3.zero, target);
            Assume.That(GetPrivateField(sceneOwner, "nextReceiverBehaviour"), Is.Not.Null);

            object entry = BuildWiringEntry(sceneOwner, null);
            ApplyWiringEntry(entry);

            Assert.IsNull(GetPrivateField(sceneOwner, "nextReceiverBehaviour"));
        }
    }
}
