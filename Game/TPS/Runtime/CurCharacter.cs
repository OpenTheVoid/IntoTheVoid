// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CurCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CurCharacter : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public PointType pointType;

  public void SafeSetReferenceID(int uid)
  {
  }

  public ITarget Copy()
  {
    CurCharacter curCharacter = ReferencePool.Acquire<CurCharacter>();
    curCharacter.pointType = this.pointType;
    return (ITarget) curCharacter;
  }

  public void Clear()
  {
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref GameObject targetGameObject)
  {
    beUnit = (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
    ref Vector3 local = ref pos;
    BeUnit beUnit1 = beUnit;
    Vector3 vector3 = beUnit1 != null ? beUnit1.beObject.GetPointPos(this.pointType) : Vector3.positiveInfinity;
    local = vector3;
    return true;
  }

  public void EditorInit()
  {
  }
}
