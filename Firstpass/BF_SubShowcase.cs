// Decompiled with JetBrains decompiler
// Type: BF_SubShowcase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class BF_SubShowcase : MonoBehaviour
{
  public BF_AssetManager aM;
  public Text uiText;
  public List<GameObject> subShowcases;
  public List<string> nameSubs;
  private int oldIndex = -1;
  private UnityAction showcaseChange;

  private void OnEnable()
  {
    this.aM.maxSubIndex = this.subShowcases.Count - 1;
    this.aM.m_ShowcaseChange.AddListener(new UnityAction(this.ChangeIndex));
  }

  private void OnDisable()
  {
    this.aM.m_ShowcaseChange.RemoveListener(new UnityAction(this.ChangeIndex));
  }

  private void Update()
  {
  }

  private void ChangeIndex()
  {
    this.oldIndex = this.aM.subShowcaseIndex;
    foreach (GameObject subShowcase in this.subShowcases)
      subShowcase.SetActive(false);
    this.subShowcases[this.oldIndex].SetActive(true);
    this.uiText.text = this.nameSubs[this.oldIndex];
  }
}
