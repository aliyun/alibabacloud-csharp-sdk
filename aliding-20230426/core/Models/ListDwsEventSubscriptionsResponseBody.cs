// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aliding20230426.Models
{
    public class ListDwsEventSubscriptionsResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("hasMore")]
        [Validation(Required=false)]
        public bool? HasMore { get; set; }

        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListDwsEventSubscriptionsResponseBodyItems> Items { get; set; }
        public class ListDwsEventSubscriptionsResponseBodyItems : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("activeItemCount")]
            [Validation(Required=false)]
            public int? ActiveItemCount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>user_im_message_receive_group</para>
            /// </summary>
            [NameInMap("eventKey")]
            [Validation(Required=false)]
            public string EventKey { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1797925556000</para>
            /// </summary>
            [NameInMap("gmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1797926002000</para>
            /// </summary>
            [NameInMap("gmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            [NameInMap("items")]
            [Validation(Required=false)]
            public List<ListDwsEventSubscriptionsResponseBodyItemsItems> Items { get; set; }
            public class ListDwsEventSubscriptionsResponseBodyItemsItems : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>APP_UNSUBSCRIBE</para>
                /// </summary>
                [NameInMap("cancelReason")]
                [Validation(Required=false)]
                public string CancelReason { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>{&quot;openConversationId&quot;:&quot;cid+H54/dXSvbqLg3j1J560qw==&quot;}</para>
                /// </summary>
                [NameInMap("filterRule")]
                [Validation(Required=false)]
                public string FilterRule { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1797925556000</para>
                /// </summary>
                [NameInMap("gmtCreate")]
                [Validation(Required=false)]
                public long? GmtCreate { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1797925936000</para>
                /// </summary>
                [NameInMap("gmtModified")]
                [Validation(Required=false)]
                public long? GmtModified { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>ACTIVE</para>
                /// </summary>
                [NameInMap("state")]
                [Validation(Required=false)]
                public string State { get; set; }

            }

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
            [NameInMap("totalItemCount")]
            [Validation(Required=false)]
            public int? TotalItemCount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>375509</para>
            /// </summary>
            [NameInMap("userId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("nextCursorId")]
        [Validation(Required=false)]
        public long? NextCursorId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0FAAEC9C-C6C8-5C87-AF8E-1195889BBXXX</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
