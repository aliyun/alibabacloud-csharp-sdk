// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIntegrationPolicyResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>CD8BA7D6-995D-578D-9941-78B0FECD14B5</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The resource information.</para>
        /// </summary>
        [NameInMap("resources")]
        [Validation(Required=false)]
        public List<ListIntegrationPolicyResourcesResponseBodyResources> Resources { get; set; }
        public class ListIntegrationPolicyResourcesResponseBodyResources : TeaModel {
            /// <summary>
            /// <para>The API version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1</para>
            /// </summary>
            [NameInMap("apiVersion")]
            [Validation(Required=false)]
            public string ApiVersion { get; set; }

            /// <summary>
            /// <para>The name of the current resource. This field is read-only.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pod</para>
            /// </summary>
            [NameInMap("kind")]
            [Validation(Required=false)]
            public string Kind { get; set; }

            /// <summary>
            /// <para>The resource metadata.</para>
            /// </summary>
            [NameInMap("metadata")]
            [Validation(Required=false)]
            public ListIntegrationPolicyResourcesResponseBodyResourcesMetadata Metadata { get; set; }
            public class ListIntegrationPolicyResourcesResponseBodyResourcesMetadata : TeaModel {
                /// <summary>
                /// <para>The annotations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;prometheus.io/path&quot;:&quot;/metrics&quot;}</para>
                /// </summary>
                [NameInMap("annotations")]
                [Validation(Required=false)]
                public Dictionary<string, string> Annotations { get; set; }

                /// <summary>
                /// <para>The labels of the resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;app&quot;:&quot;cms-exporter&quot;}</para>
                /// </summary>
                [NameInMap("labels")]
                [Validation(Required=false)]
                public Dictionary<string, string> Labels { get; set; }

                /// <summary>
                /// <para>The name of the resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mysql-exporter</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The namespace of the resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>arms-prom</para>
                /// </summary>
                [NameInMap("namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

            }

            /// <summary>
            /// <para>The resource specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxx</para>
            /// </summary>
            [NameInMap("spec")]
            [Validation(Required=false)]
            public object Spec { get; set; }

            /// <summary>
            /// <para>The resource status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxx</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public object Status { get; set; }

        }

    }

}
