// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateLoopieAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The time when the agent was created. This field may be omitted in the creation response. You can call GetLoopieAgent to query it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T08:00:00Z</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>The description submitted in the current request. After a repeated creation, you can call GetLoopieAgent to query the saved description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AgentLoop global assistant</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The business name of the Loopie assistant. This name is used when creating a session.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agentloop_bot</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The time when the agent was last updated. This field may be omitted in the creation response. You can call GetLoopieAgent to query it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T09:00:00Z</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account to which the agent belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
