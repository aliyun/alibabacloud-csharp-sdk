// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alikafka20190916.Models
{
    public class EnableAutoTopicCreationRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alikafka_post-cn-v0h1fgs2****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>Only the following three values are supported:</para>
        /// <list type="bullet">
        /// <item><description>enable: Enables automatic automatic creation.</description></item>
        /// <item><description>disable: Disables automatic automatic creation.</description></item>
        /// <item><description>updatePartition: Modifies the number of automatically created partitions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enable</para>
        /// </summary>
        [NameInMap("Operate")]
        [Validation(Required=false)]
        public string Operate { get; set; }

        /// <summary>
        /// <para>The default number of partitions for automatically created topics.</para>
        /// <remarks>
        /// <para> Specify this parameter only when Operate is set to updatePartition or UpdatePartition is set to true.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("PartitionNum")]
        [Validation(Required=false)]
        public long? PartitionNum { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Specifies whether to modify the number of partitions for automatic creation.</para>
        /// <remarks>
        /// <para> If this parameter is set to true, the Operate parameter must be set to updatePartition or left empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UpdatePartition")]
        [Validation(Required=false)]
        public bool? UpdatePartition { get; set; }

    }

}
