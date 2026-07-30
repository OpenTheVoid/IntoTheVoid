// Decompiled with JetBrains decompiler
// Type: LayerLab.PanelSciFiSurvival
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace LayerLab;

public class PanelSciFiSurvival : MonoBehaviour
{
  [SerializeField]
  private GameObject[] otherPanels;

  public void OnEnable()
  {
    for (int index = 0; index < this.otherPanels.Length; ++index)
      this.otherPanels[index].SetActive(true);
  }

  public void OnDisable()
  {
    for (int index = 0; index < this.otherPanels.Length; ++index)
      this.otherPanels[index].SetActive(false);
  }
}
