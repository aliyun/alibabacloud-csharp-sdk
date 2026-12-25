// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ExperimentConfig : TeaModel {
        /// <summary>
        /// <para>The ID of the endpoint connector. This parameter is required when the mode is set to user or agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>otv-odezh-1x1h75w7330v19783f2n4ootvro96751</para>
        /// </summary>
        [NameInMap("endpointConnectorId")]
        [Validation(Required=false)]
        public string EndpointConnectorId { get; set; }

        /// <summary>
        /// <para>The experiment label (A/B/C/D/E).</para>
        /// 
        /// <b>Example:</b>
        /// <para>A</para>
        /// </summary>
        [NameInMap("label")]
        [Validation(Required=false)]
        public string Label { get; set; }

        /// <summary>
        /// <para>The model name. Set this parameter to agent for agent scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-max</para>
        /// </summary>
        [NameInMap("modelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The model parameters.</para>
        /// </summary>
        [NameInMap("modelParameters")]
        [Validation(Required=false)]
        public ModelParameters ModelParameters { get; set; }

        /// <summary>
        /// <para>The model provider. Valid values: dashscope (default), user, and agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dashscope</para>
        /// </summary>
        [NameInMap("modelProvider")]
        [Validation(Required=false)]
        public string ModelProvider { get; set; }

        /// <summary>
        /// <para>The experiment name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>baseline</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The prompt message template. This template supports the {{variable name}} placeholder.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;role&quot;:&quot;user&quot;,&quot;content&quot;:&quot;Please answer: {{question}}&quot;}]</para>
        /// </summary>
        [NameInMap("promptTemplate")]
        [Validation(Required=false)]
        public List<PromptTemplateItem> PromptTemplate { get; set; }

        /// <summary>
        /// <para>The request body template for the agent. This parameter is required in agent mode and supports the {{variable name}} placeholder.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;input&quot;:&quot;{{question}}&quot;}</para>
        /// </summary>
        [NameInMap("requestBodyTemplate")]
        [Validation(Required=false)]
        public string RequestBodyTemplate { get; set; }

        /// <summary>
        /// <para>The request header template for the agent. This parameter is optional in agent mode and supports the {{variable name}} placeholder.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Content-Type: application/json&quot; }</para>
        /// </summary>
        [NameInMap("requestHeaderTemplate")]
        [Validation(Required=false)]
        public string RequestHeaderTemplate { get; set; }

        /// <summary>
        /// <para>The request method for the agent. Valid values: POST (default) and GET.</para>
        /// 
        /// <b>Example:</b>
        /// <para>POST</para>
        /// </summary>
        [NameInMap("requestMethod")]
        [Validation(Required=false)]
        public string RequestMethod { get; set; }

    }

}
