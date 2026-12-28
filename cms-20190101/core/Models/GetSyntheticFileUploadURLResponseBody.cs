// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class GetSyntheticFileUploadURLResponseBody : TeaModel {
        /// <summary>
        /// <para>The file name corresponding to the upload URL. If a non-empty file name is provided, the server removes the extension and appends a UUID and a millisecond timestamp to generate this name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>root-ca_6fb87420-8de3-46c7-9a62-578adf053c11_1767225600000</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>F327B14E-7C6D-4912-A8F4-E9A12A7B5C63</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The OSS pre-signed URL used to upload the file. The URL is valid for 900 seconds. Use the <c>PUT</c> method to upload the file and set <c>Content-Type</c> to <c>application/x-www-form-urlencoded</c>. The example omits signature parameters. Use the complete temporary URL returned by the API operation for actual uploads.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/uploads/root-ca_6fb87420-8de3-46c7-9a62-578adf053c11_1767225600000">https://example.com/uploads/root-ca_6fb87420-8de3-46c7-9a62-578adf053c11_1767225600000</a></para>
        /// </summary>
        [NameInMap("UploadURL")]
        [Validation(Required=false)]
        public string UploadURL { get; set; }

    }

}
