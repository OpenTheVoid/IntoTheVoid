// Decompiled with JetBrains decompiler
// Type: Protos.V2BattlePassTagPushResponse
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

public sealed class V2BattlePassTagPushResponse : 
  IMessage<V2BattlePassTagPushResponse>,
  IMessage,
  IEquatable<V2BattlePassTagPushResponse>,
  IDeepCloneable<V2BattlePassTagPushResponse>
{
  private static readonly MessageParser<V2BattlePassTagPushResponse> _parser = new MessageParser<V2BattlePassTagPushResponse>((Func<V2BattlePassTagPushResponse>) (() => new V2BattlePassTagPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BPNormalTagsFieldNumber = 1;
  private static readonly MapField<string, int>.Codec _map_bPNormalTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<string, int> bPNormalTags_ = new MapField<string, int>();
  public const int BPWeeklyTagsFieldNumber = 2;
  private static readonly MapField<string, int>.Codec _map_bPWeeklyTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<string, int> bPWeeklyTags_ = new MapField<string, int>();
  public const int BPChallengeTagsFieldNumber = 3;
  private static readonly MapField<string, int>.Codec _map_bPChallengeTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<string, int> bPChallengeTags_ = new MapField<string, int>();

  [DebuggerNonUserCode]
  public static MessageParser<V2BattlePassTagPushResponse> Parser
  {
    get => V2BattlePassTagPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[26];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => V2BattlePassTagPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public V2BattlePassTagPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public V2BattlePassTagPushResponse(V2BattlePassTagPushResponse other)
    : this()
  {
    this.bPNormalTags_ = other.bPNormalTags_.Clone();
    this.bPWeeklyTags_ = other.bPWeeklyTags_.Clone();
    this.bPChallengeTags_ = other.bPChallengeTags_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public V2BattlePassTagPushResponse Clone() => new V2BattlePassTagPushResponse(this);

  [DebuggerNonUserCode]
  public MapField<string, int> BPNormalTags => this.bPNormalTags_;

  [DebuggerNonUserCode]
  public MapField<string, int> BPWeeklyTags => this.bPWeeklyTags_;

  [DebuggerNonUserCode]
  public MapField<string, int> BPChallengeTags => this.bPChallengeTags_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as V2BattlePassTagPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(V2BattlePassTagPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.BPNormalTags.Equals(other.BPNormalTags) && this.BPWeeklyTags.Equals(other.BPWeeklyTags) && this.BPChallengeTags.Equals(other.BPChallengeTags) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.BPNormalTags.GetHashCode() ^ this.BPWeeklyTags.GetHashCode() ^ this.BPChallengeTags.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.bPNormalTags_.WriteTo(output, V2BattlePassTagPushResponse._map_bPNormalTags_codec);
    this.bPWeeklyTags_.WriteTo(output, V2BattlePassTagPushResponse._map_bPWeeklyTags_codec);
    this.bPChallengeTags_.WriteTo(output, V2BattlePassTagPushResponse._map_bPChallengeTags_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.bPNormalTags_.CalculateSize(V2BattlePassTagPushResponse._map_bPNormalTags_codec) + this.bPWeeklyTags_.CalculateSize(V2BattlePassTagPushResponse._map_bPWeeklyTags_codec) + this.bPChallengeTags_.CalculateSize(V2BattlePassTagPushResponse._map_bPChallengeTags_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(V2BattlePassTagPushResponse other)
  {
    if (other == null)
      return;
    this.bPNormalTags_.Add((IDictionary<string, int>) other.bPNormalTags_);
    this.bPWeeklyTags_.Add((IDictionary<string, int>) other.bPWeeklyTags_);
    this.bPChallengeTags_.Add((IDictionary<string, int>) other.bPChallengeTags_);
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
        case 10:
          this.bPNormalTags_.AddEntriesFrom(input, V2BattlePassTagPushResponse._map_bPNormalTags_codec);
          continue;
        case 18:
          this.bPWeeklyTags_.AddEntriesFrom(input, V2BattlePassTagPushResponse._map_bPWeeklyTags_codec);
          continue;
        case 26:
          this.bPChallengeTags_.AddEntriesFrom(input, V2BattlePassTagPushResponse._map_bPChallengeTags_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
