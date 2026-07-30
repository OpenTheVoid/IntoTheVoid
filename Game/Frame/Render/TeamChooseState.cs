// Decompiled with JetBrains decompiler
// Type: Frame.Render.TeamChooseState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace Frame.Render;

public class TeamChooseState(RenderStateType renderType) : StateBase(renderType)
{
  public override void OnEnter()
  {
    RenderMachineMgr.SetPrefabLightMapData(RenderStateType.TeamChooseState);
    Singleton<UICameraManager>.instance.d3Camera.fieldOfView = 60f;
    Singleton<URPRenderManager>.instance.RealtimeDepthFeatureEnable(true);
    this.SetMainCameraState(0, 0, false);
  }

  public override void OnExit()
  {
  }

  public override bool CanExit() => !GameEntry.Lua.WindowIsOpen(LuaWindowConfig.TeamChooseWindow);
}
