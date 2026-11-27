#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Conversions between transforms and <see cref="Pose"/>.</summary>
    public static class PoseExtensions
    {
        /// <summary>The world pose of the game object, or the identity pose if it is null or destroyed.</summary>
        public static Pose ToPose(this GameObject? g)
        {
            if (g)
            {
                return g!.transform.ToPose();
            }

            return new Pose(Vector3.zero, Quaternion.identity);
        }

        /// <summary>The world pose of the transform, or the identity pose if it is null or destroyed.</summary>
        public static Pose ToPose(this Transform? t)
        {
            if (t)
            {
                return new Pose(t!.position, t.rotation);
            }

            return new Pose(Vector3.zero, Quaternion.identity);
        }

        public static void SetPose(this Transform t, Pose p)
        {
            t.SetPositionAndRotation(p.position, p.rotation);
        }
    }
}
