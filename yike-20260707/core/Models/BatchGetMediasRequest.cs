// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class BatchGetMediasRequest : TeaModel {
        /// <summary>
        /// <para>The validity period of the authenticated file access URL, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("AuthTimeout")]
        [Validation(Required=false)]
        public long? AuthTimeout { get; set; }

        /// <summary>
        /// <para>The business configuration as a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test&quot;:&quot;codex&quot;}</para>
        /// </summary>
        [NameInMap("BizConfig")]
        [Validation(Required=false)]
        public string BizConfig { get; set; }

        /// <summary>
        /// <para>The IDs of all media assets to query, separated by commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>b48fb04483915d4f2cd8</b></b></b>,<b><b><b>c48fb37407365d4f2cd8</b></b></b></para>
        /// </summary>
        [NameInMap("MediaIds")]
        [Validation(Required=false)]
        public string MediaIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to return dynamic metadata.</para>
        /// </summary>
        [NameInMap("ReturnDynamicMeta")]
        [Validation(Required=false)]
        public bool? ReturnDynamicMeta { get; set; }

    }

}
