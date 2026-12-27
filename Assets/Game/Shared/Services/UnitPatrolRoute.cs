using UnityEngine;

namespace Game.Shared.Services
{
    public sealed class UnitPatrolRoute
    {
        private readonly Vector3[] _points;

        public int Count => _points.Length;
        public float SampleDistance { get; }
        public bool IsValid { get; }

        public UnitPatrolRoute(Transform[] points, float sampleDistance)
        {
            SampleDistance = Mathf.Max(0.1f, sampleDistance);
            _points = points == null ? new Vector3[0] : new Vector3[points.Length];

            bool valid = points != null && points.Length == 5;

            if (points != null)
            {
                for (int i = 0; i < points.Length; i++)
                {
                    if (points[i] == null)
                    {
                        valid = false;
                        continue;
                    }

                    _points[i] = points[i].position;
                }
            }

            IsValid = valid;
        }

        public Vector3 GetPoint(int index)
        {
            return _points[index];
        }
    }
}
