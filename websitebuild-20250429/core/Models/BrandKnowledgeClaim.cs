// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeClaim : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>标准版服务每月 2,000 元起。</para>
        /// </summary>
        [NameInMap("Claim")]
        [Validation(Required=false)]
        public string Claim { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>标准版服务每月 2,000 元起，含基础实施支持。</para>
        /// </summary>
        [NameInMap("Excerpt")]
        [Validation(Required=false)]
        public string Excerpt { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bkd_example001</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public string SourceId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>标准版服务手册</para>
        /// </summary>
        [NameInMap("SourceTitle")]
        [Validation(Required=false)]
        public string SourceTitle { get; set; }

    }

}
