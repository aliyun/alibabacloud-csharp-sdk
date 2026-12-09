// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribeBackupJobs2Request : TeaModel {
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
        public List<DescribeBackupJobs2RequestFilters> Filters { get; set; }
        public class DescribeBackupJobs2RequestFilters : TeaModel {
            /// <summary>
            /// <para>The key in the query filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>RegionId</b>: The region ID.</description></item>
            /// <item><description><b>PlanId</b>: The backup plan ID.</description></item>
            /// <item><description><b>JobId</b>: The backup job ID.</description></item>
            /// <item><description><b>VaultId</b>: The vault ID.</description></item>
            /// <item><description><b>InstanceId</b>: The ECS instance ID.</description></item>
            /// <item><description><b>Bucket</b>: The OSS bucket name.</description></item>
            /// <item><description><b>FileSystemId</b>: The file system ID.</description></item>
            /// <item><description><b>Status</b>: The job status.</description></item>
            /// <item><description><b>CreatedTime</b>: The start time of the job.</description></item>
            /// <item><description><b>CompleteTime</b>: The end time of the job.</description></item>
            /// <item><description><b>InstanceName</b>: The Tablestore instance name.</description></item>
            /// <item><description><b>BackupType</b>: The backup job type. This parameter is required only when SourceType is set to COMMON_NAS.</description></item>
            /// <item><description><b>ParentId</b>: The ID of the parent job. This parameter is required when you query subtasks. For example, when SourceType is set to UDM_ECS_DISK, you must specify the ID of a UDM_ECS job.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>VaultId</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The matching mode. Default value: IN. This parameter specifies the matching operator for the key and value in the filter. Valid values:</para>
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
            /// <para>The values of the query filter.</para>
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
        /// <para>The sort direction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ASCEND</b>: Ascending order.</description></item>
        /// <item><description><b>DESCEND</b>: Descending order. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DESCEND</para>
        /// </summary>
        [NameInMap("SortDirection")]
        [Validation(Required=false)]
        public string SortDirection { get; set; }

        /// <summary>
        /// <para>The data source type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ECS_FILE</b>: ECS File Backup.</description></item>
        /// <item><description><b>OSS</b>: Alibaba Cloud OSS.</description></item>
        /// <item><description><b>NAS</b>: Alibaba Cloud NAS.</description></item>
        /// <item><description><b>OTS</b>: Alibaba Cloud OTS.</description></item>
        /// <item><description><b>UDM_ECS</b>: ECS instances.</description></item>
        /// <item><description><b>UDM_ECS_DISK</b>: Cloud disk backup sub-nodes for ECS instance backups.</description></item>
        /// <item><description><b>COMMON_NAS</b>: General NAS data sources, including archive NAS data sources and on-premises NAS data sources. You must use the Values parameter of Filters to specify the data source type.</description></item>
        /// <item><description><b>File</b>: On-premises File Backup.</description></item>
        /// <item><description><b>SYNC</b>: Data synchronization.</description></item>
        /// <item><description><b>COMMON_FILE_SYSTEM</b>: CPFS backup with agents.</description></item>
        /// <item><description><b>CPFS</b>: Agentless CPFS backup.</description></item>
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
