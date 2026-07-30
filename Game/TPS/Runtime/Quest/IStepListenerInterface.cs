// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.IStepListenerInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public interface IStepListenerInterface : IReference
{
  void Init(IStepInfo stepInfo, StepMonitorSht _data, StepAction listenerEvent);

  void RegisterEvent();

  void UnRegisterEvent();

  bool CheckParams(int val1, int val2, int val3, int val4, int val5);

  void ActionEvent(int val1, int val2, int val3, int val4, int val5);
}
