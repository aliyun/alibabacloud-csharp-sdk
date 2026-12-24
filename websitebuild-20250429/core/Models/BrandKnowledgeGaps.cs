// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeGaps : TeaModel {
        [NameInMap("Conflicts")]
        [Validation(Required=false)]
        public List<BrandKnowledgeConflict> Conflicts { get; set; }

        [NameInMap("Missing")]
        [Validation(Required=false)]
        public List<BrandKnowledgeMissing> Missing { get; set; }

    }

}
