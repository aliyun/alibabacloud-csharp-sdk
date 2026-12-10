// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeAvailableModelsRequest : TeaModel {
        /// <summary>
        /// <para>The deployment form used for filtering. Valid values: shared and dedicated. This parameter is independent of the ModelType asset type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dedicated</para>
        /// </summary>
        [NameInMap("DeployForm")]
        [Validation(Required=false)]
        public string DeployForm { get; set; }

        /// <summary>
        /// <para>The Kubernetes cluster type, such as aideploy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aideploy</para>
        /// </summary>
        [NameInMap("KubeType")]
        [Validation(Required=false)]
        public string KubeType { get; set; }

        /// <summary>
        /// <para>The model name for exact matching. For custom models, you can also query by the registered asset name CustomModelName.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-qwen3</para>
        /// </summary>
        [NameInMap("ModelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The model type. Valid values: custom and public. If this parameter is not specified, all models are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("ModelType")]
        [Validation(Required=false)]
        public string ModelType { get; set; }

        /// <summary>
        /// <para>Specifies whether to query only the pricing catalog. If this parameter is set to true, ModelName must be specified, and ModelType must be set to public or custom. If this parameter is explicitly set to false, the value is passed through as is. If this parameter is omitted, no default value is injected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("PricingOnly")]
        [Validation(Required=false)]
        public bool? PricingOnly { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The model fine-tuning architecture. If this parameter is omitted, the platform uses the default value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>swift</para>
        /// </summary>
        [NameInMap("TuneArch")]
        [Validation(Required=false)]
        public string TuneArch { get; set; }

    }

}
