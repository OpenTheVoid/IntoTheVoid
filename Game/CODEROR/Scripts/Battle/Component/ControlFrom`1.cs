// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFrom`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class ControlFrom<T> : IDynamicReference, IDynamicCopy<ControlFrom<T>>, IReference
{
  public abstract void SafeSetReferenceID(int uid);

  public abstract ControlFrom<T> Copy();

  public abstract void Clear();

  public abstract void Init();

  public abstract bool TryGetValue(out T value);
}
