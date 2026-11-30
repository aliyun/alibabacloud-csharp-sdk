// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210220.Models
{
    public class GetStsTokenResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CCF92035-6231-5ABB-930E-1E003C32****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the temporary identity credential.</para>
        /// </summary>
        [NameInMap("StsTokenModel")]
        [Validation(Required=false)]
        public GetStsTokenResponseBodyStsTokenModel StsTokenModel { get; set; }
        public class GetStsTokenResponseBodyStsTokenModel : TeaModel {
            /// <summary>
            /// <para>The end user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alice</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

            /// <summary>
            /// <para>The logon token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v185fdd7f6d39fa7861981639366085772e150a390a5bb7b43c4e62440d94fc392b945770e1596cebe90085ce0af4d****</para>
            /// </summary>
            [NameInMap("LoginToken")]
            [Validation(Required=false)]
            public string LoginToken { get; set; }

            /// <summary>
            /// <para>The region where the user profile is stored.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn_hangzhou</para>
            /// </summary>
            [NameInMap("ProfileRegion")]
            [Validation(Required=false)]
            public string ProfileRegion { get; set; }

            /// <summary>
            /// <para>The logon session ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>be4be09e-cd00-4b4c-add7-11b4d8****</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The temporary identity credential.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sts****</para>
            /// </summary>
            [NameInMap("StsToken")]
            [Validation(Required=false)]
            public string StsToken { get; set; }

            /// <summary>
            /// <para>The tenant ID (Alibaba Cloud account UID).</para>
            /// 
            /// <b>Example:</b>
            /// <para>105552640689****</para>
            /// </summary>
            [NameInMap("TenantId")]
            [Validation(Required=false)]
            public long? TenantId { get; set; }

        }

    }

}
