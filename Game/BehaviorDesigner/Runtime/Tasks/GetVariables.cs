// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetVariables
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("获取SharedIntList 值")]
[TaskCategory("A* Movement")]
public class GetVariables : Action
{
  public SharedIntList IntList2Value0;
  public SharedIntList IntList2Value1;
  public SharedIntList IntList2Value2;
  public SharedIntList IntList2Value3;
  public SharedIntList IntList2Value4;
  public SharedIntList IntList2Value5;
  public SharedIntList IntList2Value6;
  public SharedIntList IntList2Value7;
  public SharedIntList IntList2Value8;
  public SharedIntList IntList2Value9;
  public SharedInt VariableIndex;
  public SharedInt R_Size;
  public SharedInt index1;
  public SharedInt R_Value;

  public override void OnStart()
  {
    List<int> intList = (List<int>) null;
    switch (this.VariableIndex.Value)
    {
      case 0:
        intList = this.IntList2Value0.Value;
        break;
      case 1:
        intList = this.IntList2Value1.Value;
        break;
      case 2:
        intList = this.IntList2Value2.Value;
        break;
      case 3:
        intList = this.IntList2Value3.Value;
        break;
      case 4:
        intList = this.IntList2Value4.Value;
        break;
      case 5:
        intList = this.IntList2Value5.Value;
        break;
      case 6:
        intList = this.IntList2Value6.Value;
        break;
      case 7:
        intList = this.IntList2Value7.Value;
        break;
      case 8:
        intList = this.IntList2Value8.Value;
        break;
      case 9:
        intList = this.IntList2Value9.Value;
        break;
    }
    if (intList == null)
    {
      LogManager.LogError($"{this.gameObject.name} 行为树 GetVariables index1 {this.VariableIndex.Value} 非法");
    }
    else
    {
      this.R_Size.SetValue((object) intList.Count);
      if (this.index1.Value > intList.Count)
      {
        LogManager.LogError($"{this.gameObject.name} 行为树 GetVariables index1 {this.index1.Value} 大于 IntList2Value.count {intList.Count}");
      }
      else
      {
        this.R_Value.SetValue((object) intList[this.index1.Value]);
        base.OnStart();
      }
    }
  }

  public override TaskStatus OnUpdate() => TaskStatus.Success;

  public override void OnReset() => base.OnReset();
}
