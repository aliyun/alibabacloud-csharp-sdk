// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribeRestoreJobs2Request : TeaModel {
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
        /// <para>The key-value pairs in the query filter.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<DescribeRestoreJobs2RequestFilters> Filters { get; set; }
        public class DescribeRestoreJobs2RequestFilters : TeaModel {
            /// <summary>
            /// <para>The key in the query filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>RegionId</b>: The region ID.</description></item>
            /// <item><description><b>PlanId</b>: Instance ID of the backup plan.</description></item>
            /// <item><description><b>JobId</b>: Instance ID of the backup job.</description></item>
            /// <item><description><b>VaultId</b>: Instance ID of the backup vault.</description></item>
            /// <item><description><b>InstanceId</b>: Instance ID of the ECS instance.</description></item>
            /// <item><description><b>Bucket</b>: The name of the OSS bucket.</description></item>
            /// <item><description><b>FileSystemId</b>: Instance ID of the file system.</description></item>
            /// <item><description><b>Status</b>: The status of the job.</description></item>
            /// <item><description><b>CompleteTime</b>: The completion time of the job.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>VaultId</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The matching operator. Default value: IN. This parameter specifies the matching operator for the key and value in the filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>EQUAL</b>: Equal to.</description></item>
            /// <item><description><b>NOT_EQUAL</b>: Not equal to.</description></item>
            /// <item><description><b>GREATER_THAN</b>: Greater than.</description></item>
            /// <item><description><b>GREATER_THAN_OR_EQUAL</b>: Greater than or equal to.</description></item>
            /// <item><description><b>LESS_THAN</b>: Less than.</description></item>
            /// <item><description><b>LESS_THAN_OR_EQUAL</b>: Less than or equal to.</description></item>
            /// <item><description><b>BETWEEN</b>: Between. The value is a JSON array in the <c>[lower bound, upper bound]</c> format.</description></item>
            /// <item><description><b>IN</b>: In. The value is an array.</description></item>
            /// </list>
            /// <remarks>
            /// <para>When you use <b>CompleteTime</b> as the key, the IN operator is not supported.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The values to match in the query filter.</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Minimum value: 1. Maximum value: 99. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The type of the restore job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ECS_FILE</b>: Restores data to ECS files.</description></item>
        /// <item><description><b>OSS</b>: Restores data to Alibaba Cloud OSS.</description></item>
        /// <item><description><b>NAS</b>: Restores data to Alibaba Cloud NAS.</description></item>
        /// <item><description><b>COMMON_FILE_SYSTEM</b>: Restores data to Cloud Paralleled File System (CPFS) by using an agent.</description></item>
        /// <item><description><b>OTS_TABLE</b>: Restores data to Alibaba Cloud Tablestore.</description></item>
        /// <item><description><b>UDM_ECS_ROLLBACK</b>: Restores data to an Alibaba Cloud ECS instance.</description></item>
        /// <item><description><b>CPFS</b>: Restores data to CPFS without using an agent.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ECS_FILE</para>
        /// </summary>
        [NameInMap("RestoreType")]
        [Validation(Required=false)]
        public string RestoreType { get; set; }

    }

}
