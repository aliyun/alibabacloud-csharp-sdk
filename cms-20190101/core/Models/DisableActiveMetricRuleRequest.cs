// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DisableActiveMetricRuleRequest : TeaModel {
        /// <summary>
        /// <para>The name of the Alibaba Cloud service that supports one-click alert rules. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ecs: cloud server.</description></item>
        /// <item><description>rds: ApsaraDB RDS.</description></item>
        /// <item><description>slb: load balancing.</description></item>
        /// <item><description>redis_standard: open-source Redis standard architecture.</description></item>
        /// <item><description>redis_sharding: open-source Redis cluster architecture.</description></item>
        /// <item><description>redis_splitrw: open-source Redis read/write splitting architecture.</description></item>
        /// <item><description>mongodb: ApsaraDB for MongoDB (replica set).</description></item>
        /// <item><description>mongodb_sharding: ApsaraDB for MongoDB (sharded cluster).</description></item>
        /// <item><description>hbase: ApsaraDB for HBase.</description></item>
        /// <item><description>elasticsearch: Elasticsearch.</description></item>
        /// <item><description>opensearch: OpenSearch.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("Product")]
        [Validation(Required=false)]
        public string Product { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
