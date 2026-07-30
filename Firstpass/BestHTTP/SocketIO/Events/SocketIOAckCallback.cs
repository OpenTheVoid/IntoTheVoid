// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Events.SocketIOAckCallback
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.SocketIO.Events;

public delegate void SocketIOAckCallback(Socket socket, Packet packet, params object[] args);
