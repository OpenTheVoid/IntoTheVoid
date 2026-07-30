// Decompiled with JetBrains decompiler
// Type: Protos.MatchTeamAddResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MatchTeamAddResponse : 
  IMessage<MatchTeamAddResponse>,
  IMessage,
  IEquatable<MatchTeamAddResponse>,
  IDeepCloneable<MatchTeamAddResponse>
{
  private static readonly MessageParser<MatchTeamAddResponse> _parser = new MessageParser<MatchTeamAddResponse>((Func<MatchTeamAddResponse>) (() => new MatchTeamAddResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LevelFieldNumber = 1;
  private int level_;

  [DebuggerNonUserCode]
  public static MessageParser<MatchTeamAddResponse> Parser => MatchTeamAddResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MatchTeamAddResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MatchTeamAddResponse()
  {
  }

  [DebuggerNonUserCode]
  public MatchTeamAddResponse(MatchTeamAddResponse other)
    : this()
  {
    this.level_ = other.level_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MatchTeamAddResponse Clone() => new MatchTeamAddResponse(this);

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MatchTeamAddResponse);

  [DebuggerNonUserCode]
  public bool Equals(MatchTeamAddResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Level == other.Level && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Level != 0)
      hashCode ^= this.Level.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Level);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MatchTeamAddResponse other)
  {
    if (other == null)
      return;
    if (other.Level != 0)
      this.Level = other.Level;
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
        this.Level = input.ReadInt32();
    }
  }
}
