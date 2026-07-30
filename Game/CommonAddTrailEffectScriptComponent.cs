// Decompiled with JetBrains decompiler
// Type: CommonAddTrailEffectScriptComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Game;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using TrailsFX;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
public class CommonAddTrailEffectScriptComponent : CommonComponentBase
{
  public EffectLevel Level;
  public SharedPBeUnit AttachTarget;
  public SharedPFloat Time;
  public SharedPString Target;
  public TrailEffectType ScriptIndex;
  public SharedPBool Active;
  public SharedPInt IgnoreFirstFrames;
  public SharedPBool Continuous;
  public SharedPBool WorldPositionChange;
  public SharedPFloat MinDistance;
  public SharedPBool Smooth;
  public PositionChangeRelative RelativeTo;
  public SharedPGameObject RelativeGameObject;
  public SharedPBool ScreenPositionChange;
  public SharedPInt MinPixelDistance;
  public Camera Camera;
  public SharedPBool TimeInterval;
  public SharedPFloat Interval;
  public SharedPBool Collisions;
  public LayerMask LayerMask;
  public SharedPBool OrientToSurface;
  public SharedPFloat SurfaceOffset;
  public TrailStyle TrailEffect;
  public ColorSequence m_ColorSequence;
  public Texture2D Texture;
  public SharedPFloat CutOff;
  public SharedPGameObject LookTarget;
  public SharedPBool LookToCamera;
  public SharedPFloat NormalThreshold;
  public SharedPColor AdditiveTint;
  public SharedPFloat Separation;
  public SharedPFloat Intensity;
  public SharedPFloat Flash;
  public SharedPColor Color;
  public Gradient Palette;
  public SharedPFloat CycleDuration;
  public SharedPFloat Speed;
  public Gradient ColorOverTime;
  public SharedPFloat Duration;
  public SharedPInt MaxStepsPerFrame;
  public SharedPInt StepsBufferSize;
  public SharedPBool DrawBehind;
  public CullMode CullMode;
  public SharedPBool AutoClose;
  private List<TrailsFX.TrailEffect> scripts;
  private CoroutineHandle _handle;

  public override void EditorInit()
  {
    this.ScriptIndex = TrailEffectType.DashTrail;
    this.AttachTarget = SharedPBeUnit.Acquire();
    this.Time = SharedPFloat.Acquire();
    this.Target = SharedPString.Acquire();
    this.Active = SharedPBool.EditorAcquire(true);
    this.IgnoreFirstFrames = SharedPInt.Acquire();
    this.Continuous = SharedPBool.Acquire();
    this.WorldPositionChange = SharedPBool.EditorAcquire(true);
    this.MinDistance = SharedPFloat.EditorAcquire(0.05f);
    this.Smooth = SharedPBool.Acquire();
    this.Smooth.SetValue(true);
    this.RelativeTo = PositionChangeRelative.World;
    this.RelativeGameObject = SharedPGameObject.Acquire();
    this.ScreenPositionChange = SharedPBool.Acquire();
    this.MinPixelDistance = SharedPInt.Acquire();
    this.TimeInterval = SharedPBool.Acquire();
    this.Interval = SharedPFloat.Acquire();
    this.Collisions = SharedPBool.Acquire();
    this.OrientToSurface = SharedPBool.Acquire();
    this.SurfaceOffset = SharedPFloat.Acquire();
    this.TrailEffect = TrailStyle.Color;
    this.m_ColorSequence = ColorSequence.Fixed;
    this.CutOff = SharedPFloat.Acquire();
    this.LookTarget = SharedPGameObject.Acquire();
    this.LookToCamera = SharedPBool.Acquire();
    this.NormalThreshold = SharedPFloat.Acquire();
    this.AdditiveTint = SharedPColor.Acquire();
    this.Separation = SharedPFloat.Acquire();
    this.Intensity = SharedPFloat.Acquire();
    this.Flash = SharedPFloat.Acquire();
    this.Color = SharedPColor.Acquire();
    this.CycleDuration = SharedPFloat.Acquire();
    this.Speed = SharedPFloat.Acquire();
    this.Duration = SharedPFloat.EditorAcquire(0.1f);
    this.MaxStepsPerFrame = SharedPInt.EditorAcquire(10);
    this.StepsBufferSize = SharedPInt.EditorAcquire(25);
    this.DrawBehind = SharedPBool.EditorAcquire(true);
    this.CullMode = CullMode.Back;
  }

