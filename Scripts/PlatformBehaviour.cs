
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class PlatformBehaviour : UdonSharpBehaviour
{
    protected void StartPlatforms()
    {
        if (IsEditorPlayer())
        {
            Debug.Log("Started in Editor");
            StartEditor();
        }
    }

    protected bool IsEditorPlayer()
    {
        var name = "[1] Local Player";
        var id = 1;
        return Networking.LocalPlayer == null || (Networking.LocalPlayer.displayName == name && Networking.LocalPlayer.playerId == id);
    }

    protected bool IsVR()
    {
        return Networking.LocalPlayer != null && Networking.LocalPlayer.IsUserInVR();
    }

    protected virtual void StartEditor() {}

    protected void UpdatePlatforms()
    {
        if (IsEditorPlayer())
        {
            UpdateEditor();
        }
    }

    protected virtual void UpdateEditor() {}

}
