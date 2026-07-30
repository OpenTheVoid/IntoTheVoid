// Decompiled with JetBrains decompiler
// Type: Protos.LevelResourceResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LevelResourceResponse : 
  IMessage<LevelResourceResponse>,
  IMessage,
  IEquatable<LevelResourceResponse>,
  IDeepCloneable<LevelResourceResponse>
{
  private static readonly MessageParser<LevelResourceResponse> _parser = new MessageParser<LevelResourceResponse>((Func<LevelResourceResponse>) (() => new LevelResourceResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;
  public const int LevelResInfosFieldNumber = 2;
  private static readonly FieldCodec<SingleRoomResource> _repeated_levelResInfos_codec = FieldCodec.ForMessage<SingleRoomResource>(18U, SingleRoomResource.Parser);
  private readonly RepeatedField<SingleRoomResource> levelResInfos_ = new RepeatedField<SingleRoomResource>();

  [DebuggerNonUserCode]
  public static MessageParser<LevelResourceResponse> Parser => LevelResourceResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LevelResourceResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LevelResourceResponse()
  {
  }

  [DebuggerNonUserCode]
  public LevelResourceResponse(LevelResourceResponse other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this.levelResInfos_ = other.levelResInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LevelResourceResponse Clone() => new LevelResourceResponse(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SingleRoomResource> LevelResInfos => this.levelResInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LevelResourceResponse);

  [DebuggerNonUserCode]
  public bool Equals(LevelResourceResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && this.levelResInfos_.Equals(other.levelResInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.LevelID != 0)
      num ^= this.LevelID.GetHashCode();
    int hashCode = num ^ this.levelResInfos_.GetHashCode();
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
    this.levelResInfos_.WriteTo(output, LevelResourceResponse._repeated_levelResInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.LevelID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    int size = num + this.levelResInfos_.CalculateSize(LevelResourceResponse._repeated_levelResInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LevelResourceResponse other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    this.levelResInfos_.Add((IEnumerable<SingleRoomResource>) other.levelResInfos_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.LevelID = input.ReadInt32();
          continue;
        case 18:
          this.levelResInfos_.AddEntriesFrom(input, LevelResourceResponse._repeated_levelResInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
