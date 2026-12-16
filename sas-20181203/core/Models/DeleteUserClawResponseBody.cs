// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteUserClawResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DeleteUserClawResponseBodyData Data { get; set; }
        public class DeleteUserClawResponseBodyData : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>b7e2f9a4c1d84e6f9a0b3c5d7e8f1a2b</para>
            /// </summary>
            [NameInMap("ClawId")]
            [Validation(Required=false)]
            public string ClawId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>32A73759-4C0F-4801-BE98-901223ACEE9A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
