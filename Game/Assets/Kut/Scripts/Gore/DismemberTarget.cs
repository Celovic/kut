using UnityEngine;

namespace Kut.Gore
{
    public enum LimbKind { Head, ArmL, ArmR, LegL, LegR }

    /// <summary>
    /// Kopabilir uzuvlar (04_TEKNIK §6A). Şimdilik ayrı parçalı yer tutucular; gerçek modellerde
    /// Blender'da önceden kesilmiş parçalar + kemik ölçeğini sıfırlama yöntemi kullanılacak.
    /// </summary>
    public sealed class DismemberTarget : MonoBehaviour
    {
        [System.Serializable]
        public struct Limb
        {
            public LimbKind Kind;
            public Transform Part;
        }

        public Limb[] Limbs;

        public bool TryGet(LimbKind k, out Transform part)
        {
            foreach (var l in Limbs)
                if (l.Kind == k && l.Part != null && l.Part.gameObject.activeSelf) { part = l.Part; return true; }
            part = null; return false;
        }

        public void RestoreAll()
        {
            foreach (var l in Limbs) if (l.Part != null) l.Part.gameObject.SetActive(true);
        }
    }
}
