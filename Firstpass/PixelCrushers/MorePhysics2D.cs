// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MorePhysics2D
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class MorePhysics2D
{
  public static bool queriesStartInColliders
  {
    get => false;
    set
    {
    }
  }

  public static int maxRaycastResults
  {
    get => 0;
    set
    {
    }
  }

  public static GameObject Raycast2DWithoutSelf(
    Transform source,
    Transform destination,
    LayerMask layerMask)
  {
    MorePhysics2D.LogUsePhysics2DWarning();
    return (GameObject) null;
  }

  public static void LogUsePhysics2DWarning()
  {
    if (!Debug.isDebugBuild)
      return;
    Debug.LogWarning((object) "To enable Physics2D support for a Pixel Crushers asset, add the Scripting Define Symbol 'USE_PHYSICS2D'.");
  }
}
