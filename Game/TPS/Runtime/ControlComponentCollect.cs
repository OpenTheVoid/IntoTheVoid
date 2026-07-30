// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ControlComponentCollect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTimed;

#nullable disable
namespace TPS.RunTime;

public class ControlComponentCollect
{
  private Dictionary<string, SkillControlComponent[]> _logicComponentDicts;
  private Dictionary<string, SkillControlComponent[]> _sfxComponentDicts;

  public Dictionary<string, SkillControlComponent[]> LogicComponentDicts
  {
    get => this._logicComponentDicts;
  }

  public Dictionary<string, SkillControlComponent[]> SfxComponentDicts => this._sfxComponentDicts;

  public void initLogicComponent()
  {
    this._logicComponentDicts = new Dictionary<string, SkillControlComponent[]>();
    this._logicComponentDicts.Clear();
    this._logicComponentDicts["跳帧"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new JumpFrame()
    };
    this._logicComponentDicts["屏蔽辅助瞄准"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new AimAssistSwitch()
    };
    this._logicComponentDicts["换弹"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new ReloadBullet()
    };
    this._logicComponentDicts["扣除子弹"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new WeaponSkillSpendCost()
    };
    this._logicComponentDicts["忽略攻速"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new ShootIgnoreAtkSpeed()
    };
    this._logicComponentDicts["设置角色锁轴"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new LockCharaPosition()
    };
    this._logicComponentDicts["屏蔽角色移动输入"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new BlockInputMove()
    };
    this._logicComponentDicts["屏蔽角色旋转输入"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new BlockInputRotate()
    };
    this._logicComponentDicts["屏蔽右摇杆输入"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new BlockInputCamera()
    };
    this._logicComponentDicts["子弹时间"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new BulletTimer()
    };
    this._logicComponentDicts["锁定镜头旋转"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new LockCameraRotate()
    };
    this._logicComponentDicts["设置镜头旋转倍率"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SetCameraRotateRatio()
    };
    this._logicComponentDicts["忽略镜头碰撞层级"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SetCameraCollisionLayerMasK()
    };
    this._logicComponentDicts["派发此技能开始事件"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new ExecuteSkillStartEvent()
    };
    this._logicComponentDicts["设置FootIK开关"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SetFookIkEnable()
    };
    this._logicComponentDicts["设置动画状态"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SetAnimState()
    };
    this._logicComponentDicts["设置IK"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new LogicIKSetting()
    };
    this._logicComponentDicts["设置LookAt"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new LookAt()
    };
    this._logicComponentDicts["八向相机动画"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new Move8DirCameraAnimation()
    };
    this._logicComponentDicts["屏蔽角色跳跃"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new BlockInputJump()
    };
    this._logicComponentDicts["技能屏蔽"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SkillBlock()
    };
    this._logicComponentDicts["技能打断"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SkillStop()
    };
    this._logicComponentDicts["技能被打断"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SkillInterrupted()
    };
    this._logicComponentDicts["技能屏蔽脚步声"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SkillBlockFootStepAudio()
    };
    this._logicComponentDicts["刷新AimIkPoint"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new SkillRefreshAimIkPoint()
    };
    this._logicComponentDicts["视效"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new LogicVFXComponent()
    };
    this._logicComponentDicts["停止技能"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new StopSkill()
    };
    this._logicComponentDicts["开启CD"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new StartCoolDown()
    };
    this._logicComponentDicts["强制向前最大输入"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new ForwardMaxInputComponent()
    };
  }

  public void initSfxComponent()
  {
    this._sfxComponentDicts = new Dictionary<string, SkillControlComponent[]>();
    this._sfxComponentDicts.Clear();
    this._sfxComponentDicts["播放音效"] = new SkillControlComponent[1]
    {
      (SkillControlComponent) new PlayAudio()
    };
  }
}
