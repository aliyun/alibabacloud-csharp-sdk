// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeCompetitor : TeaModel {
        /// <summary>
        /// <para>The competitor aliases.</para>
        /// </summary>
        [NameInMap("IdentifierList")]
        [Validation(Required=false)]
        public List<string> IdentifierList { get; set; }

        /// <summary>
        /// <para>The competitor name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample collaboration</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The competitor official website.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com">https://example.com</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public string Url { get; set; }

    }

}
