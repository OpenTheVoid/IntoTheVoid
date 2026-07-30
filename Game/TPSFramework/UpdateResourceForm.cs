// Decompiled with JetBrains decompiler
// Type: TPSFramework.UpdateResourceForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPSFramework;

public class UpdateResourceForm : MonoBehaviour
{
  [SerializeField]
  private Text m_DescriptionText;
  [SerializeField]
  private Slider m_ProgressSlider;

  private void Start()
  {
  }

  private void Update()
  {
  }

  public void SetProgress(float progress, string description)
  {
    this.m_ProgressSlider.value = progress;
    this.m_DescriptionText.text = description;
  }
}
