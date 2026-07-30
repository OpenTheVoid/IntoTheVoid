// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlChildBase`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class ControlChildBase<T> : 
  IControlChildBase,
  IDynamicReference,
  IDynamicCopy<IControlChildBase>,
  IReference
{
  public SharedPString Path;
  public ControlFrom<T> From;
  public ControlTo<T> To;
  public CODEROR.Scripts.Battle.Component.ShowCond[] ShowCond;
  protected T m_OldValue;
  private Transform m_Child;
  private bool oldShow;

  public void SafeSetReferenceID(int uid)
  {
    this.Path?.SafeSetReferenceID(uid);
    this.From?.SafeSetReferenceID(uid);
    this.To?.SafeSetReferenceID(uid);
  }

  public abstract IControlChildBase Copy();

  public void Clear()
  {
    SharedPString path = this.Path;
    if (path != null)
      ((IReference) path).Release();
    ControlFrom<T> from = this.From;
    if (from != null)
      ((IReference) from).Release();
    ControlTo<T> to = this.To;
    if (to == null)
      return;
    ((IReference) to).Release();
  }

  public void Init(Transform parent, CharacterUnit characterUnit)
  {
    if ((Object) parent == (Object) null || this.Path == null)
      return;
    string n = this.Path.GetValue();
    this.m_Child = parent.Find(n);
    if (this.From is ControlFromCharacter<T> from)
      from.SetCharacter(characterUnit);
    this.From?.Init();
    this.To?.Init(this.m_Child);
    if (this.ShowCond != null)
    {
      foreach (CODEROR.Scripts.Battle.Component.ShowCond showCond in this.ShowCond)
        showCond.Init((BeUnit) characterUnit);
    }
    this.m_OldValue = default (T);
    this.To?.Invoke(this.m_OldValue);
    this.UICustomActive(false);
    this.oldShow = false;
  }

  public void UnInit()
  {
    this.m_Child = (Transform) null;
    this.To?.UnInit();
  }

  public void Invoke()
  {
    T obj;
    if (this.From == null || this.To == null || !this.TryGetValue(out obj))
      return;
    this.To.Invoke(obj);
  }

  protected abstract bool TryGetValue(out T value);

  private void UICustomActive(bool active)
  {
    if ((Object) this.m_Child == (Object) null)
      return;
    this.m_Child.gameObject.UICustomActive(active);
  }

  public bool UpdateActive()
  {
    bool active = this.ShowCond == null || this.ShowCond._invoke();
    if (this.oldShow != active)
    {
      this.UICustomActive(active);
      this.oldShow = active;
    }
    return true;
  }
}
