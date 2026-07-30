// Decompiled with JetBrains decompiler
// Type: Protos.AchievementData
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

public sealed class AchievementData : 
  IMessage<AchievementData>,
  IMessage,
  IEquatable<AchievementData>,
  IDeepCloneable<AchievementData>
{
  private static readonly MessageParser<AchievementData> _parser = new MessageParser<AchievementData>((Func<AchievementData>) (() => new AchievementData()));
  private UnknownFieldSet _unknownFields;
  public const int MainAchievementIDFieldNumber = 1;
  private int mainAchievementID_;
  public const int StatusFieldNumber = 2;
  private AchievementStatus status_;
  public const int SubAchievementsFieldNumber = 3;
  private static readonly FieldCodec<SubAchievementData> _repeated_subAchievements_codec = FieldCodec.ForMessage<SubAchievementData>(26U, SubAchievementData.Parser);
  private readonly RepeatedField<SubAchievementData> subAchievements_ = new RepeatedField<SubAchievementData>();

  [DebuggerNonUserCode]
  public static MessageParser<AchievementData> Parser => AchievementData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AchievementData.Descriptor;
  }

  [DebuggerNonUserCode]
  public AchievementData()
  {
  }

  [DebuggerNonUserCode]
  public AchievementData(AchievementData other)
    : this()
  {
    this.mainAchievementID_ = other.mainAchievementID_;
    this.status_ = other.status_;
    this.subAchievements_ = other.subAchievements_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AchievementData Clone() => new AchievementData(this);

  [DebuggerNonUserCode]
  public int MainAchievementID
  {
    get => this.mainAchievementID_;
    set => this.mainAchievementID_ = value;
  }

  [DebuggerNonUserCode]
  public AchievementStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SubAchievementData> SubAchievements => this.subAchievements_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AchievementData);

  [DebuggerNonUserCode]
  public bool Equals(AchievementData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MainAchievementID == other.MainAchievementID && this.Status == other.Status && this.subAchievements_.Equals(other.subAchievements_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.MainAchievementID != 0)
      num ^= this.MainAchievementID.GetHashCode();
    if (this.Status != AchievementStatus.Unachieved)
      num ^= this.Status.GetHashCode();
    int hashCode = num ^ this.subAchievements_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MainAchievementID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MainAchievementID);
    }
    if (this.Status != AchievementStatus.Unachieved)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Status);
    }
    this.subAchievements_.WriteTo(output, AchievementData._repeated_subAchievements_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.MainAchievementID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.MainAchievementID);
    if (this.Status != AchievementStatus.Unachieved)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Status);
    int size = num + this.subAchievements_.CalculateSize(AchievementData._repeated_subAchievements_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AchievementData other)
  {
    if (other == null)
      return;
    if (other.MainAchievementID != 0)
      this.MainAchievementID = other.MainAchievementID;
    if (other.Status != AchievementStatus.Unachieved)
      this.Status = other.Status;
    this.subAchievements_.Add((IEnumerable<SubAchievementData>) other.subAchievements_);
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
          this.MainAchievementID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Status = (AchievementStatus) input.ReadEnum();
          continue;
        case 26:
          this.subAchievements_.AddEntriesFrom(input, AchievementData._repeated_subAchievements_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
