// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIInstanceObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.ObjectPool;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class UIInstanceObject : ObjectBase
{
  private object m_UIFormAsset;
  private int m_WindowID;
  private static int UILayer = LayerMask.NameToLayer("UI");

  public UIInstanceObject()
  {
    this.m_UIFormAsset = (object) null;
    this.m_WindowID = -1;
  }

  public static UIInstanceObject Create(
    string name,
    object uiFormAsset,
    object uiFormInstance,
    int windID)
  {
    if (uiFormAsset == null)
      throw new GameFrameworkException("UI form asset is invalid.");
    int num = windID > 0 ? 1 : 0;
    UIInstanceObject uiInstanceObject = ReferencePool.Acquire<UIInstanceObject>();
    uiInstanceObject.Priority = num;
    uiInstanceObject.Initialize(name, uiFormInstance);
    uiInstanceObject.m_UIFormAsset = uiFormAsset;
    uiInstanceObject.m_WindowID = windID;
    return uiInstanceObject;
  }

  public virtual void Clear()
  {
    base.Clear();
    this.m_UIFormAsset = (object) null;
  }

  protected virtual void OnUnspawn()
  {
    if (!(this.Target is GameObject target))
      return;
    RectTransform uiPoolRoot = GameEntry.Lua.GetUIPoolRoot();
    target.transform.SetParent((Transform) uiPoolRoot);
    target.gameObject.CustomActive(false);
    target.gameObject.SetLayer(UIInstanceObject.UILayer);
  }

  protected override void Release(bool isShutdown)
  {
    GameEntry.Resource.UnloadAsset(this.m_UIFormAsset);
    Object.Destroy((Object) this.Target);
  }
}
