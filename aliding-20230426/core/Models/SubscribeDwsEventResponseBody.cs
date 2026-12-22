// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aliding20230426.Models
{
    public class SubscribeDwsEventResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>user_im_message_receive_group</para>
        /// </summary>
        [NameInMap("eventKey")]
        [Validation(Required=false)]
        public string EventKey { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("failedCount")]
        [Validation(Required=false)]
        public int? FailedCount { get; set; }

        [NameInMap("items")]
        [Validation(Required=false)]
        public List<SubscribeDwsEventResponseBodyItems> Items { get; set; }
        public class SubscribeDwsEventResponseBodyItems : TeaModel {
            [NameInMap("condition")]
            [Validation(Required=false)]
            public SubscribeDwsEventResponseBodyItemsCondition Condition { get; set; }
            public class SubscribeDwsEventResponseBodyItemsCondition : TeaModel {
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
            /// <b>Example:</b>
            /// <para>SUBSCRIBE_FAILED</para>
            /// </summary>
            [NameInMap("errorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            [NameInMap("errorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;openConversationId&quot;:&quot;cid+H54/dXSvbqLg3j1J560qw==&quot;}</para>
            /// </summary>
            [NameInMap("filterRule")]
            [Validation(Required=false)]
            public string FilterRule { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0FAAEC9C-C6C8-5C87-AF8E-1195889BBXXX</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>ACTIVE</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>asub_7c8b6e4f574c40acb1be73580cb29041</para>
        /// </summary>
        [NameInMap("subscriptionId")]
        [Validation(Required=false)]
        public string SubscriptionId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("successCount")]
        [Validation(Required=false)]
        public int? SuccessCount { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>375509</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
