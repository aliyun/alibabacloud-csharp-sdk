// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLJobSettings : TeaModel {
        /// <summary>
        /// <para>The key-value conventions for advanced settings inherited from DLC. Runtime values must be strings and keys cannot be empty. Whether specific options take effect depends on the support of the runtime environment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;EnableDinD&quot;:&quot;true&quot;}</para>
        /// </summary>
        [NameInMap("AdvancedSettings")]
        [Validation(Required=false)]
        public Dictionary<string, object> AdvancedSettings { get; set; }

        /// <summary>
        /// <para>The ID of the user associated with the job, which follows the trusted caller rules of DLC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>166924</para>
        /// </summary>
        [NameInMap("BusinessUserId")]
        [Validation(Required=false)]
        public string BusinessUserId { get; set; }

        /// <summary>
        /// <para>The caller identifier, which is consistent with DLC Settings.Caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pai-cli</para>
        /// </summary>
        [NameInMap("Caller")]
        [Validation(Required=false)]
        public string Caller { get; set; }

        /// <summary>
        /// <para>The RDMA configuration inherited from DLC, where its effectiveness depends on the quota and runtime environment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableRDMA")]
        [Validation(Required=false)]
        public bool? EnableRDMA { get; set; }

        /// <summary>
        /// <para>The workflow ID, which is consistent with DLC Settings.PipelineId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pid-123456</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        /// <summary>
        /// <para>The DLC job tags, where the scenario uses rls.scene.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;rls.scene&quot;:&quot;code-rl&quot;}</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public Dictionary<string, string> Tags { get; set; }

    }

}
