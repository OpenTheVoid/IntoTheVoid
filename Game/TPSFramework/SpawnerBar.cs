// Decompiled with JetBrains decompiler
// Type: TPSFramework.SpawnerBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EnergyBarToolkit;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class SpawnerBar
{
  private RectTransform m_RectTransform;
  private FilledRendererUGUI m_RendererUGUI;
  private EnergyBar m_EnergyBar;
  private RectTransform m_ShineRect;
  private float m_SliderWidth = -1f;
  private float oldValueF;
  private float oldMax;

  public void FindComponent(Transform parent)
  {
    if ((Object) parent == (Object) null)
      return;
    this.m_RectTransform = parent.GetComponent<RectTransform>();
    this.m_RendererUGUI = parent.GetComponent<FilledRendererUGUI>();
    this.m_EnergyBar = parent.gameObject.SafeAddComponent<EnergyBar>();
    this.m_ShineRect = parent.Find("ShinePoint")?.GetComponent<RectTransform>();
    this.m_SliderWidth = this.m_RectTransform.rect.width;
  }

  public void OnObjectCreate()
  {
    if ((Object) this.m_RendererUGUI != (Object) null)
      this.m_RendererUGUI.ShowBar();
    this.m_EnergyBar.ValueF = 0.0f;
    this.oldValueF = -1f;
    this.oldMax = -1f;
  }

  public void HideBar()
  {
    if (!((Object) this.m_RendererUGUI != (Object) null))
      return;
    this.m_RendererUGUI.HideBar();
  }

  public void OnHide(bool isShutdown, object userData)
  {
    if ((bool) (Object) this.m_RendererUGUI)
      this.m_RendererUGUI.ResetFillValue();
    if (!((Object) this.m_EnergyBar != (Object) null))
      return;
    this.m_EnergyBar.OnHide(isShutdown, userData);
  }

  public void SetEnable(bool enable)
  {
    if ((Object) this.m_RendererUGUI != (Object) null)
      this.m_RendererUGUI.enabled = enable;
    if (!((Object) this.m_EnergyBar != (Object) null))
      return;
    this.m_EnergyBar.enabled = enable;
  }

  public void SetValueF(float value)
  {
    if ((Object) this.m_EnergyBar == (Object) null || (double) this.oldValueF == (double) value)
      return;
    this.oldValueF = value;
    this.m_EnergyBar.ValueF = value;
  }

  public int GetValueMax() => (bool) (Object) this.m_EnergyBar ? this.m_EnergyBar.valueMax : 0;

  public bool SetValueMax(int maxNum)
  {
    if ((Object) this.m_EnergyBar == (Object) null || (double) this.oldMax == (double) maxNum)
      return false;
    this.oldMax = (float) maxNum;
    this.oldValueF = -1f;
    this.m_EnergyBar.SetValueMax(maxNum);
    return true;
  }

  public float GetWidth() => this.m_SliderWidth;

  public void SetWidth(float width)
  {
    this.m_RectTransform.sizeDelta = new Vector2(width, this.m_RectTransform.sizeDelta.y);
    this.m_SliderWidth = width;
  }

  public void SetColor(Color color) => this.m_RendererUGUI.spriteBarColor = color;

  public bool SetShinePoint(float percent)
  {
    if ((Object) this.m_ShineRect == (Object) null)
      return false;
    Vector2 vector2 = Vector2.zero;
    Quaternion quaternion = Quaternion.identity;
    switch (this.m_RendererUGUI.growDirection)
    {
      case EnergyBarBase.GrowDirection.LeftToRight:
        vector2 = new Vector2((float) ((double) this.m_SliderWidth * (double) percent - (double) this.m_SliderWidth / 2.0), 0.0f);
        break;
      case EnergyBarBase.GrowDirection.RightToLeft:
        vector2 = new Vector2((float) ((double) this.m_SliderWidth / 2.0 - (double) this.m_SliderWidth * (double) percent), 0.0f);
        break;
      case EnergyBarBase.GrowDirection.RadialCW:
        float num1 = this.m_SliderWidth / 2f;
        float num2 = (float) ((double) this.m_RendererUGUI.radialOffset * 3.1415927410125732 * 2.0);
        float f1 = (float) (-(double) percent * 3.1415927410125732 * 2.0 - (double) num2 + 1.5707963705062866);
        vector2 = new Vector2(Mathf.Cos(f1) * num1, Mathf.Sin(f1) * num1);
        quaternion = Quaternion.AngleAxis((float) (((double) f1 - 1.5707963705062866) * 57.295780181884766), this.m_ShineRect.transform.forward);
        break;
      case EnergyBarBase.GrowDirection.RadialCCW:
        float num3 = this.m_SliderWidth / 2f;
        float num4 = (float) ((double) this.m_RendererUGUI.radialOffset * 3.1415927410125732 * 2.0);
        float f2 = (float) ((double) percent * 3.1415927410125732 * 2.0 + (double) num4 + 1.5707963705062866);
        vector2 = new Vector2(Mathf.Cos(f2) * num3, Mathf.Sin(f2) * num3);
        quaternion = Quaternion.AngleAxis((float) (((double) f2 - 1.5707963705062866) * 57.295780181884766), this.m_ShineRect.transform.forward);
        break;
    }
    this.m_ShineRect.anchoredPosition = vector2;
    this.m_ShineRect.localRotation = quaternion;
    return true;
  }
}
