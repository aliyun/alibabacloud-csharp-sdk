// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictOrigin : TeaModel {
        /// <summary>
        /// <para>ISO 8601 格式，包含时区；不是同步完成时间，可为空。</para>
        /// </summary>
        [NameInMap("gmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        /// <summary>
        /// <para>新检测原样保存并返回原点业务标识，不脱敏，不返回物理行 ID。</para>
        /// </summary>
        [NameInMap("identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>新检测原样保存并返回原点名称，不脱敏；按纯文本展示。</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>独立对象或派生对象的原点类型，例如 DIRECT_WEBHOOK、CONTACT_CALLBACK。</para>
        /// </summary>
        [NameInMap("originKind")]
        [Validation(Required=false)]
        public string OriginKind { get; set; }

    }

}
