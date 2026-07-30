// Decompiled with JetBrains decompiler
// Type: CommonGetEleDmgFromArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetEleDmgFromArray : CommonComponentBase
{
  public ElementFlag m_ElementFlag = ElementFlag.ELMT0;
  public SharedPElementFlagArray R_elementFlagArray;
  public SharedPFloatArray2 R_floatArray2;
  public SharedPFloat R_float;

  public override void EditorInit()
  {
    this.R_elementFlagArray = SharedPElementFlagArray.Acquire();
    this.R_floatArray2 = SharedPFloatArray2.Acquire();
    this.R_float = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_elementFlagArray?.SafeSetReferenceID(uid);
    this.R_floatArray2?.SafeSetReferenceID(uid);
    this.R_float?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetEleDmgFromArray getEleDmgFromArray = ReferencePool.Acquire<CommonGetEleDmgFromArray>();
    getEleDmgFromArray.m_ElementFlag = this.m_ElementFlag;
    getEleDmgFromArray.R_elementFlagArray = this.R_elementFlagArray?.Copy();
    getEleDmgFromArray.R_floatArray2 = this.R_floatArray2?.Copy();
    getEleDmgFromArray.R_float = this.R_float?.Copy();
    return (IComponent) getEleDmgFromArray;
  }

  public override void Clear()
  {
    SharedPElementFlagArray elementFlagArray = this.R_elementFlagArray;
    if (elementFlagArray != null)
      ((IReference) elementFlagArray).Release();
    SharedPFloatArray2 rFloatArray2 = this.R_floatArray2;
    if (rFloatArray2 != null)
      ((IReference) rFloatArray2).Release();
    SharedPFloat rFloat = this.R_float;
    if (rFloat == null)
      return;
    ((IReference) rFloat).Release();
  }

  public override bool OnEnter()
  {
    ElementFlag elementFlag1 = this.m_ElementFlag;
    int index = 0;
    foreach (ElementFlag elementFlag2 in this.R_elementFlagArray.GetValue())
    {
      if (elementFlag2 == elementFlag1)
      {
        this.R_float.SetValue(this.R_floatArray2.GetValue()[index]);
        return true;
      }
      ++index;
    }
    this.R_float.SetValue(0.0f);
    return true;
  }
}
