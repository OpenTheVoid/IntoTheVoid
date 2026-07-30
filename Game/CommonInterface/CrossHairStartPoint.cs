// Decompiled with JetBrains decompiler
// Type: CommonInterface.CrossHairStartPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
namespace CommonInterface;

public class CrossHairStartPoint : 
  IStartPoint,
  IDynamicReference,
  IDynamicCopy<IStartPoint>,
  IReference
{
  public void SafeSetReferenceID(int uid)
  {
  }

  public IStartPoint Copy() => (IStartPoint) ReferencePool.Acquire<CrossHairStartPoint>();

  public void Clear()
  {
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    return Utility.CameraPosition();
  }
}
