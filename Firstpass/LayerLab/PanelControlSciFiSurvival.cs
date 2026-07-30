// Decompiled with JetBrains decompiler
// Type: LayerLab.PanelControlSciFiSurvival
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace LayerLab;

public class PanelControlSciFiSurvival : MonoBehaviour
{
  private int page;
  private bool isReady;
  [SerializeField]
  private List<GameObject> panels = new List<GameObject>();
  private TextMeshProUGUI textTitle;
  [SerializeField]
  private Transform panelTransform;
  [SerializeField]
  private Button buttonPrev;
  [SerializeField]
  private Button buttonNext;

  private void Start()
  {
    this.textTitle = this.transform.GetComponentInChildren<TextMeshProUGUI>();
    this.buttonPrev.onClick.AddListener(new UnityAction(this.Click_Prev));
    this.buttonNext.onClick.AddListener(new UnityAction(this.Click_Next));
    foreach (Transform transform in this.panelTransform)
    {
      this.panels.Add(transform.gameObject);
      transform.gameObject.SetActive(false);
    }
    this.panels[this.page].SetActive(true);
    this.isReady = true;
    this.CheckControl();
  }

  private void Update()
  {
    if (this.panels.Count <= 0 || !this.isReady)
      return;
    if (Input.GetKeyDown(KeyCode.LeftArrow))
    {
      this.Click_Prev();
    }
    else
    {
      if (!Input.GetKeyDown(KeyCode.RightArrow))
        return;
      this.Click_Next();
    }
  }

  public void Click_Prev()
  {
    if (this.page <= 0 || !this.isReady)
      return;
    this.panels[this.page].SetActive(false);
    this.panels[--this.page].SetActive(true);
    this.textTitle.text = this.panels[this.page].name;
    this.CheckControl();
  }

  public void Click_Next()
  {
    if (this.page >= this.panels.Count - 1)
      return;
    this.panels[this.page].SetActive(false);
    this.panels[++this.page].SetActive(true);
    this.CheckControl();
  }

  private void SetArrowActive()
  {
    this.buttonPrev.gameObject.SetActive(this.page > 0);
    this.buttonNext.gameObject.SetActive(this.page < this.panels.Count - 1);
  }

  private void CheckControl()
  {
    this.textTitle.text = this.panels[this.page].name.Replace("_", " ");
    this.SetArrowActive();
  }
}
