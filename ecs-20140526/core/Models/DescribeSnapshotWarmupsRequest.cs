// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DescribeSnapshotWarmupsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries per page in a paging query. Maximum value: 100. </para>
        /// <para>Default value: </para>
        /// <list type="bullet">
        /// <item><description>If you do not specify a value in the Settings or the specified value is less than 10, the default value is 10. </description></item>
        /// <item><description>If the specified value in the Settings is greater than 100, the default value is 100.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The query token. Set the value to the <c>NextToken</c> value returned from the previous API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the <a href="https://www.alibabacloud.com/help/en/ecs/developer-reference/api-ecs-2014-05-26-describeregions">DescribeRegions</a> operation to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The IDs of the snapshots. The array length ranges from 1 to 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;s-bp67acfmxazb4p****&quot;]</para>
        /// </summary>
        [NameInMap("SnapshotId")]
        [Validation(Required=false)]
        public List<string> SnapshotId { get; set; }

        /// <summary>
        /// <para>The prefetch status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Enabling: The prefetch is being enabled.</description></item>
        /// <item><description>Progressing: The prefetch is in progress.</description></item>
        /// <item><description>Enabled: The prefetch is completed.</description></item>
        /// <item><description>Disabling: The prefetch is being disabled.</description></item>
        /// <item><description>Disabled: The prefetch is disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The IDs of the zones. The array length ranges from 1 to 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;cn-hangzhou-h&quot;]</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public List<string> ZoneId { get; set; }

    }

}