  public override void OnAwake(int uid)
  {
    this.AttachTarget?.SafeSetReferenceID(uid);
    this.Time?.SafeSetReferenceID(uid);
    this.Target?.SafeSetReferenceID(uid);
    this.Active?.SafeSetReferenceID(uid);
    this.IgnoreFirstFrames?.SafeSetReferenceID(uid);
    this.Continuous?.SafeSetReferenceID(uid);
    this.WorldPositionChange?.SafeSetReferenceID(uid);
    this.MinDistance?.SafeSetReferenceID(uid);
    this.Smooth?.SafeSetReferenceID(uid);
    this.RelativeGameObject?.SafeSetReferenceID(uid);
    this.ScreenPositionChange?.SafeSetReferenceID(uid);
    this.MinPixelDistance?.SafeSetReferenceID(uid);
    this.TimeInterval?.SafeSetReferenceID(uid);
    this.Interval?.SafeSetReferenceID(uid);
    this.Collisions?.SafeSetReferenceID(uid);
    this.OrientToSurface?.SafeSetReferenceID(uid);
    this.SurfaceOffset?.SafeSetReferenceID(uid);
    this.CutOff?.SafeSetReferenceID(uid);
    this.LookTarget?.SafeSetReferenceID(uid);
    this.LookToCamera?.SafeSetReferenceID(uid);
    this.NormalThreshold?.SafeSetReferenceID(uid);
    this.AdditiveTint?.SafeSetReferenceID(uid);
    this.Separation?.SafeSetReferenceID(uid);
    this.Intensity?.SafeSetReferenceID(uid);
    this.Flash?.SafeSetReferenceID(uid);
    this.Color?.SafeSetReferenceID(uid);
    this.CycleDuration?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.MaxStepsPerFrame?.SafeSetReferenceID(uid);
    this.StepsBufferSize?.SafeSetReferenceID(uid);
    this.DrawBehind?.SafeSetReferenceID(uid);
    this.AutoClose?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonAddTrailEffectScriptComponent effectScriptComponent = ReferencePool.Acquire<CommonAddTrailEffectScriptComponent>();
    effectScriptComponent.ScriptIndex = this.ScriptIndex;
    effectScriptComponent.AttachTarget = this.AttachTarget?.Copy();
    effectScriptComponent.Time = this.Time?.Copy();
    effectScriptComponent.Target = this.Target?.Copy();
    effectScriptComponent.Active = this.Active?.Copy();
    effectScriptComponent.IgnoreFirstFrames = this.IgnoreFirstFrames?.Copy();
    effectScriptComponent.Continuous = this.Continuous?.Copy();
    effectScriptComponent.WorldPositionChange = this.WorldPositionChange?.Copy();
    effectScriptComponent.MinDistance = this.MinDistance?.Copy();
    effectScriptComponent.Smooth = this.Smooth?.Copy();
    effectScriptComponent.RelativeTo = this.RelativeTo;
    effectScriptComponent.RelativeGameObject = this.RelativeGameObject?.Copy();
    effectScriptComponent.ScreenPositionChange = this.ScreenPositionChange?.Copy();
    effectScriptComponent.MinPixelDistance = this.MinPixelDistance?.Copy();
    effectScriptComponent.Camera = this.Camera;
    effectScriptComponent.TimeInterval = this.TimeInterval?.Copy();
    effectScriptComponent.Interval = this.Interval?.Copy();
    effectScriptComponent.Collisions = this.Collisions?.Copy();
    effectScriptComponent.LayerMask = this.LayerMask;
    effectScriptComponent.OrientToSurface = this.OrientToSurface?.Copy();
    effectScriptComponent.SurfaceOffset = this.SurfaceOffset?.Copy();
    effectScriptComponent.TrailEffect = this.TrailEffect;
    effectScriptComponent.m_ColorSequence = this.m_ColorSequence;
    effectScriptComponent.Texture = this.Texture;
    effectScriptComponent.CutOff = this.CutOff?.Copy();
    effectScriptComponent.LookTarget = this.LookTarget?.Copy();
    effectScriptComponent.LookToCamera = this.LookToCamera?.Copy();
    effectScriptComponent.NormalThreshold = this.NormalThreshold?.Copy();
    effectScriptComponent.AdditiveTint = this.AdditiveTint?.Copy();
    effectScriptComponent.Separation = this.Separation?.Copy();
    effectScriptComponent.Intensity = this.Intensity?.Copy();
    effectScriptComponent.Flash = this.Flash?.Copy();
    effectScriptComponent.Color = this.Color?.Copy();
    effectScriptComponent.Palette = this.Palette;
    effectScriptComponent.CycleDuration = this.CycleDuration?.Copy();
    effectScriptComponent.Speed = this.Speed?.Copy();
    effectScriptComponent.ColorOverTime = this.ColorOverTime;
    effectScriptComponent.Duration = this.Duration?.Copy();
    effectScriptComponent.MaxStepsPerFrame = this.MaxStepsPerFrame?.Copy();
    effectScriptComponent.StepsBufferSize = this.StepsBufferSize?.Copy();
    effectScriptComponent.DrawBehind = this.DrawBehind?.Copy();
    effectScriptComponent.CullMode = this.CullMode;
    effectScriptComponent.AutoClose = this.AutoClose?.Copy();
    effectScriptComponent.Level = this.Level;
    return (IComponent) effectScriptComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit attachTarget = this.AttachTarget;
    if (attachTarget != null)
      ((IReference) attachTarget).Release();
    SharedPFloat time = this.Time;
    if (time != null)
      ((IReference) time).Release();
    SharedPString target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPBool active = this.Active;
    if (active != null)
      ((IReference) active).Release();
    SharedPInt ignoreFirstFrames = this.IgnoreFirstFrames;
    if (ignoreFirstFrames != null)
      ((IReference) ignoreFirstFrames).Release();
    SharedPBool continuous = this.Continuous;
    if (continuous != null)
      ((IReference) continuous).Release();
    SharedPGameObject relativeGameObject = this.RelativeGameObject;
    if (relativeGameObject != null)
      ((IReference) relativeGameObject).Release();
    SharedPBool worldPositionChange = this.WorldPositionChange;
    if (worldPositionChange != null)
      ((IReference) worldPositionChange).Release();
    SharedPFloat minDistance = this.MinDistance;
    if (minDistance != null)
      ((IReference) minDistance).Release();
    SharedPBool smooth = this.Smooth;
    if (smooth != null)
      ((IReference) smooth).Release();
    SharedPBool screenPositionChange = this.ScreenPositionChange;
    if (screenPositionChange != null)
      ((IReference) screenPositionChange).Release();
    SharedPInt minPixelDistance = this.MinPixelDistance;
    if (minPixelDistance != null)
      ((IReference) minPixelDistance).Release();
    SharedPBool timeInterval = this.TimeInterval;
    if (timeInterval != null)
      ((IReference) timeInterval).Release();
    SharedPFloat interval = this.Interval;
    if (interval != null)
      ((IReference) interval).Release();
    SharedPBool collisions = this.Collisions;
    if (collisions != null)
      ((IReference) collisions).Release();
    SharedPBool orientToSurface = this.OrientToSurface;
    if (orientToSurface != null)
      ((IReference) orientToSurface).Release();
    SharedPFloat surfaceOffset = this.SurfaceOffset;
    if (surfaceOffset != null)
      ((IReference) surfaceOffset).Release();
    SharedPFloat cutOff = this.CutOff;
    if (cutOff != null)
      ((IReference) cutOff).Release();
    SharedPGameObject lookTarget = this.LookTarget;
    if (lookTarget != null)
      ((IReference) lookTarget).Release();
    SharedPBool lookToCamera = this.LookToCamera;
    if (lookToCamera != null)
      ((IReference) lookToCamera).Release();
    SharedPFloat normalThreshold = this.NormalThreshold;
    if (normalThreshold != null)
      ((IReference) normalThreshold).Release();
    SharedPColor additiveTint = this.AdditiveTint;
    if (additiveTint != null)
      ((IReference) additiveTint).Release();
    SharedPFloat separation = this.Separation;
    if (separation != null)
      ((IReference) separation).Release();
    SharedPFloat intensity = this.Intensity;
    if (intensity != null)
      ((IReference) intensity).Release();
    SharedPFloat flash = this.Flash;
    if (flash != null)
      ((IReference) flash).Release();
    SharedPColor color = this.Color;
    if (color != null)
      ((IReference) color).Release();
    SharedPFloat cycleDuration = this.CycleDuration;
    if (cycleDuration != null)
      ((IReference) cycleDuration).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPInt maxStepsPerFrame = this.MaxStepsPerFrame;
    if (maxStepsPerFrame != null)
      ((IReference) maxStepsPerFrame).Release();
    SharedPInt stepsBufferSize = this.StepsBufferSize;
    if (stepsBufferSize != null)
      ((IReference) stepsBufferSize).Release();
    SharedPBool drawBehind = this.DrawBehind;
    if (drawBehind != null)
      ((IReference) drawBehind).Release();
    SharedPBool autoClose = this.AutoClose;
    if (autoClose == null)
      return;
    ((IReference) autoClose).Release();
  }

