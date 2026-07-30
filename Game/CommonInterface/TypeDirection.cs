// Decompiled with JetBrains decompiler
// Type: CommonInterface.TypeDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class TypeDirection : IDirection, IDynamicReference, IDynamicCopy<IDirection>, IReference
{
  public DirectionType dirType;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IDirection Copy()
  {
    TypeDirection typeDirection = ReferencePool.Acquire<TypeDirection>();
    typeDirection.dirType = this.dirType;
    return (IDirection) typeDirection;
  }

  public void Clear()
  {
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    Vector3 resultDir;
    CommonDirectionChooseComponent.DirectionMapper(com.Caster, com.Self, this.dirType, true, out resultDir, Vector3.zero);
    return resultDir;
  }
}
