// Decompiled with JetBrains decompiler
// Type: SelfDestroyV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SelfDestroyV3D : MonoBehaviour
{
  public float timeToDestroy = 2f;

  private void Start() => Object.Destroy((Object) this.gameObject, this.timeToDestroy);
}
