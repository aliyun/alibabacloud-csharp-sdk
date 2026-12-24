// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeConflict : TeaModel {
        [NameInMap("A")]
        [Validation(Required=false)]
        public BrandKnowledgeClaim A { get; set; }

        [NameInMap("B")]
        [Validation(Required=false)]
        public BrandKnowledgeClaim B { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>标准版服务的每月起价</para>
        /// </summary>
        [NameInMap("Topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
