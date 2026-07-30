// Decompiled with JetBrains decompiler
// Type: CommonInterface.ResIDBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public abstract class ResIDBase : IResID, IDynamicReference, IDynamicCopy<IResID>, IReference
{
  public abstract void SafeSetReferenceID(int uid);

  public abstract IResID Copy();

  public abstract void Clear();

  public abstract bool TryGet(out int resID);
}
