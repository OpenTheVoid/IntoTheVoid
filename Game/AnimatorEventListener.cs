// Decompiled with JetBrains decompiler
// Type: AnimatorEventListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class AnimatorEventListener : MonoBehaviour
{
  public void SetWeaponBlendShapes(int num)
  {
    MeshExtractor componentInChildren = this.GetComponentInChildren<MeshExtractor>();
    if (!(bool) (Object) componentInChildren)
      LogManager.LogError("Dont Find MeshExtractor");
    else
      componentInChildren.SetBlendShapes((float) num, 0.2f);
  }
}
