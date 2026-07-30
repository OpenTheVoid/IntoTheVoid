// Decompiled with JetBrains decompiler
// Type: Protos.GMAddGuildPointResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GMAddGuildPointResponse : 
  IMessage<GMAddGuildPointResponse>,
  IMessage,
  IEquatable<GMAddGuildPointResponse>,
  IDeepCloneable<GMAddGuildPointResponse>
{
  private static readonly MessageParser<GMAddGuildPointResponse> _parser = new MessageParser<GMAddGuildPointResponse>((Func<GMAddGuildPointResponse>) (() => new GMAddGuildPointResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PointFieldNumber = 1;
  private int point_;

  [DebuggerNonUserCode]
  public static MessageParser<GMAddGuildPointResponse> Parser => GMAddGuildPointResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[49];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GMAddGuildPointResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GMAddGuildPointResponse()
  {
  }

  [DebuggerNonUserCode]
  public GMAddGuildPointResponse(GMAddGuildPointResponse other)
    : this()
  {
    this.point_ = other.point_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GMAddGuildPointResponse Clone() => new GMAddGuildPointResponse(this);

  [DebuggerNonUserCode]
  public int Point
  {
    get => this.point_;
    set => this.point_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GMAddGuildPointResponse);

  [DebuggerNonUserCode]
  public bool Equals(GMAddGuildPointResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Point == other.Point && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Point != 0)
      hashCode ^= this.Point.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Point != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Point);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Point != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Point);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GMAddGuildPointResponse other)
  {
    if (other == null)
      return;
    if (other.Point != 0)
      this.Point = other.Point;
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
        this.Point = input.ReadInt32();
    }
  }
}
