// Decompiled with JetBrains decompiler
// Type: DirectoryWatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.IO;

#nullable disable
public class DirectoryWatcher
{
  public FileSystemWatcher watcher { get; private set; }

  public DirectoryWatcher(string dirPath, FileSystemEventHandler handler)
  {
    this.CreateWatch(dirPath, handler);
  }

  private void CreateWatch(string dirPath, FileSystemEventHandler handler)
  {
    if (!Directory.Exists(dirPath))
      return;
    this.watcher = new FileSystemWatcher();
    this.watcher.IncludeSubdirectories = true;
    this.watcher.Path = dirPath;
    this.watcher.NotifyFilter = NotifyFilters.LastWrite;
    this.watcher.Filter = "*.lua.txt";
    this.watcher.Changed += handler;
    this.watcher.EnableRaisingEvents = true;
    this.watcher.InternalBufferSize = 10240;
  }
}
