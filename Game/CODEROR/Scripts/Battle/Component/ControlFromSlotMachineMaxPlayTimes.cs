// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromSlotMachineMaxPlayTimes
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.Lua;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromSlotMachineMaxPlayTimes : ControlFrom<int>
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override ControlFrom<int> Copy()
  {
    return (ControlFrom<int>) ReferencePool.Acquire<ControlFromSlotMachineMaxPlayTimes>();
  }

  public override void Clear()
  {
  }

  public override void Init()
  {
  }

  public override bool TryGetValue(out int value)
  {
    value = LuaCSharpBridgeUtil.GetSlotMachineMaxPlayTimes();
    return true;
  }
}
