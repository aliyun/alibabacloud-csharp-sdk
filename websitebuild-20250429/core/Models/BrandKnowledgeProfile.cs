// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeProfile : TeaModel {
        /// <summary>
        /// <para>The differentiated advantages of the brand.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Provides implementation support based on business processes</para>
        /// </summary>
        [NameInMap("Advantages")]
        [Validation(Required=false)]
        public string Advantages { get; set; }

        /// <summary>
        /// <para>The confirmed competitors.</para>
        /// </summary>
        [NameInMap("Competitors")]
        [Validation(Required=false)]
        public List<BrandKnowledgeCompetitor> Competitors { get; set; }

        /// <summary>
        /// <para>The target customer description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Primarily serves operations teams of small and medium-sized enterprises that require cross-departmental collaboration</para>
        /// </summary>
        [NameInMap("Customers")]
        [Validation(Required=false)]
        public string Customers { get; set; }

        /// <summary>
        /// <para>The list of brand FAQs with answers.</para>
        /// </summary>
        [NameInMap("Faqs")]
        [Validation(Required=false)]
        public List<BrandKnowledgeFaq> Faqs { get; set; }

        /// <summary>
        /// <para>The profile gaps and obvious conflicts.</para>
        /// </summary>
        [NameInMap("Gaps")]
        [Validation(Required=false)]
        public BrandKnowledgeGaps Gaps { get; set; }

        /// <summary>
        /// <para>The confirmed brand aliases.</para>
        /// </summary>
        [NameInMap("IdentifierList")]
        [Validation(Required=false)]
        public List<string> IdentifierList { get; set; }

        /// <summary>
        /// <para>The brand identity description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Example Technology is a collaborative software service provider for small and medium-sized enterprises</para>
        /// </summary>
        [NameInMap("Identity")]
        [Validation(Required=false)]
        public string Identity { get; set; }

        /// <summary>
        /// <para>The list of core brand keywords.</para>
        /// </summary>
        [NameInMap("Keywords")]
        [Validation(Required=false)]
        public List<string> Keywords { get; set; }

        /// <summary>
        /// <para>The products and services description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Provides task collaboration, project progress tracking, and online approval features</para>
        /// </summary>
        [NameInMap("Offerings")]
        [Validation(Required=false)]
        public string Offerings { get; set; }

        /// <summary>
        /// <para>The brand perception based on the profile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Values ease of use and emphasizes team collaboration and operational efficiency</para>
        /// </summary>
        [NameInMap("Perception")]
        [Validation(Required=false)]
        public string Perception { get; set; }

        /// <summary>
        /// <para>The one-sentence brand positioning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Software service provider for small and medium-sized enterprises</para>
        /// </summary>
        [NameInMap("Positioning")]
        [Validation(Required=false)]
        public string Positioning { get; set; }

        /// <summary>
        /// <para>The main brand products and services.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enterprise collaboration software and implementation services</para>
        /// </summary>
        [NameInMap("Products")]
        [Validation(Required=false)]
        public string Products { get; set; }

        /// <summary>
        /// <para>The target audience of the brand.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Operations teams of small and medium-sized enterprises</para>
        /// </summary>
        [NameInMap("TargetAudience")]
        [Validation(Required=false)]
        public string TargetAudience { get; set; }

        /// <summary>
        /// <para>The writing tone for content creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Pragmatic and clear</para>
        /// </summary>
        [NameInMap("WritingTone")]
        [Validation(Required=false)]
        public string WritingTone { get; set; }

    }

}
