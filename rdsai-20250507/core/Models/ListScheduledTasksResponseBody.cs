// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListScheduledTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Task information queried successfully</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FE9C65D7-930F-57A5-A207-8C396329****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of scheduled inspection tasks.</para>
        /// </summary>
        [NameInMap("Schedules")]
        [Validation(Required=false)]
        public List<ListScheduledTasksResponseBodySchedules> Schedules { get; set; }
        public class ListScheduledTasksResponseBodySchedules : TeaModel {
            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-02-04T06:51:24Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the inspection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Automatically inspect production ApsaraDB RDS instances at 2:00 AM every day</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the scheduled inspection is enabled. A value of false indicates that the inspection is paused.</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The inspection frequency. Separate multiple values with commas (,). Default value: DAILY. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DAILY: Every day.</description></item>
            /// <item><description>Monday: Monday.</description></item>
            /// <item><description>Tuesday: Tuesday.</description></item>
            /// <item><description>Wednesday: Wednesday.</description></item>
            /// <item><description>Thursday: Thursday.</description></item>
            /// <item><description>Friday: Friday.</description></item>
            /// <item><description>Saturday: Saturday.</description></item>
            /// <item><description>Sunday: Sunday.</description></item>
            /// </list>
            /// <h3>Note: DAILY overrides specific days of the week. For example, if you specify DAILY,Monday, the system uses DAILY as the inspection frequency.</h3>
            /// 
            /// <b>Example:</b>
            /// <para>Monday</para>
            /// </summary>
            [NameInMap("Frequency")]
            [Validation(Required=false)]
            public string Frequency { get; set; }

            /// <summary>
            /// <para>The list of legacy inspection items. Separate multiple values with commas (,). This field is used for compatibility with existing clients. The complete execution scope of a custom template is subject to the template content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>instance_info,resource_usage</para>
            /// </summary>
            [NameInMap("InspectionItems")]
            [Validation(Required=false)]
            public string InspectionItems { get; set; }

            /// <summary>
            /// <para>The number of task instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstanceCount")]
            [Validation(Required=false)]
            public long? InstanceCount { get; set; }

            /// <summary>
            /// <para>The name of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Inspection test</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The language of the report. zh-CN indicates Simplified Chinese, zh-TW indicates Traditional Chinese, en-US indicates English, and ja-JP indicates Japanese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zh-CN</para>
            /// </summary>
            [NameInMap("ReportLanguage")]
            [Validation(Required=false)]
            public string ReportLanguage { get; set; }

            /// <summary>
            /// <para>The report type. mysql indicates the standard inspection compatibility type, and rds_custom_report indicates the extended report type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mysql</para>
            /// </summary>
            [NameInMap("ReportType")]
            [Validation(Required=false)]
            public string ReportType { get; set; }

            /// <summary>
            /// <para>The ID of the scheduled inspection configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9d246af2-a0cd-4f69-857d-3785048f****</para>
            /// </summary>
            [NameInMap("ScheduledId")]
            [Validation(Required=false)]
            public string ScheduledId { get; set; }

            /// <summary>
            /// <para>The actual start time of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>18:00:00Z</para>
            /// </summary>
            [NameInMap("TaskStartTime")]
            [Validation(Required=false)]
            public string TaskStartTime { get; set; }

            /// <summary>
            /// <para>The ID of the inspection template associated with the scheduled inspection task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>system-default-mysql-template</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The name of the inspection template associated with the scheduled inspection task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL default inspection template</para>
            /// </summary>
            [NameInMap("TemplateName")]
            [Validation(Required=false)]
            public string TemplateName { get; set; }

            /// <summary>
            /// <para>The inspection time range. Default value: the last 24 hours. Valid values: 1 to 168 (up to 7 days).</para>
            /// 
            /// <b>Example:</b>
            /// <para>24 hours</para>
            /// </summary>
            [NameInMap("TimeRange")]
            [Validation(Required=false)]
            public string TimeRange { get; set; }

        }

        /// <summary>
        /// <para>The request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
