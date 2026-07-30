// Decompiled with JetBrains decompiler
// Type: Frame.Render.CraftState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace Frame.Render;

public class CraftState(RenderStateType renderType) : StateBase(renderType)
{
  public override void OnEnter()
  {
    Singleton<URPRenderManager>.GetInstance().CustomCharacterVFXEnable(true);
  }

  public override void OnExit()
  {
    Singleton<URPRenderManager>.GetInstance().CustomCharacterVFXEnable(false);
  }
}
