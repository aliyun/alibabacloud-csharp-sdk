// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListLicenseKeysResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of collection credential metadata in the workspace. The plaintext of the credentials is not included.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListLicenseKeysResponseBodyData> Data { get; set; }
        public class ListLicenseKeysResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the credential was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:00:00.000Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The description of the collection credential. If no description is provided, null is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Application collection credential</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the credential is the default collection credential.</para>
            /// </summary>
            [NameInMap("isDefault")]
            [Validation(Required=false)]
            public bool? IsDefault { get; set; }

            /// <summary>
            /// <para>The name of the collection credential. The name is case-sensitive and must be 1 to 32 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prod01</para>
            /// </summary>
            [NameInMap("keyName")]
            [Validation(Required=false)]
            public string KeyName { get; set; }

            /// <summary>
            /// <para>The time when the credential was last modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:00:00.000Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fe39a2c1b00f4a0eb7ba4f81d983165d27809294417b4b488f4f099220d31f60</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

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
