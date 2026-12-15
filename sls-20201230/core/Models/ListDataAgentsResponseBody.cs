// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListDataAgentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of DataAgents, sorted by creation time in descending order. An empty array is returned if no matching results are found.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListDataAgentsResponseBodyItems> Items { get; set; }
        public class ListDataAgentsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The list of context model names associated with the DataAgent.</para>
            /// </summary>
            [NameInMap("contextModels")]
            [Validation(Required=false)]
            public List<string> ContextModels { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 format in the UTC time zone, accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-14T10:00:03Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The description of the DataAgent. An empty string is returned if not set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Responsible for analyzing order and revenue-related logs and generating daily summary reports</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The display name. An empty string is returned if not set, and it is not backfilled with the name value. When displaying, fall back to displayName || name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Order analysis assistant</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The name of the DataAgent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>order-analysis-agent</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ARN of the RAM role assumed by the DataAgent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::123456789012****:role/sls-dataagent-role</para>
            /// </summary>
            [NameInMap("roleArn")]
            [Validation(Required=false)]
            public string RoleArn { get; set; }

            /// <summary>
            /// <para>The system prompt of the DataAgent. An empty string is returned if not set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a data analysis assistant for the order domain. Only answer questions related to orders and revenue. If you are unsure, explain the reason instead of guessing</para>
            /// </summary>
            [NameInMap("systemPrompt")]
            [Validation(Required=false)]
            public string SystemPrompt { get; set; }

            /// <summary>
            /// <para>The time of the last update. The format is the same as createdAt.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-15T09:20:31Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The pagination cursor for the next page. This field is not returned when the last page is reached, and no further requests are needed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MjAyNi0wOC0xNFQxMDowMDowM1oAbXktYWdlbnQ</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
