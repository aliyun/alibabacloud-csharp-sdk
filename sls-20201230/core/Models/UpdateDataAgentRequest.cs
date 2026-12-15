// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateDataAgentRequest : TeaModel {
        /// <summary>
        /// <para>The list of names of context models associated with the DataAgent. This parameter is required and must contain at least one context model. The update performs a full replacement. The list submitted in this request becomes the complete set of associations after the update.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("contextModels")]
        [Validation(Required=false)]
        public List<string> ContextModels { get; set; }

        /// <summary>
        /// <para>The description of the DataAgent. It is used to describe its scope of responsibilities and applicable scenarios. It is only for display and search purposes and does not affect runtime behavior. If this parameter is not passed or an empty string is passed, the description is cleared. The keyword parameter in the list operation performs a fuzzy match with this description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analyzes order and revenue-related logs and outputs daily summary reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name, which can be up to 256 characters in length and can contain Chinese characters. <b>This operation performs a full replacement: omitting this field is equivalent to passing an empty string, which clears the existing display name</b>. To retain the existing display name, submit it together with its original value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order analysis assistant</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The ARN of the RAM role assumed by DataAgent to access resources in your account. The format is acs:ram::&lt;Alibaba Cloud account ID&gt;:role/&lt;role name&gt;. This parameter is required. If you call this operation as a RAM user or by assuming a role, the caller must also have the ram:PassRole permission on this role. Otherwise, a 401 error is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::123456789012****:role/sls-dataagent-role</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The system prompt of the DataAgent. It is used to set its role positioning, capability boundaries, and response style. If this parameter is not passed or an empty string is passed, the system prompt is cleared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are a data analysis assistant in the order domain. Only answer questions related to orders and revenue. When uncertain, explain the reason instead of guessing</para>
        /// </summary>
        [NameInMap("systemPrompt")]
        [Validation(Required=false)]
        public string SystemPrompt { get; set; }

    }

}
