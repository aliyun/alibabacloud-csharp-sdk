// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountAlertHistoriesByTimeRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the alert rule used to filter the history of a specific rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rule-abc123</para>
        /// </summary>
        [NameInMap("alertRuleId")]
        [Validation(Required=false)]
        public string AlertRuleId { get; set; }

        /// <summary>
        /// <para>The business source, such as CI for CloudInsight.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("bizSource")]
        [Validation(Required=false)]
        public string BizSource { get; set; }

        /// <summary>
        /// <para>The keyword used to filter the display name of the alert rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Monitoring topic</para>
        /// </summary>
        [NameInMap("displayNameKeyWord")]
        [Validation(Required=false)]
        public string DisplayNameKeyWord { get; set; }

        /// <summary>
        /// <para>The unique identifier of the alert object.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1234567890abcdef</para>
        /// </summary>
        [NameInMap("instanceKey")]
        [Validation(Required=false)]
        public string InstanceKey { get; set; }

        /// <summary>
        /// <para>The statistical time interval, in seconds. Default value: 300.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>The label filter conditions.</para>
        /// </summary>
        [NameInMap("labelFilter")]
        [Validation(Required=false)]
        public AlertRuleLabelFilter LabelFilter { get; set; }

        /// <summary>
        /// <para>The latest alert level of the alert records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WARNING</para>
        /// </summary>
        [NameInMap("latestLevel")]
        [Validation(Required=false)]
        public string LatestLevel { get; set; }

        /// <summary>
        /// <para>The maximum alert level of the alert records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CRITICAL</para>
        /// </summary>
        [NameInMap("maxLevel")]
        [Validation(Required=false)]
        public string MaxLevel { get; set; }

        /// <summary>
        /// <para>The filter used for the alert rule list. Only rules that contain at least one Notification Recipient specified in notifyTargets are included in the result list.</para>
        /// </summary>
        [NameInMap("notificationFilter")]
        [Validation(Required=false)]
        public AlertRuleNotificationFilter NotificationFilter { get; set; }

        /// <summary>
        /// <para>The filtering method for the monitored resource scope. If you set this parameter to <c>true</c>, only alert records in the global monitoring scope are counted, and instance IDs are ignored. If you set this parameter to <c>false</c>, alert records are filtered by instance ID. In this case, you must also specify <c>observeResourceInstanceId</c>. Alert records triggered by global rules that meet the instance conditions are also counted.</para>
        /// </summary>
        [NameInMap("observeResourceGlobalScope")]
        [Validation(Required=false)]
        public bool? ObserveResourceGlobalScope { get; set; }

        /// <summary>
        /// <para>The ID of the monitored resource instance used to filter the alert history. Separate multiple IDs with commas (,). The system matches any of the specified instances. When you specify instance IDs, you must explicitly specify <c>observeResourceGlobalScope</c>. If <c>observeResourceGlobalScope</c> is set to <c>false</c>, the system filters by instance. If it is set to <c>true</c>, the system ignores the instance IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demoapp001@demo</para>
        /// </summary>
        [NameInMap("observeResourceInstanceId")]
        [Validation(Required=false)]
        public string ObserveResourceInstanceId { get; set; }

        /// <summary>
        /// <para>The identifier of the monitored resource type used to filter the alert history. For example, <c>apm.service</c> indicates the application monitoring service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apm.service</para>
        /// </summary>
        [NameInMap("observeResourceType")]
        [Validation(Required=false)]
        public string ObserveResourceType { get; set; }

        /// <summary>
        /// <para>The start timestamp of the alert start time range, in milliseconds. Example: 1739866071668. If you do not specify this parameter, the default value is the time one hour ago.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1739866071668</para>
        /// </summary>
        [NameInMap("startTimeFrom")]
        [Validation(Required=false)]
        public long? StartTimeFrom { get; set; }

        /// <summary>
        /// <para>The end timestamp of the alert start time range, in milliseconds. Example: 1739866071668. If you do not specify this parameter, the default value is the current time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1739866071668</para>
        /// </summary>
        [NameInMap("startTimeTo")]
        [Validation(Required=false)]
        public long? StartTimeTo { get; set; }

        /// <summary>
        /// <para>The status used to filter the alert history.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The name of the sub-grouping query field. If you specify this parameter, you can group and count the results by this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>level</para>
        /// </summary>
        [NameInMap("subGroupByField")]
        [Validation(Required=false)]
        public string SubGroupByField { get; set; }

        /// <summary>
        /// <para>The name of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workspace-test</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
