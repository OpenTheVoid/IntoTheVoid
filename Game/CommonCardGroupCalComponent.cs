// Decompiled with JetBrains decompiler
// Type: CommonCardGroupCalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonCardGroupCalComponent : CommonComponentBase
{
  public R_VAlUEList value1;

  public override void OnAwake(int uid) => this.value1?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonCardGroupCalComponent groupCalComponent = ReferencePool.Acquire<CommonCardGroupCalComponent>();
    groupCalComponent.value1 = this.value1?.Copy();
    return (IComponent) groupCalComponent;
  }

  public override void Clear()
  {
    R_VAlUEList reference = this.value1;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    List<R_VAlUE> rValUeList = this.value1.value1;
    if (rValUeList == null)
      return true;
    for (int index = 0; index < rValUeList.Count; ++index)
    {
      R_VAlUE rValUe = rValUeList[index];
      if (rValUe._values == null)
        return true;
      rValUe.CalValue();
    }
    return base.OnEnter();
  }
}
