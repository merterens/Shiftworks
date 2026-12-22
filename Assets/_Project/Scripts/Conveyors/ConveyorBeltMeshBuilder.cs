using System.Collections.Generic;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13C.7, "Seçenek C: Kesintisiz dinamik eğri mesh") Pure, EditMode-testable belt
    /// mesh builder — turns an ordered polyline of centerline samples (already-computed
    /// route data from ConveyorCurveCalculator, see ConveyorCurveTile.CenterlineSamples) into
    /// a closed "ribbon" box mesh (top/bottom/two sides/two end caps) of constant width and
    /// height that follows every sample exactly, instead of one flat rotated box per tile.
    ///
    /// Purely visual geometry — never touches ConveyorSegment's own movement/detection/power
    /// contract (see ConveyorSegment's class doc and the Stage 13C.7 report: the mechanical
    /// path is still the plain Start/End Vector3.Lerp it always was; only the thing players
    /// SEE was changed). Input points are expected to already be in whatever local space the
    /// caller's MeshFilter transform will render them in (callers transform world-space
    /// samples via Transform.InverseTransformPoint before calling, so this class stays
    /// transform-agnostic and trivially unit-testable).
    ///
    /// Why this removes the Stage 13C visual-acceptance report's joint defect: two adjacent
    /// tiles sampled from the SAME underlying Bezier (exactly how ConveyorCurveCalculator.
    /// Calculate already tiles a route) share a boundary sample verbatim — the same Vector3,
    /// not a re-approximation of it — so Build() called once per tile produces two meshes
    /// whose shared edge sits at IDENTICAL world positions on both sides. That is an exact
    /// identity, not a tolerance, which is what eliminates the inner/outer-edge gap a chain
    /// of independently-rotated flat boxes always has at a bend.
    /// </summary>
    public static class ConveyorBeltMeshBuilder
    {
        /// <summary>Builds one ribbon mesh spanning every sample in order. Needs at least 2
        /// samples (a degenerate single-point "tile" has no direction to extrude along and
        /// returns null rather than guessing one).
        ///
        /// tangents (optional, same length as samples) should be the REAL curve tangent at
        /// each sample when the caller has one (ConveyorCurveTile.CenterlineTangents) — using
        /// the exact tangent instead of a finite-difference estimate is what makes two
        /// independently-built adjacent tiles' shared boundary ring come out byte-for-byte
        /// identical (same function, same input, same output), which is what actually removes
        /// the Stage 13C joint-gap defect. Null falls back to a per-ring finite-difference
        /// estimate (used by tests that only have raw points, and by any future caller with
        /// no tangent data) — still reasonable, but adjacent independently-built meshes are
        /// then only approximately, not exactly, seamless at the boundary.</summary>
        public static Mesh Build(IReadOnlyList<Vector3> samples, float width, float height,
            IReadOnlyList<Vector3> tangents = null)
        {
            if (samples == null || samples.Count < 2 || width <= 0f || height <= 0f)
            {
                return null;
            }

            int ringCount = samples.Count;
            float halfWidth = width * 0.5f;
            float halfHeight = height * 0.5f;
            bool hasTangents = tangents != null && tangents.Count == ringCount;

            Vector3[] rightVectors = new Vector3[ringCount];
            Vector3 lastValidRight = Vector3.right;
            for (int i = 0; i < ringCount; i++)
            {
                Vector3 dir;
                if (hasTangents)
                {
                    dir = tangents[i];
                }
                else if (i == 0)
                {
                    dir = samples[1] - samples[0];
                }
                else if (i == ringCount - 1)
                {
                    dir = samples[ringCount - 1] - samples[ringCount - 2];
                }
                else
                {
                    dir = samples[i + 1] - samples[i - 1];
                }

                Vector3 right = Vector3.Cross(Vector3.up, dir);
                rightVectors[i] = right.sqrMagnitude > 0.0001f ? right.normalized : lastValidRight;
                lastValidRight = rightVectors[i];
            }

            // 4 corners per ring: 0=topLeft, 1=topRight, 2=bottomRight, 3=bottomLeft.
            Vector3[] corners = new Vector3[ringCount * 4];
            for (int i = 0; i < ringCount; i++)
            {
                Vector3 center = samples[i];
                Vector3 right = rightVectors[i] * halfWidth;
                Vector3 up = Vector3.up * halfHeight;
                corners[i * 4 + 0] = center - right + up;
                corners[i * 4 + 1] = center + right + up;
                corners[i * 4 + 2] = center + right - up;
                corners[i * 4 + 3] = center - right - up;
            }

            List<Vector3> vertices = new(corners);
            List<Vector2> uvs = new(corners.Length);
            float totalLength = 0f;
            float[] cumulative = new float[ringCount];
            for (int i = 1; i < ringCount; i++)
            {
                totalLength += Vector3.Distance(samples[i - 1], samples[i]);
                cumulative[i] = totalLength;
            }

            if (totalLength < 0.0001f)
            {
                totalLength = 1f;
            }

            for (int i = 0; i < ringCount; i++)
            {
                float v = cumulative[i] / totalLength;
                uvs.Add(new Vector2(0f, v));
                uvs.Add(new Vector2(1f, v));
                uvs.Add(new Vector2(1f, v));
                uvs.Add(new Vector2(0f, v));
            }

            List<int> triangles = new();

            // Side strips: top (corners 0-1), right (1-2), bottom (2-3), left (3-0).
            for (int i = 0; i < ringCount - 1; i++)
            {
                int a = i * 4;
                int b = (i + 1) * 4;
                AddSideQuad(triangles, a + 0, a + 1, b + 0, b + 1); // top
                AddSideQuad(triangles, a + 1, a + 2, b + 1, b + 2); // right
                AddSideQuad(triangles, a + 2, a + 3, b + 2, b + 3); // bottom
                AddSideQuad(triangles, a + 3, a + 0, b + 3, b + 0); // left
            }

            // End caps — first ring facing backward, last ring facing forward.
            int firstRing = 0;
            int lastRing = (ringCount - 1) * 4;
            AddCapQuad(triangles, firstRing + 0, firstRing + 3, firstRing + 2, firstRing + 1);
            AddCapQuad(triangles, lastRing + 0, lastRing + 1, lastRing + 2, lastRing + 3);

            Mesh mesh = new() { name = "ConveyorBeltMesh" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        /// <summary>One side quad between two rings, both winding orders (so it renders the
        /// same whichever direction the ring's corner ordering ends up facing) — two
        /// triangles, vertices supplied in the already-correct order for an outward-facing
        /// normal via Unity's clockwise-front convention.</summary>
        private static void AddSideQuad(List<int> triangles, int a0, int a1, int b0, int b1)
        {
            triangles.Add(a0); triangles.Add(b0); triangles.Add(a1);
            triangles.Add(a1); triangles.Add(b0); triangles.Add(b1);
        }

        private static void AddCapQuad(List<int> triangles, int a, int b, int c, int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(a); triangles.Add(c); triangles.Add(d);
        }
    }
}
