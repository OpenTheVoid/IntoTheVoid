// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.AddHpImmediate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class AddHpImmediate : IResurgenceAddHp
{
  public int ResurgenceOnHpChange(BeUnit beUnit, IResurgenceData data)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit, "OnResurgenceStart");
    beUnit.Attr.AddValue(2, (float) data.LockHp);
    return data.LockHp;
  }

  public void OnResurgenceComplete(BeUnit beUnit, IResurgenceData data)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit, nameof (OnResurgenceComplete));
  }

  public void Stop(IResurgenceData data)
  {
  }

  public bool CheckHp(int value, IResurgenceData data) => value > data.LockHp;
}
