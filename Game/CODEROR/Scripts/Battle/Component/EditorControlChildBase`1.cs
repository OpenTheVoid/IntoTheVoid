// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlChildBase`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class EditorControlChildBase<T> : IEditorControlChildBase
{
  public string Path;
  public EditorControlFrom<T> From;
  public EditorControlTo<T> To;
  public EditorShowCond[] ShowCond;
  protected T m_OldValue;
  private Transform m_Child;
  private bool oldShow;

  public void Init(Transform parent, CharacterUnit characterUnit)
  {
    if ((Object) parent == (Object) null || this.Path == null)
      return;
    this.m_Child = parent.Find(this.Path);
    if (this.From is EditorControlFromCharacter<T> from)
      from.SetCharacter(characterUnit);
    this.From?.Init();
    this.To?.Init(this.m_Child);
    if (this.ShowCond != null)
    {
      foreach (EditorShowCond editorShowCond in this.ShowCond)
        editorShowCond?.Init((BeUnit) characterUnit);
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
    if (this.ShowCond == null)
      return;
    foreach (EditorShowCond editorShowCond in this.ShowCond)
      editorShowCond?.UnInit();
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
