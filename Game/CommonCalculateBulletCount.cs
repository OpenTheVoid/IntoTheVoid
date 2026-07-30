// Decompiled with JetBrains decompiler
// Type: CommonCalculateBulletCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonCalculateBulletCount : CommonComponentBase
{
  public SharedPFloat targetValue;
  public SharedPFloat targetVariable;

  public override void EditorInit()
  {
    this.targetValue = SharedPFloat.Acquire();
    this.targetVariable = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.targetValue?.SafeSetReferenceID(uid);
    this.targetVariable?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCalculateBulletCount calculateBulletCount = ReferencePool.Acquire<CommonCalculateBulletCount>();
    calculateBulletCount.targetValue = this.targetValue?.Copy();
    calculateBulletCount.targetVariable = this.targetVariable?.Copy();
    return (IComponent) calculateBulletCount;
  }

  public override void Clear()
  {
    SharedPFloat targetValue = this.targetValue;
    if (targetValue != null)
      ((IReference) targetValue).Release();
    SharedPFloat targetVariable = this.targetVariable;
    if (targetVariable == null)
      return;
    ((IReference) targetVariable).Release();
  }

  public override bool OnEnter()
  {
    if (this.targetValue != null)
    {
      SharedPFloat targetValue = this.targetValue;
      this.targetVariable?.SetValue((float) FormulaCalculate.GetShrapnelValue(targetValue != null ? targetValue.Value : 0.0f));
      return true;
    }
    LogManager.LogError($"@策划 [计算多重值返回数量]{this.Self.ExcelID} 获取的传入值为null");
    return false;
  }
}
