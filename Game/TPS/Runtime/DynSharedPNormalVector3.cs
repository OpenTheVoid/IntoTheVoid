// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynSharedPNormalVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynSharedPNormalVector3 : DynSharedPVector3
{
  public SharedPVector3 pos;

  public override Vector3 Value => this.pos.Value;

  public override void EditorInit() => this.pos = SharedPVector3.Acquire();

  public override void SafeSetReferenceID(int id) => this.pos?.SafeSetReferenceID(id);

  public override DynSharedPVector3 Copy()
  {
    DynSharedPNormalVector3 sharedPnormalVector3 = ReferencePool.Acquire<DynSharedPNormalVector3>();
    sharedPnormalVector3.pos = this.pos?.Copy();
    return (DynSharedPVector3) sharedPnormalVector3;
  }

  public override void Clear()
  {
    SharedPVector3 pos = this.pos;
    if (pos == null)
      return;
    ((IReference) pos).Release();
  }
}
