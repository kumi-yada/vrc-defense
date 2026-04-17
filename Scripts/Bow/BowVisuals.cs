
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class BowVisuals : UdonSharpBehaviour
{
    [SerializeField] private GameObject arrowVisual;
    [SerializeField] private float arrowStartDistance = 0.5f;
    [SerializeField] private float arrowEndDistance = 0.5f;
    [SerializeField] private SkinnedMeshRenderer bowMesh;

    public void SetArrowActive(bool active)
    {
        arrowVisual.SetActive(active);
    }

    public void SetPullDistance(float pullDistance)
    {
        var dist = Mathf.Lerp(arrowStartDistance, arrowEndDistance, pullDistance);
        arrowVisual.transform.localPosition = new Vector3(0f, dist, 0f);
        bowMesh.SetBlendShapeWeight(0, pullDistance * 100f);
    }

}
