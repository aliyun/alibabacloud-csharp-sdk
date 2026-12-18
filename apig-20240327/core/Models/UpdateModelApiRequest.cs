// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateModelApiRequest : TeaModel {
        /// <summary>
        /// <para>The access prefix of the API. The default value is / when created. If this parameter is omitted during an update, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/beta</para>
        /// </summary>
        [NameInMap("basePath")]
        [Validation(Required=false)]
        public string BasePath { get; set; }

        /// <summary>
        /// <para>The description of the model API. If this parameter is omitted during an update, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Model API for business integration</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the direct supply fallback. If this parameter is omitted during an update, the original value is retained. An explicit value of false disables the feature.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("directSupplyFallbackEnabled")]
        [Validation(Required=false)]
        public bool? DirectSupplyFallbackEnabled { get; set; }

        /// <summary>
        /// <para>The IDs of the selected custom or instance default domain names. This parameter must be explicitly non-empty when created. If this parameter is omitted during an update, the original value is retained. When submitted, the entire list is replaced and cannot be empty.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("domainIds")]
        [Validation(Required=false)]
        public List<string> DomainIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable consumer API key authentication. If this parameter is omitted during an update, the original value is retained. The type is fixed to Apikey or Custom.</para>
        /// </summary>
        [NameInMap("enableAuth")]
        [Validation(Required=false)]
        public bool? EnableAuth { get; set; }

        /// <summary>
        /// <para>The timeout period for waiting for the backend to return the first byte.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30000</para>
        /// </summary>
        [NameInMap("firstByteTimeout")]
        [Validation(Required=false)]
        public int? FirstByteTimeout { get; set; }

        /// <summary>
        /// <para>The model selection. This parameter is required when created. If this parameter is omitted during an update, the original value is retained. When submitted, the entire list is replaced.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("modelSelection")]
        [Validation(Required=false)]
        public ModelSelection ModelSelection { get; set; }

        /// <summary>
        /// <para>The model selection delta. This parameter is supported only by the new version of ModelAPI in minimalist mode. It merges the incremental operations of models and model groups in the current request into the current open scope. This parameter is mutually exclusive with modelSelection and cannot be null or an empty delta. The standard update and release process is followed.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("modelSelectionDelta")]
        [Validation(Required=false)]
        public ModelSelectionDelta ModelSelectionDelta { get; set; }

        /// <summary>
        /// <para>The name of the model API. If this parameter is omitted or set to null, the original value is retained. When submitted, the value must not be empty after leading and trailing whitespaces are trimmed, must be up to 128 UTF-8 bytes in length, and cannot contain at signs (@) or forward slashes (/). Changing the name does not change the API ID or access prefix.</para>
        /// 
        /// <b>Example:</b>
        /// <para>beta-model-api</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The policy configurations, which apply only to AI request logs and AI security protection. If this parameter is omitted during an update, the original value is retained. When submitted, the two types of inline policies are entirely replaced. An empty array clears both types. Independent token quotas are not affected.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("policyConfigs")]
        [Validation(Required=false)]
        public List<ModelApiPolicyConfig> PolicyConfigs { get; set; }

    }

}
