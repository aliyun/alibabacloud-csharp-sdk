// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class UpdateOptimizeTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The version number and update time returned when saving managed backtesting configurations. Idempotent replays return the original receipt from the first save.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;revision&quot;:19,&quot;updateTime&quot;:&quot;2026-12-15T06:00:00.123456Z&quot;}</para>
        /// </summary>
        [NameInMap("extra")]
        [Validation(Required=false)]
        public Dictionary<string, object> Extra { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-3D4E-5F6G-7H8I9J0K1L2M</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
