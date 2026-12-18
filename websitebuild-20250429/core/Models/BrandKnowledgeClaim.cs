// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeClaim : TeaModel {
        /// <summary>
        /// <para>The claim in the material.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Standard Edition service starts at 2,000 CNY per month</para>
        /// </summary>
        [NameInMap("Claim")]
        [Validation(Required=false)]
        public string Claim { get; set; }

        /// <summary>
        /// <para>The source text excerpt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Standard Edition service starts at 2,000 CNY per month, including basic implementation support</para>
        /// </summary>
        [NameInMap("Excerpt")]
        [Validation(Required=false)]
        public string Excerpt { get; set; }

        /// <summary>
        /// <para>The source material ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bkd_example001</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public string SourceId { get; set; }

        /// <summary>
        /// <para>The source material name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Standard Edition service manual</para>
        /// </summary>
        [NameInMap("SourceTitle")]
        [Validation(Required=false)]
        public string SourceTitle { get; set; }

    }

}
