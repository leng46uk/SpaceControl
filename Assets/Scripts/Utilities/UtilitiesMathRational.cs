using UnityEngine;

/// <summary>
/// RationalMath — Wildberger-style rational geometry utilities for SpaceControl.
///
/// Philosophy: stay in squared quantities as long as possible.
/// Avoid Mathf.Sqrt and trig functions (Sin, Cos, Acos, Atan2) for
/// comparisons, range checks, and geometric tests wherever possible.
///
/// Glossary:
///   Quadrance  — squared distance between two points          (replaces distance)
///   Spread     — rational measure of separation between lines (replaces angle)
///   Quadrea    — 16 × squared triangle area                   (replaces area)
/// </summary>
public static class UtilitiesMathRational
{
    // -------------------------------------------------------------------------
    // QUADRANCE
    // Squared distance between two points. No Sqrt ever needed for comparisons.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Quadrance between two world positions.
    /// Q = (b - a) · (b - a)
    /// </summary>
    public static float Quadrance(Vector3 a, Vector3 b)
    {
        Vector3 d = b - a;
        float d_dot = Vector3.Dot(d, d);
        //Debug.Log("Quadrance d: " + d + ", d_dot: " + d_dot);
        return d_dot;
    }

    /// <summary>
    /// Quadrance between two Rigidbody positions.
    /// </summary>
    public static float Quadrance(Rigidbody a, Rigidbody b)
        => Quadrance(a.position, b.position);

    /// <summary>
    /// Quadrance of a single vector from the origin — its squared magnitude.
    /// Equivalent to Vector3.Dot(v, v) or v.sqrMagnitude.
    /// </summary>
    public static float Quadrance(Vector3 v)
        => Vector3.Dot(v, v);

    /// <summary>
    /// Range check without Sqrt.
    /// Returns true if two positions are within range units of each other.
    /// Use instead of: Vector3.Distance(a, b) &lt; range
    /// </summary>
    public static bool CheckWithinQuadrance(Vector3 a, Vector3 b, float quadrance)
        => Quadrance(a, b) < quadrance;

    /// <summary>
    /// Range check using Rigidbody positions.
    /// </summary>
    public static bool CheckWithinQuadrance_rb(Rigidbody a, Rigidbody b, float quadrance)
        => CheckWithinQuadrance(a.position, b.position, quadrance);

    /// <summary>
    /// Exceeded given range check without Sqrt.
    /// Returns true if two positions are beyond range units of each other.
    /// </summary>
    public static bool CheckExceededQuadrance(Vector3 a, Vector3 b, float val)
    {
        float quadrance_ab = Quadrance(a, b);
        bool result = quadrance_ab > val;
        //Debug.Log("CheckExceededQuadrance --q_ab: " + quadrance_ab + ", val: " + val + "  >>  " + result);
        return result;
    }
        

    /// <summary>
    /// Range exceeded check using Rigidbody positions.
    /// </summary>
    public static bool CheckExceededQuadrance_rb(Rigidbody a, Rigidbody b, float quadrance)
        => CheckExceededQuadrance(a.position, b.position, quadrance);


    // -------------------------------------------------------------------------
    // SPREAD
    // Rational analogue of angle between two direction vectors.
    // Spread = 0  → lines are parallel  (0°)
    // Spread = 1  → lines are perpendicular (90°)
    // Spread is symmetric and always in [0, 1] for non-zero vectors.
    // Does NOT distinguish < 90° from > 90° — use sign of Dot for that.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Spread between two direction vectors.
    /// s = 1 - (a·b)² / ((a·a)(b·b))
    /// </summary>
    public static float Spread(Vector3 a, Vector3 b)
    {
        float dot = Vector3.Dot(a, b);
        float qa  = Vector3.Dot(a, a);
        float qb  = Vector3.Dot(b, b);

        if (qa == 0f || qb == 0f) return 0f; // degenerate — treat as parallel

        return 1f - (dot * dot) / (qa * qb);
    }

