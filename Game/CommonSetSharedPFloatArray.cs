// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPFloatArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetSharedPFloatArray : CommonComponentBase
{
  public CommonSetSharedPFloat[] Array;

  public override void OnAwake(int uid)
  {
    if (this.Array == null)
      return;
    foreach (CommonSetSharedPFloat commonSetSharedPfloat in this.Array)
    {
      commonSetSharedPfloat.UID = uid;
      commonSetSharedPfloat.OwnerExcelID = this.OwnerExcelID;
      commonSetSharedPfloat.Type = this.Type;
      commonSetSharedPfloat.OnAwake(uid);
    }
  }

  public override IComponent Copy()
  {
    CommonSetSharedPFloatArray sharedPfloatArray = ReferencePool.Acquire<CommonSetSharedPFloatArray>();
    if (this.Array != null)
    {
      sharedPfloatArray.Array = new CommonSetSharedPFloat[this.Array.Length];
      for (int index = 0; index < this.Array.Length; ++index)
        sharedPfloatArray.Array[index] = (CommonSetSharedPFloat) this.Array[index]?.Copy();
    }
    return (IComponent) sharedPfloatArray;
  }

  public override void Clear()
  {
    if (this.Array == null)
      return;
    foreach (CommonComponentBase commonComponentBase in this.Array)
      commonComponentBase.Clear();
  }

  public override bool OnEnter()
  {
    if (this.Array != null)
    {
      foreach (CommonComponentBase commonComponentBase in this.Array)
        commonComponentBase.OnEnter();
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.Array != null)
    {
      foreach (CommonComponentBase commonComponentBase in this.Array)
        commonComponentBase.OnExit();
    }
    return true;
  }
}
