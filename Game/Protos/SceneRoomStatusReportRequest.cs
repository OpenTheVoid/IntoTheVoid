// Decompiled with JetBrains decompiler
// Type: Protos.SceneRoomStatusReportRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneRoomStatusReportRequest : 
  IMessage<SceneRoomStatusReportRequest>,
  IMessage,
  IEquatable<SceneRoomStatusReportRequest>,
  IDeepCloneable<SceneRoomStatusReportRequest>
{
  private static readonly MessageParser<SceneRoomStatusReportRequest> _parser = new MessageParser<SceneRoomStatusReportRequest>((Func<SceneRoomStatusReportRequest>) (() => new SceneRoomStatusReportRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerStatusFieldNumber = 1;
  private SceneRoomPlayerStatus playerStatus_;

  [DebuggerNonUserCode]
  public static MessageParser<SceneRoomStatusReportRequest> Parser
  {
    get => SceneRoomStatusReportRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[81];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneRoomStatusReportRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneRoomStatusReportRequest()
  {
  }

  [DebuggerNonUserCode]
  public SceneRoomStatusReportRequest(SceneRoomStatusReportRequest other)
    : this()
  {
    this.playerStatus_ = other.playerStatus_ != null ? other.playerStatus_.Clone() : (SceneRoomPlayerStatus) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneRoomStatusReportRequest Clone() => new SceneRoomStatusReportRequest(this);

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatus PlayerStatus
  {
    get => this.playerStatus_;
    set => this.playerStatus_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneRoomStatusReportRequest);

  [DebuggerNonUserCode]
  public bool Equals(SceneRoomStatusReportRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.PlayerStatus, (object) other.PlayerStatus) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.playerStatus_ != null)
      hashCode ^= this.PlayerStatus.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.playerStatus_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.PlayerStatus);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.playerStatus_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PlayerStatus);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneRoomStatusReportRequest other)
  {
    if (other == null)
      return;
    if (other.playerStatus_ != null)
    {
      if (this.playerStatus_ == null)
        this.PlayerStatus = new SceneRoomPlayerStatus();
      this.PlayerStatus.MergeFrom(other.PlayerStatus);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.playerStatus_ == null)
          this.PlayerStatus = new SceneRoomPlayerStatus();
        input.ReadMessage((IMessage) this.PlayerStatus);
      }
    }
  }
}
