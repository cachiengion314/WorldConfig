using UnityEngine;
using Unity.Mathematics;

namespace HoangNam.WorldConfig
{
  /// Extra debug shapes. This is a separate part of the same partial class, so
  /// your existing Helper file does not need to change.
  public static partial class Helper
  {
    /// Draws the area of a cone-limited spread (a slice of a sphere).
    /// coneAngleDeg is the FULL angle, same as ImpactRequest.ConeAngle.
    /// length is the slant length (tip to rim), so the rim sits on a sphere
    /// with that radius, exactly like the hit test in SpreadImpactJob.
    public static void DrawCone(
      float3 origin,
      float3 dir,
      float coneAngleDeg,
      float length,
      ColorIndex colorIndex = 0,
      float colorAlpha = 1.0f,
      int segments = 24,
      float duration = 0f)
    {
#if UNITY_EDITOR
      if (length <= 0f) return;
      if (coneAngleDeg >= 360f)
      {
        DrawSphere(origin, length, colorIndex, colorAlpha, segments, duration);
        return;
      }
      if (segments < 3) segments = 3;

      var n = math.normalizesafe(dir, new float3(0f, 0f, 1f));
      var half = math.radians(math.max(coneAngleDeg, 0f) * .5f);
      var ringCenter = origin + n * (length * math.cos(half));
      var ringRadius = length * math.sin(half);

      // rim circle and the center axis
      DrawCircle(ringCenter, ringRadius, n,
        colorIndex, colorAlpha, segments, duration);
      DrawLine(origin, origin + n * length, colorIndex, colorAlpha, duration);

      // side lines from the tip to the rim
      DebugPerpAxes(n, out var t, out var b);
      for (var i = 0; i < 8; ++i)
      {
        var angle = i / 8f * 2f * math.PI;
        var rim = ringCenter +
          (t * math.cos(angle) + b * math.sin(angle)) * ringRadius;
        DrawLine(origin, rim, colorIndex, colorAlpha, duration);
      }
#endif
    }

    /// Draws a cylinder that starts at 'start' and goes 'length' along 'dir'.
    /// Matches the tube in SpreadImpactJob (start = Origin, dir = Direction,
    /// length = CurrRadius, radius = TubeRadius).
    /// For a cylinder around a center point with a half height, use
    /// start = center - axis * halfHeight, length = 2 * halfHeight.
    public static void DrawCylinder(
      float3 start,
      float3 dir,
      float length,
      float radius,
      ColorIndex colorIndex = 0,
      float colorAlpha = 1.0f,
      int segments = 24,
      float duration = 0f)
    {
#if UNITY_EDITOR
      var n = math.normalizesafe(dir, new float3(0f, 0f, 1f));
      var end = start + n * length;

      // two caps and the center axis
      DrawCircle(start, radius, n, colorIndex, colorAlpha, segments, duration);
      DrawCircle(end, radius, n, colorIndex, colorAlpha, segments, duration);
      DrawLine(start, end, colorIndex, colorAlpha, duration);
      if (radius <= 0f) return;

      // side lines connecting the two caps
      DebugPerpAxes(n, out var t, out var b);
      for (var i = 0; i < 8; ++i)
      {
        var angle = i / 8f * 2f * math.PI;
        var offset = (t * math.cos(angle) + b * math.sin(angle)) * radius;
        DrawLine(start + offset, end + offset,
          colorIndex, colorAlpha, duration);
      }
#endif
    }

#if UNITY_EDITOR
    // Two axes perpendicular to n. Burst-safe (no managed code).
    static void DebugPerpAxes(float3 n, out float3 t, out float3 b)
    {
      var up = math.abs(n.y) < .99f
        ? new float3(0f, 1f, 0f)
        : new float3(1f, 0f, 0f);
      t = math.normalizesafe(math.cross(n, up));
      b = math.cross(n, t);
    }
#endif
  }
}
