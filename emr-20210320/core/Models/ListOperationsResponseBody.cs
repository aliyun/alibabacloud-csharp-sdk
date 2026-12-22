// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListOperationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of records returned for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that indicates the position of the next read. An empty value indicates that all data has been read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of operations.</para>
        /// </summary>
        [NameInMap("Operations")]
        [Validation(Required=false)]
        public List<ListOperationsResponseBodyOperations> Operations { get; set; }
        public class ListOperationsResponseBodyOperations : TeaModel {
            /// <summary>
            /// <para>The cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>C-C95F0A39D8FF****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The time consumed by the operation, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("CostTime")]
            [Validation(Required=false)]
            public long? CostTime { get; set; }

            /// <summary>
            /// <para>The time when the operation was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1628589439114</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>start</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The time when the operation ended. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1628589439114</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public long? EndTime { get; set; }

            /// <summary>
            /// <para>The ID of the user who performed the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>170906468757****</para>
            /// </summary>
            [NameInMap("OperateUserId")]
            [Validation(Required=false)]
            public string OperateUserId { get; set; }

            /// <summary>
            /// <para>The cluster operation data.</para>
            /// </summary>
            [NameInMap("OperationData")]
            [Validation(Required=false)]
            public OperationData OperationData { get; set; }

            /// <summary>
            /// <para>The operation ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9E3A7161-EB7B-172B-8D18-FFB06BA3****</para>
            /// </summary>
            [NameInMap("OperationId")]
            [Validation(Required=false)]
            public string OperationId { get; set; }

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

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The operation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>HUMAN_PROCESSING</description></item>
            /// <item><description>COMPLETED</description></item>
            /// <item><description>FAILED</description></item>
            /// <item><description>IN_PROGRESS</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
            /// </summary>
            [NameInMap("OperationStatus")]
            [Validation(Required=false)]
            [Obsolete]
            public string OperationStatus { get; set; }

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
            /// <para>The current progress of the operation in percentage. Valid values: 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("Progress")]
            [Validation(Required=false)]
            public int? Progress { get; set; }

            /// <summary>
            /// <para>The time when the operation started. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1628589439114</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public long? StartTime { get; set; }

            /// <summary>
            /// <para>The reason for the failure.</para>
            /// </summary>
            [NameInMap("StateChangeReason")]
            [Validation(Required=false)]
            public StateChangeReason StateChangeReason { get; set; }

            /// <summary>
            /// <para>The additional information about the operation status. For example, if a failed task exists, the value is EXIST_FAILED_TASK.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EXIST_FAILED_TASK</para>
            /// </summary>
            [NameInMap("StatusSummary")]
            [Validation(Required=false)]
            public string StatusSummary { get; set; }

            /// <summary>
            /// <para>The list of supported operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;RETRY&quot;]</para>
            /// </summary>
            [NameInMap("SupportActions")]
            [Validation(Required=false)]
            public List<string> SupportActions { get; set; }

            /// <summary>
            /// <para>The resource instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;c-62096565bc9d****&quot;]</para>
            /// </summary>
            [NameInMap("TargetResourceIds")]
            [Validation(Required=false)]
            public string TargetResourceIds { get; set; }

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

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9E3A7161-EB7B-172B-8D18-FFB06BA3****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the conditions of the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
