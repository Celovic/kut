using UnityEngine;

namespace Kut.CameraSystem
{
    /// <summary>
    /// Yönetmen kamerası (04_TEKNIK): oyuncu kamerayı döndürmez; açı sahneye/bölgeye göre belirlenir.
    /// Varsayılan: yüksek, geniş açılı takip. CameraZone tetikleyicileri açıyı yumuşakça değiştirir.
    /// </summary>
    public sealed class DirectorCamera : MonoBehaviour
    {
        public Transform Target;
        public Vector3 Offset = new Vector3(0f, 9f, -9f);   // hedefe göre dünya uzayında
        public float LookHeight = 1.2f;
        public float FollowSharpness = 6f;
        public float BlendSharpness = 2.5f;
        public float Fov = 50f;

        Vector3 _offset;
        float _fov;
        Camera _cam;

        public static DirectorCamera Instance { get; private set; }

        void Awake()
        {
            Instance = this;
            _cam = GetComponent<Camera>();
            _offset = Offset; _fov = Fov;
        }

        /// <summary>Bölge açısı (CameraZone çağırır). null: varsayılana dön.</summary>
        public void SetShot(Vector3? offset, float? fov)
        {
            _targetOffset = offset ?? Offset;
            _targetFov = fov ?? Fov;
            _hasShot = true;
        }

        Vector3 _targetOffset; float _targetFov; bool _hasShot;

        void LateUpdate()
        {
            if (Target == null) return;
            float dt = Time.unscaledDeltaTime;     // vuruş donmasında kamera titremesin
            Vector3 wantOffset = _hasShot ? _targetOffset : Offset;
            float wantFov = _hasShot ? _targetFov : Fov;
            _offset = Vector3.Lerp(_offset, wantOffset, 1f - Mathf.Exp(-BlendSharpness * dt));
            _fov = Mathf.Lerp(_fov, wantFov, 1f - Mathf.Exp(-BlendSharpness * dt));

            Vector3 desired = Target.position + _offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-FollowSharpness * dt));
            transform.rotation = Quaternion.LookRotation(Target.position + Vector3.up * LookHeight - transform.position);
            if (_cam != null) _cam.fieldOfView = _fov;
        }

        public void SnapNow()
        {
            if (Target == null) return;
            transform.position = Target.position + _offset;
            transform.rotation = Quaternion.LookRotation(Target.position + Vector3.up * LookHeight - transform.position);
        }
    }
}
