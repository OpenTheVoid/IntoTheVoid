// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BoundaryNotify
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Lua;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.RunTime;

public class BoundaryNotify : MonoBehaviour
{
  private LuaTable luaTable;
  private bool succeed;

  private void Start()
  {
    this.luaTable = LuaEnvironment.LuaEnv.NewTable();
    this.succeed = false;
  }

  private void OnDestroy()
  {
    this.luaTable = (LuaTable) null;
    this.succeed = false;
  }

  public void OnTriggerEnter(Collider other)
  {
    HurtBox component = other.GetComponent<HurtBox>();
    if ((Object) component == (Object) null || !(component.TryGetOwnerBeObject()?.beUnit is CharacterUnit beUnit) || beUnit.IsNetworkedPlayer())
      return;
    this.succeed = Singleton<TeamManager>.instance.TryDelayRespawn((float) GameConfigUtilities.BoundaryRespawn[1] / 1000f);
    if (!this.succeed)
      return;
    this.luaTable.Set<string, bool>("isShow", true);
    this.luaTable.Set<string, int>("langID", GameConfigUtilities.BoundaryRespawn[0]);
    this.luaTable.Set<string, int>("time", GameConfigUtilities.BoundaryRespawn[1]);
    GlobalEvent.DispatchEvent("OtherCountdownNotify", (object) this.luaTable);
  }

  public void OnTriggerExit(Collider other)
  {
    HurtBox component = other.GetComponent<HurtBox>();
    if ((Object) component == (Object) null || !(component.TryGetOwnerBeObject()?.beUnit is CharacterUnit beUnit) || beUnit.IsNetworkedPlayer() || !this.succeed)
      return;
    Singleton<TeamManager>.instance.CancelDelayRespawn();
    this.luaTable.Set<string, bool>("isShow", false);
    this.luaTable.Set<string, int>("langID", 0);
    this.luaTable.Set<string, int>("time", 0);
    GlobalEvent.DispatchEvent("OtherCountdownNotify", (object) this.luaTable);
  }
}
