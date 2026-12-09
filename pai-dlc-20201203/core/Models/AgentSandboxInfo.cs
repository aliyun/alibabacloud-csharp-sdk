// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class AgentSandboxInfo : TeaModel {
        /// <summary>
        /// <para>The number of CPU cores. This value is null if not collected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("CPUCount")]
        [Validation(Required=false)]
        public long? CPUCount { get; set; }

        /// <summary>
        /// <para>The collection time in UTC RFC3339 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-30T06:00:00.500Z</para>
        /// </summary>
        [NameInMap("CollectedAt")]
        [Validation(Required=false)]
        public string CollectedAt { get; set; }

        /// <summary>
        /// <para>The total disk capacity in bytes. This value is null if not collected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21474836480</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("DiskTotal")]
        [Validation(Required=false)]
        public long? DiskTotal { get; set; }

        /// <summary>
        /// <para>The memory size in MB. This value is null if not collected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4096</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("MemoryMB")]
        [Validation(Required=false)]
        public long? MemoryMB { get; set; }

    }

}
