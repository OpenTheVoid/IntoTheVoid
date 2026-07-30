// Decompiled with JetBrains decompiler
// Type: CommonInterface.IResID
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public interface IResID : IDynamicReference, IDynamicCopy<IResID>, IReference
{
  bool TryGet(out int resID);
}
