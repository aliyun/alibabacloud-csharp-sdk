// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetLicenseKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The access credential details.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetLicenseKeyResponseBodyData Data { get; set; }
        public class GetLicenseKeyResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:00:00.000Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The description of the purpose of the access credential. If not specified, null is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Application access credential</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the access credential is the default credential.</para>
            /// </summary>
            [NameInMap("isDefault")]
            [Validation(Required=false)]
            public bool? IsDefault { get; set; }

            /// <summary>
            /// <para>The name of the access credential. The name is case-sensitive and must be 1 to 32 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prod01</para>
            /// </summary>
            [NameInMap("keyName")]
            [Validation(Required=false)]
            public string KeyName { get; set; }

            /// <summary>
            /// <para>The plaintext value of the access credential. Keep it secure and avoid writing it to logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-license-key-****</para>
            /// </summary>
            [NameInMap("licenseKey")]
            [Validation(Required=false)]
            public string LicenseKey { get; set; }

            /// <summary>
            /// <para>The last modified time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:00:00.000Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-1234-4ABC-8DEF-1234567890AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
