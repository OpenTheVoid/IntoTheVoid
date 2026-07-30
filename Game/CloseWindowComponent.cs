// Decompiled with JetBrains decompiler
// Type: CloseWindowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CloseWindowComponent : EntityComponentBase
{
  public string m_WindowName;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    CloseWindowComponent closeWindowComponent = ReferencePool.Acquire<CloseWindowComponent>();
    closeWindowComponent.m_WindowName = this.m_WindowName;
    return (IComponent) closeWindowComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (string.IsNullOrEmpty(this.m_WindowName))
      return false;
    int winID;
    if (!LuaWindowConfig.GetWindowIDByName(this.m_WindowName, out winID))
    {
      LogManager.LogError("dont find window id by name=" + this.m_WindowName);
      return false;
    }
    GameEntry.Lua.CloseUIWindow(winID);
    return true;
  }

  public override bool OnExit() => true;
}
