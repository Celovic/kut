using UnityEngine;

namespace Kut.CameraSystem
{
    /// <summary>Oyuncu girince kamera açısını değiştiren tetikleyici bölge (yönetmen kamerası).</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CameraZone : MonoBehaviour
    {
        public Vector3 Offset = new Vector3(0f, 12f, -6f);
        public float Fov = 45f;
        public string PlayerTag = "Player";

        void Reset() => GetComponent<Collider>().isTrigger = true;

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(PlayerTag) && DirectorCamera.Instance != null)
                DirectorCamera.Instance.SetShot(Offset, Fov);
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(PlayerTag) && DirectorCamera.Instance != null)
                DirectorCamera.Instance.SetShot(null, null);
        }
    }
}
