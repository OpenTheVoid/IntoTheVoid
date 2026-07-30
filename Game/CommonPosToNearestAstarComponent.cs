// Decompiled with JetBrains decompiler
// Type: CommonPosToNearestAstarComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonPosToNearestAstarComponent : CommonComponentBase
{
  public SharedPVector3 OriginPos;
  public SharedPBool inFly;
  public SharedPVector3 AstarPos;

  public override void EditorInit()
  {
    this.OriginPos = SharedPVector3.Acquire();
    this.inFly = SharedPBool.Acquire();
    this.AstarPos = SharedPVector3.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    if (this.OriginPos == null)
      LogManager.LogError("[CommonPosToNearestAstartComponent]=>OriginPos is null");
    else if (this.AstarPos == null)
    {
      LogManager.LogError("[CommonPosToNearestAstarComponent]=> AstarPos is null");
    }
    else
    {
      SharedPBool inFly = this.inFly;
      bool isFly = inFly != null && inFly.GetValue(uid);
      Vector3 origin = this.OriginPos.GetValue(uid).AstarPosFixed(isFly);
      this.AstarPos.SetValue(uid, origin);
      RaycastHit hitInfo;
      if (isFly || !Physics.Raycast(new Ray(origin, Vector3.down), out hitInfo, 0.5f, 1 << LayerManager.MovingPlatform))
        return;
      this.AstarPos.SetValue(uid, hitInfo.point);
    }
  }

  public override bool OnExit() => true;
}
