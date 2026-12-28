// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListMissionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of items returned per page in this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The list of missions returned on the current page.</para>
        /// </summary>
        [NameInMap("missions")]
        [Validation(Required=false)]
        public List<ListMissionsResponseBodyMissions> Missions { get; set; }
        public class ListMissionsResponseBodyMissions : TeaModel {
            /// <summary>
            /// <para>The time when the mission was created. The time is in the ISO 8601 format.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-01-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The name of the digital employee associated with the mission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom-emp</para>
            /// </summary>
            [NameInMap("digitalEmployeeName")]
            [Validation(Required=false)]
            public string DigitalEmployeeName { get; set; }

            /// <summary>
            /// <para>The display name of the mission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Routine inspection task</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Indicates whether the mission is enabled. A value of true indicates that the mission is enabled. A value of false indicates that the mission is disabled.</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The resource name of the mission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>plain-mission</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The notification policy of the mission, which includes the region, workspace, and human-in-the-loop (HIL) instant messaging notification channels.</para>
            /// </summary>
            [NameInMap("notificationPolicy")]
            [Validation(Required=false)]
            public ListMissionsResponseBodyMissionsNotificationPolicy NotificationPolicy { get; set; }
            public class ListMissionsResponseBodyMissionsNotificationPolicy : TeaModel {
                /// <summary>
                /// <para>The HIL IM notification channels.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;C0123456789&quot;,&quot;displayName&quot;:&quot;Inspection notification group&quot;,&quot;targetType&quot;:&quot;group&quot;}]}</para>
                /// </summary>
                [NameInMap("hilChannels")]
                [Validation(Required=false)]
                public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

                /// <summary>
                /// <para>The ID of the region used by the notification policy. An empty string is returned if it is not configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The name of the workspace used by the notification policy. An empty string is returned if it is not configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ops-demo</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

            /// <summary>
            /// <para>The time when the mission was last updated. The time is in the ISO 8601 format.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-01-02T00:00:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The runtime variables of the mission, returned as an object consisting of variable names and string values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;workspace&quot;:&quot;ops-demo&quot;}</para>
            /// </summary>
            [NameInMap("variables")]
            [Validation(Required=false)]
            public Dictionary<string, object> Variables { get; set; }

        }

        /// <summary>
        /// <para>The pagination cursor for the next page. If more results are available, pass this value as the nextToken parameter in the next request. If no more results are available, an empty string is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pY4F9_xA2-Vw1Q6R3s0nBA</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the ID to locate and troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C3E1A5B-68E0-4D6C-92BB-8C7D6A1E5D20</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of missions that meet the filter conditions and are visible to the caller, including all pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
