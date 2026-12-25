// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class UpdateTaskFlowScheduleRequest : TeaModel {
        /// <summary>
        /// <para>The start time of timed scheduling. The task flow is not scheduled before this point in time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CronBeginDate_test</para>
        /// </summary>
        [NameInMap("CronBeginDate")]
        [Validation(Required=false)]
        public string CronBeginDate { get; set; }

        /// <summary>
        /// <para>The end time of timed scheduling. The task flow is not scheduled after this point in time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CronEndDate_test</para>
        /// </summary>
        [NameInMap("CronEndDate")]
        [Validation(Required=false)]
        public string CronEndDate { get; set; }

        /// <summary>
        /// <para>The cron expression for timed scheduling.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CronStr_test</para>
        /// </summary>
        [NameInMap("CronStr")]
        [Validation(Required=false)]
        public string CronStr { get; set; }

        /// <summary>
        /// <para>The scheduling cycle type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>HOUR</b>: hourly scheduling</description></item>
        /// <item><description><b>DAY</b>: daily scheduling</description></item>
        /// <item><description><b>WEEK</b>: weekly scheduling</description></item>
        /// <item><description><b>MONTH</b>: monthly scheduling</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>HOUR</para>
        /// </summary>
        [NameInMap("CronType")]
        [Validation(Required=false)]
        public string CronType { get; set; }

        /// <summary>
        /// <para>The task flow ID, which is the unique identifier of the task flow.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7***</para>
        /// </summary>
        [NameInMap("DagId")]
        [Validation(Required=false)]
        public long? DagId { get; set; }

        /// <summary>
        /// <para>The event scheduling configuration in JSON string format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ScheduleParam_test</para>
        /// </summary>
        [NameInMap("ScheduleParam")]
        [Validation(Required=false)]
        public string ScheduleParam { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable scheduling.</para>
        /// <list type="bullet">
        /// <item><description><b>true</b></description></item>
        /// <item><description><b>false</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ScheduleSwitch")]
        [Validation(Required=false)]
        public bool? ScheduleSwitch { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>Move the pointer over the profile picture in the upper-right corner of the console to view the tenant ID. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>The time zone setting. Default value: Asia/Shanghai (UTC+8).</para>
        /// 
        /// <b>Example:</b>
        /// <para>Asia/Shanghai</para>
        /// </summary>
        [NameInMap("TimeZoneId")]
        [Validation(Required=false)]
        public string TimeZoneId { get; set; }

        /// <summary>
        /// <para>The trigger type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Cron</b>: timed scheduling</description></item>
        /// <item><description><b>Event</b>: event-triggered</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Event</para>
        /// </summary>
        [NameInMap("TriggerType")]
        [Validation(Required=false)]
        public string TriggerType { get; set; }

    }

}
