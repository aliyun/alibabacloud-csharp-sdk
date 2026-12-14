// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListMissionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The actual maximum number of records returned per page for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The list of mission summaries.</para>
        /// </summary>
        [NameInMap("missions")]
        [Validation(Required=false)]
        public List<ListMissionsResponseBodyMissions> Missions { get; set; }
        public class ListMissionsResponseBodyMissions : TeaModel {
            /// <summary>
            /// <para>The identifier of the Alibaba Cloud service that hosts the mission. This field is read-only and is empty for regular missions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>apm</para>
            /// </summary>
            [NameInMap("cloudProduct")]
            [Validation(Required=false)]
            public string CloudProduct { get; set; }

            /// <summary>
            /// <para>The time when the mission was created. The time is in the ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ).</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-01T08:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The name of the associated digital employee.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ops-bot</para>
            /// </summary>
            [NameInMap("digitalEmployeeName")]
            [Validation(Required=false)]
            public string DigitalEmployeeName { get; set; }

            /// <summary>
            /// <para>The display name of the mission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily inspection task</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Specifies whether the mission is enabled overall.</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The mission name. The name can contain lowercase letters, digits, hyphens (-), and underscores (_). It must start with a lowercase letter or a digit and can be up to 64 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>daily-ops-mission</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The notification policy configuration for the mission, including the event routing region, workspace, and human-in-the-loop (HIL) notification channels.</para>
            /// </summary>
            [NameInMap("notificationPolicy")]
            [Validation(Required=false)]
            public ListMissionsResponseBodyMissionsNotificationPolicy NotificationPolicy { get; set; }
            public class ListMissionsResponseBodyMissionsNotificationPolicy : TeaModel {
                /// <summary>
                /// <para>The mapping of human-in-the-loop (HIL) interactive card receiving targets, grouped by IM platform identifier. The identifiers are in lowercase and support dingtalk, feishu, lark, wecom, slack, and msteams.</para>
                /// </summary>
                [NameInMap("hilChannels")]
                [Validation(Required=false)]
                public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

                /// <summary>
                /// <para>The ID of the region associated with the notification policy. It must be specified together with the workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The name of the observability workspace associated with the notification policy. It must be specified together with the region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default-workspace</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

            /// <summary>
            /// <para>The time when the mission was last updated. The time is in the ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ).</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-01T08:00:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The custom variables at the mission level. The variables are key-value pairs in a JSON object, where the values are strings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("variables")]
            [Validation(Required=false)]
            public Dictionary<string, object> Variables { get; set; }

        }

        /// <summary>
        /// <para>The pagination cursor token for the next page. This field is empty if no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of missions that meet the filter criteria.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
