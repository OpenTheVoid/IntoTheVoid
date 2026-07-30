// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.CustomData.IEvaluationStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;

#nullable disable
namespace BehaviorDesigner.Runtime.CustomData;

public interface IEvaluationStrategy
{
  float GetValue(EvaluatorType evaType, Task task, ConsiderationData considertion);
}
