// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnableItemRef
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnableItemRef
{
  private string name;
  private string tag;
  private int id = -1;

  public string Name => this.name;

  public string Tag => this.tag;

  public int ID => this.id;

  public bool IsNamed => this.name != null;

  public bool IsTagged => this.tag != null;

  public bool IsID => this.id != -1;

  public bool IsValid
  {
    get
    {
      if (this.IsNamed)
        return !string.IsNullOrEmpty(this.name);
      return this.IsTagged ? !string.IsNullOrEmpty(this.tag) : this.id != -1;
    }
  }

  private SpawnableItemRef()
  {
  }

  public static SpawnableItemRef WithName(string spawnableName)
  {
    return new SpawnableItemRef() { name = spawnableName };
  }

  public static SpawnableItemRef WithTag(string spawnableTag)
  {
    return new SpawnableItemRef() { tag = spawnableTag };
  }

  public static SpawnableItemRef WithID(int spawnableID)
  {
    return new SpawnableItemRef() { id = spawnableID };
  }
}
