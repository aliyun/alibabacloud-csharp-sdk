// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListOperationProcessResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListOperationProcessResponseBodyPageInfo PageInfo { get; set; }
        public class ListOperationProcessResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries displayed on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page displayed during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>263</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The list of operation task information.</para>
        /// </summary>
        [NameInMap("Processes")]
        [Validation(Required=false)]
        public List<ListOperationProcessResponseBodyProcesses> Processes { get; set; }
        public class ListOperationProcessResponseBodyProcesses : TeaModel {
            /// <summary>
            /// <para>The ID of the check item for the current real-time check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>133</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The name of the check item for the current real-time check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample check item</para>
            /// </summary>
            [NameInMap("CheckName")]
            [Validation(Required=false)]
            public string CheckName { get; set; }

            /// <summary>
            /// <para>The final check result of the current check: 3 indicates passed, 5 indicates failed, 6 indicates execution timed out, and 7 indicates detection failed. If the desired state is not reached, this parameter is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("CheckResult")]
            [Validation(Required=false)]
            public int? CheckResult { get; set; }

            /// <summary>
            /// <para>The creation time of the task. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1674388824000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The number of completed subtasks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("DetailTaskReadyCount")]
            [Validation(Required=false)]
            public int? DetailTaskReadyCount { get; set; }

            /// <summary>
            /// <para>The total number of subtasks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("DetailTaskTotalCount")]
            [Validation(Required=false)]
            public int? DetailTaskTotalCount { get; set; }

            /// <summary>
            /// <para>The end time of the task. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1705467559000</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public long? EndTime { get; set; }

            /// <summary>
            /// <para>The number of completed tasks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>197</para>
            /// </summary>
            [NameInMap("FinishCount")]
            [Validation(Required=false)]
            public int? FinishCount { get; set; }

            /// <summary>
            /// <para>Specifies whether risks exist in the current check. A value of true indicates that risks exist. A value of false indicates that no risks exist. An empty value indicates that no valid risk conclusion is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasRisk")]
            [Validation(Required=false)]
            public bool? HasRisk { get; set; }

            /// <summary>
            /// <para>The instance ID of the asset for the current real-time check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The previous desired state of the same asset and the same check item: 3 indicates passed, 5 indicates failed, 6 indicates execution timed out, and 7 indicates detection failed. A value of 0 indicates no history, and an empty value indicates unknown. Intermediate states are not overwritten.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("PreviousStatus")]
            [Validation(Required=false)]
            public int? PreviousStatus { get; set; }

            /// <summary>
            /// <para>The reason code for the end of the real-time task. For specific values and meanings, refer to the detailed description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-not-found</para>
            /// </summary>
            [NameInMap("ReasonCode")]
            [Validation(Required=false)]
            public string ReasonCode { get; set; }

            /// <summary>
            /// <para>The reason description for the end of the real-time task, which corresponds to ReasonCode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The asset does not exist or is no longer visible</para>
            /// </summary>
            [NameInMap("ReasonMessage")]
            [Validation(Required=false)]
            public string ReasonMessage { get; set; }

            /// <summary>
            /// <para>The final result change type. Valid values: CHANGED (changed), UNCHANGED (unchanged), NO_HISTORY (no history), and UNKNOWN (cannot be compared). Only desired states are compared.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CHANGED</para>
            /// </summary>
            [NameInMap("ResultChange")]
            [Validation(Required=false)]
            public string ResultChange { get; set; }

            /// <summary>
            /// <para>Specifies whether the final result of the current check is different from that of the previous check. A value of true indicates that the final result has changed. A value of false indicates that the final result remains unchanged. An empty value indicates that the final results cannot be compared. Failures and timeouts are included in the comparison.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ResultChanged")]
            [Validation(Required=false)]
            public bool? ResultChanged { get; set; }

            /// <summary>
            /// <para>The risk change type. Valid values: NEW_RISK (new risk), RESOLVED (risk resolved), UNCHANGED (unchanged), NO_HISTORY (no history), and UNKNOWN (cannot be compared).</para>
            /// 
            /// <b>Example:</b>
            /// <para>NEW_RISK</para>
            /// </summary>
            [NameInMap("RiskChange")]
            [Validation(Required=false)]
            public string RiskChange { get; set; }

            /// <summary>
            /// <para>Specifies whether the risk conclusion of the current check is different from that of the previous check. A value of true indicates that the risk conclusion has changed. A value of false indicates that the risk conclusion remains unchanged. An empty value indicates that the risk conclusions cannot be compared.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("RiskChanged")]
            [Validation(Required=false)]
            public bool? RiskChanged { get; set; }

            /// <summary>
            /// <para>The identifier of the cloud service that triggers the current real-time check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ecs</para>
            /// </summary>
            [NameInMap("ServiceName")]
            [Validation(Required=false)]
            public string ServiceName { get; set; }

            /// <summary>
            /// <para>The start time of the task. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1705457102000</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public long? StartTime { get; set; }

            /// <summary>
            /// <para>The check task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Not started.</description></item>
            /// <item><description>1: Checking.</description></item>
            /// <item><description>2: Check completed.</description></item>
            /// <item><description>3: Timed out.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("StatusCode")]
            [Validation(Required=false)]
            public int? StatusCode { get; set; }

            /// <summary>
            /// <para>The ID of the operation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3d7a1b68-599f-4e16-9b45-e920a183b***</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The task source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>YAO_CHI</b>: ApsaraDB.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>YAO_CHI</para>
            /// </summary>
            [NameInMap("TaskSource")]
            [Validation(Required=false)]
            public string TaskSource { get; set; }

            /// <summary>
            /// <para>The task type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CHECK_ALL: Full check.</description></item>
            /// <item><description>CHECK_POLICY: Check executed based on the check items of the configured policy.</description></item>
            /// <item><description>CHECK_SCHEDULE: Scheduled check.</description></item>
            /// <item><description>CHECK_ITEM: Check executed based on specified check items.</description></item>
            /// <item><description>CHECK_INSTANCE: Check executed based on specified check items and instances.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CHECK_POLICY</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The total number of queried entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>337</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F8B6F758-BCD4-597A-8A2C-DA5A552C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
