// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PlayAudio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class PlayAudio : SkillControlComponent
{
  public int StaticResID;
  public int Index = -1;
  public int IndexUnitID;
  public int DynamicsID;
  public TPSData.PointType PointType = TPSData.PointType.chest;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter))
      return;
    BeUnit originalCreator = skillUnit.OriginalCreator;
    int beUnitID = originalCreator != null ? originalCreator.ExcelID : 16100038;
    if (this.IndexUnitID != 0)
      beUnitID = this.IndexUnitID;
    GameObject pointGameObject = originalCreator.beObject.GetPointGameObject(this.PointType);
    Singleton<AudioManager>.instance.PlayBeUnitVoice(this.StaticResID, beUnitID, pointGameObject, this.Index, dynamicsID: this.DynamicsID, beUnit: originalCreator);
  }

  private static IEnumerable GetAudioID()
  {
    ValueDropdownList<int> audioId = new ValueDropdownList<int>();
    foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
    {
      if (resourceSht.ResourceType == ResourceType.Audio)
        audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
    }
    return (IEnumerable) audioId;
  }
}
