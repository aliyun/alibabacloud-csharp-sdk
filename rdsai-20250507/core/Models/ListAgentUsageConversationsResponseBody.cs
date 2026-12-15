// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListAgentUsageConversationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The settled usage. Intelligent O&amp;M records are aggregated by TaskId, while records from other sources are aggregated by session. The usage type can be free, postpay, included, or mixed.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListAgentUsageConversationsResponseBodyData Data { get; set; }
        public class ListAgentUsageConversationsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The session, inspection, or alert analysis usage records on the current page.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListAgentUsageConversationsResponseBodyDataItems> Items { get; set; }
            public class ListAgentUsageConversationsResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The time when the alert occurred, in UTC ISO 8601 format. You can use this time to set the filter range for alert records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-02T08:10:00Z</para>
                /// </summary>
                [NameInMap("AlertTime")]
                [Validation(Required=false)]
                public string AlertTime { get; set; }

                /// <summary>
                /// <para>The UUID of the associated IM channel. This field can be empty if there is no associated IM channel or if the channel is invisible to the caller.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c72ca8e4-70f7-4a2a-9a09-c3c35c4738ec</para>
                /// </summary>
                [NameInMap("ChannelId")]
                [Validation(Required=false)]
                public string ChannelId { get; set; }

                /// <summary>
                /// <para>The type of the visible IM channel. Valid values: dingtalk (DingTalk), feishu (Lark), and wechat (WeCom). This field is empty when the type is unknown.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dingtalk</para>
                /// </summary>
                [NameInMap("ChannelType")]
                [Validation(Required=false)]
                public string ChannelType { get; set; }

                /// <summary>
                /// <para>The UUID of the session. Inspection or alert analysis records are identified by TaskId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>14bd2b24-0cb1-4b13-8c58-ec472830824f</para>
                /// </summary>
                [NameInMap("ConversationId")]
                [Validation(Required=false)]
                public string ConversationId { get; set; }

                /// <summary>
                /// <para>The ID of the associated connection flow. This field can be empty when there is no visible association.</para>
                /// 
                /// <b>Example:</b>
                /// <para>flow-0bf1640de8714271a2d5</para>
                /// </summary>
                [NameInMap("FlowId")]
                [Validation(Required=false)]
                public string FlowId { get; set; }

                /// <summary>
                /// <para>Indicates whether the associated scheduled task or IM channel is deleted. If deleted, you can still view the usage details, but the related redirect fields are empty. This field is not returned for other sources or when the association is missing.</para>
                /// </summary>
                [NameInMap("IsDeleted")]
                [Validation(Required=false)]
                public bool? IsDeleted { get; set; }

                /// <summary>
                /// <para>The execution completion time corresponding to the most recent usage settlement for this record. The time is recorded in UTC, with the date and time separated by T. Fractional seconds are allowed, and the time zone suffix is omitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-02T08:15:42</para>
                /// </summary>
                [NameInMap("LastUsedAt")]
                [Validation(Required=false)]
                public string LastUsedAt { get; set; }

                /// <summary>
                /// <para>The list of model IDs that generated the usage.</para>
                /// </summary>
                [NameInMap("Models")]
                [Validation(Required=false)]
                public List<string> Models { get; set; }

                /// <summary>
                /// <para>The session title or the display name of the inspection or alert analysis record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Query instances in the Beijing region</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The execution type of intelligent O&amp;M. Valid values: inspection and alert. This field is empty for session records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>inspection</para>
                /// </summary>
                [NameInMap("RecordType")]
                [Validation(Required=false)]
                public string RecordType { get; set; }

                /// <summary>
                /// <para>The ID of the scheduled task associated with the current session. You can use this ID together with ConversationId to open the task run records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>68c91a09-59e0-4050-b477-5188653c82d4</para>
                /// </summary>
                [NameInMap("ScheduleId")]
                [Validation(Required=false)]
                public string ScheduleId { get; set; }

                /// <summary>
                /// <para>The name of the scheduled task. This field is returned only for scheduled task sessions and when the task is associated with the same Alibaba Cloud account and application.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily instance check</para>
                /// </summary>
                [NameInMap("ScheduleName")]
                [Validation(Required=false)]
                public string ScheduleName { get; set; }

                /// <summary>
                /// <para>The ID of the scheduled inspection plan. You can use this ID to access the inspection report list of the plan. This field is empty for manual inspections.</para>
                /// 
                /// <b>Example:</b>
                /// <para>97317830-5092-48a1-a1e2-15a7dc9fd204</para>
                /// </summary>
                [NameInMap("ScheduledId")]
                [Validation(Required=false)]
                public string ScheduledId { get; set; }

                /// <summary>
                /// <para>The usage source. A value of chat indicates a normal conversation, im indicates an IM channel, scheduled_task indicates a scheduled task, and ai_post indicates inspection or alert analysis.</para>
                /// 
                /// <b>Example:</b>
                /// <para>im</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The time when the inspection record was generated, in UTC ISO 8601 format. You can use this time to locate the inspection report.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-02T08:00:00Z</para>
                /// </summary>
                [NameInMap("StartedAt")]
                [Validation(Required=false)]
                public string StartedAt { get; set; }

                /// <summary>
                /// <para>The ID of the task executed by intelligent O&amp;M.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7aede8570a9945e08053a17a32fc3756</para>
                /// </summary>
                [NameInMap("TaskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

                /// <summary>
                /// <para>The settled usage for this record, in credits, rounded to one decimal place.</para>
                /// 
                /// <b>Example:</b>
                /// <para>48.5</para>
                /// </summary>
                [NameInMap("TotalCredits")]
                [Validation(Required=false)]
                public string TotalCredits { get; set; }

                /// <summary>
                /// <para>The usage type. A value of free indicates free quota, postpay indicates pay-as-you-go, included indicates usage within a plan, and mixed indicates a combination of multiple usage types.</para>
                /// 
                /// <b>Example:</b>
                /// <para>free</para>
                /// </summary>
                [NameInMap("UsageType")]
                [Validation(Required=false)]
                public string UsageType { get; set; }

            }

            /// <summary>
            /// <para>The cursor for the next page. This field is empty when the end of the list is reached.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-02T08:15:42|14bd2b24-0cb1-4b13-8c58-ec472830824f</para>
            /// </summary>
            [NameInMap("NextCursor")]
            [Validation(Required=false)]
            public string NextCursor { get; set; }

            /// <summary>
            /// <para>The total number of sessions and tasks that meet the filter conditions. Intelligent O&amp;M records are aggregated by executed tasks, while records from other sources are aggregated by session. The total count is not affected by the page size or cursor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20B57C06-AB61-4A87-9F43-D3AD4399319F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
