// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeWebsiteTask : TeaModel {
        [NameInMap("Analysis")]
        [Validation(Required=false)]
        public BrandKnowledgeProfileAnalysis Analysis { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("AnalysisStatus")]
        [Validation(Required=false)]
        public string AnalysisStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>示例科技</para>
        /// </summary>
        [NameInMap("BrandName")]
        [Validation(Required=false)]
        public string BrandName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SPECIFIED_URLS</para>
        /// </summary>
        [NameInMap("CaptureScope")]
        [Validation(Required=false)]
        public string CaptureScope { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-12-11T04:00:00Z</para>
        /// </summary>
        [NameInMap("DeadlineAt")]
        [Validation(Required=false)]
        public string DeadlineAt { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>面向企业提供软件服务</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>GEO_BRAND_OFFICIAL_SITE_UNREADABLE</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>网页读取失败</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        [NameInMap("Evidence")]
        [Validation(Required=false)]
        public List<BrandKnowledgeProfileEvidence> Evidence { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;示例科技&quot;]</para>
        /// </summary>
        [NameInMap("IdentifierList")]
        [Validation(Required=false)]
        public List<string> IdentifierList { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("ImportStatus")]
        [Validation(Required=false)]
        public string ImportStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bkb_example001</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("LatestAnalysisStatus")]
        [Validation(Required=false)]
        public string LatestAnalysisStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("LatestFetchStatus")]
        [Validation(Required=false)]
        public string LatestFetchStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("LatestImportStatus")]
        [Validation(Required=false)]
        public string LatestImportStatus { get; set; }

        [NameInMap("Pages")]
        [Validation(Required=false)]
        public List<BrandKnowledgeWebsitePage> Pages { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>COMPLETE</para>
        /// </summary>
        [NameInMap("Phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        [NameInMap("PlatformFallback")]
        [Validation(Required=false)]
        public bool? PlatformFallback { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bkm_example001</para>
        /// </summary>
        [NameInMap("RefreshMaterialId")]
        [Validation(Required=false)]
        public string RefreshMaterialId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{&quot;brandName&quot;:&quot;示例科技&quot;,&quot;description&quot;:&quot;面向企业提供协同软件&quot;,&quot;competitors&quot;:[],&quot;unknowns&quot;:[],&quot;sourcePageIds&quot;:[&quot;page_example001&quot;]}</para>
        /// </summary>
        [NameInMap("ResearchJson")]
        [Validation(Required=false)]
        public string ResearchJson { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>已确认主营业务，暂未找到可核实的公司主体名称。</para>
        /// </summary>
        [NameInMap("ResearchReason")]
        [Validation(Required=false)]
        public string ResearchReason { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>PARTIAL</para>
        /// </summary>
        [NameInMap("ResearchStatus")]
        [Validation(Required=false)]
        public string ResearchStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>CUSTOM</para>
        /// </summary>
        [NameInMap("SourceDomainType")]
        [Validation(Required=false)]
        public string SourceDomainType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://example.com/about">https://example.com/about</a></para>
        /// </summary>
        [NameInMap("SourceUrl")]
        [Validation(Required=false)]
        public string SourceUrl { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bwb_example001</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
