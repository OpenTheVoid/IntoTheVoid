// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Event.LevelSequenceAnimatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Event;

public class LevelSequenceAnimatorComponent : MonoBehaviour
{
  [SerializeField]
  private int _indexIdentifier;

  private void Start()
  {
    LevelSequenceRegister[] objectsOfType = Object.FindObjectsOfType<LevelSequenceRegister>();
    if (objectsOfType == null)
      return;
    foreach (LevelSequenceRegister sequenceRegister in objectsOfType)
    {
      if (sequenceRegister.IsMatched(this._indexIdentifier))
      {
        Animator component = sequenceRegister.GetComponent<Animator>();
        if ((bool) (Object) component)
          component.enabled = true;
      }
    }
  }
}
