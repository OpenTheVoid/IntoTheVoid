// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GetAllEnemyFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GetAllEnemyFunc : 
  IFindNextTarget,
  IDynamicParams<IFindNextTarget>,
  IDynamicReference,
  IDynamicCopy<IFindNextTarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBool containCharacter;

  public IEnumerable<Transform> GetNextTarget(BeUnit self, BeUnitCampRelation camp)
  {
    SharedPBool containCharacter = this.containCharacter;
    if ((containCharacter != null ? (containCharacter.Value ? 1 : 0) : 0) != 0)
      yield return Singleton<CharacterManager>.GetInstance().Character.beObject.GetNormalPointGameObject().transform;
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.instance.GetAllUnit();
    if (allUnit != null)
    {
      foreach (EnemyUnit other in Util.RandomSort<EnemyUnit>(allUnit))
      {
        if (other != null && !other.Invalid() && (camp == BeUnitCampRelation.None || BeUnitCampUtility.CheckCampRelation(self, (BeUnit) other, camp)))
          yield return other.beObject.GetNormalPointGameObject().transform;
      }
    }
  }

  public void SafeSetReferenceID(int uid) => this.containCharacter?.SafeSetReferenceID(uid);

  public IFindNextTarget Copy()
  {
    GetAllEnemyFunc getAllEnemyFunc = ReferencePool.Acquire<GetAllEnemyFunc>();
    getAllEnemyFunc.containCharacter = this.containCharacter?.Copy();
    return (IFindNextTarget) getAllEnemyFunc;
  }

  public void Clear()
  {
    SharedPBool containCharacter = this.containCharacter;
    if (containCharacter == null)
      return;
    ((IReference) containCharacter).Release();
  }

  public void EditorInit()
  {
  }
}
