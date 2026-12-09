// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class CreateIndexTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E1136AE9-4E49-4585-9358-6FDD2A6D****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the data stream. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables the data stream.</description></item>
        /// <item><description>false: disables the data stream. This is the default value.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("dataStream")]
        [Validation(Required=false)]
        public bool? DataStream { get; set; }

        /// <summary>
        /// <para>The name of the lifecycle policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>policy-1</para>
        /// </summary>
        [NameInMap("ilmPolicy")]
        [Validation(Required=false)]
        public string IlmPolicy { get; set; }

        /// <summary>
        /// <para>The regular expression for the index pattern.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("indexPatterns")]
        [Validation(Required=false)]
        public List<string> IndexPatterns { get; set; }

        /// <summary>
        /// <para>The name of the index template.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>index-template</para>
        /// </summary>
        [NameInMap("indexTemplate")]
        [Validation(Required=false)]
        public string IndexTemplate { get; set; }

        /// <summary>
        /// <para>The priority of the cluster index template. A larger value indicates a higher priority.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The template settings. For more information, see <a href="https://www.elastic.co/guide/en/elasticsearch/reference/current/indices-put-template.html#multiple-component-templates">Multiple Component Templates</a>.</para>
        /// </summary>
        [NameInMap("template")]
        [Validation(Required=false)]
        public CreateIndexTemplateRequestTemplate Template { get; set; }
        public class CreateIndexTemplateRequestTemplate : TeaModel {
            /// <summary>
            /// <para>The aliases.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;mydata&quot;:{}}</para>
            /// </summary>
            [NameInMap("aliases")]
            [Validation(Required=false)]
            public string Aliases { get; set; }

            /// <summary>
            /// <para>The mappings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;properties&quot;:{&quot;created_at&quot;:{&quot;format&quot;:&quot;EEE MMM dd HH:mm:ss Z yyyy&quot;,&quot;type&quot;:&quot;date&quot;},&quot;host_name&quot;:{&quot;type&quot;:&quot;keyword&quot;}}}</para>
            /// </summary>
            [NameInMap("mappings")]
            [Validation(Required=false)]
            public string Mappings { get; set; }

            /// <summary>
            /// <para>The settings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;index.number_of_shards&quot;:&quot;1&quot;}</para>
            /// </summary>
            [NameInMap("settings")]
            [Validation(Required=false)]
            public string Settings { get; set; }

        }

    }

}
