// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.IResurgenceAddHp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public interface IResurgenceAddHp
{
  int ResurgenceOnHpChange(BeUnit beUnit, IResurgenceData data);

  void OnResurgenceComplete(BeUnit beUnit, IResurgenceData data);

  void Stop(IResurgenceData data);

  // bool CheckHp(int value, IResurgenceData data) => value > data.LockHp;
  bool CheckHp(int value, IResurgenceData data);

  static void OnResurgence(BeUnit beUnit, ResurgenceState state)
  {
    if (!((Object) beUnit.beObject != (Object) null))
      return;
    beUnit.beObject.OnResurgence(state);
  }
}
