// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateDataAgentRequest : TeaModel {
        /// <summary>
        /// <para>The list of context model names associated with the DataAgent. Context models provide business semantics (data sources, metrics, dimensions, and terms) for the DataAgent. After association, the DataAgent can locate your log data when answering questions.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("contextModels")]
        [Validation(Required=false)]
        public List<string> ContextModels { get; set; }

        /// <summary>
        /// <para>The description of the DataAgent. It is used to describe its scope of responsibilities and applicable scenarios. It is only for display and search purposes and does not affect runtime behavior. The keyword parameter in the list operation performs fuzzy matching with this description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Responsible for analyzing order and revenue-related logs and outputting daily summary reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name. A short title for UI display. It can contain Chinese characters, spaces, and punctuation marks, with a maximum length of 256 characters (calculated by character count, not byte count). If this parameter is not passed or an empty string is passed, it indicates that it is not set. In this case, the operation returns an empty string <c>&quot;&quot;</c> (it is not backfilled with <c>name</c>). For display, you can fall back to <c>displayName || name</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order Analysis Assistant</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The name of the DataAgent. It must be unique within the same account. It can contain only uppercase and lowercase letters, digits, underscores (_), and hyphens (-), and must be 4 to 128 characters in length. It cannot be modified after creation. Subsequent queries, updates, and deletions of the DataAgent and its sessions use this name to locate the resource.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-analysis-agent</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ARN of the RAM role that the DataAgent assumes to access resources in your account. The format is acs:ram::<Alibaba Cloud account UID>:role/<Role name>. The role must allow Simple Log Service to assume it so that the DataAgent can read your data with its permissions. If you call this operation as a RAM user or by assuming a role, the caller must also have the ram:PassRole permission for the role. Otherwise, a 401 error is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::123456789012****:role/sls-dataagent-role</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The system prompt of the DataAgent. It is used to set its role positioning, capability boundaries, and response style.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are a data analytics assistant in the order domain. Only answer questions related to orders and revenue. If you are unsure, explain the reason instead of guessing</para>
        /// </summary>
        [NameInMap("systemPrompt")]
        [Validation(Required=false)]
        public string SystemPrompt { get; set; }

    }

}
