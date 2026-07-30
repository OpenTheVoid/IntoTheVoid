// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerSplashScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class UIManagerSplashScreen : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private TextMeshProUGUI PAKStart;
  [SerializeField]
  private TextMeshProUGUI PAKKey;
  [SerializeField]
  private TextMeshProUGUI PAKEnd;
  private bool dynamicLoad;

  private UIManager UIManagerAsset => MonoSingleton<HexUIManager>.Instance.customUIManager;

  private void Awake()
  {
    this.enabled = true;
    if (this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdatePAK();
    this.enabled = false;
  }

  private void Update()
  {
    if ((UnityEngine.Object) this.UIManagerAsset == (UnityEngine.Object) null)
      return;
    if (this.UIManagerAsset.enableDynamicUpdate)
      this.UpdatePAK();
    if (!Application.isPlaying)
      return;
    this.enabled = false;
  }

  private void AnalyzePAKText()
  {
    string[] strArray1 = this.UIManagerAsset.pakText.Split(char.Parse("{"), StringSplitOptions.None);
    string str = strArray1[0];
    if (!string.IsNullOrEmpty(str) && (UnityEngine.Object) this.PAKStart != (UnityEngine.Object) null)
    {
      this.PAKStart.gameObject.SetActive(true);
      this.PAKStart.text = str.Substring(0, str.Length - 1);
    }
    else if ((UnityEngine.Object) this.PAKStart != (UnityEngine.Object) null)
      this.PAKStart.gameObject.SetActive(false);
    if (strArray1.Length <= 1)
    {
      if ((UnityEngine.Object) this.PAKKey != (UnityEngine.Object) null)
        this.PAKKey.transform.parent.gameObject.SetActive(false);
      if (!((UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null))
        return;
      this.PAKEnd.gameObject.SetActive(false);
    }
    else
    {
      string[] strArray2 = strArray1[1].Split(new string[1]
      {
        "}"
      }, StringSplitOptions.None);
      if (!string.IsNullOrEmpty(strArray2[0].ToString()) && (UnityEngine.Object) this.PAKKey != (UnityEngine.Object) null)
      {
        this.PAKKey.transform.parent.gameObject.SetActive(true);
        this.PAKKey.text = strArray2[0].ToString();
      }
      else if ((UnityEngine.Object) this.PAKKey != (UnityEngine.Object) null)
        this.PAKKey.transform.parent.gameObject.SetActive(false);
      if (strArray2.Length <= 1)
      {
        if (!((UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null))
          return;
        this.PAKEnd.gameObject.SetActive(false);
      }
      else if (!string.IsNullOrEmpty(strArray2[1].ToString()) && (UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null)
      {
        this.PAKEnd.gameObject.SetActive(true);
        this.PAKEnd.text = strArray2[1].Substring(1, strArray2[1].ToString().Length - 1).ToString();
      }
      else
      {
        if (!((UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null))
          return;
        this.PAKEnd.gameObject.SetActive(false);
      }
    }
  }

  private void AnalyzePAKLocalizationText()
  {
    if (!Application.isPlaying)
      return;
    LocalizedObject component1 = this.PAKStart.GetComponent<LocalizedObject>();
    LocalizedObject component2 = this.PAKKey.GetComponent<LocalizedObject>();
    LocalizedObject component3 = this.PAKEnd.GetComponent<LocalizedObject>();
    if ((UnityEngine.Object) component1 == (UnityEngine.Object) null || (UnityEngine.Object) component2 == (UnityEngine.Object) null || (UnityEngine.Object) component3 == (UnityEngine.Object) null)
      return;
    string[] strArray1 = this.UIManagerAsset.pakLocalizationText.Split(char.Parse("{"), StringSplitOptions.None);
    string str = strArray1[0];
    if (!string.IsNullOrEmpty(str) && (UnityEngine.Object) this.PAKStart != (UnityEngine.Object) null)
    {
      string key = str.Substring(0, str.Length - 1);
      string keyOutput = component1.GetKeyOutput(key);
      this.PAKStart.gameObject.SetActive(true);
      this.PAKStart.text = keyOutput;
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.PAKStart.transform.parent.GetComponent<RectTransform>());
    }
    else if ((UnityEngine.Object) this.PAKStart != (UnityEngine.Object) null)
      this.PAKStart.gameObject.SetActive(false);
    if (strArray1.Length <= 1)
    {
      if ((UnityEngine.Object) this.PAKKey != (UnityEngine.Object) null)
        this.PAKKey.transform.parent.gameObject.SetActive(false);
      if (!((UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null))
        return;
      this.PAKEnd.gameObject.SetActive(false);
    }
    else
    {
      string[] strArray2 = strArray1[1].Split(new string[1]
      {
        "}"
      }, StringSplitOptions.None);
      string key1 = strArray2[0].ToString();
      if (!string.IsNullOrEmpty(strArray2[0].ToString()) && (UnityEngine.Object) this.PAKKey != (UnityEngine.Object) null)
      {
        string keyOutput = component2.GetKeyOutput(key1);
        this.PAKKey.transform.parent.gameObject.SetActive(true);
        this.PAKKey.text = keyOutput;
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.PAKKey.transform.parent.GetComponent<RectTransform>());
      }
      else if ((UnityEngine.Object) this.PAKKey != (UnityEngine.Object) null)
        this.PAKKey.transform.parent.gameObject.SetActive(false);
      if (strArray2.Length <= 1)
      {
        if (!((UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null))
          return;
        this.PAKEnd.gameObject.SetActive(false);
      }
      else if (!string.IsNullOrEmpty(strArray2[1].ToString()) && (UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null)
      {
        string key2 = strArray2[1].Substring(1, strArray2[1].ToString().Length - 1).ToString();
        string keyOutput = component3.GetKeyOutput(key2);
        this.PAKEnd.gameObject.SetActive(true);
        this.PAKEnd.text = keyOutput;
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.PAKEnd.transform.parent.GetComponent<RectTransform>());
      }
      else
      {
        if (!((UnityEngine.Object) this.PAKEnd != (UnityEngine.Object) null))
          return;
        this.PAKEnd.gameObject.SetActive(false);
      }
    }
  }

  private void UpdatePAK()
  {
    if (this.UIManagerAsset.pakType == UIManager.PressAnyKeyTextType.CKTK_Bold_Dynamic)
      return;
    if (this.UIManagerAsset.pakType == UIManager.PressAnyKeyTextType.Default && !this.UIManagerAsset.enableLocalization)
    {
      this.AnalyzePAKText();
    }
    else
    {
      if (this.UIManagerAsset.pakType != UIManager.PressAnyKeyTextType.Default || !this.UIManagerAsset.enableLocalization)
        return;
      this.AnalyzePAKLocalizationText();
    }
  }
}
