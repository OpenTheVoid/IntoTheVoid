// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.CurCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public class CurCharacter : 
  ITargetObject,
  IDynamicParams<ITargetObject>,
  IDynamicReference,
  IDynamicCopy<ITargetObject>,
  IReference,
  IDynamicEditorInit
{
  public PointType pointType;

  public void SafeSetReferenceID(int uid)
  {
  }

  public ITargetObject Copy()
  {
    CurCharacter curCharacter = ReferencePool.Acquire<CurCharacter>();
    curCharacter.pointType = this.pointType;
    return (ITargetObject) curCharacter;
  }

  public void Clear()
  {
  }

  public bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
      if ((allCharacter == null ? 0 : (((IReadOnlyCollection<CharacterUnit>) allCharacter).Count > 0 ? 1 : 0)) != 0)
      {
        Vector3 position1 = entityUnit.beObject.transform.position;
        float num = float.MaxValue;
        for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allCharacter).Count; ++index)
        {
          if (!((Object) allCharacter[index].beObject == (Object) null))
          {
            Vector3 position2 = allCharacter[index].beObject.transform.position;
            float sqrMagnitude = (position2 - position1).sqrMagnitude;
            if ((double) sqrMagnitude < (double) num)
            {
              targetPos = position2;
              num = sqrMagnitude;
            }
          }
        }
      }
    }
    else
    {
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (character == null || (Object) character.beObject == (Object) null)
        return false;
      GameObject pointGameObject = character.beObject.GetPointGameObject(this.pointType);
      if ((Object) pointGameObject == (Object) null)
        return false;
      targetPos = pointGameObject.transform.position;
    }
    return true;
  }

  public void EditorInit()
  {
  }
}
