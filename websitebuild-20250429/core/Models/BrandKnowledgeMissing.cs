// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeMissing : TeaModel {
        /// <summary>
        /// <para>The content not covered in the materials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Missing the main feature differences between the Standard Edition and the Professional Edition</para>
        /// </summary>
        [NameInMap("Missing")]
        [Validation(Required=false)]
        public string Missing { get; set; }

        /// <summary>
        /// <para>The suggested supplementary materials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Supplement the existing service version comparison table</para>
        /// </summary>
        [NameInMap("SuggestMaterial")]
        [Validation(Required=false)]
        public string SuggestMaterial { get; set; }

    }

}