  public override bool OnEnter()
  {
    GameSettingData settingDataUser = Singleton<GameSettingManager>.instance?.settingDataUser;
    if (settingDataUser?.GameSettingGamePlay != null && (settingDataUser.GameSettingGamePlay.HideSelfEffect && this.Caster.IsLocalPlayer() || settingDataUser.GameSettingGamePlay.HideOtherPlayerEffect && this.Caster.IsNetworkedPlayer()))
      return false;
    if (QualityManager.EffectLevel < this.Level)
      return true;
    if (this.scripts == null)
      this.scripts = IPool<TrailsFX.TrailEffect>.Get();
    this.scripts.Clear();
    List<GameObject> targets = IPool<GameObject>.Get();
    if (this.TryGetTargets(ref targets))
    {
      foreach (GameObject target in targets)
      {
        if (!((UnityEngine.Object) target == (UnityEngine.Object) null))
          this.AddTrailEffect(target);
      }
      this.DelayCloseScripts();
    }
    IPool<GameObject>.Release(targets);
    return true;
  }

  public override bool OnExit()
  {
    SharedPBool autoClose = this.AutoClose;
    if ((autoClose != null ? (autoClose.Value ? 1 : 0) : 0) != 0)
    {
      this.CloseScripts();
      Timing.KillCoroutines(this._handle);
    }
    if (this.scripts != null)
    {
      IPool<TrailsFX.TrailEffect>.Release(this.scripts);
      this.scripts = (List<TrailsFX.TrailEffect>) null;
    }
    return true;
  }