    /// <summary>
    /// Returns true if the angle between two directions is within a cone
    /// defined by spreadThreshold, without any trig.
    ///
    /// spreadThreshold examples (approximate):
    ///   0.0   → exactly parallel
    ///   0.25  → within ~30°
    ///   0.5   → within ~45°
    ///   0.75  → within ~60°
    ///   1.0   → up to 90°
    ///
    /// Use instead of: Vector3.Angle(a, b) &lt; degrees
    /// </summary>
    public static bool WithinSpread(Vector3 a, Vector3 b, float spreadThreshold)
        => Spread(a, b) <= spreadThreshold;

    /// <summary>
    /// Weapon arc / facing check.
    /// Returns true if 'target' lies within the forward cone of 'observer'.
    /// spreadThreshold = 0.25 is roughly a 30° half-angle cone.
    /// Also checks that target is in front (positive dot) to exclude behind.
    /// </summary>
    public static bool IsInFacingCone(Vector3 observerForward, Vector3 toTarget, float spreadThreshold)
    {
        if (Vector3.Dot(observerForward, toTarget) <= 0f) return false; // behind
        return Spread(observerForward, toTarget) <= spreadThreshold;
    }


    // -------------------------------------------------------------------------
    // TRIPLE QUAD FORMULA
    // Three points A, B, C are collinear iff:
    //   (Q1 + Q2 + Q3)² = 2(Q1² + Q2² + Q3²)
    // where Q1=Q(A,B), Q2=Q(B,C), Q3=Q(A,C)
    // -------------------------------------------------------------------------

    /// <summary>
    /// Returns true if three points are collinear (within tolerance).
    /// Pure rational test — no Sqrt or trig.
    /// Useful for: line-of-sight, laser path, projectile trajectory checks.
    /// </summary>
    public static bool AreCollinear(Vector3 a, Vector3 b, Vector3 c, float tolerance = 0.01f)
    {
        float q1 = Quadrance(a, b);
        float q2 = Quadrance(b, c);
        float q3 = Quadrance(a, c);

        float lhs = (q1 + q2 + q3) * (q1 + q2 + q3);
        float rhs = 2f * (q1 * q1 + q2 * q2 + q3 * q3);

        return Mathf.Abs(lhs - rhs) <= tolerance;
    }


    // -------------------------------------------------------------------------
    // CROSS LAW
    // Rational analogue of the cosine rule.
    // In a triangle with quadrances Q1, Q2, Q3 (opposite to spreads s1, s2, s3):
    //   (Q1 + Q2 - Q3)² = 4·Q1·Q2·(1 - s3)
    //
    // Rearranged to solve for the spread at the vertex opposite Q3:
    //   s3 = 1 - (Q1 + Q2 - Q3)² / (4·Q1·Q2)
    // -------------------------------------------------------------------------

    /// <summary>
    /// Given three points forming a triangle, returns the spread at vertex C
    /// (i.e. the rational angle at C, opposite the edge AB).
    /// Equivalent to the rational cosine rule.
    /// </summary>
    public static float SpreadAtVertex(Vector3 a, Vector3 b, Vector3 c)
    {
        float q_ab = Quadrance(a, b); // opposite C — this is Q3 in the formula
        float q_ca = Quadrance(c, a); // Q1
        float q_cb = Quadrance(c, b); // Q2

        float denom = 4f * q_ca * q_cb;
        if (denom == 0f) return 0f; // degenerate triangle

        float num = q_ca + q_cb - q_ab;
        return 1f - (num * num) / denom;
    }


    // -------------------------------------------------------------------------
    // SPREAD LAW
    // Rational analogue of the sine rule.
    // s1/Q1 = s2/Q2 = s3/Q3  (the common ratio)
    //
    // Given two known pairs (s, Q) solve for an unknown spread or quadrance.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Given a known (spread, quadrance) pair in a triangle, and one further
    /// quadrance, returns the spread opposite that quadrance.
    /// Rational analogue of the sine rule.
    /// </summary>
    public static float SpreadLaw_Spread(float knownSpread, float knownQuadrance, float targetQuadrance)
    {
        if (knownQuadrance == 0f) return 0f;
        return (knownSpread / knownQuadrance) * targetQuadrance;
    }

