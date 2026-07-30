// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.ForceLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class ForceLayout : MonoBehaviour
{
  private void OnEnable()
  {
    foreach (ContentSizeFitter componentsInChild in this.GetComponentsInChildren<ContentSizeFitter>(true))
    {
      componentsInChild.enabled = false;
      componentsInChild.enabled = true;
    }
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.transform as RectTransform);
  }
}
