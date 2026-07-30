// Decompiled with JetBrains decompiler
// Type: Frame.Render.JustPanelState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace Frame.Render;

public class JustPanelState(RenderStateType renderType) : StateBase(renderType)
{
  public override void OnEnter()
  {
    Singleton<UICameraManager>.instance.ExitBattle();
    Singleton<UICameraManager>.instance.RestoreCtrlCamera();
  }
}
