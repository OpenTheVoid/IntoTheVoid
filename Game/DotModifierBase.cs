// Decompiled with JetBrains decompiler
// Type: DotModifierBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public abstract class DotModifierBase : 
  IDotModifier,
  IDynamicReference,
  IDynamicCopy<IDotModifier>,
  IReference
{
  public DotModifierBase.AddOrRemove m_AddOrRemove;

  public virtual void EditorInit()
  {
  }

  public virtual void SafeSetReferenceID(int uid)
  {
  }

  public abstract IDotModifier Copy();

  public virtual void Clear()
  {
  }

  public abstract void Invoke(BeUnit attacker, BeUnit target);

  public enum AddOrRemove : byte
  {
    添加,
    移除,
  }
}
