// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class SubmitAgentToolResultRequest : TeaModel {
        /// <summary>
        /// <para>The text of the tool result, which is the user&quot;s response to the follow-up question. Maximum length: 8,000 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Select Option 1: Use the basic edition of Cloud Backup for ECS file backup</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The event ID of the associated custom tool calling invoke (the event ID of agent.custom_tool_use).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>evt_00***2gh8</para>
        /// </summary>
        [NameInMap("CustomToolUseId")]
        [Validation(Required=false)]
        public string CustomToolUseId { get; set; }

        /// <summary>
        /// <para>Specifies whether the tool execution encountered an error. Default value: false.</para>
        /// </summary>
        [NameInMap("IsError")]
        [Validation(Required=false)]
        public bool? IsError { get; set; }

    }

}
