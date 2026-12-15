// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class MergeShardRequest : TeaModel {
        /// <summary>
        /// <para>The number of shards to merge. Valid values: 2 to 16. The merge operation starts from the specified shard and merges the specified number of consecutive adjacent read/write shards. If the preceding conditions are not met, an error is reported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("shardCount")]
        [Validation(Required=false)]
        public int? ShardCount { get; set; }

    }

}
