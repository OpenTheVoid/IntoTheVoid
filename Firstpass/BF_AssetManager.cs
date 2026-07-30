// Decompiled with JetBrains decompiler
// Type: BF_AssetManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class BF_AssetManager : MonoBehaviour
{
  public GameObject UIText;
  public int showcaseIndex;
  [HideInInspector]
  public int subShowcaseIndex;
  public List<GameObject> showcasesGO;
  public List<GameObject> cameras;
  public List<GameObject> lights;
  private int maxIndex = 4;
  [HideInInspector]
  public int maxSubIndex = 3;
  [HideInInspector]
  public UnityEvent m_ShowcaseChange = new UnityEvent();

  private void Start()
  {
    this.SwitchShowcase(0);
    this.SwitchSubShowcase(0);
    RenderSettings.fog = true;
    this.UIText.SetActive(false);
  }

  public void SwitchShowcase(int addIndex)
  {
    for (int index = 0; index <= this.maxIndex; ++index)
    {
      this.showcasesGO[index].SetActive(false);
      this.cameras[index].SetActive(false);
      this.lights[index].SetActive(false);
    }
    this.showcaseIndex += addIndex;
    if (this.showcaseIndex <= -1)
      this.showcaseIndex = this.maxIndex;
    else if (this.showcaseIndex == this.maxIndex + 1)
      this.showcaseIndex = 0;
    this.showcasesGO[this.showcaseIndex].SetActive(true);
    this.cameras[this.showcaseIndex].SetActive(true);
    this.lights[this.showcaseIndex].SetActive(true);
    this.subShowcaseIndex = 0;
    this.m_ShowcaseChange.Invoke();
  }

  public void SwitchSubShowcase(int addIndex)
  {
    this.subShowcaseIndex += addIndex;
    if (this.subShowcaseIndex <= -1)
      this.subShowcaseIndex = this.maxSubIndex;
    else if (this.subShowcaseIndex == this.maxSubIndex + 1)
      this.subShowcaseIndex = 0;
    this.m_ShowcaseChange.Invoke();
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Alpha1))
      this.SwitchSubShowcase(-1);
    if (!Input.GetKeyDown(KeyCode.Alpha2))
      return;
    this.SwitchSubShowcase(1);
  }
}
