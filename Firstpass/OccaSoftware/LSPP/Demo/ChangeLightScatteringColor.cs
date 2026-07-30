// Decompiled with JetBrains decompiler
// Type: OccaSoftware.LSPP.Demo.ChangeLightScatteringColor
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using OccaSoftware.LSPP.Runtime;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace OccaSoftware.LSPP.Demo;

public class ChangeLightScatteringColor : MonoBehaviour
{
  private void Update()
  {
    LightScatteringPostProcess component;
    if (!Input.GetKeyDown(KeyCode.Space) || !Object.FindObjectOfType<Volume>().profile.TryGet<LightScatteringPostProcess>(out component))
      return;
    component.tint.overrideState = true;
    component.tint.value = Random.ColorHSV(0.0f, 1f);
  }
}
