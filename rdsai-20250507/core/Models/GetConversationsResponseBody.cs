// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class GetConversationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The request result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<GetConversationsResponseBodyData> Data { get; set; }
        public class GetConversationsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1764055092</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The ID of the historical conversation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60b335ca-124d-4ee1-864b-de554987****</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The conversation introduction.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test searching for RDS resources</para>
            /// </summary>
            [NameInMap("Introduction")]
            [Validation(Required=false)]
            public string Introduction { get; set; }

            /// <summary>
            /// <para>The running status of the session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsRunning")]
            [Validation(Required=false)]
            public bool? IsRunning { get; set; }

            /// <summary>
            /// <para>The name of the historical conversation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Search for RDS resources</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the message that first triggered the scheduled task. This parameter is returned only when a scheduled task is specified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7f4a9b2c-63de-4e81-9a27-5cb8d103e6f2</para>
            /// </summary>
            [NameInMap("ScheduledMessageId")]
            [Validation(Required=false)]
            public string ScheduledMessageId { get; set; }

            /// <summary>
            /// <para>The trigger type of the first run of the scheduled task. This parameter is returned only when the task run record provides a trigger type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>scheduled</para>
            /// </summary>
            [NameInMap("ScheduledTriggerType")]
            [Validation(Required=false)]
            public string ScheduledTriggerType { get; set; }

            /// <summary>
            /// <para>The session status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>idle</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1785919275</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether more pages exist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("HasMore")]
        [Validation(Required=false)]
        public string HasMore { get; set; }

        /// <summary>
        /// <para>The Settings for the number of entries per page during paging in a paged query. Valid values: 1 to 100. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public long? Limit { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FE9C65D7-930F-57A5-A207-8C396329****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
