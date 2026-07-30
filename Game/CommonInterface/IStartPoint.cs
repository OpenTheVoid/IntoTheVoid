// Decompiled with JetBrains decompiler
// Type: CommonInterface.IStartPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public interface IStartPoint : IDynamicReference, IDynamicCopy<IStartPoint>, IReference
{
  Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir;
}
