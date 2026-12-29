// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ModifyScheduledTaskRequest : TeaModel {
        /// <summary>
        /// <para>The new description of the inspection configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Scheduled RDS instance inspection task</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the scheduled inspection. This parameter is valid only when passed together with ScheduledId. Set this parameter to false to pause subsequent schedules and retain the task, or set it to true to resume the task at the next scheduled time. If this parameter is not specified, the original state is retained.</para>
        /// </summary>
        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The new inspection frequency. Separate multiple values with commas (,). Default value: DAILY. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DAILY: every day</description></item>
        /// <item><description>Monday: Monday</description></item>
        /// <item><description>Tuesday: Tuesday</description></item>
        /// <item><description>Wednesday: Wednesday</description></item>
        /// <item><description>Thursday: Thursday</description></item>
        /// <item><description>Friday: Friday</description></item>
        /// <item><description>Saturday: Saturday</description></item>
        /// <item><description>Sunday: Sunday</description></item>
        /// </list>
        /// <h3>Note: DAILY overrides the days of the week. For example, if you specify DAILY,Monday, the system uses DAILY as the inspection frequency.</h3>
        /// 
        /// <b>Example:</b>
        /// <para>Monday</para>
        /// </summary>
        [NameInMap("Frequency")]
        [Validation(Required=false)]
        public string Frequency { get; set; }

        /// <summary>
        /// <para>The filter parameter for legacy inspection items. Separate multiple values with commas (,). This parameter takes effect only in the default MySQL template scenario. For custom templates, the inspection is executed based on the template content. If this parameter is not specified or no valid items are provided, the original settings are retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance_info, resource_usage</para>
        /// </summary>
        [NameInMap("InspectionItems")]
        [Validation(Required=false)]
        public string InspectionItems { get; set; }

        /// <summary>
        /// <para>The new list of associated instances. Separate multiple values with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-2ze6mk259v322****,rm-2zef3b65430j0****</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public string InstanceIds { get; set; }

        /// <summary>
        /// <para>The new name of the inspection configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS inspection task</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The new language of the report. If this parameter is not specified, the original configuration is retained. Valid values: zh-CN (Simplified Chinese), zh-TW (Traditional Chinese), en-US (English), and ja-JP (Japanese).</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("ReportLanguage")]
        [Validation(Required=false)]
        public string ReportLanguage { get; set; }

        /// <summary>
        /// <para>The ID of the scheduled inspection configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>847268a4-196f-416b-aa12-bfe0c115****</para>
        /// </summary>
        [NameInMap("ScheduledId")]
        [Validation(Required=false)]
        public string ScheduledId { get; set; }

        /// <summary>
        /// <para>The new time to execute the inspection task. Format: HH:mm:ssZ (UTC time).</para>
        /// 
        /// <b>Example:</b>
        /// <para>02:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The new ID of the inspection template. You can call the ListInspectionConfigs operation with ConfigType set to template to query the templates accessible to the current user. If a non-empty and accessible template ID is specified, the original template is replaced. If this parameter is not specified or is left empty, the original template is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>system-default-mysql-template</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The time range for the inspection. Default value: the last 24 hours. Valid values: 1 to 168 (up to 7 days).</para>
        /// 
        /// <b>Example:</b>
        /// <para>24</para>
        /// </summary>
        [NameInMap("TimeRange")]
        [Validation(Required=false)]
        public string TimeRange { get; set; }

    }

}
