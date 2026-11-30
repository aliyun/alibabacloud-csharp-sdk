// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class DraftMetaInfoErrorDetail : TeaModel {
        /// <summary>
        /// <para>The error message of the metadata validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Job draft metadata validation failed</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The reason for the metadata validation failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SQL语句引用的表不存在。</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

    }

}