  private bool TryGetTargets(ref List<GameObject> targets)
  {
    BeUnit beUnit = this.AttachTarget?.GetValue();
    if ((UnityEngine.Object) beUnit?.beObject == (UnityEngine.Object) null)
      return false;
    if (this.Target == null)
    {
      LogManager.LogError($"@策划 {this.OwnerExcelID}：[通用挂载TrailEffect脚本] 子物体名字为null");
      return false;
    }
    string[] strArray = this.Target?.GetValue().Split('|', StringSplitOptions.None);
    if (strArray.Length == 1 && strArray[0] == "")
    {
      Transform transform1 = beUnit.beObject.transform.Find("ModelSlot");
      if ((UnityEngine.Object) transform1 == (UnityEngine.Object) null)
      {
        LogManager.LogError($"@策划 [通用挂载TrailEffect脚本]：{this.OwnerExcelID}单位下没找到ModelSlot");
        return false;
      }
      foreach (Transform transform2 in transform1)
        targets.Add(transform2.gameObject);
    }
    else
    {
      foreach (string pointName in strArray)
      {
        GameObject pointObjByName = beUnit.beObject.GetPointObjByName(pointName, true);
        if ((UnityEngine.Object) pointObjByName == (UnityEngine.Object) null)
          LogManager.LogError($"@策划 {this.OwnerExcelID} [通用挂载TrailEffect脚本] 创建拖影失败 {beUnit.beObject.name}下未找到挂点{pointName}");
        else
          targets.Add(pointObjByName);
      }
    }
    return targets.Count != 0;
  }

