// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class UpdateModelProviderTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The model provider configuration.</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public UpdateModelProviderTemplateRequestConfig Config { get; set; }
        public class UpdateModelProviderTemplateRequestConfig : TeaModel {
            /// <summary>
            /// <para>The API key of the model service, used for authentication. The key is encrypted and stored after creation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sk-xxxxxxxxxxxxxxxxxxxx</para>
            /// </summary>
            [NameInMap("ApiKey")]
            [Validation(Required=false)]
            public string ApiKey { get; set; }

            /// <summary>
            /// <para>The API protocol type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>openai-completions</para>
            /// </summary>
            [NameInMap("ApiType")]
            [Validation(Required=false)]
            public string ApiType { get; set; }

            /// <summary>
            /// <para>The base API URL of the model service.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://dashscope.aliyuncs.com/compatible-mode/v1">https://dashscope.aliyuncs.com/compatible-mode/v1</a></para>
            /// </summary>
            [NameInMap("BaseUrl")]
            [Validation(Required=false)]
            public string BaseUrl { get; set; }

        }

        /// <summary>
        /// <para>The description of the model provider template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Model Studio provider</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Wuying secure gateway proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableWuyingProxy")]
        [Validation(Required=false)]
        public bool? EnableWuyingProxy { get; set; }

        /// <summary>
        /// <para>The name of the model provider template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Model Studio</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the model provider template.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mpt-xxxx</para>
        /// </summary>
        [NameInMap("ProviderTemplateId")]
        [Validation(Required=false)]
        public string ProviderTemplateId { get; set; }

    }

}
