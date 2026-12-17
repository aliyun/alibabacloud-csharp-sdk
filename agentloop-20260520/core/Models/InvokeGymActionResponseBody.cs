// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class InvokeGymActionResponseBody : TeaModel {
        /// <summary>
        /// <para>Accepted gym action name</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>Gym resource snapshot after accepting the action (assets omitted)</para>
        /// </summary>
        [NameInMap("gym")]
        [Validation(Required=false)]
        public Gym Gym { get; set; }

        /// <summary>
        /// <para>Request ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-4D4E-8F6A-7B8C9D0E1F2A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Trigger ID for this action, used to correlate and query execution results in gym.actions of the GetGym response</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke-001</para>
        /// </summary>
        [NameInMap("triggerId")]
        [Validation(Required=false)]
        public string TriggerId { get; set; }

    }

}
