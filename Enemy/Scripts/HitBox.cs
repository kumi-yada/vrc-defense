
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Any)]
public class HitBox : UdonSharpBehaviour
{
    [Header("Damage")]
    public int damage = 10;

}
