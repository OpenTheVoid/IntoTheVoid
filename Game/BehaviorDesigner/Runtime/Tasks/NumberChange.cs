// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.NumberChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("NumberChange")]
[TaskDescription("类型转化")]
public class NumberChange : Action
{
  public NumberChange.ChangeType Type;
  public SharedInt Value1 = (SharedInt) 0;
  public SharedFloat Value2 = (SharedFloat) 0.0f;

  public override void OnStart()
  {
    switch (this.Type)
    {
      case NumberChange.ChangeType.Int2Float:
        this.Value1.Value = (int) this.Value2.Value;
        break;
      case NumberChange.ChangeType.Float2Int:
        this.Value2.Value = (float) this.Value1.Value;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    base.OnStart();
  }

  public override void OnReset() => base.OnReset();

  public enum ChangeType
  {
    Int2Float,
    Float2Int,
  }
}
