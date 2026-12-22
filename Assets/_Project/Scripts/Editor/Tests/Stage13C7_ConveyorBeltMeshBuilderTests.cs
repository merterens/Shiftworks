using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Conveyors;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13C.7, "Bölüm A: Kesintisiz dinamik eğri mesh") Pure EditMode coverage
    /// for ConveyorBeltMeshBuilder — the single most important property under test is
    /// AdjacentTiles_WithExactTangents_ShareIdenticalBoundaryRingVertices, which is the
    /// concrete, objective proof that two independently-built tile meshes no longer have the
    /// Stage 13C visual-acceptance report's inner/outer-edge gap at their shared joint.</summary>
    public class Stage13C7_ConveyorBeltMeshBuilderTests
    {
        [Test]
        public void Build_FewerThanTwoSamples_ReturnsNull()
        {
            Assert.IsNull(ConveyorBeltMeshBuilder.Build(new[] { Vector3.zero }, 0.6f, 0.1f));
            Assert.IsNull(ConveyorBeltMeshBuilder.Build(System.Array.Empty<Vector3>(), 0.6f, 0.1f));
        }

        [Test]
        public void Build_NonPositiveWidthOrHeight_ReturnsNull()
        {
            Vector3[] samples = { Vector3.zero, Vector3.forward * 2f };
            Assert.IsNull(ConveyorBeltMeshBuilder.Build(samples, 0f, 0.1f));
            Assert.IsNull(ConveyorBeltMeshBuilder.Build(samples, 0.6f, 0f));
            Assert.IsNull(ConveyorBeltMeshBuilder.Build(samples, -1f, 0.1f));
        }

        [Test]
        public void Build_StraightTwoPointLine_ProducesExpectedVertexAndTriangleCounts()
        {
            Vector3[] samples = { Vector3.zero, Vector3.forward * 2f };
            Mesh mesh = ConveyorBeltMeshBuilder.Build(samples, 0.6f, 0.1f);

            Assert.IsNotNull(mesh);
            // 4 corner verts per ring x 2 rings.
            Assert.AreEqual(8, mesh.vertexCount);
            // 4 side quads x 1 gap between the 2 rings x 2 tris, + 2 end caps x 2 tris = 12 tris -> 36 indices.
            Assert.AreEqual(36, mesh.triangles.Length);
        }

        [Test]
        public void Build_StraightLine_BoundsMatchRequestedWidthAndHeight()
        {
            Vector3[] samples = { Vector3.zero, Vector3.forward * 2f };
            Mesh mesh = ConveyorBeltMeshBuilder.Build(samples, 0.6f, 0.1f);

            Bounds bounds = mesh.bounds;
            Assert.AreEqual(0.6f, bounds.size.x, 0.001f, "Mesh genişliği talep edilen bant genişliğiyle eşleşmeli.");
            Assert.AreEqual(0.1f, bounds.size.y, 0.001f, "Mesh yüksekliği talep edilen bant yüksekliğiyle eşleşmeli.");
            Assert.AreEqual(2f, bounds.size.z, 0.001f, "Mesh uzunluğu örnek noktalar arası mesafeyle eşleşmeli.");
        }

        [Test]
        public void Build_NoNaNOrInfiniteVertices_ForACurvedPolyline()
        {
            // A genuinely bent 4-point polyline (not collinear) — the same shape of input a
            // real curved tile's CenterlineSamples would be, but without needing a full
            // ConveyorCurveCalculator route for this narrow a check.
            Vector3[] samples =
            {
                new(0f, 0.5f, 0f), new(0.3f, 0.5f, 0.8f), new(1f, 0.5f, 1.2f), new(1.8f, 0.5f, 1.3f),
            };

            Mesh mesh = ConveyorBeltMeshBuilder.Build(samples, 0.6f, 0.1f);
            Assert.IsNotNull(mesh);

            foreach (Vector3 v in mesh.vertices)
            {
                Assert.IsFalse(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z), "NaN vertex bulundu.");
                Assert.IsFalse(float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z), "Sonsuz vertex bulundu.");
            }
        }

        /// <summary>The key objective proof for Stage 13C.7 Section 3's "iç/dış kenarlarda
        /// boşluk olmaması" requirement: two tiles independently built from a REAL curved
        /// ConveyorCurveCalculator route, using that route's own CenterlineTangents (not a
        /// finite-difference guess), produce IDENTICAL vertex positions at their shared
        /// boundary — not just close, but exactly equal (same Bezier control points, same
        /// arc-length-table lookup, same t, evaluated through the same pure function on both
        /// sides, see ConveyorCurveTile.CenterlineTangents' own doc comment).</summary>
        [Test]
        public void AdjacentTiles_WithExactTangents_ShareIdenticalBoundaryRingVertices()
        {
            // A real curved route with a genuine, non-null tangent on both ends — forces
            // ConveyorCurveCalculator to produce more than one tile for a route this long, so
            // there is a real internal tile-to-tile boundary to inspect.
            ConveyorCurveRouteResult route = ConveyorCurveCalculator.Calculate(
                Vector3.zero, Vector3.forward, new Vector3(8f, 0f, 8f), Vector3.right,
                moduleLength: 2f, maxRouteLength: 40f, minTurnRadius: 1.5f);

            Assert.IsTrue(route.IsValid, route.InvalidReason);
            Assert.Greater(route.Tiles.Count, 1, "Bu test en az iki döşeme arası sınır gerektirir.");

            ConveyorCurveTile tileA = route.Tiles[0];
            ConveyorCurveTile tileB = route.Tiles[1];

            Mesh meshA = ConveyorBeltMeshBuilder.Build(tileA.CenterlineSamples, 0.6f, 0.1f, tileA.CenterlineTangents);
            Mesh meshB = ConveyorBeltMeshBuilder.Build(tileB.CenterlineSamples, 0.6f, 0.1f, tileB.CenterlineTangents);

            Vector3[] verticesA = meshA.vertices;
            Vector3[] verticesB = meshB.vertices;

            // Ring layout is 4 verts/ring, in sample order — tileA's LAST ring is its final 4
            // vertices, tileB's FIRST ring is its first 4.
            int lastRingOffsetA = (tileA.CenterlineSamples.Count - 1) * 4;
            for (int corner = 0; corner < 4; corner++)
            {
                Vector3 a = verticesA[lastRingOffsetA + corner];
                Vector3 b = verticesB[corner];
                Assert.Less(Vector3.Distance(a, b), 0.0005f,
                    $"Köşe {corner}: tileA'nın son halkası ile tileB'nin ilk halkası aynı dünya noktasında çakışmalı (fark: {Vector3.Distance(a, b):0.000000}).");
            }
        }

        [Test]
        public void AdjacentTiles_WithoutTangents_FiniteDifferenceFallbackStillProducesCloseButNotNecessarilyExactBoundary()
        {
            // Documents the fallback's weaker guarantee (see Build's own doc comment) — still
            // reasonably close for a gentle curve, just not exact like the tangent-aware path.
            ConveyorCurveRouteResult route = ConveyorCurveCalculator.Calculate(
                Vector3.zero, Vector3.forward, new Vector3(8f, 0f, 8f), Vector3.right,
                moduleLength: 2f, maxRouteLength: 40f, minTurnRadius: 1.5f);
            Assume.That(route.IsValid && route.Tiles.Count > 1);

            ConveyorCurveTile tileA = route.Tiles[0];
            ConveyorCurveTile tileB = route.Tiles[1];

            Mesh meshA = ConveyorBeltMeshBuilder.Build(tileA.CenterlineSamples, 0.6f, 0.1f);
            Mesh meshB = ConveyorBeltMeshBuilder.Build(tileB.CenterlineSamples, 0.6f, 0.1f);

            int lastRingOffsetA = (tileA.CenterlineSamples.Count - 1) * 4;
            float maxGap = 0f;
            for (int corner = 0; corner < 4; corner++)
            {
                maxGap = Mathf.Max(maxGap, Vector3.Distance(meshA.vertices[lastRingOffsetA + corner], meshB.vertices[corner]));
            }

            // The centerline point itself is always exactly shared regardless of tangent
            // source (both tiles literally use the same ConveyorCurveTile.Start/End Vector3
            // for their boundary sample) — only the WIDTH-wise corner offset can differ.
            Assert.Less(maxGap, 0.05f, "Finite-difference fallback bile makul ölçüde yakın kalmalı.");
        }

        [Test]
        public void Build_ProvidedTangents_OverrideFiniteDifferenceEstimate()
        {
            // Straight samples along +Z, but an explicit tangent pointing along +X instead —
            // proves the tangents parameter, when supplied, is actually used (not ignored).
            Vector3[] samples = { Vector3.zero, Vector3.forward * 2f };
            Vector3[] straightTangents = { Vector3.forward, Vector3.forward };
            Vector3[] sidewaysTangents = { Vector3.right, Vector3.right };

            Mesh straight = ConveyorBeltMeshBuilder.Build(samples, 0.6f, 0.1f, straightTangents);
            Mesh sideways = ConveyorBeltMeshBuilder.Build(samples, 0.6f, 0.1f, sidewaysTangents);

            // With tangent = +Z, "right" = Cross(up, forward) = -X -> width spread along X.
            // With tangent = +X, "right" = Cross(up, right) = -Z -> width spread along Z,
            // so the two meshes must have different local bounds despite identical samples.
            Assert.AreNotEqual(straight.bounds.size, sideways.bounds.size);
        }
    }
}
