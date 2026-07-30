// Decompiled with JetBrains decompiler
// Type: Protos.LevelBeginResponse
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

public sealed class LevelBeginResponse : 
  IMessage<LevelBeginResponse>,
  IMessage,
  IEquatable<LevelBeginResponse>,
  IDeepCloneable<LevelBeginResponse>
{
  private static readonly MessageParser<LevelBeginResponse> _parser = new MessageParser<LevelBeginResponse>((Func<LevelBeginResponse>) (() => new LevelBeginResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;
  public const int InteractionDropListFieldNumber = 2;
  private static readonly MapField<int, EnemyDropInfo>.Codec _map_interactionDropList_codec = new MapField<int, EnemyDropInfo>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<EnemyDropInfo>(18U, EnemyDropInfo.Parser), 18U);
  private readonly MapField<int, EnemyDropInfo> interactionDropList_ = new MapField<int, EnemyDropInfo>();
  public const int BoostDataFieldNumber = 3;
  private static readonly FieldCodec<BoostType> _repeated_boostData_codec = FieldCodec.ForMessage<BoostType>(26U, BoostType.Parser);
  private readonly RepeatedField<BoostType> boostData_ = new RepeatedField<BoostType>();
  public const int StalkerWeightFieldNumber = 4;
  private float stalkerWeight_;

  [DebuggerNonUserCode]
  public static MessageParser<LevelBeginResponse> Parser => LevelBeginResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LevelBeginResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LevelBeginResponse()
  {
  }

  [DebuggerNonUserCode]
  public LevelBeginResponse(LevelBeginResponse other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this.interactionDropList_ = other.interactionDropList_.Clone();
    this.boostData_ = other.boostData_.Clone();
    this.stalkerWeight_ = other.stalkerWeight_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LevelBeginResponse Clone() => new LevelBeginResponse(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, EnemyDropInfo> InteractionDropList => this.interactionDropList_;

  [DebuggerNonUserCode]
  public RepeatedField<BoostType> BoostData => this.boostData_;

  [DebuggerNonUserCode]
  public float StalkerWeight
  {
    get => this.stalkerWeight_;
    set => this.stalkerWeight_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LevelBeginResponse);

  [DebuggerNonUserCode]
  public bool Equals(LevelBeginResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && this.InteractionDropList.Equals(other.InteractionDropList) && this.boostData_.Equals(other.boostData_) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.StalkerWeight, other.StalkerWeight) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.LevelID != 0)
      num ^= this.LevelID.GetHashCode();
    int hashCode = num ^ this.InteractionDropList.GetHashCode() ^ this.boostData_.GetHashCode();
    if ((double) this.StalkerWeight != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.StalkerWeight);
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
    this.interactionDropList_.WriteTo(output, LevelBeginResponse._map_interactionDropList_codec);
    this.boostData_.WriteTo(output, LevelBeginResponse._repeated_boostData_codec);
    if ((double) this.StalkerWeight != 0.0)
    {
      output.WriteRawTag((byte) 37);
      output.WriteFloat(this.StalkerWeight);
    }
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
    int size = num + this.interactionDropList_.CalculateSize(LevelBeginResponse._map_interactionDropList_codec) + this.boostData_.CalculateSize(LevelBeginResponse._repeated_boostData_codec);
    if ((double) this.StalkerWeight != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LevelBeginResponse other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    this.interactionDropList_.Add((IDictionary<int, EnemyDropInfo>) other.interactionDropList_);
    this.boostData_.Add((IEnumerable<BoostType>) other.boostData_);
    if ((double) other.StalkerWeight != 0.0)
      this.StalkerWeight = other.StalkerWeight;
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
          this.interactionDropList_.AddEntriesFrom(input, LevelBeginResponse._map_interactionDropList_codec);
          continue;
        case 26:
          this.boostData_.AddEntriesFrom(input, LevelBeginResponse._repeated_boostData_codec);
          continue;
        case 37:
          this.StalkerWeight = input.ReadFloat();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
