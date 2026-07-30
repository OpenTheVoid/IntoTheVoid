// Decompiled with JetBrains decompiler
// Type: CommonInterface.OBJDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class OBJDirection : IDirection, IDynamicReference, IDynamicCopy<IDirection>, IReference
{
  public SharedPGameObject gameobj;

  public void SafeSetReferenceID(int uid) => this.gameobj?.SafeSetReferenceID(uid);

  public IDirection Copy()
  {
    OBJDirection objDirection = ReferencePool.Acquire<OBJDirection>();
    objDirection.gameobj = this.gameobj?.Copy();
    return (IDirection) objDirection;
  }

  public void Clear()
  {
    SharedPGameObject gameobj = this.gameobj;
    if (gameobj == null)
      return;
    ((IReference) gameobj).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    return this.gameobj == null || (Object) this.gameobj.Value == (Object) null || (Object) this.gameobj.Value.gameObject == (Object) null ? Vector3.zero : this.gameobj.Value.transform.position - com.GetIStartPoint().GetValue<T>(com);
  }
}
