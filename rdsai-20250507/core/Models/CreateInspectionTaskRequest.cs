// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class CreateInspectionTaskRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the inspection range. Format: YYYY-MM-DDTHH:mm:ssZ (ISO 8601 standard UTC time format). Default value: the last 24 hours.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-01-30T02:10:48Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The inspection items. Separate multiple items with commas (,). If this parameter is empty or not provided, all inspection items are executed.</para>
        /// <h3>Available inspection items:</h3>
        /// <list type="bullet">
        /// <item><description>instance_info (Instance information)</description></item>
        /// <item><description>resource_usage (Resource usage)</description></item>
        /// <item><description>connection_session_management (Connection and session management)</description></item>
        /// <item><description>performance_metrics (Performance metrics)</description></item>
        /// <item><description>slow_query_analysis (Slow query analysis)</description></item>
        /// <item><description>error_log_analysis (Error log analysis)</description></item>
        /// <item><description>lock_wait_deadlock_analysis (Lock wait and deadlock analysis)</description></item>
        /// <item><description>backup_recovery_analysis (Backup and recovery analysis)</description></item>
        /// <item><description>high_availability_disaster_recovery_analysis (High availability and disaster recovery inspection)</description></item>
        /// <item><description>security_configuration_analysis (Security configuration inspection)</description></item>
        /// <item><description>storage_engine_analysis (Storage engine inspection)</description></item>
        /// <item><description>schema_object_analysis (Schema and object inspection)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>instance_info, resource_usage</para>
        /// </summary>
        [NameInMap("InspectionItems")]
        [Validation(Required=false)]
        public string InspectionItems { get; set; }

        /// <summary>
        /// <para>The list of associated instance IDs. Separate multiple values with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-2ze6mk259v322****,rm-2zef3b65430j0****</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public string InstanceIds { get; set; }

        /// <summary>
        /// <para>The region ID of the OpenAPI request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The language of the report. Default value: zh-CN. Valid values: zh-CN, zh-TW, ja-JP, and en-US.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("ReportLanguage")]
        [Validation(Required=false)]
        public string ReportLanguage { get; set; }

        /// <summary>
        /// <para>The region ID to which the report business belongs. This parameter takes effect only when ReportType is set to rds_custom_report. It is not required for standard inspections.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("ReportRegionId")]
        [Validation(Required=false)]
        public string ReportRegionId { get; set; }

        /// <summary>
        /// <para>The report type. A value of mysql indicates the standard inspection compatibility type. A value of rds_custom_report indicates the extended report type. If this parameter is not specified, the standard inspection pipeline is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mysql</para>
        /// </summary>
        [NameInMap("ReportType")]
        [Validation(Required=false)]
        public string ReportType { get; set; }

        /// <summary>
        /// <para>The start time of the inspection range. Format: YYYY-MM-DDTHH:mm:ssZ (ISO 8601 standard UTC time format). Default value: the last 24 hours.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-12-28T16:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The ID of the inspection template. You can call the ListInspectionConfigs operation with ConfigType set to template to query the templates accessible to the current user. If this parameter is not specified for a standard MySQL inspection, the system default template is used. For other database engines, specify a template that matches the target engine.</para>
        /// 
        /// <b>Example:</b>
        /// <para>system-default-mysql-template</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
