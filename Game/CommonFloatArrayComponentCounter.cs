// Decompiled with JetBrains decompiler
// Type: CommonFloatArrayComponentCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;

#nullable disable
public class CommonFloatArrayComponentCounter : CommonComponentBase
{
  public SharedPFloatArray2 FloatArrayValue2;
  public SharedPFloat R_result;

  public override void EditorInit()
  {
    this.FloatArrayValue2 = new SharedPFloatArray2();
    this.R_result = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.FloatArrayValue2?.SafeSetReferenceID(uid);
    this.R_result?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFloatArrayComponentCounter componentCounter = ReferencePool.Acquire<CommonFloatArrayComponentCounter>();
    componentCounter.FloatArrayValue2 = this.FloatArrayValue2?.Copy();
    componentCounter.R_result = this.R_result?.Copy();
    return (IComponent) componentCounter;
  }

  public override void Clear()
  {
    SharedPFloatArray2 floatArrayValue2 = this.FloatArrayValue2;
    if (floatArrayValue2 != null)
      ((IReference) floatArrayValue2).Release();
    SharedPFloat rResult = this.R_result;
    if (rResult == null)
      return;
    ((IReference) rResult).Release();
  }

  public override bool OnEnter()
  {
    if (this.FloatArrayValue2 == null)
    {
      LogManager.LogError($"@策划 [通用获取FloatArray总数组件] 组件 输入值 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    float[] source = this.FloatArrayValue2.Value;
    if (source == null)
      return false;
    this.R_result.SetValue(((IEnumerable<float>) source).Sum());
    return base.OnEnter();
  }
}
