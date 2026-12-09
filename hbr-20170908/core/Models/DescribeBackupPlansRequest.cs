// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribeBackupPlansRequest : TeaModel {
        /// <summary>
        /// <para>The edition type. Valid values: BASIC and STANDARD. Default value: STANDARD.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STANDARD</para>
        /// </summary>
        [NameInMap("Edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>The query filters.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<DescribeBackupPlansRequestFilters> Filters { get; set; }
        public class DescribeBackupPlansRequestFilters : TeaModel {
            /// <summary>
            /// <para>The key of the query filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>regionId</b>: The region ID.</description></item>
            /// <item><description><b>planId</b>: The plan ID.</description></item>
            /// <item><description><b>sourceType</b>: The backup source type.</description></item>
            /// <item><description><b>vaultId</b>: The vault ID.</description></item>
            /// <item><description><b>instanceName</b>: The instance name.</description></item>
            /// <item><description><b>instanceId</b>: The instance ID.</description></item>
            /// <item><description><b>planName</b>: The plan name.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>vaultId</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The values to match in the query filter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;v-*********************&quot;]</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The number of the page to return. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Minimum value: 1. Maximum value: 99. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The data source type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ECS_FILE</b>: ECS files.</description></item>
        /// <item><description><b>OSS</b>: Alibaba Cloud OSS.</description></item>
        /// <item><description><b>NAS</b>: Alibaba Cloud NAS.</description></item>
        /// <item><description><b>OTS</b>: Alibaba Cloud Tablestore.</description></item>
        /// <item><description><b>UDM_ECS</b>: Alibaba Cloud ECS instances.</description></item>
        /// <item><description><b>SYNC</b>: Data synchronization.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ECS_FILE</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

    }

}