  private void AddTrailEffect(GameObject target)
  {
    TrailsFX.TrailEffect[] cachedComponents = GameObjectExtensions.GetCachedComponents<TrailsFX.TrailEffect>(target);
    if (cachedComponents.Length < 3)
      return;
    int index = (int) (this.ScriptIndex - 1);
    if (index < 0)
      return;
    TrailsFX.TrailEffect trailEffect1 = cachedComponents[index];
    trailEffect1.target = target.transform;
    TrailsFX.TrailEffect trailEffect2 = trailEffect1;
    SharedPBool active = this.Active;
    int num1 = active != null ? (active.GetValue() ? 1 : 0) : 1;
    trailEffect2.active = num1 != 0;
    TrailsFX.TrailEffect trailEffect3 = trailEffect1;
    SharedPInt ignoreFirstFrames = this.IgnoreFirstFrames;
    int num2 = ignoreFirstFrames != null ? ignoreFirstFrames.GetValue() : 0;
    trailEffect3.ignoreFrames = num2;
    TrailsFX.TrailEffect trailEffect4 = trailEffect1;
    SharedPBool continuous = this.Continuous;
    int num3 = continuous != null ? (continuous.GetValue() ? 1 : 0) : 0;
    trailEffect4.continuous = num3 != 0;
    TrailsFX.TrailEffect trailEffect5 = trailEffect1;
    SharedPBool worldPositionChange = this.WorldPositionChange;
    int num4 = worldPositionChange != null ? (worldPositionChange.GetValue() ? 1 : 0) : 1;
    trailEffect5.checkWorldPosition = num4 != 0;
    TrailsFX.TrailEffect trailEffect6 = trailEffect1;
    SharedPFloat minDistance = this.MinDistance;
    double num5 = minDistance != null ? (double) minDistance.GetValue() : 0.05000000074505806;
    trailEffect6.minDistance = (float) num5;
    TrailsFX.TrailEffect trailEffect7 = trailEffect1;
    SharedPBool smooth = this.Smooth;
    int num6 = smooth != null ? (smooth.GetValue() ? 1 : 0) : 1;
    trailEffect7.smooth = num6 != 0;
    trailEffect1.worldPositionRelativeOption = this.RelativeTo;
    trailEffect1.worldPositionRelativeTransform = this.RelativeGameObject?.GetValue()?.transform;
    TrailsFX.TrailEffect trailEffect8 = trailEffect1;
    SharedPBool screenPositionChange = this.ScreenPositionChange;
    int num7 = screenPositionChange != null ? (screenPositionChange.GetValue() ? 1 : 0) : 0;
    trailEffect8.checkScreenPosition = num7 != 0;
    TrailsFX.TrailEffect trailEffect9 = trailEffect1;
    SharedPInt minPixelDistance = this.MinPixelDistance;
    int num8 = minPixelDistance != null ? minPixelDistance.GetValue() : 0;
    trailEffect9.minPixelDistance = num8;
    trailEffect1.cam = this.Camera;
    TrailsFX.TrailEffect trailEffect10 = trailEffect1;
    SharedPBool timeInterval = this.TimeInterval;
    int num9 = timeInterval != null ? (timeInterval.GetValue() ? 1 : 0) : 0;
    trailEffect10.checkTime = num9 != 0;
    TrailsFX.TrailEffect trailEffect11 = trailEffect1;
    SharedPFloat interval = this.Interval;
    double num10 = interval != null ? (double) interval.GetValue() : 0.0;
    trailEffect11.timeInterval = (float) num10;
    TrailsFX.TrailEffect trailEffect12 = trailEffect1;
    SharedPBool collisions = this.Collisions;
    int num11 = collisions != null ? (collisions.GetValue() ? 1 : 0) : 0;
    trailEffect12.checkCollisions = num11 != 0;
    trailEffect1.collisionLayerMask = this.LayerMask;
    TrailsFX.TrailEffect trailEffect13 = trailEffect1;
    SharedPBool orientToSurface = this.OrientToSurface;
    int num12 = orientToSurface != null ? (orientToSurface.GetValue() ? 1 : 0) : 0;
    trailEffect13.orientToSurface = num12 != 0;
    TrailsFX.TrailEffect trailEffect14 = trailEffect1;
    SharedPFloat surfaceOffset = this.SurfaceOffset;
    double num13 = surfaceOffset != null ? (double) surfaceOffset.GetValue() : 0.0;
    trailEffect14.surfaceOffset = (float) num13;
    trailEffect1.effect = this.TrailEffect;
    trailEffect1.colorSequence = this.m_ColorSequence;
    trailEffect1.texture = this.Texture;
    TrailsFX.TrailEffect trailEffect15 = trailEffect1;
    SharedPFloat cutOff = this.CutOff;
    double num14 = cutOff != null ? (double) cutOff.GetValue() : 0.5;
    trailEffect15.textureCutOff = (float) num14;
    trailEffect1.lookTarget = this.LookTarget?.GetValue()?.transform;
    TrailsFX.TrailEffect trailEffect16 = trailEffect1;
    SharedPBool lookToCamera = this.LookToCamera;
    int num15 = lookToCamera != null ? (lookToCamera.GetValue() ? 1 : 0) : 1;
    trailEffect16.lookToCamera = num15 != 0;
    TrailsFX.TrailEffect trailEffect17 = trailEffect1;
    SharedPFloat normalThreshold = this.NormalThreshold;
    double num16 = normalThreshold != null ? (double) normalThreshold.GetValue() : 0.30000001192092896;
    trailEffect17.normalThreshold = (float) num16;
    TrailsFX.TrailEffect trailEffect18 = trailEffect1;
    SharedPColor additiveTint = this.AdditiveTint;
    UnityEngine.Color color1 = additiveTint != null ? additiveTint.GetValue() : UnityEngine.Color.black;
    trailEffect18.trailTint = color1;
    TrailsFX.TrailEffect trailEffect19 = trailEffect1;
    SharedPFloat separation = this.Separation;
    double num17 = separation != null ? (double) separation.GetValue() : 0.10000000149011612;
    trailEffect19.laserBandWidth = (float) num17;
    TrailsFX.TrailEffect trailEffect20 = trailEffect1;
    SharedPFloat intensity = this.Intensity;
    double num18 = intensity != null ? (double) intensity.GetValue() : 20.0;
    trailEffect20.laserIntensity = (float) num18;
    TrailsFX.TrailEffect trailEffect21 = trailEffect1;
    SharedPFloat flash = this.Flash;
    double num19 = flash != null ? (double) flash.GetValue() : 0.20000000298023224;
    trailEffect21.laserFlash = (float) num19;
    TrailsFX.TrailEffect trailEffect22 = trailEffect1;
    SharedPColor color2 = this.Color;
    UnityEngine.Color color3 = color2 != null ? color2.GetValue() : UnityEngine.Color.black;
    trailEffect22.color = color3;
    trailEffect1.colorStartPalette = this.Palette;
    TrailsFX.TrailEffect trailEffect23 = trailEffect1;
    SharedPFloat cycleDuration = this.CycleDuration;
    double num20 = cycleDuration != null ? (double) cycleDuration.GetValue() : 0.0;
    trailEffect23.colorCycleDuration = (float) num20;
    TrailsFX.TrailEffect trailEffect24 = trailEffect1;
    SharedPFloat speed = this.Speed;
    double num21 = speed != null ? (double) speed.GetValue() : 0.0;
    trailEffect24.pingPongSpeed = (float) num21;
    trailEffect1.colorOverTime = this.ColorOverTime;
    TrailsFX.TrailEffect trailEffect25 = trailEffect1;
    SharedPFloat duration = this.Duration;
    double num22 = duration != null ? (double) duration.GetValue() : 0.10000000149011612;
    trailEffect25.duration = (float) num22;
    TrailsFX.TrailEffect trailEffect26 = trailEffect1;
    SharedPInt maxStepsPerFrame = this.MaxStepsPerFrame;
    int num23 = maxStepsPerFrame != null ? maxStepsPerFrame.GetValue() : 5;
    trailEffect26.maxStepsPerFrame = num23;
    TrailsFX.TrailEffect trailEffect27 = trailEffect1;
    SharedPInt stepsBufferSize = this.StepsBufferSize;
    int num24 = stepsBufferSize != null ? stepsBufferSize.GetValue() : 30;
    trailEffect27.stepsBufferSize = num24;
    TrailsFX.TrailEffect trailEffect28 = trailEffect1;
    SharedPBool drawBehind = this.DrawBehind;
    int num25 = drawBehind != null ? (drawBehind.GetValue() ? 1 : 0) : 0;
    trailEffect28.drawBehind = num25 != 0;
    trailEffect1.cullMode = this.CullMode;
    trailEffect1.enabled = true;
    this.scripts.Add(trailEffect1);
  }

  private void DelayCloseScripts()
  {
    SharedPFloat time = this.Time;
    float num = time != null ? time.GetValue() : 0.0f;
    if ((double) num <= 0.0)
      return;
    this._handle = Timing.CallDelayed(num / 1000f, new Action(this.CloseScripts));
  }

  private void CloseScripts()
  {
    if (this.scripts == null)
      return;
    foreach (Behaviour script in this.scripts)
      script.enabled = false;
  }
}
