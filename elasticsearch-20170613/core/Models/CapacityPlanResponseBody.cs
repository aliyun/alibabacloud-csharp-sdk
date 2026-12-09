// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class CapacityPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E91B7129-A669-4D9D-A743-F90A0FF1F5EF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result of the request.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public CapacityPlanResponseBodyResult Result { get; set; }
        public class CapacityPlanResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The extended configuration information.</para>
            /// </summary>
            [NameInMap("ExtendConfigs")]
            [Validation(Required=false)]
            public List<CapacityPlanResponseBodyResultExtendConfigs> ExtendConfigs { get; set; }
            public class CapacityPlanResponseBodyResultExtendConfigs : TeaModel {
                /// <summary>
                /// <para>The configuration type. The only valid value is sharedDisk.</para>
                /// <remarks>
                /// <para>This extendConfigs property may appear when the planned instance type is Advanced Edition (advanced).</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>sharedDisk</para>
                /// </summary>
                [NameInMap("ConfigType")]
                [Validation(Required=false)]
                public string ConfigType { get; set; }

                /// <summary>
                /// <para>The disk size. Unit: GiB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2048</para>
                /// </summary>
                [NameInMap("Disk")]
                [Validation(Required=false)]
                public long? Disk { get; set; }

                /// <summary>
                /// <para>The disk type. The only valid value is CPFS_PREMIUM.</para>
                /// <remarks>
                /// <para>This extendConfigs property may appear when the planned instance type is Advanced Edition (advanced).</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>CPFS_PREMIUM</para>
                /// </summary>
                [NameInMap("DiskType")]
                [Validation(Required=false)]
                public string DiskType { get; set; }

            }

            /// <summary>
            /// <para>The edition type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>advanced: Advanced Edition.</description></item>
            /// <item><description>x-pack: Commercial Edition.</description></item>
            /// <item><description>community: Community Edition.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>advanced</para>
            /// </summary>
            [NameInMap("InstanceCategory")]
            [Validation(Required=false)]
            public string InstanceCategory { get; set; }

            /// <summary>
            /// <para>The node information.</para>
            /// </summary>
            [NameInMap("NodeConfigurations")]
            [Validation(Required=false)]
            public List<CapacityPlanResponseBodyResultNodeConfigurations> NodeConfigurations { get; set; }
            public class CapacityPlanResponseBodyResultNodeConfigurations : TeaModel {
                /// <summary>
                /// <para>The number of nodes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Amount")]
                [Validation(Required=false)]
                public long? Amount { get; set; }

                /// <summary>
                /// <para>The number of CPUs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Cpu")]
                [Validation(Required=false)]
                public long? Cpu { get; set; }

                /// <summary>
                /// <para>The disk size. Unit: GiB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("Disk")]
                [Validation(Required=false)]
                public long? Disk { get; set; }

                /// <summary>
                /// <para>The disk type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>cloud_essd: ESSD.</description></item>
                /// <item><description>cloud_ssd: standard SSD.</description></item>
                /// <item><description>cloud_efficiency: ultra disk.</description></item>
                /// <item><description>local_ssd: local SSD.</description></item>
                /// <item><description>local_efficiency: local ultra disk.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>cloud_ssd</para>
                /// </summary>
                [NameInMap("DiskType")]
                [Validation(Required=false)]
                public string DiskType { get; set; }

                /// <summary>
                /// <para>The memory size for the current node role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Memory")]
                [Validation(Required=false)]
                public long? Memory { get; set; }

                /// <summary>
                /// <para>The node type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>WORKER: data node.</description></item>
                /// <item><description>WORKER_WARM: warm node.</description></item>
                /// <item><description>MASTER: dedicated master node.</description></item>
                /// <item><description>KIBANA: Kibana node.</description></item>
                /// <item><description>COORDINATING: client node.</description></item>
                /// <item><description>ELASTIC_WORKER: elastic node.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>WORKER</para>
                /// </summary>
                [NameInMap("NodeType")]
                [Validation(Required=false)]
                public string NodeType { get; set; }

            }

            /// <summary>
            /// <para>The result calculated based on capacity planning. No default value is provided. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: indicates an oversized cluster, which means the number of data nodes calculated by capacity planning exceeds the threshold of 50.</description></item>
            /// <item><description>false: indicates that the number of data nodes calculated by capacity planning is 50 or less.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("OversizedCluster")]
            [Validation(Required=false)]
            public bool? OversizedCluster { get; set; }

        }

    }

}
