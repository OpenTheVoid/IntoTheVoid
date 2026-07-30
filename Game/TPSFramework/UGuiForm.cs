// Decompiled with JetBrains decompiler
// Type: TPSFramework.UGuiForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public abstract class UGuiForm : UIFormLogic
{
  public const int DepthFactor = 100;
  private const float FadeTime = 0.3f;
  private static Font s_MainFont;
  private Canvas m_CachedCanvas;
  private CanvasGroup m_CanvasGroup;
  private List<Canvas> m_CachedCanvasContainer = new List<Canvas>();

  public int OriginalDepth { get; private set; }

  public int Depth => this.m_CachedCanvas.sortingOrder;

  public void Close() => this.Close(false);

  public void Close(bool ignoreFade)
  {
    this.StopAllCoroutines();
    if (ignoreFade)
      GameEntry.UI.CloseUIForm(this);
    else
      this.StartCoroutine(this.CloseCo(0.3f));
  }

  public void PlayUISound(int uiSoundId)
  {
  }

  public static void SetMainFont(Font mainFont)
  {
    if ((Object) mainFont == (Object) null)
      Log.Error("Main font is invalid.");
    else
      UGuiForm.s_MainFont = mainFont;
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.m_CachedCanvas = this.gameObject.GetOrAddComponent<Canvas>();
    this.m_CachedCanvas.overrideSorting = true;
    this.OriginalDepth = this.m_CachedCanvas.sortingOrder;
    this.m_CanvasGroup = this.gameObject.GetOrAddComponent<CanvasGroup>();
    RectTransform component = this.GetComponent<RectTransform>();
    component.anchorMin = Vector2.zero;
    component.anchorMax = Vector2.one;
    component.anchoredPosition = Vector2.zero;
    component.sizeDelta = Vector2.zero;
    this.gameObject.GetOrAddComponent<GraphicRaycaster>();
    Text[] componentsInChildren = this.GetComponentsInChildren<Text>(true);
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      componentsInChildren[index].font = UGuiForm.s_MainFont;
      if (!string.IsNullOrEmpty(componentsInChildren[index].text))
        componentsInChildren[index].text = GameEntry.Localization.GetString(componentsInChildren[index].text);
    }
  }

  protected internal override void OnRecycle() => base.OnRecycle();

  protected internal override void OnOpen(object userData)
  {
    base.OnOpen(userData);
    this.m_CanvasGroup.alpha = 0.0f;
    this.StopAllCoroutines();
    this.StartCoroutine(this.m_CanvasGroup.FadeToAlpha(1f, 0.3f));
  }

  protected internal override void OnClose(bool isShutdown, object userData)
  {
    base.OnClose(isShutdown, userData);
  }

  protected internal override void OnPause() => base.OnPause();

  protected internal override void OnResume()
  {
    base.OnResume();
    this.m_CanvasGroup.alpha = 0.0f;
    this.StopAllCoroutines();
    this.StartCoroutine(this.m_CanvasGroup.FadeToAlpha(1f, 0.3f));
  }

  protected internal override void OnCover() => base.OnCover();

  protected internal override void OnReveal() => base.OnReveal();

  protected internal override void OnRefocus(object userData) => base.OnRefocus(userData);

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    base.OnUpdate(elapseSeconds, realElapseSeconds);
  }

  protected internal override void OnDepthChanged(int uiGroupDepth, int depthInUIGroup)
  {
    int depth = this.Depth;
    base.OnDepthChanged(uiGroupDepth, depthInUIGroup);
    int num = 10000 * uiGroupDepth + 100 * depthInUIGroup - depth + this.OriginalDepth;
    this.GetComponentsInChildren<Canvas>(true, this.m_CachedCanvasContainer);
    for (int index = 0; index < this.m_CachedCanvasContainer.Count; ++index)
      this.m_CachedCanvasContainer[index].sortingOrder += num;
    this.m_CachedCanvasContainer.Clear();
  }

  private IEnumerator CloseCo(float duration)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    UGuiForm uiForm = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      GameEntry.UI.CloseUIForm(uiForm);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) uiForm.m_CanvasGroup.FadeToAlpha(0.0f, duration);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
