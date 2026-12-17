// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountAlertHistoriesByFieldsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the alert rule used to filter the alert history.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rule-abc123</para>
        /// </summary>
        [NameInMap("alertRuleId")]
        [Validation(Required=false)]
        public string AlertRuleId { get; set; }

        /// <summary>
        /// <para>The business source, such as CI--CloudInsight.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("bizSource")]
        [Validation(Required=false)]
        public string BizSource { get; set; }

        /// <summary>
        /// <para>The keyword in the display name of the alert rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>High CPU load</para>
        /// </summary>
        [NameInMap("displayNameKeyWord")]
        [Validation(Required=false)]
        public string DisplayNameKeyWord { get; set; }

        /// <summary>
        /// <para>The names of the fields used for aggregation. Supported fields:
        /// maxLevel, latestLevel, bizSource, status, and workspace.</para>
        /// </summary>
        [NameInMap("fieldList")]
        [Validation(Required=false)]
        public List<string> FieldList { get; set; }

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
        /// <para>The label filter conditions.</para>
        /// </summary>
        [NameInMap("labelFilter")]
        [Validation(Required=false)]
        public AlertRuleLabelFilter LabelFilter { get; set; }

        /// <summary>
        /// <para>The latest alert level of the alert record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WARNING</para>
        /// </summary>
        [NameInMap("latestLevel")]
        [Validation(Required=false)]
        public string LatestLevel { get; set; }

        /// <summary>
        /// <para>The maximum alert level of the alert record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CRITICAL</para>
        /// </summary>
        [NameInMap("maxLevel")]
        [Validation(Required=false)]
        public string MaxLevel { get; set; }

        /// <summary>
        /// <para>Filters the alert rule list. Only rules that contain at least one notification recipient specified in notifyTargets are included in the result list.</para>
        /// </summary>
        [NameInMap("notificationFilter")]
        [Validation(Required=false)]
        public AlertRuleNotificationFilter NotificationFilter { get; set; }

        /// <summary>
        /// <para>Specifies whether to filter the alert history by the global monitoring scope. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Counts only the alert history within the global monitoring scope and ignores observeResourceInstanceId.</description></item>
        /// <item><description>false: Filters by instance. You must also specify observeResourceInstanceId.
        /// You must explicitly specify this parameter when specifying an instance ID.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("observeResourceGlobalScope")]
        [Validation(Required=false)]
        public bool? ObserveResourceGlobalScope { get; set; }

        /// <summary>
        /// <para>The IDs of the resource instances used to filter the alert history. Separate multiple IDs with commas (,). When you specify this parameter, you must explicitly specify observeResourceGlobalScope. If observeResourceGlobalScope is set to false, the alert history is filtered by instance. If observeResourceGlobalScope is set to true, this parameter is ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demoapp123@demo</para>
        /// </summary>
        [NameInMap("observeResourceInstanceId")]
        [Validation(Required=false)]
        public string ObserveResourceInstanceId { get; set; }

        /// <summary>
        /// <para>The observable resource type used to filter the alert history. For example, apm.service indicates the application monitoring service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apm.service</para>
        /// </summary>
        [NameInMap("observeResourceType")]
        [Validation(Required=false)]
        public string ObserveResourceType { get; set; }

        /// <summary>
        /// <para>The start timestamp of the alert start time range, in milliseconds. Example: 1739866071668. If not specified, the default value is 30 days ago.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1739866071668</para>
        /// </summary>
        [NameInMap("startTimeFrom")]
        [Validation(Required=false)]
        public long? StartTimeFrom { get; set; }

        /// <summary>
        /// <para>The end timestamp of the alert start time range, in milliseconds. Example: 1739866071668. If not specified, the default value is the current time.</para>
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
        /// <para>ALARM</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The name of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test2</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
