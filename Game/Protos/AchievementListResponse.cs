// Decompiled with JetBrains decompiler
// Type: Protos.AchievementListResponse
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

public sealed class AchievementListResponse : 
  IMessage<AchievementListResponse>,
  IMessage,
  IEquatable<AchievementListResponse>,
  IDeepCloneable<AchievementListResponse>
{
  private static readonly MessageParser<AchievementListResponse> _parser = new MessageParser<AchievementListResponse>((Func<AchievementListResponse>) (() => new AchievementListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AchievementDataFieldNumber = 1;
  private static readonly FieldCodec<Protos.AchievementData> _repeated_achievementData_codec = FieldCodec.ForMessage<Protos.AchievementData>(10U, Protos.AchievementData.Parser);
  private readonly RepeatedField<Protos.AchievementData> achievementData_ = new RepeatedField<Protos.AchievementData>();

  [DebuggerNonUserCode]
  public static MessageParser<AchievementListResponse> Parser => AchievementListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AchievementListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AchievementListResponse()
  {
  }

  [DebuggerNonUserCode]
  public AchievementListResponse(AchievementListResponse other)
    : this()
  {
    this.achievementData_ = other.achievementData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AchievementListResponse Clone() => new AchievementListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.AchievementData> AchievementData => this.achievementData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AchievementListResponse);

  [DebuggerNonUserCode]
  public bool Equals(AchievementListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.achievementData_.Equals(other.achievementData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.achievementData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.achievementData_.WriteTo(output, AchievementListResponse._repeated_achievementData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.achievementData_.CalculateSize(AchievementListResponse._repeated_achievementData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AchievementListResponse other)
  {
    if (other == null)
      return;
    this.achievementData_.Add((IEnumerable<Protos.AchievementData>) other.achievementData_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.achievementData_.AddEntriesFrom(input, AchievementListResponse._repeated_achievementData_codec);
    }
  }
}