    /// <summary>
    /// Given a known (spread, quadrance) pair, and a further spread,
    /// returns the quadrance opposite that spread.
    /// </summary>
    public static float SpreadLaw_Quadrance(float knownSpread, float knownQuadrance, float targetSpread)
    {
        if (knownSpread == 0f) return 0f;
        return (knownQuadrance / knownSpread) * targetSpread;
    }


    // -------------------------------------------------------------------------
    // QUADREA
    // 16 × (squared area) of a triangle — stays entirely rational.
    // Classical area  = sqrt(Quadrea / 16)  — but you rarely need that.
    // Use Quadrea directly for: overlap tests, spawn exclusion, comparisons.
    //
    // Formula: Quadrea = 4·Q1·Q2 - (Q1 + Q2 - Q3)²
    // where Q1, Q2, Q3 are the three quadrances of the triangle.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Returns 16 × (squared triangle area) for points a, b, c.
    /// Entirely rational — no Sqrt.
    /// A value of 0 means the points are collinear.
    /// Compare Quadrea values directly for relative size.
    /// To recover classical area: Mathf.Sqrt(Quadrea(a,b,c) / 16f)
    /// </summary>
    public static float Quadrea(Vector3 a, Vector3 b, Vector3 c)
    {
        float q1 = Quadrance(a, b);
        float q2 = Quadrance(b, c);
        float q3 = Quadrance(a, c);

        float diff = q1 + q2 - q3;
        return 4f * q1 * q2 - diff * diff;
    }

    /// <summary>
    /// Returns true if point p is inside the spawn exclusion triangle (a, b, c)
    /// using a Quadrea-based area comparison. Rational, no Sqrt or trig.
    /// </summary>
    public static bool IsInsideTriangle_Quadrea(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        // Sub-triangle quadreas must sum to whole triangle quadrea if p is inside.
        // Note: this is an approximation for planar/near-planar cases.
        float total = Quadrea(a, b, c);
        float sub1  = Quadrea(p, a, b);
        float sub2  = Quadrea(p, b, c);
        float sub3  = Quadrea(p, a, c);

        // Compare squared areas — take sqrts only for the final sum check
        // (unavoidable here, but Quadrea still avoids intermediate sqrts)
        float sqTotal = Mathf.Sqrt(total);
        float sqSum   = Mathf.Sqrt(sub1) + Mathf.Sqrt(sub2) + Mathf.Sqrt(sub3);

        return Mathf.Approximately(sqTotal, sqSum);
    }


    // -------------------------------------------------------------------------
    // SPHERE SURFACE UTILITIES
    // Quadrance of the 3D chord between two surface points is a cheap,
    // monotonically valid proxy for surface arc-length proximity.
    // All range comparisons remain valid — no conversion to angles needed.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Chord quadrance between two points on the sphere surface.
    /// Monotonically related to arc length — valid for all range comparisons
    /// without converting to angles or arc lengths.
    /// </summary>
    public static float SurfaceChordQuadrance(Vector3 surfacePointA, Vector3 surfacePointB)
        => Quadrance(surfacePointA, surfacePointB);

    /// <summary>
    /// Returns true if two surface points are within chordRange of each other
    /// (chord distance, not arc length — valid proxy for all proximity checks).
    /// </summary>
    public static bool WithinSurfaceRange(Vector3 surfacePointA, Vector3 surfacePointB, float chordRange)
        => Quadrance(surfacePointA, surfacePointB) < chordRange * chordRange;

    /// <summary>
    /// Spread between two surface normals — rational measure of angular
    /// separation of two positions on the sphere (as seen from the centre).
    /// Spread = 0 → same location, Spread = 1 → opposite hemisphere boundary.
    /// </summary>
    public static float SurfaceSpread(Vector3 normalA, Vector3 normalB)
        => Spread(normalA, normalB);

		
}