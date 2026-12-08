// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class Gym : TeaModel {
        /// <summary>
        /// <para>The list of recent gym action records in descending order of update time. This corresponds to InvokeGymAction. ListGyms omits the params and result fields of each action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;action&quot;:&quot;smoke&quot;,&quot;status&quot;:&quot;passed&quot;,&quot;triggerId&quot;:&quot;smoke-001&quot;}]</para>
        /// </summary>
        [NameInMap("actions")]
        [Validation(Required=false)]
        public List<GymAction> Actions { get; set; }

        /// <summary>
        /// <para>The gym assets. This field is returned only when includeAssets is set to true in GetGym. The prompt and skill bodies share a 1.5 MiB budget.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;prompts&quot;:[{&quot;assetId&quot;:&quot;prompt-system&quot;,&quot;name&quot;:&quot;system.md&quot;,&quot;targetId&quot;:&quot;prompts/system.md&quot;,&quot;content&quot;:&quot;请回答用户的问题。&quot;}],&quot;skills&quot;:[],&quot;truncated&quot;:false}</para>
        /// </summary>
        [NameInMap("assets")]
        [Validation(Required=false)]
        public GymAssets Assets { get; set; }
        public class GymAssets : TeaModel {
            /// <summary>
            /// <para>The prompt snapshot entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;assetId&quot;:&quot;prompt-system&quot;,&quot;name&quot;:&quot;system.md&quot;,&quot;targetId&quot;:&quot;prompts/system.md&quot;,&quot;content&quot;:&quot;请回答用户的问题。&quot;}]</para>
            /// </summary>
            [NameInMap("prompts")]
            [Validation(Required=false)]
            public List<GymAsset> Prompts { get; set; }

            /// <summary>
            /// <para>The skill snapshot entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;name&quot;:&quot;support&quot;,&quot;targetId&quot;:&quot;skills/support/SKILL.md&quot;,&quot;version&quot;:&quot;1.0.0&quot;}]</para>
            /// </summary>
            [NameInMap("skills")]
            [Validation(Required=false)]
            public List<GymAsset> Skills { get; set; }

            /// <summary>
            /// <para>Specifies whether the snapshot or returned asset content is truncated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("truncated")]
            [Validation(Required=false)]
            public bool? Truncated { get; set; }

        }

        /// <summary>
        /// <para>The type-specific extended configuration, merged by explicit subfields.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, object> Config { get; set; }

        /// <summary>
        /// <para>The time when the resource was created in ISO 8601 format. The original value is retained upon the first binding.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-30T08:45:00Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the gym, which can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Linux gym for the Q&amp;A bot</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The desired O&amp;M state. Valid values: active, draining, and disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("desiredState")]
        [Validation(Required=false)]
        public string DesiredState { get; set; }

        /// <summary>
        /// <para>The display name of the gym, which must be 1 to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Q&amp;A bot gym</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The gym ID, which is an immutable canonical lowercase UUIDv4 after creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440001</para>
        /// </summary>
        [NameInMap("gymId")]
        [Validation(Required=false)]
        public string GymId { get; set; }

        /// <summary>
        /// <para>The health diagnostic code. This value is an empty string when the gym is healthy and ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>missing_python</para>
        /// </summary>
        [NameInMap("healthCode")]
        [Validation(Required=false)]
        public string HealthCode { get; set; }

        /// <summary>
        /// <para>The time of the last heartbeat in ISO 8601 format. This field is omitted if the gym has not been registered for the first time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-30T08:45:00Z</para>
        /// </summary>
        [NameInMap("lastSeenAt")]
        [Validation(Required=false)]
        public string LastSeenAt { get; set; }

        /// <summary>
        /// <para>The maximum number of parallel items per run reported by the client gym.yaml file. This parameter is read-only. The value is 0 if the gym is not registered.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("maxConcurrency")]
        [Validation(Required=false)]
        public long? MaxConcurrency { get; set; }

        /// <summary>
        /// <para>The occupancy status. Valid values: idle, busy, and needs_restore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idle</para>
        /// </summary>
        [NameInMap("occupancy")]
        [Validation(Required=false)]
        public string Occupancy { get; set; }

        /// <summary>
        /// <para>The identifier of the entity that currently occupies the gym, such as a run ID. This value is an empty string when the gym is idle.</para>
        /// 
        /// <b>Example:</b>
        /// <para>run_9c314b73e1af55a0</para>
        /// </summary>
        [NameInMap("occupiedBy")]
        [Validation(Required=false)]
        public string OccupiedBy { get; set; }

        /// <summary>
        /// <para>The read-only runtime and observation information interpreted by the gym type, such as the client version, resource metrics, and in-flight execution progress reported by local_gym. Unreported fields are omitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;clientVersion&quot;:&quot;0.4.0&quot;,&quot;protocolVersion&quot;:&quot;v1&quot;,&quot;keyEnrolled&quot;:true}</para>
        /// </summary>
        [NameInMap("runtimeInfo")]
        [Validation(Required=false)]
        public Dictionary<string, object> RuntimeInfo { get; set; }

        /// <summary>
        /// <para>The running status. Valid values: pending, online, degraded, and offline. If the gym is online but fails self-checks, the status converges to degraded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>online</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The type of the gym. This parameter is immutable after creation. The current valid value is local_gym.</para>
        /// 
        /// <b>Example:</b>
        /// <para>local_gym</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The time when the resource was last updated in ISO 8601 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-30T08:45:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
