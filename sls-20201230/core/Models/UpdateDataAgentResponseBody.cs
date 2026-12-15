// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateDataAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of names of context models associated with the DataAgent after the update.</para>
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
        /// <para>The updated description of the DataAgent. An empty string is returned if it is not set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analyzes order and revenue-related logs and outputs daily summary reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The updated display name. An empty string <c>&quot;&quot;</c> is returned if it is not set (it is not backfilled with <c>name</c>). When displaying, fall back to <c>displayName || name</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order analysis assistant</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The name of the DataAgent, which is the same as the name passed in the request path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-analysis-agent</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ARN of the RAM role assumed by the DataAgent after the update. The format is acs:ram::123456789012****:role/<role name>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::123456789012****:role/sls-dataagent-role</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The updated system prompt. An empty string is returned if it is not set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are a data analysis assistant in the order domain. Only answer questions related to orders and revenue. When uncertain, explain the reason instead of guessing</para>
        /// </summary>
        [NameInMap("systemPrompt")]
        [Validation(Required=false)]
        public string SystemPrompt { get; set; }

        /// <summary>
        /// <para>The time when this update takes effect. The format is the same as createdAt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-14T11:20:35Z</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account to which the DataAgent belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789012****</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
