// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class ItemsEngineConfigsValue : TeaModel {
        /// <summary>
        /// <para>The preview of the complete startup command generated for the current model based on the selected specification and inference engine. This is for display purposes only. DirectCommand is submitted only when the user explicitly overrides the command.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vllm serve /model/Qwen3-32B --tensor-parallel-size 4 --port 5000</para>
        /// </summary>
        [NameInMap("CommandPreview")]
        [Validation(Required=false)]
        public string CommandPreview { get; set; }

        /// <summary>
        /// <para>The explicitly overridden model startup command. This parameter is empty if not configured.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vllm serve /model/Qwen3-32B --tensor-parallel-size 4 --port 5000</para>
        /// </summary>
        [NameInMap("DirectCommand")]
        [Validation(Required=false)]
        public string DirectCommand { get; set; }

        /// <summary>
        /// <para>The default model parameters for the inference engine. The case of business keys and the value types of nested JSON are preserved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;--max-model-len&quot;:32768}</para>
        /// </summary>
        [NameInMap("ModelParams")]
        [Validation(Required=false)]
        public Dictionary<string, object> ModelParams { get; set; }

    }

}
