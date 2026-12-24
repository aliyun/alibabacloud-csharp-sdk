// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListAgentUsageConversationsRequest : TeaModel {
        /// <summary>
        /// <para>The UUIDs of the IM channels. Separate multiple UUIDs with commas (,). This parameter takes effect only when the IM source is selected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c72ca8e4-70f7-4a2a-9a09-c3c35c4738ec</para>
        /// </summary>
        [NameInMap("ChannelIds")]
        [Validation(Required=false)]
        public string ChannelIds { get; set; }

        /// <summary>
        /// <para>The NextCursor returned by the previous query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-02T08:15:42|14bd2b24-0cb1-4b13-8c58-ec472830824f</para>
        /// </summary>
        [NameInMap("Cursor")]
        [Validation(Required=false)]
        public string Cursor { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The model IDs. Separate multiple IDs with commas (,). If a match is found, the total consumption of the session or message is displayed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen4-max</para>
        /// </summary>
        [NameInMap("ModelIds")]
        [Validation(Required=false)]
        public string ModelIds { get; set; }

        /// <summary>
        /// <para>The calendar month in the YYYY-MM format. If omitted, the current month is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12</para>
        /// </summary>
        [NameInMap("Month")]
        [Validation(Required=false)]
        public string Month { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Maximum value: 2147483647. If you specify this parameter, the corresponding page is directly queried. This parameter cannot be used together with a non-empty Cursor. If this parameter is omitted, cursor-based pagination is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The sources. Valid values: chat, im, scheduled_task, and ai_post. Separate multiple values with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>chat,im</para>
        /// </summary>
        [NameInMap("Sources")]
        [Validation(Required=false)]
        public string Sources { get; set; }

        /// <summary>
        /// <para>Filters the usage types aggregated by session or task. Valid values: free, postpay, included, and mixed. Separate multiple values with commas. Only the specified types are matched. The total count is calculated and the results are paginated after filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>postpay</para>
        /// </summary>
        [NameInMap("UsageTypes")]
        [Validation(Required=false)]
        public string UsageTypes { get; set; }

    }

}
