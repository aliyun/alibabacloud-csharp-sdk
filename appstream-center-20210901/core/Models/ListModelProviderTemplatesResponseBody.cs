// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListModelProviderTemplatesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of returned data objects.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListModelProviderTemplatesResponseBodyData> Data { get; set; }
        public class ListModelProviderTemplatesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The JSON object of the model provider configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;api&quot;: &quot;openai-completions&quot;,
            ///     &quot;apiKey&quot;: &quot;sk-xxxx&quot;,
            ///     &quot;baseUrl&quot;: &quot;<a href="https://dashscope.aliyuncs.com/compatible-mode/v1">https://dashscope.aliyuncs.com/compatible-mode/v1</a>&quot;
            /// }</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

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
            /// <para>Indicates whether the Wuying security gateway proxy is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableWuyingProxy")]
            [Validation(Required=false)]
            public bool? EnableWuyingProxy { get; set; }

            /// <summary>
            /// <para>The number of added models visible to the caller under this configuration. If the configuration is empty, 0 is returned.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ModelCount")]
            [Validation(Required=false)]
            public int? ModelCount { get; set; }

            /// <summary>
            /// <para>The visible model groups that the provider configuration has joined. The groups are sorted by group ID in ascending order. If no groups are joined, an empty array is returned.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;ModelTemplateId&quot;:&quot;mt-123456&quot;,&quot;ModelTemplateName&quot;:&quot;研发组&quot;}]</para>
            /// </summary>
            [NameInMap("ModelTemplates")]
            [Validation(Required=false)]
            public List<ListModelProviderTemplatesResponseBodyDataModelTemplates> ModelTemplates { get; set; }
            public class ListModelProviderTemplatesResponseBodyDataModelTemplates : TeaModel {
                /// <summary>
                /// <para>The model group ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mt-123456</para>
                /// </summary>
                [NameInMap("ModelTemplateId")]
                [Validation(Required=false)]
                public string ModelTemplateId { get; set; }

                /// <summary>
                /// <para>The current name of the model group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>R&amp;D group</para>
                /// </summary>
                [NameInMap("ModelTemplateName")]
                [Validation(Required=false)]
                public string ModelTemplateName { get; set; }

            }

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
            /// <para>The name of the model provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>bailian</para>
            /// </summary>
            [NameInMap("ProviderName")]
            [Validation(Required=false)]
            public string ProviderName { get; set; }

            /// <summary>
            /// <para>The model provider template ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mpt-xxxx</para>
            /// </summary>
            [NameInMap("ProviderTemplateId")]
            [Validation(Required=false)]
            public string ProviderTemplateId { get; set; }

            /// <summary>
            /// <para>The model provider type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WuyingCredit</para>
            /// </summary>
            [NameInMap("ProviderType")]
            [Validation(Required=false)]
            public string ProviderType { get; set; }

            /// <summary>
            /// <para>Indicates whether the platform supports connection tests for the provider configuration. A value of true indicates that connection tests are supported. A value of false indicates that connection tests are not supported. This field does not indicate whether the current credentials are valid.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportConnectionTest")]
            [Validation(Required=false)]
            public bool? SupportConnectionTest { get; set; }

            /// <summary>
            /// <para>The ProviderKey of the Wuying security gateway proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wuying-key-12345</para>
            /// </summary>
            [NameInMap("WuyingProviderKey")]
            [Validation(Required=false)]
            public string WuyingProviderKey { get; set; }

        }

        /// <summary>
        /// <para>The current page number of the query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
