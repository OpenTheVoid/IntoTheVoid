// Decompiled with JetBrains decompiler
// Type: PixelCrushers.DontDestroyGameObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class DontDestroyGameObject : MonoBehaviour
{
  private void Awake()
  {
    this.transform.SetParent((Transform) null);
    Object.DontDestroyOnLoad((Object) this.gameObject);
  }
}
