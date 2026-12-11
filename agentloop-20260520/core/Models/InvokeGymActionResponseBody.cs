// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class InvokeGymActionResponseBody : TeaModel {
        /// <summary>
        /// <para>The name of the accepted gym action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The snapshot of the gym resource after the action is accepted. The assets are omitted.</para>
        /// </summary>
        [NameInMap("gym")]
        [Validation(Required=false)]
        public Gym Gym { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-4D4E-8F6A-7B8C9D0E1F2A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The trigger ID of the current action. You can use this ID to query the execution result in the gym.actions list of the GetGym response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke-001</para>
        /// </summary>
        [NameInMap("triggerId")]
        [Validation(Required=false)]
        public string TriggerId { get; set; }

    }

}
