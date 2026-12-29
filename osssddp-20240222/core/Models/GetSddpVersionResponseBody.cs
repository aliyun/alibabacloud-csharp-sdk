// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class GetSddpVersionResponseBody : TeaModel {
        /// <summary>
        /// <para>The version number of Sensitive Data Discovery and Protection (SDDP).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public int? Content { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9A5A8001-B192-50DB-A3ED-7BF63D0741C9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
