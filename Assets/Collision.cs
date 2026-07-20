using UnityEngine;

public class Collision : MonoBehaviour
{
    public GameObject sword;

    private void SetActiveSafely(GameObject go, bool active)
    {
        if (go == null) return;
        go.SetActive(active);
    }

    public void EnableSwordHitbox() => SetActiveSafely(sword,true);
    public void DisableSwordHitbox() => SetActiveSafely(sword,false);
}