// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountAlertRulesByFieldsRequest : TeaModel {
        /// <summary>
        /// <para>The business source, which is the monitoring type. The valid values are the same as the app codes in CloudMonitor 2.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS_ENT</para>
        /// </summary>
        [NameInMap("bizSource")]
        [Validation(Required=false)]
        public string BizSource { get; set; }

        /// <summary>
        /// <para>Filters alert rules by data source type. For example, <c>ENTITY_DS</c> indicates an entity data source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTITY_DS</para>
        /// </summary>
        [NameInMap("datasourceType")]
        [Validation(Required=false)]
        public string DatasourceType { get; set; }

        /// <summary>
        /// <para>The keyword contained in the display name of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Container</para>
        /// </summary>
        [NameInMap("displayNameKeyWord")]
        [Validation(Required=false)]
        public string DisplayNameKeyWord { get; set; }

        /// <summary>
        /// <para>Specifies whether the rule is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The names of the fields used for aggregation. Valid values: status, level, workspace, enabled, and bizSource.</para>
        /// </summary>
        [NameInMap("fieldList")]
        [Validation(Required=false)]
        public List<string> FieldList { get; set; }

        /// <summary>
        /// <para>The filter condition for rule tags.</para>
        /// </summary>
        [NameInMap("labelFilter")]
        [Validation(Required=false)]
        public AlertRuleLabelFilter LabelFilter { get; set; }

        /// <summary>
        /// <para>The filter list for notification recipients.</para>
        /// </summary>
        [NameInMap("notificationFilter")]
        [Validation(Required=false)]
        public AlertRuleNotificationFilter NotificationFilter { get; set; }

        /// <summary>
        /// <para>Filters alert rules by the scope of monitored resources. A value of <c>true</c> includes only rules that monitor all resources. A value of <c>false</c> includes only rules that monitor specific resources, and you must also specify observeResourceInstanceId. If observeResourceInstanceId is specified, this parameter is processed as <c>false</c>.</para>
        /// </summary>
        [NameInMap("observeResourceGlobalScope")]
        [Validation(Required=false)]
        public bool? ObserveResourceGlobalScope { get; set; }

        /// <summary>
        /// <para>Filters alert rules by resource instance ID. If specified, only rules that do not monitor all resources and include this ID in the monitored resource list are included in the statistics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-j6ca1b2c3d4e5f6g7</para>
        /// </summary>
        [NameInMap("observeResourceInstanceId")]
        [Validation(Required=false)]
        public string ObserveResourceInstanceId { get; set; }

        /// <summary>
        /// <para>Filters alert rules by the type of monitored resources. For example, <c>acs.polardb.cluster</c> indicates a PolarDB cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs.polardb.cluster</para>
        /// </summary>
        [NameInMap("observeResourceType")]
        [Validation(Required=false)]
        public string ObserveResourceType { get; set; }

        /// <summary>
        /// <para>Filters alert rules by the configured severity levels. Valid values: <c>CRITICAL</c>, <c>ERROR</c>, <c>WARNING</c>, and <c>INFO</c>. Separate multiple levels with commas (<c>,</c>). Rules that match any of the specified levels are included in the statistics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CRITICAL,ERROR</para>
        /// </summary>
        [NameInMap("severityLevels")]
        [Validation(Required=false)]
        public string SeverityLevels { get; set; }

        /// <summary>
        /// <para>The status used to filter alert rules. Valid values: OK, ALARM, and NODATA.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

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
