// Decompiled with JetBrains decompiler
// Type: Protos.RogueSquadInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RogueSquadInfoRequest : 
  IMessage<RogueSquadInfoRequest>,
  IMessage,
  IEquatable<RogueSquadInfoRequest>,
  IDeepCloneable<RogueSquadInfoRequest>
{
  private static readonly MessageParser<RogueSquadInfoRequest> _parser = new MessageParser<RogueSquadInfoRequest>((Func<RogueSquadInfoRequest>) (() => new RogueSquadInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;

  [DebuggerNonUserCode]
  public static MessageParser<RogueSquadInfoRequest> Parser => RogueSquadInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[149];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RogueSquadInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RogueSquadInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public RogueSquadInfoRequest(RogueSquadInfoRequest other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RogueSquadInfoRequest Clone() => new RogueSquadInfoRequest(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RogueSquadInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(RogueSquadInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.LevelID != 0)
      hashCode ^= this.LevelID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LevelID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LevelID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RogueSquadInfoRequest other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.LevelID = input.ReadInt32();
    }
  }
}
