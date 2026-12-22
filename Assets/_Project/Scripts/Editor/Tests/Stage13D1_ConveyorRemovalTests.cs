using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Player;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13D.1, "konveyör sökme sistemi") Covers the three new pure/testable
    /// pieces this stage introduces: ConveyorCostApportionment's largest-remainder refund
    /// split (EK-3 — must always sum exactly to the charged total, never drift by rounding),
    /// ConveyorLineSplit's connected-component LineId reassignment (a partial removal must
    /// fragment LineId while OriginalBuildId never changes), and ConveyorSegment's two-identity
    /// model itself (OriginalBuildId set once at construction, LineId mutable afterward). Also
    /// covers ConveyorRemovalController.ComputeSelection's "whole build group" scope — the
    /// specific risk that two independently-built starter segments (both with an empty
    /// OriginalBuildId) could be incorrectly grouped together.
    ///
    /// Does NOT attempt to unit-test ConveyorRemovalController's own F/Tab/click/Esc Update()
    /// loop or live scene raycasting — same discipline this project already applies to
    /// ConveyorLineReversal's scene-scanning wrapper (only its pure core got EditMode
    /// coverage); the live mode flow is verified via real MCP Play Mode testing instead.</summary>
    public class Stage13D1_ConveyorRemovalTests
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
            Physics.SyncTransforms();
        }

        private T Track<T>(T obj) where T : Object
        {
            _spawned.Add(obj);
            return obj;
        }

        private ConveyorSegment CreateSegment(Vector3 start, Vector3 end, Object nextReceiver = null)
        {
            GameObject segmentGo = Track(new GameObject("TestSegment"));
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

        // --- ConveyorCostApportionment (EK-3 largest-remainder refund split) ---

        [Test]
        public void Apportion_EqualLengthTiles_SumsExactlyToChargedTotal()
        {
            // The exact rounding-drift scenario the user found: three equal-length tiles of
            // a route charged $10 total — naive per-tile rounding of a $3.33 share each
            // would sum to $9, losing a dollar. Apportioning the ALREADY-ROUNDED $10 must
            // never lose (or gain) anything.
            int[] costs = ConveyorCostApportionment.Apportion(new List<float> { 1f, 1f, 1f }, 10);

            Assert.AreEqual(10, costs.Sum(), "Three equal shares of a $10 total must still sum to exactly $10.");
            Assert.That(costs, Has.All.GreaterThanOrEqualTo(3), "Every tile's floor share of an equal 3-way split of 10 is 3.");
        }

        [Test]
        public void Apportion_UnevenLengths_SumsExactlyToChargedTotal()
        {
            int[] costs = ConveyorCostApportionment.Apportion(new List<float> { 1f, 2f, 3.7f, 0.3f }, 137);

            Assert.AreEqual(137, costs.Sum(), "Apportionment must sum to the charged total regardless of how uneven the tile lengths are.");
        }

        [Test]
        public void Apportion_SingleTile_GetsTheWholeTotal()
        {
            int[] costs = ConveyorCostApportionment.Apportion(new List<float> { 5f }, 42);

            Assert.AreEqual(1, costs.Length);
            Assert.AreEqual(42, costs[0]);
        }

        [Test]
        public void Apportion_ZeroChargedTotal_YieldsAllZeros()
        {
            int[] costs = ConveyorCostApportionment.Apportion(new List<float> { 1f, 1f, 1f }, 0);

            Assert.AreEqual(0, costs.Sum());
            Assert.That(costs, Has.All.EqualTo(0));
        }

        [Test]
        public void Apportion_TieBreaksDeterministicallyByLowestIndex()
        {
            // Two equal-length tiles sharing a total that doesn't divide evenly (101 over 2
            // equal tiles -> each shares 50.5, remainder 0.5 each, a genuine tie) must always
            // give the single leftover unit to the SAME tile (index 0) every time, never to
            // whichever happens to sort first in some other unstable order.
            int[] first = ConveyorCostApportionment.Apportion(new List<float> { 1f, 1f }, 101);
            int[] second = ConveyorCostApportionment.Apportion(new List<float> { 1f, 1f }, 101);

            Assert.AreEqual(101, first.Sum());
            Assert.AreEqual(first[0], second[0], "A genuine remainder tie must resolve the same way every time (lowest index), not vary run to run.");
            Assert.AreEqual(51, first[0], "Index 0 gets the single leftover unit on a tie.");
            Assert.AreEqual(50, first[1]);
        }

        [Test]
        public void Apportion_LargerShareAlwaysGetsAtLeastAsMuchAsSmallerShare()
        {
            int[] costs = ConveyorCostApportionment.Apportion(new List<float> { 9f, 1f }, 100);

            Assert.AreEqual(100, costs.Sum());
            Assert.Greater(costs[0], costs[1], "The 9x-longer tile must receive a proportionally larger share, not an equal or smaller one.");
        }

        // --- ConveyorSegment two-identity model (OriginalBuildId vs. LineId) ---

        [Test]
        public void MarkAsPlayerPlaced_SetsOriginalBuildIdEqualToInitialLineId()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            segment.MarkAsPlayerPlaced("inst-1", "def-1", "line-A", 50f);

            Assert.AreEqual("line-A", segment.LineId);
            Assert.AreEqual("line-A", segment.OriginalBuildId, "OriginalBuildId must start out equal to the LineId it was first built with.");
        }

        [Test]
        public void AssignSplitLineId_ChangesLineId_ButNeverOriginalBuildId()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            segment.MarkAsPlayerPlaced("inst-1", "def-1", "line-A", 50f);

            segment.AssignSplitLineId("line-A-split-2");

            Assert.AreEqual("line-A-split-2", segment.LineId, "A split must actually change the current physical-line identity.");
            Assert.AreEqual("line-A", segment.OriginalBuildId, "The original construction-batch identity must never change, even across a split.");
        }

        [Test]
        public void AssignSplitLineId_OnStarterSegment_IsANoOp()
        {
            // A scene-baked starter segment never calls MarkAsPlayerPlaced, so IsPlayerPlaced
            // is false and LineId/OriginalBuildId both stay "" — AssignSplitLineId must never
            // give a starter segment a LineId it never had.
            ConveyorSegment starter = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            starter.AssignSplitLineId("should-not-apply");

            Assert.AreEqual("", starter.LineId);
            Assert.AreEqual("", starter.OriginalBuildId);
        }

        [Test]
        public void MarkAsPlayerPlaced_CalledTwice_NeverReassignsOriginalBuildId()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            segment.MarkAsPlayerPlaced("inst-1", "def-1", "line-A", 50f);

            segment.MarkAsPlayerPlaced("inst-2", "def-2", "line-B", 999f); // no-op, already placed

            Assert.AreEqual("line-A", segment.OriginalBuildId);
            Assert.AreEqual("line-A", segment.LineId);
            Assert.AreEqual(50f, segment.PurchaseCost);
        }

        // --- ConveyorLineSplit (connected-component LineId reassignment after a removal) ---

        [Test]
        public void ReassignLineIdsAfterRemoval_StillOneConnectedPiece_IsANoOp()
        {
            // Removing an END segment (not the middle) leaves the remainder as one piece —
            // the common case, and it must never get a new LineId for no reason.
            ConveyorSegment b = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f, b);
            a.MarkAsPlayerPlaced("a", "def", "line-A", 10f);
            b.MarkAsPlayerPlaced("b", "def", "line-A", 10f);

            ConveyorLineSplit.ReassignLineIdsAfterRemoval("line-A", new List<ConveyorSegment> { a, b });

            Assert.AreEqual("line-A", a.LineId);
            Assert.AreEqual("line-A", b.LineId);
        }

        [Test]
        public void ReassignLineIdsAfterRemoval_MiddleSegmentGone_SplitsIntoTwoNewPieces()
        {
            // A -> B -> C -> D, with B removed: the caller passes the remaining {A, C, D}
            // (A no longer connects to anything in the set, C->D still does).
            ConveyorSegment d = CreateSegment(Vector3.forward * 6f, Vector3.forward * 8f);
            ConveyorSegment c = CreateSegment(Vector3.forward * 4f, Vector3.forward * 6f, d);
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            a.MarkAsPlayerPlaced("a", "def", "line-A", 10f);
            c.MarkAsPlayerPlaced("c", "def", "line-A", 10f);
            d.MarkAsPlayerPlaced("d", "def", "line-A", 10f);

            ConveyorLineSplit.ReassignLineIdsAfterRemoval("line-A", new List<ConveyorSegment> { a, c, d });

            Assert.AreNotEqual(a.LineId, c.LineId, "A and C are no longer physically connected (B, between them, is gone) — they must end up with different LineIds.");
            Assert.AreEqual(c.LineId, d.LineId, "C and D are still physically connected — they must keep sharing one LineId.");
            Assert.AreEqual("line-A", c.LineId, "The larger remaining piece (C+D, 2 segments) keeps the original LineId.");
            Assert.AreNotEqual("line-A", a.LineId, "The smaller remaining piece (A alone) gets a freshly assigned LineId, not the old one.");
        }

        [Test]
        public void ReassignLineIdsAfterRemoval_PreservesOriginalBuildIdOnBothSplitPieces()
        {
            ConveyorSegment c = CreateSegment(Vector3.forward * 4f, Vector3.forward * 6f);
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            a.MarkAsPlayerPlaced("a", "def", "line-A", 10f);
            c.MarkAsPlayerPlaced("c", "def", "line-A", 10f);

            ConveyorLineSplit.ReassignLineIdsAfterRemoval("line-A", new List<ConveyorSegment> { a, c });

            Assert.AreNotEqual(a.LineId, c.LineId, "Precondition: the two really did split into separate LineIds.");
            Assert.AreEqual("line-A", a.OriginalBuildId, "OriginalBuildId must survive the split unchanged on every piece...");
            Assert.AreEqual("line-A", c.OriginalBuildId, "...including the piece that did NOT keep the old LineId.");
        }

        [Test]
        public void ReassignLineIdsAfterRemoval_TieBetweenEqualSizedPieces_ResolvesByLowestInstanceId()
        {
            ConveyorSegment segB = CreateSegment(Vector3.forward * 4f, Vector3.forward * 6f);
            ConveyorSegment segA = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            // Deliberately named so "segA" sorts before "segB" by ordinal InstanceId.
            segA.MarkAsPlayerPlaced("segA", "def", "line-A", 10f);
            segB.MarkAsPlayerPlaced("segB", "def", "line-A", 10f);

            ConveyorLineSplit.ReassignLineIdsAfterRemoval("line-A", new List<ConveyorSegment> { segA, segB });

            Assert.AreEqual("line-A", segA.LineId, "On a tie between two single-segment pieces, the one with the lowest InstanceId keeps the old LineId.");
            Assert.AreNotEqual("line-A", segB.LineId);
        }

        [Test]
        public void ReassignLineIdsAfterRemoval_EmptyOrNullOldLineId_IsANoOp()
        {
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            a.MarkAsPlayerPlaced("a", "def", "", 10f);

            ConveyorLineSplit.ReassignLineIdsAfterRemoval("", new List<ConveyorSegment> { a });
            ConveyorLineSplit.ReassignLineIdsAfterRemoval(null, new List<ConveyorSegment> { a });

            Assert.AreEqual("", a.LineId);
        }

        // --- ConveyorRemovalController.ComputeSelection ("whole build group" scope) ---

        private ConveyorRemovalController CreateRemovalController()
        {
            GameObject go = Track(new GameObject("TestPlayer"));
            go.AddComponent<CharacterController>();
            go.AddComponent<Shiftworks.Player.PlayerInteractor>();
            return go.AddComponent<ConveyorRemovalController>();
        }

        private List<ConveyorSegment> InvokeComputeSelection(ConveyorRemovalController controller, ConveyorSegment target, bool wholeGroup)
        {
            System.Type scopeType = typeof(ConveyorRemovalController).GetNestedType("RemovalScope",
                System.Reflection.BindingFlags.NonPublic);
            object scopeValue = System.Enum.ToObject(scopeType, wholeGroup ? 1 : 0); // Single = 0, WholeBuildGroup = 1

            TestUtils.SetPrivateField(controller, "_targetSegment", target);
            TestUtils.SetPrivateField(controller, "_scope", scopeValue);
            System.Reflection.MethodInfo method = typeof(ConveyorRemovalController).GetMethod("ComputeSelection",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (List<ConveyorSegment>)method.Invoke(controller, null);
        }

        [Test]
        public void ComputeSelection_SingleScope_AlwaysJustTheTarget()
        {
            ConveyorSegment b = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f, b);
            a.MarkAsPlayerPlaced("a", "def", "line-A", 10f);
            b.MarkAsPlayerPlaced("b", "def", "line-A", 10f);

            List<ConveyorSegment> selection = InvokeComputeSelection(CreateRemovalController(), a, wholeGroup: false);

            CollectionAssert.AreEquivalent(new[] { a }, selection);
        }

        [Test]
        public void ComputeSelection_WholeGroupScope_CollectsEveryOriginalBuildIdMatch_AcrossSplitLineIds()
        {
            // Simulates a build group that was already split by an earlier single-segment
            // removal into two different LineIds — both pieces still share OriginalBuildId,
            // and "whole group" selection must collect BOTH, scoped by OriginalBuildId, not
            // by the now-fragmented LineId.
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment c = CreateSegment(Vector3.forward * 4f, Vector3.forward * 6f);
            a.MarkAsPlayerPlaced("a", "def", "line-A", 10f);
            c.MarkAsPlayerPlaced("c", "def", "line-A", 10f);
            ConveyorLineSplit.ReassignLineIdsAfterRemoval("line-A", new List<ConveyorSegment> { a, c });
            Assume.That(a.LineId, Is.Not.EqualTo(c.LineId), "Precondition: the split actually happened.");

            List<ConveyorSegment> selection = InvokeComputeSelection(CreateRemovalController(), a, wholeGroup: true);

            CollectionAssert.AreEquivalent(new[] { a, c }, selection, "Whole-group selection must still find both pieces, since OriginalBuildId was never touched by the split.");
        }

        [Test]
        public void ComputeSelection_WholeGroupScope_OnStarterSegment_DegradesToSingleSegment()
        {
            // Two independent, never-player-placed starter segments both have OriginalBuildId
            // == "" — a naive "match by OriginalBuildId" would incorrectly group ALL starters
            // in the scene together. Requiring IsPlayerPlaced as well as a non-empty
            // OriginalBuildId is exactly what prevents that.
            ConveyorSegment starterA = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment starterB = CreateSegment(Vector3.forward * 10f, Vector3.forward * 12f);
            Assert.AreEqual("", starterA.OriginalBuildId);
            Assert.AreEqual("", starterB.OriginalBuildId);

            List<ConveyorSegment> selection = InvokeComputeSelection(CreateRemovalController(), starterA, wholeGroup: true);

            CollectionAssert.AreEquivalent(new[] { starterA }, selection, "A starter segment's 'whole group' selection must degrade to just itself, never sweep up unrelated starter segments sharing the same empty OriginalBuildId.");
        }
    }
}
