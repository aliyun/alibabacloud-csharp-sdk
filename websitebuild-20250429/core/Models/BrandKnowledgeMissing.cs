// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeMissing : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>缺少标准版与专业版的主要功能差异。</para>
        /// </summary>
        [NameInMap("Missing")]
        [Validation(Required=false)]
        public string Missing { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>补充现有的服务版本对比表。</para>
        /// </summary>
        [NameInMap("SuggestMaterial")]
        [Validation(Required=false)]
        public string SuggestMaterial { get; set; }

    }

}
