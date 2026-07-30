// Decompiled with JetBrains decompiler
// Type: TPSFramework.BarEntityObjectBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPSFramework;

public abstract class BarEntityObjectBase : CommonEntityObject
{
  public abstract void InitFollowObject(GameObject followObject, Vector3 offset, Transform canvas);

  protected abstract bool IsPossiblyVisible();

  public abstract void SetValueF(float value);

  public abstract void SetValueMax(int value);

  public abstract void SetOffset(Vector3 offset);

  public abstract void UpdateScale(Vector3 scale);

  public abstract void SetFadeAnimation();

  public void SetVisible(bool visible) => this.Visible = visible && this.IsPossiblyVisible();

  protected internal override void OnRecycle() => this.OnObjectRecycle();
}
