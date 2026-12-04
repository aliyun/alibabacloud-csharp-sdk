// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VoiceNavigator20180612.Models
{
    public class ListInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The array of instances.</para>
        /// </summary>
        [NameInMap("Instances")]
        [Validation(Required=false)]
        public List<ListInstancesResponseBodyInstances> Instances { get; set; }
        public class ListInstancesResponseBodyInstances : TeaModel {
            /// <summary>
            /// <para>The list of available operations for the instance.</para>
            /// </summary>
            [NameInMap("ApplicableOperations")]
            [Validation(Required=false)]
            public List<string> ApplicableOperations { get; set; }

            /// <summary>
            /// <para>The concurrency.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Concurrency")]
            [Validation(Required=false)]
            public long? Concurrency { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1658202465000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test instance</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dc437bba-5a25-4bbc-b4c2-f268864bebb5</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The configured concurrency upper limit for the navigation instance. The value equals the sum of the guaranteed concurrency, valid subscribed shared concurrency, and valid hybrid shared concurrency. This value does not represent the real-time remaining concurrency. If the upper-level concurrency configuration is insufficient to cover the configured guaranteed concurrency, this parameter returns -1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("MaxAvailableConcurrency")]
            [Validation(Required=false)]
            public long? MaxAvailableConcurrency { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1582266750353</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The operator.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("ModifyUserName")]
            [Validation(Required=false)]
            public string ModifyUserName { get; set; }

            /// <summary>
            /// <para>The name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test instance</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The JSON string of large language model service parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;agentId&quot;:&quot;1213503&quot;,&quot;isCCCAgent&quot;:&quot;true&quot;,&quot;agentKey&quot;:&quot;107e04a7519243eb83c9b549ea3b6829_p_ccc_public&quot;}</para>
            /// </summary>
            [NameInMap("NluServiceParamsJson")]
            [Validation(Required=false)]
            public string NluServiceParamsJson { get; set; }

            /// <summary>
            /// <para>The list of inbound numbers.</para>
            /// </summary>
            [NameInMap("Numbers")]
            [Validation(Required=false)]
            public List<string> Numbers { get; set; }

            /// <summary>
            /// <para>Specifies whether the navigation instance is allowed to use the subscribed shared concurrency of the associated Cloud Call Center instance. A value of true indicates that the navigation instance is allowed to use the shared concurrency. A value of false indicates that the navigation instance does not use the shared concurrency.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SharedConcurrencyEnabled")]
            [Validation(Required=false)]
            public bool? SharedConcurrencyEnabled { get; set; }

            /// <summary>
            /// <para>Specifies whether the navigation instance is allowed to use the hybrid billing shared concurrency. This parameter returns true only when the tenant uses the hybrid billing mode and both the associated Cloud Call Center instance and the navigation instance have hybrid sharing enabled. Otherwise, this parameter returns false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("SharedHybridConcurrencyEnabled")]
            [Validation(Required=false)]
            public bool? SharedHybridConcurrencyEnabled { get; set; }

            /// <summary>
            /// <para>The instance status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Published</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The instance ID. If UnionSource is set to CCC, this parameter indicates the ID of the Cloud Call Center instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zhyl</para>
            /// </summary>
            [NameInMap("UnionInstanceId")]
            [Validation(Required=false)]
            public string UnionInstanceId { get; set; }

            /// <summary>
            /// <para>The source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CCC: Cloud Call Center.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CCC</para>
            /// </summary>
            [NameInMap("UnionSource")]
            [Validation(Required=false)]
            public string UnionSource { get; set; }

        }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A8AED3C8-F57B-5D71-9A34-4A170287533F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
