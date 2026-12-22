// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aliding20230426.Models
{
    public class UnsubscribeDwsEventRequest : TeaModel {
        [NameInMap("filterConditions")]
        [Validation(Required=false)]
        public List<UnsubscribeDwsEventRequestFilterConditions> FilterConditions { get; set; }
        public class UnsubscribeDwsEventRequestFilterConditions : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;primary&quot;]</para>
            /// </summary>
            [NameInMap("calendarIds")]
            [Validation(Required=false)]
            public List<string> CalendarIds { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;eventCreated&quot;,&quot;eventUpdated&quot;]</para>
            /// </summary>
            [NameInMap("changeTypes")]
            [Validation(Required=false)]
            public List<string> ChangeTypes { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cid+H54/dXSvbqLg3j1J560qw==</para>
            /// </summary>
            [NameInMap("openConversationId")]
            [Validation(Required=false)]
            public string OpenConversationId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>dentryUuid_xxx</para>
            /// </summary>
            [NameInMap("resourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>team_file</para>
            /// </summary>
            [NameInMap("resourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;creator&quot;,&quot;executor&quot;]</para>
            /// </summary>
            [NameInMap("roleTypes")]
            [Validation(Required=false)]
            public List<string> RoleTypes { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>363784</para>
            /// </summary>
            [NameInMap("targetUserId")]
            [Validation(Required=false)]
            public string TargetUserId { get; set; }

        }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asub_7c8b6e4f574c40acb1be73580cb29041</para>
        /// </summary>
        [NameInMap("subscriptionId")]
        [Validation(Required=false)]
        public string SubscriptionId { get; set; }

    }

}
