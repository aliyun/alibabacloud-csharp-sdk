// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetDatasetResponseBody : TeaModel {
        /// <summary>
        /// <para>The name of the agent space.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sop-agent</para>
        /// </summary>
        [NameInMap("agentSpace")]
        [Validation(Required=false)]
        public string AgentSpace { get; set; }

        /// <summary>
        /// <para>The snapshot information of the open-source license and source attribution when copied from the data marketplace.</para>
        /// </summary>
        [NameInMap("attribution")]
        [Validation(Required=false)]
        public GetDatasetResponseBodyAttribution Attribution { get; set; }
        public class GetDatasetResponseBodyAttribution : TeaModel {
            /// <summary>
            /// <para>The author or publisher of the dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Datacurve AI</para>
            /// </summary>
            [NameInMap("author")]
            [Validation(Required=false)]
            public string Author { get; set; }

            /// <summary>
            /// <para>The ID of the source entry in the data marketplace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>deepswe</para>
            /// </summary>
            [NameInMap("catalogId")]
            [Validation(Required=false)]
            public string CatalogId { get; set; }

            /// <summary>
            /// <para>The SPDX identifier of the open-source license.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Apache-2.0</para>
            /// </summary>
            [NameInMap("license")]
            [Validation(Required=false)]
            public string License { get; set; }

            /// <summary>
            /// <para>The full text of the open-source license.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Apache License, Version 2.0</para>
            /// </summary>
            [NameInMap("licenseText")]
            [Validation(Required=false)]
            public string LicenseText { get; set; }

            /// <summary>
            /// <para>The name of the source dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DeepSWE</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The content of the open-source attribution notice.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DeepSWE by Datacurve AI, licensed under Apache-2.0</para>
            /// </summary>
            [NameInMap("notice")]
            [Validation(Required=false)]
            public string Notice { get; set; }

            /// <summary>
            /// <para>The version identifier of the source dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-21</para>
            /// </summary>
            [NameInMap("releaseId")]
            [Validation(Required=false)]
            public string ReleaseId { get; set; }

            /// <summary>
            /// <para>The SHA-256 checksum of the source data package.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("sha256")]
            [Validation(Required=false)]
            public string Sha256 { get; set; }

            /// <summary>
            /// <para>The URL of the upstream open-source repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://github.com/datacurve-ai/deep-swe">https://github.com/datacurve-ai/deep-swe</a></para>
            /// </summary>
            [NameInMap("sourceUrl")]
            [Validation(Required=false)]
            public string SourceUrl { get; set; }

            /// <summary>
            /// <para>The variant identifier of the source dataset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sample-20</para>
            /// </summary>
            [NameInMap("variantId")]
            [Validation(Required=false)]
            public string VariantId { get; set; }

        }

        /// <summary>
        /// <para>The time when the resource was created, in RFC 3339 format.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-06-15T10:30:00Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The name of the dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>product_faq_dataset</para>
        /// </summary>
        [NameInMap("datasetName")]
        [Validation(Required=false)]
        public string DatasetName { get; set; }

        /// <summary>
        /// <para>The description of the dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product FAQ dataset for semantic search</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Indicates whether the dataset is added to favorites.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("isFavorite")]
        [Validation(Required=false)]
        public bool? IsFavorite { get; set; }

        /// <summary>
        /// <para>The labels of the dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;Agent&quot;: [&quot;Member Marketing&quot;]
        /// }</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public Dictionary<string, List<string>> Labels { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D17DE39E-6C62-50E3-9EB7-FDE41BB0D43D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The table schema of the dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;field1&quot;: {
        ///         &quot;chn&quot;: false,
        ///         &quot;embedding&quot;: null,
        ///         &quot;jsonKeys&quot;: {
        ///             &quot;test&quot;: {
        ///                 &quot;chn&quot;: true,
        ///                 &quot;type&quot;: &quot;text&quot;
        ///             }
        ///         },
        ///         &quot;type&quot;: &quot;json&quot;
        ///     }
        /// }</para>
        /// </summary>
        [NameInMap("schema")]
        [Validation(Required=false)]
        public Dictionary<string, IndexKey> Schema { get; set; }

        /// <summary>
        /// <para>The data retention period in days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("ttlDays")]
        [Validation(Required=false)]
        public int? TtlDays { get; set; }

        /// <summary>
        /// <para>The time when the resource was last updated, in RFC 3339 format.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-06-15T11:20:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
