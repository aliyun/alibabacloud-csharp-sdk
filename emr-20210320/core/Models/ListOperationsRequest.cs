// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListOperationsRequest : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C-C95F0A39D8FF****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The end time of the query. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1628589439114</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return in a single call. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that specifies the start position for the query. Leave this parameter empty to start from the beginning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>170906468757****</para>
        /// </summary>
        [NameInMap("OperateUserId")]
        [Validation(Required=false)]
        public string OperateUserId { get; set; }

        /// <summary>
        /// <para>The list of operation IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;op-123231&quot;]</para>
        /// </summary>
        [NameInMap("OperationIds")]
        [Validation(Required=false)]
        public List<string> OperationIds { get; set; }

        /// <summary>
        /// <para>The operation status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>HUMAN_PROCESSING: Pending manual processing.</description></item>
        /// <item><description>COMPLETED: Completed.</description></item>
        /// <item><description>FAILED: Failed.</description></item>
        /// <item><description>IN_PROGRESS: In progress.</description></item>
        /// <item><description>RUNNING: Running.</description></item>
        /// <item><description>TERMINATED: Terminated.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>COMPLETED</para>
        /// </summary>
        [NameInMap("OperationState")]
        [Validation(Required=false)]
        public string OperationState { get; set; }

        /// <summary>
        /// <para>The list of operation statuses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;COMPLETED&quot;]</para>
        /// </summary>
        [NameInMap("OperationStates")]
        [Validation(Required=false)]
        public List<string> OperationStates { get; set; }

        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>RELEASE_CLUSTER</description></item>
        /// <item><description>CREATE_CLUSTER</description></item>
        /// <item><description>DEPLOY_SERVICE_FOR_CREATE_CLUSTER</description></item>
        /// <item><description>RESIZE_CLUSTER</description></item>
        /// <item><description>ELASTIC_RELEASE_CLUSTER_HOST_GROUP_GRACEFULLY</description></item>
        /// <item><description>ELASTIC_RELEASE_CLUSTER_HOST_GROUP</description></item>
        /// <item><description>REPLACE_DISK</description></item>
        /// <item><description>MODIFY_CLUSTER_SERVICE_CONFIG</description></item>
        /// <item><description>CLUSTER_SERVICE_ACTION</description></item>
        /// <item><description>REPLACE_DISK_FOR_ADMIN</description></item>
        /// <item><description>RESTART_CLUSTER_HOST_GROUP</description></item>
        /// <item><description>RESTART_CLUSTER_HOST</description></item>
        /// <item><description>RESIZE_CLUSTER_DISK</description></item>
        /// <item><description>RESIZE_HOST_DISK</description></item>
        /// <item><description>CREATE_ORDER</description></item>
        /// <item><description>QUERY_PRICE</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CREATE_CLUSTER</para>
        /// </summary>
        [NameInMap("OperationType")]
        [Validation(Required=false)]
        public string OperationType { get; set; }

        /// <summary>
        /// <para>The ID of the parent activity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9E3A7161-EB7B-172B-8D18-FFB06BA3****</para>
        /// </summary>
        [NameInMap("ParentActivityId")]
        [Validation(Required=false)]
        public string ParentActivityId { get; set; }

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
        /// <para>The start time of the query. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1628589439114</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The additional information about the activity status. For example, if a failed task exists, the value is EXIST_FAILED_TASK.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EXIST_FAILED_TASK</para>
        /// </summary>
        [NameInMap("StatusSummary")]
        [Validation(Required=false)]
        public string StatusSummary { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<Tag> Tags { get; set; }

        /// <summary>
        /// <para>The target resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cluster</para>
        /// </summary>
        [NameInMap("TargetResourceType")]
        [Validation(Required=false)]
        public string TargetResourceType { get; set; }

    }

}
