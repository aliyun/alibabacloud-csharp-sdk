// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class ListAuthorizedJobSchedulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The paginated list of scheduled tasks for which you have artifact viewing permissions.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAuthorizedJobSchedulesResponseBodyData Data { get; set; }
        public class ListAuthorizedJobSchedulesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of scheduled tasks for which you have artifact viewing permissions and that have valid artifacts.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("jobSchedules")]
            [Validation(Required=false)]
            public List<ListAuthorizedJobSchedulesResponseBodyDataJobSchedules> JobSchedules { get; set; }
            public class ListAuthorizedJobSchedulesResponseBodyDataJobSchedules : TeaModel {
                /// <summary>
                /// <para>The ID of the scheduled task. You can pass this ID to ListJobScheduleArtifacts to query the list of artifacts under this task.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>st_0123456789abcdef0123456789abcdef</para>
                /// </summary>
                [NameInMap("jobScheduleId")]
                [Validation(Required=false)]
                public string JobScheduleId { get; set; }

                /// <summary>
                /// <para>The current name of the scheduled task.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily cloud resource inspection</para>
                /// </summary>
                [NameInMap("jobScheduleName")]
                [Validation(Required=false)]
                public string JobScheduleName { get; set; }

                /// <summary>
                /// <para>The current scheduling expression of the scheduled task, such as a Cron expression, rate(...), or at(...).</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 0 9 * * ?</para>
                /// </summary>
                [NameInMap("scheduleExpression")]
                [Validation(Required=false)]
                public string ScheduleExpression { get; set; }

                /// <summary>
                /// <para>The scheduling type. Valid values: CRON (Cron expression scheduling), RATE (fixed-interval scheduling), and AT (one-time trigger scheduling).</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CRON</para>
                /// </summary>
                [NameInMap("scheduleType")]
                [Validation(Required=false)]
                public string ScheduleType { get; set; }

                /// <summary>
                /// <para>The start time when the schedule takes effect, in ISO 8601 format with a time zone. If no start time is configured, null is returned.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-01-01T09:00:00+08:00</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("startTime")]
                [Validation(Required=false)]
                public string StartTime { get; set; }

                /// <summary>
                /// <para>The enablement status of the scheduled task. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Enabled: The task is enabled.</description></item>
                /// <item><description>Disabled: The task is disabled.
                /// Enabled and disabled tasks are returned as long as they have valid artifacts.</description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Enabled</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of entries per page that takes effect for this query.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("maxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The pagination cursor for the next page. If the last page is reached or the result is empty, null is returned.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJ2IjoyLCJpZCI6MTIzNDV9</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("nextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>The business error code. This field is not returned when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The HTTP status code. This field is not returned when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is not returned when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The request parameters are invalid</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to locate and troubleshoot issues.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of true indicates success.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
