// Decompiled with JetBrains decompiler
// Type: TPSFramework.UpdateDialogWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPSFramework;

public class UpdateDialogWindow : MonoBehaviour
{
  private UpdateDialogWindowData m_Data;
  private Text tmp_Title;
  private Text tmp_Content;
  private Text tmp_ConfirmBtn;
  private Text tmp_CancelBtn;
  private Button btn_ConfirmBtn;
  private Button btn_CancelBtn;

  private void Awake()
  {
    Transform transform = this.transform.Find("root/TipsGroup");
    this.tmp_Title = transform.Find("TitleText").GetComponent<Text>();
    this.tmp_Content = transform.Find("DesContent/DesText").GetComponent<Text>();
    this.tmp_ConfirmBtn = transform.Find("BtnGroup/ConfirmBtn/Text").GetComponent<Text>();
    this.btn_ConfirmBtn = transform.Find("BtnGroup/ConfirmBtn").GetComponent<Button>();
    this.tmp_CancelBtn = transform.Find("BtnGroup/CancelBtn/Text").GetComponent<Text>();
    this.btn_CancelBtn = transform.Find("BtnGroup/CancelBtn").GetComponent<Button>();
  }

  public void ShowWindow(UpdateDialogWindowData data)
  {
    this.tmp_Title.text = data.title;
    this.tmp_Content.text = data.content;
    bool bActive1 = !string.IsNullOrEmpty(data.confirmBtnData.text);
    bool bActive2 = !string.IsNullOrEmpty(data.cancelBtnData.text);
    this.btn_ConfirmBtn.gameObject.CustomActive(bActive1);
    this.btn_CancelBtn.gameObject.CustomActive(bActive2);
    if (bActive1)
    {
      this.tmp_ConfirmBtn.text = data.confirmBtnData.text;
      this.btn_ConfirmBtn.onClick.RemoveAllListeners();
      this.btn_ConfirmBtn.onClick.AddListener((UnityAction) (() =>
      {
        Action action = data.confirmBtnData.action;
        if (action != null)
          action();
        this.gameObject.CustomActive(false);
      }));
    }
    if (!bActive2)
      return;
    this.tmp_CancelBtn.text = data.cancelBtnData.text;
    this.btn_CancelBtn.onClick.RemoveAllListeners();
    this.btn_CancelBtn.onClick.AddListener((UnityAction) (() =>
    {
      Action action = data.cancelBtnData.action;
      if (action != null)
        action();
      this.gameObject.CustomActive(false);
    }));
  }
}
