// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListAgentUsageMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The settled message usage for the specified conversation. The usage type can be free, postpay, included, or mixed.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListAgentUsageMessagesResponseBodyData Data { get; set; }
        public class ListAgentUsageMessagesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The settled message usage records on the current page.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListAgentUsageMessagesResponseBodyDataItems> Items { get; set; }
            public class ListAgentUsageMessagesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The UUID of the associated instant messaging (IM) channel. This parameter can be empty if there is no associated IM channel or if the channel is invisible to the caller.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c72ca8e4-70f7-4a2a-9a09-c3c35c4738ec</para>
                /// </summary>
                [NameInMap("ChannelId")]
                [Validation(Required=false)]
                public string ChannelId { get; set; }

                /// <summary>
                /// <para>The ID of the associated flow. This parameter can be empty if no visible association exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>flow-0bf1640de8714271a2d5</para>
                /// </summary>
                [NameInMap("FlowId")]
                [Validation(Required=false)]
                public string FlowId { get; set; }

                /// <summary>
                /// <para>The execution completion time corresponding to the most recent usage settlement for the record. The time is recorded in UTC, with the date and time separated by T. Fractional seconds are allowed, and the time zone suffix is omitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-02T08:15:42</para>
                /// </summary>
                [NameInMap("LastUsedAt")]
                [Validation(Required=false)]
                public string LastUsedAt { get; set; }

                /// <summary>
                /// <para>The UUID of the message that generated the usage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7f4a9b2c-63de-4e81-9a27-5cb8d103e6f2</para>
                /// </summary>
                [NameInMap("MessageId")]
                [Validation(Required=false)]
                public string MessageId { get; set; }

                /// <summary>
                /// <para>The list of model IDs that generated the usage.</para>
                /// </summary>
                [NameInMap("Models")]
                [Validation(Required=false)]
                public List<string> Models { get; set; }

                /// <summary>
                /// <para>The message source. A value of chat indicates a regular conversation, im indicates instant messaging, and scheduled_task indicates a scheduled task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>im</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The settled usage for the record, in credits, rounded to one decimal place.</para>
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
            /// <para>The cursor for the next page. This parameter is empty when the end of the list is reached.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-02T08:15:42|7f4a9b2c-63de-4e81-9a27-5cb8d103e6f2</para>
            /// </summary>
            [NameInMap("NextCursor")]
            [Validation(Required=false)]
            public string NextCursor { get; set; }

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
