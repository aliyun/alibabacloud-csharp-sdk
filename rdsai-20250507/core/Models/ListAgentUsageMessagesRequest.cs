// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListAgentUsageMessagesRequest : TeaModel {
        /// <summary>
        /// <para>The conversation UUID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>14bd2b24-0cb1-4b13-8c58-ec472830824f</para>
        /// </summary>
        [NameInMap("ConversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>The NextCursor returned by the previous query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-02T08:15:42|7f4a9b2c-63de-4e81-9a27-5cb8d103e6f2</para>
        /// </summary>
        [NameInMap("Cursor")]
        [Validation(Required=false)]
        public string Cursor { get; set; }

        /// <summary>
        /// <para>The number of items per page. Valid values: 1 to 100. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The model IDs, separated by commas. If a match is found, the total consumption of the conversation or message is displayed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>deepseek-v4.1-flash</para>
        /// </summary>
        [NameInMap("ModelIds")]
        [Validation(Required=false)]
        public string ModelIds { get; set; }

        /// <summary>
        /// <para>The calendar month in YYYY-MM format. If omitted, all settled usage for the conversation is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12</para>
        /// </summary>
        [NameInMap("Month")]
        [Validation(Required=false)]
        public string Month { get; set; }

    }

}
