// Decompiled with JetBrains decompiler
// Type: CommonShowOrHideChildGameObjectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;

#nullable disable
public class CommonShowOrHideChildGameObjectComponent : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPString GameObjectName;
  public SharedPBool Show;
  public SharedPBool SkinEnable;
  public SharedPBool IsOnlyLocal;

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.GameObjectName = SharedPString.Acquire();
    this.Show = SharedPBool.Acquire();
    this.SkinEnable = SharedPBool.Acquire();
    this.IsOnlyLocal = SharedPBool.Acquire();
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
    if (this.TargetBeUnit == null)
    {
      LogManager.LogError($"[显示隐藏子物体]组件 id:{context?.ExcelID} 目标不存在!!");
    }
    else
    {
      BeUnit beUnit = this.TargetBeUnit.GetValue(uid);
      if (beUnit != null)
      {
        int num = (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null ? 1 : 0;
      }
      BeObject beObject = beUnit?.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      SharedPBool isOnlyLocal = this.IsOnlyLocal;
      if ((isOnlyLocal != null ? (isOnlyLocal.GetValue(uid) ? 1 : 0) : 0) != 0 && !beObject.beUnit.IsLocalPlayer())
        return;
      string[] strArray = (this.GameObjectName?.GetValue(uid) ?? "").Split('|', StringSplitOptions.None);
      SharedPBool show = this.Show;
      bool active = show != null && show.GetValue(uid);
      SharedPBool skinEnable = this.SkinEnable;
      bool flag = skinEnable != null && skinEnable.GetValue(uid);
      foreach (string pointName in strArray)
      {
        if (flag)
          beObject.SetPointSkinEnableByName(pointName, active);
        else
          beObject.SetPointActiveByName(pointName, active);
      }
    }
  }

  public override bool OnExit() => true;
}
