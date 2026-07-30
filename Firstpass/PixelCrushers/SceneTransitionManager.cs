// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SceneTransitionManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public abstract class SceneTransitionManager : MonoBehaviour
{
  public virtual IEnumerator LeaveScene()
  {
    yield break;
  }

  public virtual IEnumerator EnterScene()
  {
    yield break;
  }
}
