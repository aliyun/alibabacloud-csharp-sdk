// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateDataAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of context model names associated with the DataAgent.</para>
        /// </summary>
        [NameInMap("contextModels")]
        [Validation(Required=false)]
        public List<string> ContextModels { get; set; }

        /// <summary>
        /// <para>The creation time. The time is in ISO 8601 format in the UTC time zone and accurate to seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-14T10:00:03Z</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>The description of the DataAgent. An empty string is returned if it is not set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Responsible for analyzing order and revenue-related logs and outputting daily summary reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name. An empty string <c>&quot;&quot;</c> is returned if it is not set (it is not backfilled with <c>name</c>). For display, fall back to <c>displayName || name</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order Analysis Assistant</para>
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
        /// <para>The system prompt of the DataAgent. An empty string is returned if it is not set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are a data analytics assistant in the order domain. Only answer questions related to orders and revenue. If you are unsure, explain the reason instead of guessing</para>
        /// </summary>
        [NameInMap("systemPrompt")]
        [Validation(Required=false)]
        public string SystemPrompt { get; set; }

        /// <summary>
        /// <para>The time of the last update. The format is the same as that of createdAt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-15T09:20:31Z</para>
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
