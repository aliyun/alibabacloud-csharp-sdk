// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ShardingPolicy : TeaModel {
        /// <summary>
        /// <para>The enablement status. Default value: true. If you set the value to false, the shardingPolicy feature is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The effective period of the query. The value is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1764659409</para>
        /// </summary>
        [NameInMap("queryActiveTime")]
        [Validation(Required=false)]
        public long? QueryActiveTime { get; set; }

        /// <summary>
        /// <para>The ShardGroup configuration. The hash range of the entire Logstore is evenly split into multiple ShardGroups of the same size. The system calculates the first-level hash of the data to be written and writes the data to the corresponding ShardGroup.</para>
        /// </summary>
        [NameInMap("shardGroup")]
        [Validation(Required=false)]
        public ShardingPolicyShardGroup ShardGroup { get; set; }
        public class ShardingPolicyShardGroup : TeaModel {
            /// <summary>
            /// <para>The number of ShardGroups. The value must be a power of 2 and must be less than the number of shards. The value is typically in the range of 4 to 32.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("groupCount")]
            [Validation(Required=false)]
            public int? GroupCount { get; set; }

            /// <summary>
            /// <para>The keys used to calculate hashes. The keys are case-sensitive and order-sensitive. The keys must be unique.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("keys")]
            [Validation(Required=false)]
            public List<string> Keys { get; set; }

        }

        /// <summary>
        /// <para>The ShardHash configuration. This configuration is the second-level hash and is used to select a shard within a ShardGroup for writing.</para>
        /// </summary>
        [NameInMap("shardHash")]
        [Validation(Required=false)]
        public ShardingPolicyShardHash ShardHash { get; set; }
        public class ShardingPolicyShardHash : TeaModel {
            /// <summary>
            /// <para>The keys used to calculate hashes. The keys are case-sensitive and order-sensitive. The keys must be unique.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("keys")]
            [Validation(Required=false)]
            public List<string> Keys { get; set; }

            /// <summary>
            /// <para>The number of hash retries. If a write fails, the system switches to another hash value to retry the write. Valid values: 1, 2, and 4. The value 1 indicates no retry. The value 2 indicates a maximum of one retry. The value 4 indicates a maximum of three retries.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("maxHashCount")]
            [Validation(Required=false)]
            public int? MaxHashCount { get; set; }

        }

    }

}
