// Decompiled with JetBrains decompiler
// Type: CamEffectCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Canvas))]
public class CamEffectCtrl : MonoBehaviour
{
  private static Camera effCamera;

  private void Awake()
  {
    Canvas component = this.GetComponent<Canvas>();
    if ((Object) component == (Object) null)
      return;
    CamEffectCtrl.effCamera = (bool) (Object) CamEffectCtrl.effCamera ? CamEffectCtrl.effCamera : GameObject.FindWithTag("EffectCamera")?.GetComponent<Camera>();
    if ((Object) CamEffectCtrl.effCamera == (Object) null)
      return;
    component.renderMode = RenderMode.ScreenSpaceCamera;
    component.worldCamera = CamEffectCtrl.effCamera;
  }
}
