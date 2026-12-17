// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class GetVideoAutoFlipJobRequest : TeaModel {
        /// <summary>
        /// <para>The task ID returned by the Submit operation. The ID cannot be empty or contain control characters. It must be 1 to 64 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vaf_1e513a549c2e45d1abfd1c1493f524a0</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The optional language for displaying error messages, such as zh-CN or en-US. This parameter only affects the displayed text and does not change the error code or task status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("YikeLang")]
        [Validation(Required=false)]
        public string YikeLang { get; set; }

    }

}
