// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Event.LevelSequenceRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Event;

public class LevelSequenceRegister : MonoBehaviour
{
  [SerializeField]
  private int _indexIdentifier;

  public bool IsMatched(int identifier) => identifier == this._indexIdentifier;
}
