// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.IBeUnitPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class IBeUnitPredict : IDynamicCopy<IBeUnitPredict>, IReference, IDynamicReference
{
  public bool m_Reverse;

  public bool Invoke(BeUnit unit) => !this.m_Reverse ? this._invoke(unit) : !this._invoke(unit);

  protected abstract bool _invoke(BeUnit unit);

  public abstract void SafeSetReferenceID(int uid);

  public abstract IBeUnitPredict Copy();

  public abstract void Clear();

  public virtual void EditorInit()
  {
  }
}
