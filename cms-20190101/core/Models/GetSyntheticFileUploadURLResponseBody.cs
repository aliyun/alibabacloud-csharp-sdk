// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class GetSyntheticFileUploadURLResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>root-ca_6fb87420-8de3-46c7-9a62-578adf053c11_1767225600000</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>F327B14E-7C6D-4912-A8F4-E9A12A7B5C63</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://example.com/uploads/root-ca_6fb87420-8de3-46c7-9a62-578adf053c11_1767225600000">https://example.com/uploads/root-ca_6fb87420-8de3-46c7-9a62-578adf053c11_1767225600000</a></para>
        /// </summary>
        [NameInMap("UploadURL")]
        [Validation(Required=false)]
        public string UploadURL { get; set; }

    }

}
