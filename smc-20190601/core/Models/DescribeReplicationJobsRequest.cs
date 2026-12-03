// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class DescribeReplicationJobsRequest : TeaModel {
        /// <summary>
        /// <para>The business status of the migration task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Preparing: Preparing.</description></item>
        /// <item><description>Syncing: Synchronizing.</description></item>
        /// <item><description>Processing: Processing.</description></item>
        /// <item><description>Cleaning: Cleaning.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Preparing</para>
        /// </summary>
        [NameInMap("BusinessStatus")]
        [Validation(Required=false)]
        public string BusinessStatus { get; set; }

        /// <summary>
        /// <para>The instance IDs.</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public List<string> InstanceId { get; set; }

        /// <summary>
        /// <para>The IDs of the migration tasks. Maximum value of N: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;j-bp19vlwm0tyigbmj****&quot;]</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public List<string> JobId { get; set; }

        /// <summary>
        /// <para>The type of the migration task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Server migration.</description></item>
        /// <item><description>1: Operating system migration.</description></item>
        /// <item><description>2: Cross-zone migration.</description></item>
        /// <item><description>3: VMware agentless migration.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public int? JobType { get; set; }

        /// <summary>
        /// <para>The name of the migration task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testMigrationTaskName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The page number of the migration task list in the returned result. Pages start from 1.</para>
        /// <para>Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The paging settings for the number of entries per page in a paged query. Maximum value: 50.</para>
        /// <para>Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the destination Alibaba Cloud region to which the migration source is migrated.</para>
        /// <para>For example, if you want to migrate a source server to the China (Hangzhou) region, set RegionId to <c>cn-hangzhou</c>. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the most recent region list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmw3ty5y7****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>The IDs of the migration sources. Maximum value of N: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;s-bp1e2fsl57knvuug****&quot;]</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public List<string> SourceId { get; set; }

        /// <summary>
        /// <para>The main status of the migration task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Ready: Not started.</description></item>
        /// <item><description>Running: Running.</description></item>
        /// <item><description>Stopped: Paused.</description></item>
        /// <item><description>InError: Error.</description></item>
        /// <item><description>Finished: Completed.</description></item>
        /// <item><description>Waiting: Waiting.</description></item>
        /// <item><description>Expired: Expired.</description></item>
        /// <item><description>Deleting: Deleting.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Ready</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tags that are added to Server Migration Center (SMC) resources.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<DescribeReplicationJobsRequestTag> Tag { get; set; }
        public class DescribeReplicationJobsRequestTag : TeaModel {
            /// <summary>
            /// <para>The key of the tag that is added to an SMC resource. Valid values of N: 1 to 20.</para>
            /// <para>The tag key can be an empty string. The tag key can be up to 64 characters in length and cannot contain http:// or https://.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value of the tag that is added to an SMC resource. Valid values of N: 1 to 20.</para>
            /// <para>The tag value can be an empty string. The tag value can be up to 64 characters in length and cannot contain http:// or https://.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
