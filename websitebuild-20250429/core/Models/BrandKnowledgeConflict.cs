// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeConflict : TeaModel {
        /// <summary>
        /// <para>The statement in the first material.</para>
        /// </summary>
        [NameInMap("A")]
        [Validation(Required=false)]
        public BrandKnowledgeClaim A { get; set; }

        /// <summary>
        /// <para>The statement in the second material.</para>
        /// </summary>
        [NameInMap("B")]
        [Validation(Required=false)]
        public BrandKnowledgeClaim B { get; set; }

        /// <summary>
        /// <para>The conflicting item.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Starting monthly price for the Standard Edition service</para>
        /// </summary>
        [NameInMap("Topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
