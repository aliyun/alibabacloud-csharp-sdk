// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class SavedQueryResource : TeaModel {
        /// <summary>
        /// <para>资源提供方，固定为 DLF。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("provider")]
        [Validation(Required=false)]
        public string Provider { get; set; }

        /// <summary>
        /// <para>可扩展的 Fusion tier 标识，例如 standard、preview。非空且不能全为空白，最多 32 个 Unicode 字符；保存时不校验规格是否已启用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("spec")]
        [Validation(Required=false)]
        public string Spec { get; set; }

    }

}
